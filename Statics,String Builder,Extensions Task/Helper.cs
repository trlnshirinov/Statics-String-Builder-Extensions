using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Statics_String_Builder_Extensions_Task
{
    public static class Helper
    {
        public static bool IsOdd(this int number)
        {
            return number % 2 != 0;

        }

        public static bool IsEven(this int number)
        {
            return number % 2 == 0;
        }
        public static bool HasDigit(this string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }
            foreach (char c in text)
            {
                if (char.IsDigit(c))
                {
                    return true;
                }
            }
            return false;
        }
        public static bool CheckPassword(this string password)
        {
            if(string.IsNullOrEmpty(password) || password.Length < 8)
            {
                return false;
            }
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;

            foreach(char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                if (hasUpper && hasLower && hasDigit)
                {
                    return true;
                }
            }
            return false;
        }
        public static string Capitalize(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return text;
            }
            if (text.Length == 1)
            {
                return char.ToUpper(text[0]).ToString();
            }
            return char.ToUpper(text[0]) + text.Substring(1).ToLower();
        }
        public static string CusotomSubstring(this string text, int sartIndex)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }
            if (sartIndex < 0 || sartIndex >= text.Length)
            {
                return string.Empty;
            }
            int length = text.Length - sartIndex;
            char[] result = new char[length];

            for (int i = 0; i < length; i++)
            {
                result[i] = text[sartIndex + i];
            }
            return new string(result);
        }
        public static string CustomSubstring(this string text, int startIndex, int length)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            if (startIndex < 0 || length <= 0 || startIndex >= text.Length)
                return string.Empty;

            if (startIndex + length > text.Length)
                length = text.Length - startIndex;

            char[] result = new char[length];

            for (int i = 0; i < length; i++)
                result[i] = text[startIndex + i];

            return new string(result);
        }

        public static bool CustomContains(this string text, string value)
        {
            if (string .IsNullOrEmpty(text) || string.IsNullOrEmpty(value))
                return false;
            if (value.Length > text.Length)
                return false;

            for (int i = 0; i <= text.Length - value.Length; i++)
            {
                int j;
                for (j = 0; j < value.Length; j++)
                {
                    if (text[i + j] != value[j])
                        break;
                }
                if (j == value.Length)
                    return true;
            }
            return false;
        }
        public static bool CustomContains(this string text, char ch)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            foreach (char c in text)
            {
                if (c == ch)
                    return true;
            }
            return false;
        }

    }
}
