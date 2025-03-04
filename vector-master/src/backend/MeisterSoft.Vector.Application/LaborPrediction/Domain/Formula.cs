using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain
{
    public static class Formula
    {
        public static string Normalize(string formula)
        {
            return formula?.Trim().ToLower();
        }

        public static string[] GetVariableNames(string formula)
        {
            if (formula == null)
                return new string[0];

            const string splitChars = "+-*/()^ ";
            char[] splitCharsArray = splitChars.ToCharArray();

            return formula.Split(splitCharsArray, StringSplitOptions.RemoveEmptyEntries);
        }

        public static char[] GetInvalidCharacters(string formula)
        {
            var invalidCharacters = new List<char>();

            foreach (var charapter in formula)
            {
                if (Regex.IsMatch(charapter.ToString(), 
                    $@"^[{MarkValidator.ValidCharaptersInFormulaAsRegex}]$") == false)
                    invalidCharacters.Add(charapter);
            }

            return invalidCharacters.ToArray();
        }
    }
}
