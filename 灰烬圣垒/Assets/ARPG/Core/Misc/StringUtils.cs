using UnityEngine;
using System.Text.RegularExpressions;

namespace PLAYERTWO.ARPGProject
{
    public class StringUtils
    {
        public static string ConvertToTitleCase(string input)
        {
            var result = Regex.Replace(input, @"([a-z])([A-Z])", "$1 $2");
            result = Regex.Replace(result, @"([A-Z])([A-Z][a-z])", "$1 $2");
            result = char.ToUpper(result[0]) + result.Substring(1);
            return result;
        }

        public static string StringWithColor(string input, Color color)
        {
            var hex = ColorUtility.ToHtmlStringRGB(color);
            return $"<color=#{hex}>{input}</color>";
        }
    }
}
