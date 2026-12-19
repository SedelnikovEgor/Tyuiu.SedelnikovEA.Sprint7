using System;
using System.IO;

namespace Tyuiu.SedelnikovEA.Sprint7.V1.Lib
{
    public class DataService
    {
        public string[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;

            string[,] arrayValues = new string[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = line_r[c];
                }
            }
            return arrayValues;
        }

        public int GetCount(string[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            return rows;
        }

        public double GetSum(string[,] matrix, int colIndex)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            double sum = 0;

            for (int r = 0; r < rows; r++)
            {
                try
                {
                    double val = Convert.ToDouble(matrix[r, colIndex]);
                    sum = sum + val;
                }
                catch
                {
                }
            }
            return Math.Round(sum, 2);
        }

        public double GetAverage(string[,] matrix, int colIndex)
        {
            int count = GetCount(matrix);
            if (count == 0)
            {
                return 0;
            }
            double sum = GetSum(matrix, colIndex);
            return Math.Round(sum / count, 2);
        }

        public double GetMin(string[,] matrix, int colIndex)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            double min = 1000000;
            bool found = false;

            for (int r = 0; r < rows; r++)
            {
                try
                {
                    double val = Convert.ToDouble(matrix[r, colIndex]);
                    if (val < min)
                    {
                        min = val;
                        found = true;
                    }
                }
                catch
                {
                }
            }

            if (found == false)
            {
                return 0;
            }
            return min;
        }

        public double GetMax(string[,] matrix, int colIndex)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            double max = -1000000;
            bool found = false;

            for (int r = 0; r < rows; r++)
            {
                try
                {
                    double val = Convert.ToDouble(matrix[r, colIndex]);
                    if (val > max)
                    {
                        max = val;
                        found = true;
                    }
                }
                catch
                {
                }
            }

            if (found == false)
            {
                return 0;
            }
            return max;
        }

        public string[,] SortByColumn(string[,] matrix, int colIndex, bool ascending)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int cols = matrix.Length / rows;
            string[,] sorted = new string[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    sorted[r, c] = matrix[r, c];
                }
            }

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - i - 1; j++)
                {
                    double v1 = 0;
                    double v2 = 0;
                    try
                    {
                        v1 = Convert.ToDouble(sorted[j, colIndex]);
                    }
                    catch
                    {
                    }

                    try
                    {
                        v2 = Convert.ToDouble(sorted[j + 1, colIndex]);
                    }
                    catch
                    {
                    }

                    bool needSwap = false;
                    if (ascending == true)
                    {
                        if (v1 > v2)
                        {
                            needSwap = true;
                        }
                    }
                    else
                    {
                        if (v1 < v2)
                        {
                            needSwap = true;
                        }
                    }

                    if (needSwap == true)
                    {
                        for (int c = 0; c < cols; c++)
                        {
                            string temp = sorted[j, c];
                            sorted[j, c] = sorted[j + 1, c];
                            sorted[j + 1, c] = temp;
                        }
                    }
                }
            }
            return sorted;
        }
    }
}