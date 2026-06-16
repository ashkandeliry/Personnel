using DbUp;
using DbUp.Engine;
using DbUp.Helpers;
using DbUp.Support;
using System.Globalization;
using System.Reflection;


namespace Service.Infrastructure.DAL
{
    public static class DbUpdater
    {
        public static void DbUpServiceRunner(string connectionString)
        {
            try
            {
                //var assembly = typeof(ReadAssembly).Assembly;
                //var assembly = Assembly.GetExecutingAssembly();
                var assembly = typeof(DbUpdater).Assembly;
                if (assembly != null)
                {
                    var getManifestResourceNames = assembly.GetManifestResourceNames();
                    var dateValidationResult = ValidateScriptDates(getManifestResourceNames, assembly);
                    if (dateValidationResult)
                    {
                        foreach (var config in ScriptExecutionConfigs())
                        {
                            var scripts = FilterScripts(getManifestResourceNames, assembly, config.Filter);
                            ExecScripts(connectionString, config, scripts);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Database migration failed!");
                Console.WriteLine(ex);
                Console.ResetColor();
            }

        }
        /// <summary>
        /// اجرای نهایی اسکریپت ها
        /// </summary>
        /// <param name="connectionString"></param>
        /// <param name="config"></param>
        /// <param name="scripts"></param>
        /// <param name="logger"></param>
        //private static void ExecScripts(string connectionString, ScriptExecutionConfig config, List<SqlScript> scripts)
        //{
        //    PrintSectionStartOrEnd(config.SectionName, SectionStatus.Start);
        //    DatabaseUpgradeResult databaseUpgradeResult = null;
        //    if (scripts.Any())
        //    {
        //        if (config.ScriptType == ScriptType.RunOnce)
        //        {
        //            var upgrader = DeployChanges.To
        //                .SqlDatabase(connectionString)
        //                .WithScripts(scripts)
        //                .LogToConsole()
        //                .Build();
        //            if (upgrader.IsUpgradeRequired())
        //                databaseUpgradeResult = upgrader.PerformUpgrade();
        //        }
        //        else
        //        {
        //            var upgrader = DeployChanges.To
        //           .SqlDatabase(connectionString)
        //           .WithScripts(scripts)
        //           .JournalTo(new NullJournal())
        //           .LogToConsole()
        //           .Build();
        //            databaseUpgradeResult = upgrader.PerformUpgrade();
        //        }
        //        //if (databaseUpgradeResult != null)
        //        //{
        //        //    if (!databaseUpgradeResult.Successful)
        //        //    {
        //        //        Console.ForegroundColor = ConsoleColor.Red;
        //        //        Console.WriteLine($"*** {config.SectionName} failed on: {databaseUpgradeResult.ErrorScript.Name} : {databaseUpgradeResult.Error.Message}");
        //        //    }
        //        //    foreach (var item in databaseUpgradeResult.Scripts)
        //        //    {
        //        //        Console.ForegroundColor = ConsoleColor.Green;
        //        //        Console.WriteLine($"*** {config.SectionName} success on: {item.Name}");
        //        //    }
        //        //}
        //    }
        //    PrintSectionStartOrEnd(config.SectionName, SectionStatus.End);
        //}
        private static void ExecScripts(
    string connectionString,
    ScriptExecutionConfig config,
    List<SqlScript> scripts)
        {
            PrintSectionStartOrEnd(config.SectionName, SectionStatus.Start);

            if (!scripts.Any())
            {
                PrintSectionStartOrEnd(config.SectionName, SectionStatus.End);
                return;
            }

            DatabaseUpgradeResult databaseUpgradeResult;

            if (config.ScriptType == ScriptType.RunOnce)
            {
                var upgrader = DeployChanges.To
                    .SqlDatabase(connectionString)
                    .WithScripts(scripts)
                    .LogToConsole()
                    .Build();

                if (!upgrader.IsUpgradeRequired())
                {
                    PrintSectionStartOrEnd(config.SectionName, SectionStatus.End);
                    return;
                }

                databaseUpgradeResult = upgrader.PerformUpgrade();
            }
            else
            {
                var upgrader = DeployChanges.To
                    .SqlDatabase(connectionString)
                    .WithScripts(scripts)
                    .JournalTo(new NullJournal())
                    .LogToConsole()
                    .Build();

                databaseUpgradeResult = upgrader.PerformUpgrade();
            }

            if (!databaseUpgradeResult.Successful)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{config.SectionName} failed.");
                Console.WriteLine(databaseUpgradeResult.ErrorScript?.Name);
                Console.WriteLine(databaseUpgradeResult.Error);
                Console.ResetColor();

                throw databaseUpgradeResult.Error;
            }

            foreach (var item in databaseUpgradeResult.Scripts)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{config.SectionName} success: {item.Name}");
            }

            Console.ResetColor();
            PrintSectionStartOrEnd(config.SectionName, SectionStatus.End);
        }

        /// <summary>
        /// بررسی و پرینت تاریخ های نامعتبر
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="logger"></param>
        private static bool ValidateScriptDates(IEnumerable<string> getManifestResourceNames, Assembly assembly)
        {
            var invalids = new List<string>();
            var resources = getManifestResourceNames.Where(n => n.EndsWith(".sql", StringComparison.OrdinalIgnoreCase));

            foreach (var name in resources)
            {
                var reader = new StreamReader(assembly.GetManifestResourceStream(name));
                var firstLine = reader.ReadLine();
                if (!TryParseScriptDate(firstLine, out _, out var error))
                    invalids.Add($"{error} : {name}");
            }

            if (invalids.Any())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid script dates:");
                invalids.ForEach(Console.WriteLine);
                Console.ResetColor();
                return false;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("All script dates are valid.");
                Console.ResetColor();
                return true;
            }
        }

