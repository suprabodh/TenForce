using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Test_Taste_Console_Application.Utilities
{
    public static class ConsoleWriter
    {
        public static void CreateLine(int[] columnSizes)
        {
            var stringBuilder = new StringBuilder();

            for (var i = 0; i < columnSizes.Length; i++)
            {
                stringBuilder.Append(string.Concat(Enumerable.Repeat('-', columnSizes[i])));
                if (i != columnSizes.Length - 1)
                {
                    stringBuilder.Append('+');
                }
            }

            Console.WriteLine(stringBuilder.ToString());
            stringBuilder.Clear();
        }

        public static void CreateText(string[] columnLabels, int[] columnSizes)
        {
            if (!columnLabels.Length.Equals(columnSizes.Length))
            {
                return;
            }

            var result = string.Empty;
            var currentPosition = 0;
            for (var i = 0; i < columnLabels.Length; i++)
            {
                currentPosition += columnSizes[i];
                result += columnLabels[i];
                if (i != columnLabels.Length - 1)
                {
                    result = result.PadRight(currentPosition + i);
                    result += '|';
                }
            }

            Console.WriteLine(result);
        }

        public static void CreateHeader(string[] columnLabels, int[] columnSizes)
        {
            CreateLine(columnSizes);
            CreateText(columnLabels, columnSizes);
            CreateLine(columnSizes);
        }

        public static void CreateEmptyLines(int totalEmptyLines)
        {
            for (var i = 0; i < totalEmptyLines; i++)
            {
                Console.WriteLine();
            }
        }
    }
}
