using static Salary.Core.Model.Enums;

namespace Salary.Core.Model
{
    public class StaticModelsForDnnOUptput
    {
        public StaticVMDnnOutPut Ezafekar { get; set; } = new StaticVMDnnOutPut { DnnValue = "80:45" };
        public StaticVMDnnOutPut Kasrkar { get; set; } = new StaticVMDnnOutPut { DnnValue = "80:45" };
        public StaticVMDnnOutPut Ghebat { get; set; } = new StaticVMDnnOutPut {DnnValue = "80:45" };
        public StaticVMDnnOutPut Tajil { get; set; } = new StaticVMDnnOutPut {DnnValue = "80:45" };
        public StaticVMDnnOutPut Takhir { get; set; } = new StaticVMDnnOutPut {DnnValue = "80:45" };
        public StaticVMDnnOutPut ShabKari { get; set; } = new StaticVMDnnOutPut {DnnValue = "80:45" };
        public StaticVMDnnOutPut Mamurieat { get; set; } = new StaticVMDnnOutPut {DnnValue = "80:45" };
    }


    //در صورت عوض شدن نام ها دیتابیس هم بروز رسانی شود 
    // KarChartBase_AttendanceParameters
    public class AttendanceStaticModels
    {
        public StaticVM Ezafekar { get; set; }  
        public StaticVM Kasrkar { get; set; }
        public StaticVM Ghebat { get; set; }
        public StaticVM Tajil { get; set; }
        public StaticVM Takhir { get; set; }
        public StaticVM ShabKari { get; set; }
        public StaticVM Mamurieat { get; set; }
    }

    public class StaticVMDnnOutPut
    {
        public string DnnValue { get; set; }
    }
    
    public class SeparateDnnOutPut
    {
        public decimal Hour { get; set; }
        public decimal Minut { get; set; }
    }


    public class StaticVM
    {
        public decimal Zarib { get; set; }

        public Operands operands { get; set; }

        public string DnnValue { get; set; }
        
        public Guid AttendanceParametrId { get; set; }

        public decimal? Y { get; set; }

        public decimal? X { get; set; }
    }
}
