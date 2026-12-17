using System;
using System.Collections.Generic;
using System.IO;

namespace Core
{
    public static class FileManager
    {
        private static char[] separators = new char[] { ' ', ';' }; 

        public static PairSamples LoadSamples(string pathToSamples)
        {
            List<double> x = new List<double>();
            List<double> y = new List<double>();

            int lineCount = 1;

            foreach (string line in File.ReadAllLines(pathToSamples))
            {
                string[] parts = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 2)
                {
                    throw new IncorrectSamplesFileException(
                        String.Format("Ошибка в строке {0} по номеру {1}. " +
                        "Некорректное число столбцов: {2}. " +
                        "Выборки должно быть две", line, lineCount, parts.Length));
                }

                x.Add(double.Parse(parts[0]));
                y.Add(double.Parse(parts[1]));

                ++lineCount;
            }

            return new PairSamples(new Sample(x), new Sample(y));
        }

        public static void WriteCorrelationResult(string pathToSave, string correlationResult)
        {
            File.WriteAllText(pathToSave, correlationResult);
        }
    }
}
