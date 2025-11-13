using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace HRBoxLibrary.Helper.Extensions
{
    public static class DateTools
    {
        public static string MiladiToShamsi(DateTime miladiDateTime)
        {
            try
            {
                PersianCalendar pc = new PersianCalendar();
                string month = pc.GetMonth(miladiDateTime) > 9 ? pc.GetMonth(miladiDateTime) + "" : "0" + pc.GetMonth(miladiDateTime);
                string day = pc.GetDayOfMonth(miladiDateTime) > 9 ? pc.GetDayOfMonth(miladiDateTime) + "" : "0" + pc.GetDayOfMonth(miladiDateTime);
                return string.Format("{0}/{1}/{2}", pc.GetYear(miladiDateTime), month, day);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static string ShamsiToMiladi(string shamsiDateTime)
        {
            try
            {
                PersianCalendar pc = new PersianCalendar();
                int year = int.Parse(shamsiDateTime.Substring(0, 4));
                int month = int.Parse(shamsiDateTime.Substring(5, 2));
                int day = int.Parse(shamsiDateTime.Substring(8, 2));
                return pc.ToDateTime(year, month, day, 0, 0, 0, 0).ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static string GetPersianDate(string ShamsiDate)
        {
            int day = 0, MonthDay = 0, Month = 0, Year = 0;
            string[] SpliteDate = ShamsiDate.Split(" ");
            if (SpliteDate.Length == 10)
            {
                switch (SpliteDate[0])
                {
                    case "شنبه":
                        day = 0;
                        break;
                    case "یکشنبه":
                        day = 1;
                        break;
                    case "دوشنبه":
                        day = 2;
                        break;
                    case "سه":
                        day = 3;
                        break;
                    case "چهار":
                        day = 4;
                        break;
                    case "پنج":
                        day = 5;
                        break;
                    default:
                        day = 6;
                        break;
                }
                MonthDay = int.Parse(PersianToEnglish(SpliteDate[2]));
                Year = int.Parse(PersianToEnglish(SpliteDate[4]));
                switch (SpliteDate[3])
                {
                    case "فروردین":
                        Month = 1;
                        break;
                    case "اردیبهشت":
                        Month = 2;
                        break;
                    case "خرداد":
                        Month = 3;
                        break;
                    case "تیر":
                        Month = 4;
                        break;
                    case "مرداد":
                        Month = 5;
                        break;
                    case "شهریور":
                        Month = 6;
                        break;
                    case "مهر":
                        Month = 7;
                        break;
                    case "آبان":
                        Month = 8;
                        break;
                    case "آذر":
                        Month = 9;
                        break;
                    case "دی":
                        Month = 10;
                        break;
                    case "بهمن":
                        Month = 11;
                        break;
                    default:
                        Month = 12;
                        break;
                }
            }
            else
            {
                switch (SpliteDate[0])
                {
                    case "شنبه":
                        day = 0;
                        break;
                    case "یکشنبه":
                        day = 1;
                        break;
                    case "دوشنبه":
                        day = 2;
                        break;
                    case "سه":
                        day = 3;
                        break;
                    case "چهار":
                        day = 4;
                        break;
                    case "پنج":
                        day = 5;
                        break;
                    default:
                        day = 6;
                        break;
                }
                MonthDay = int.Parse(PersianToEnglish(SpliteDate[1]));
                Year = int.Parse(PersianToEnglish(SpliteDate[3]));
                switch (SpliteDate[2])
                {
                    case "فروردین":
                        Month = 1;
                        break;
                    case "اردیبهشت":
                        Month = 2;
                        break;
                    case "خرداد":
                        Month = 3;
                        break;
                    case "تیر":
                        Month = 4;
                        break;
                    case "مرداد":
                        Month = 5;
                        break;
                    case "شهریور":
                        Month = 6;
                        break;
                    case "مهر":
                        Month = 7;
                        break;
                    case "آبان":
                        Month = 8;
                        break;
                    case "آذر":
                        Month = 9;
                        break;
                    case "دی":
                        Month = 10;
                        break;
                    case "بهمن":
                        Month = 11;
                        break;
                    default:
                        Month = 12;
                        break;
                }
            }
            return Year.ToString() + "/" + Month.ToString() + "/" + MonthDay.ToString() + " " + day;
        }

        public static string PersianToEnglish(string persianStr)
        {
            Dictionary<char, char> LettersDictionary = new Dictionary<char, char>
            {
                ['۰'] = '0',
                ['۱'] = '1',
                ['۲'] = '2',
                ['۳'] = '3',
                ['۴'] = '4',
                ['۵'] = '5',
                ['۶'] = '6',
                ['۷'] = '7',
                ['۸'] = '8',
                ['۹'] = '9'
            };
            string NewCharStr = "";
            foreach (char item in persianStr)
            {
                NewCharStr += LettersDictionary[item];
            }
            return NewCharStr;
        }
        public static string GetShamsiMonthTitle(this byte id)
        {
            string month = "";
            switch (id)
            {
                case 1:
                    month = "فروردین";
                    break;
                case 2:
                    month = "اردیبهشت";
                    break;
                case 3:
                    month = "خرداد";
                    break;
                case 4:
                    month = "تیر";
                    break;
                case 5:
                    month = "مرداد";
                    break;
                case 6:
                    month = "شهریور";
                    break;
                case 7:
                    month = "مهر";
                    break;
                case 8:
                    month = "آبان";
                    break;
                case 9:
                    month = "آذر";
                    break;
                case 10:
                    month = "دی";
                    break;
                case 11:
                    month = "بهمن";
                    break;
                case 12:
                    month = "اسفند";
                    break;

            }
            return month;
        }

        public static string GetTime(DateTime dateTime)
        {
            return dateTime.ToString("hh:mm tt");
        }

    }


}