        /// <summary>
        /// متد بررسی تاریخ اسکریپت
        /// </summary>
        /// <param name="firstLine"></param>
        /// <param name="date"></param>
        /// <param name="error"></param>
        /// <returns></returns>
        private static bool TryParseScriptDate(string firstLine, out DateTime date, out string error)
        {
            date = default;
            error = null;
            if (string.IsNullOrWhiteSpace(firstLine) || !firstLine.StartsWith("--"))
            {
                error = "Missing date comment";
                return false;
            }

            var str = firstLine.Substring(2).Trim();
            if (!DateTime.TryParseExact(str, "yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                error = $"Invalid date format '{str}'";
                return false;
            }

            return true;
        }

        /// <summary>
        /// پرینت های کنسول
        /// </summary>
        /// <param name="section"></param>
        /// <param name="status"></param>
        private static void PrintSectionStartOrEnd(string section, SectionStatus status)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            if (status == SectionStatus.Start)
                Console.WriteLine($"{section} is running...");
            if (status == SectionStatus.End)
                Console.WriteLine($"{section} is Finished.");
            Console.ResetColor();
        }

        /// <summary>
        /// فیتر اسکریپت ها بر اساس فیلترهای اعمال شده برای هر بخش
        /// </summary>
        /// <param name="getManifestResourceNames"></param>
        /// <param name="assembly"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        private static List<SqlScript> FilterScripts(IEnumerable<string> getManifestResourceNames, Assembly assembly, Func<string, bool> filter)
        {
            //var logger = LogManager.GetCurrentClassLogger();
            var scripts = new List<SqlScript>();
            List<string> resourceNames = new List<string>();
            resourceNames = getManifestResourceNames.OrderBy(o => o).Where(n => n.EndsWith(".sql", StringComparison.OrdinalIgnoreCase) && filter(n)).ToList();
            foreach (var name in resourceNames)
            {
                var reader = new StreamReader(assembly.GetManifestResourceStream(name));
                var firstLine = reader.ReadLine();
                if (!TryParseScriptDate(firstLine, out var date, out var error))
                    continue;
                var content = reader.ReadToEnd();
                var script = new SqlScript(name + "--" + date.ToString("yyyyMMddHHmmss"), content);
                scripts.Add(script);
            }
            return scripts;
        }
        /// <summary>
        /// کانفیگ و فیلتر اسکریپت هایی که باید در هر بخش اجرا شوند
        /// </summary>
        /// <returns></returns>
        private static List<ScriptExecutionConfig> ScriptExecutionConfigs()
        {
            List<ScriptExecutionConfig> Configs = new List<ScriptExecutionConfig>
        {
            new ScriptExecutionConfig
            {
                SectionName = "PreDeployment.everytime",
                ScriptType = ScriptType.RunAlways,
                Filter = name => name.ToLower().Contains("predeployment.everytime"),
                FilterText = "name => name.ToLower().Contains('predeployment.everytime')"
            },
            new ScriptExecutionConfig
            {
                SectionName = "PreDeployment",
                ScriptType = ScriptType.RunOnce,
                Filter = name => name.ToLower().Contains("predeployment") && name.ToLower().Contains("schema") && !name.ToLower().Contains("everytime"),
                FilterText = "name => name.ToLower().Contains('predeployment') && name.ToLower().Contains('schema') && !name.ToLower().Contains('everytime')"
            },
            new ScriptExecutionConfig
            {
                SectionName = "Deployment",
                ScriptType = ScriptType.RunOnce,
                Filter = name => name.ToLower().Contains("deployment") && name.ToLower().Contains("schema") && !name.ToLower().Contains("everytime") && !name.ToLower().Contains("predeployment") && !name.ToLower().Contains("postdeployment"),
                FilterText = "name => name.ToLower().Contains('deployment') && name.ToLower().Contains('schema') && !name.ToLower().Contains('everytime') && !name.ToLower().Contains('predeployment') && !name.ToLower().Contains('postdeployment')"
            },
            new ScriptExecutionConfig
            {
                SectionName = "PostDeployment",
                ScriptType = ScriptType.RunOnce,
                Filter = name => name.ToLower().Contains("postdeployment") && name.ToLower().Contains("schema") && !name.ToLower().Contains("everytime"),
                FilterText = "name => name.ToLower().Contains('postdeployment') && name.ToLower().Contains('schema') && !name.ToLower().Contains('everytime')"
            },
            new ScriptExecutionConfig
            {
                SectionName = "PostDeployment.Everytime",
                ScriptType = ScriptType.RunAlways,
                Filter = name => name.ToLower().Contains("postdeployment.everytime"),
                FilterText = "name => name.ToLower().Contains('postdeployment.everytime')"
            }
        };

            return Configs;
        }
        public class ScriptExecutionConfig
        {
            public string SectionName { get; set; }
            public ScriptType ScriptType { get; set; }
            public Func<string, bool> Filter { get; set; }
            public string FilterText { get; set; }
        }

        public enum SectionStatus
        {
            Start,
            End
        }

    }
}
