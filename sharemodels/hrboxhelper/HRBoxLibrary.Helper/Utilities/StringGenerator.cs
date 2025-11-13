using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRBoxLibrary.Helper.Utilities
{
    public class StringGenerator
    {
        public static string RandomConfirmationCode()
        {
            Random random = new Random();

            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, 5)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        public static List<int> GetIntListFromText(string text, char split = ',', string ignorDefaultValue = "")
        {
            List<int> numList = new List<int>();
            if (string.IsNullOrEmpty(text))
            {
                return numList;
            }
            if (text.Trim() == ignorDefaultValue.Trim())
            {
                return numList;
            }
            var splitData = text.Split(split);
            int number = -1;
            foreach (var num in splitData)
            {
                if (int.TryParse(num, out number))
                {
                    numList.Add(number);
                }
            }
            return numList;
        }

    }
}
