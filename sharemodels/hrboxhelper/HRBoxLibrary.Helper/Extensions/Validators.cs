using System;
using System.Collections.Generic;
using System.Text;

namespace HRBoxLibrary.Helper.Extensions
{
    public class ExtValidators
    {
        public bool IsValidEmail(string email)
        {
            var trimmedEmail = email.Trim();

            if (trimmedEmail.EndsWith("."))
            {
                return false; // suggested by @TK-421
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == trimmedEmail;
            }
            catch
            {
                return false;
            }
        }
        public static string NumberToEn(string num)
        {
            if (string.IsNullOrEmpty(num))
                return "";
            return num.Replace("۰", "0").Replace("۱", "1").Replace("۲", "2")
                .Replace("۳", "3").Replace("۴", "4").Replace("۵", "5")
                .Replace("۶", "6").Replace("۷", "7").Replace("۸", "8").Replace("۹", "9");
        }
        public static bool IsNumber(object obj)
        {
            if (obj == null)
                return false;
            var text = obj.ToString();
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }
            bool isNumeric = text.All(char.IsDigit);
            return isNumeric;
        }
        public static bool IsPersian(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }
            bool isPersian = input.All(c =>
           (c >= '\u0600' && c <= '\u06FF') || // حروف و علائم فارسی
           (c >= '\u0750' && c <= '\u077F') || // حروف اضافی عربی
           (c >= '\u08A0' && c <= '\u08FF') || // حروف اضافه عربی
           (c >= '\uFB50' && c <= '\uFDFF') || // حروف تغییرشکل‌یافته فارسی و عربی
           (c >= '\uFE70' && c <= '\uFEFF') || // انواع مختلف علائم فارسی/عربی
                                               //(c >= '\u060C' && c <= '\u061B') || // علائم مانند "،" و "؛"
           c == ' '); // فضای خالی

            return isPersian;
        }
        public static bool TryFixMobile(ref string mobile)
        {
            mobile = NumberToEn(mobile);
            if (IsNumber(mobile) == false)
                return false;
            if (mobile.Length == 0)
            {
                return false;
            }
            if (mobile.StartsWith("0"))
                mobile = mobile.Substring(1);
            if (mobile.Length > 10)
                mobile = mobile.Substring(0, 10);
            if (mobile.Length != 10)
                return false;
            mobile = "0" + mobile;
            return true;
        }
        public static bool IsMobile(string mobile)
        {
            if (IsNumber(mobile) == false || mobile.StartsWith("09") == false || mobile.Length != 11)
                return false;
            return true;
        }
        public static bool IsNationalCode(string meli_code)
        {
            if (IsNumber(meli_code) == false || meli_code.Length != 10)
                return false;
            if (meli_code.Distinct().Count() == 1)//111111111-2222222222
            {
                return false;
            }
            var charsCode = meli_code.ToCharArray().Select(o => o.ToString()).ToList();
            var c = Convert.ToInt32(charsCode[9]);
            var n = Convert.ToInt32(charsCode[0]) * 10 + Convert.ToInt32(charsCode[1]) * 9 + Convert.ToInt32(charsCode[2]) * 8 + Convert.ToInt32(charsCode[3]) * 7 + Convert.ToInt32(charsCode[4]) * 6 + Convert.ToInt32(charsCode[5]) * 5 + Convert.ToInt32(charsCode[6]) * 4 + Convert.ToInt32(charsCode[7]) * 3 + Convert.ToInt32(charsCode[8]) * 2;
            var r = n - Convert.ToInt32(n / 11) * 11;
            if ((r == 0 && c == 0) || (r == 1 && c == 1) || (r > 1 && c == 11 - r))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
