using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Utilidades
{
    public class Clean
    {

        public static string SanitizeString(string input)
        {
            // Convertir el string a minúsculas
            input = input.ToLowerInvariant();

            // Reemplazar las tildes y acentos por letras sin acento
            input = input.Normalize(NormalizationForm.FormD); // Descomponer caracteres Unicode
            StringBuilder sb = new StringBuilder();
            foreach (char c in input)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            // Eliminar todos los caracteres especiales y espacios dejando solo a-z y 0-9
            string sanitized = Regex.Replace(sb.ToString(), @"[^a-z0-9]", "");

            return sanitized;
        }
    }
}
