using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Text.RegularExpressions;

namespace MultipleChoise.Utils
{
    public class ManageUltimate
    {

        public static string NomalizationString(String sto)
        {
            string patternString = "";
            string st = sto.Trim();

            Regex.Replace(st, @"\s+", " ");
            Regex.Replace(st, @"\.\S*", ". ");
            Regex.Replace(st, @";\S*", "; ");
            Regex.Replace(st, @"\?\s*", "? ");
            Regex.Replace(st, @",\S*", ", ");
            st = Regex.Replace(st, @"(?<= \.\s)\p{Ll}", m => m.Value.ToUpper());

            patternString = st;
            return patternString;
        }
    }
}
