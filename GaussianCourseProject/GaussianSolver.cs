using System;
using System.Text;

namespace GaussianCourseProject
{
    public class GaussianSolver
    {
        private const double EPS = 0.000001;

        public GaussianResult Solve(double[,] matrix)
        {
            GaussianResult result = new GaussianResult();
            StringBuilder steps = new StringBuilder();

            int n = matrix.GetLength(0);

            steps.AppendLine("Начальная расширенная матрица:");
            steps.AppendLine(MatrixToString(matrix, n));

            // Прямой ход метода Гаусса
            for (int k = 0; k < n; k++)
            {
                steps.AppendLine("Шаг " + (k + 1));
                steps.AppendLine("Работаем со столбцом x" + (k + 1));

                // Если главный элемент равен нулю, пробуем найти строку ниже и поменять местами
                if (Math.Abs(matrix[k, k]) < EPS)
                {
                    int swapRow = -1;

                    for (int i = k + 1; i < n; i++)
                    {
                        if (Math.Abs(matrix[i, k]) > EPS)
                        {
                            swapRow = i;
                            break;
                        }
                    }

                    if (swapRow != -1)
                    {
                        SwapRows(matrix, k, swapRow, n);
                        steps.AppendLine("Главный элемент был равен нулю.");
                        steps.AppendLine("Меняем строки " + (k + 1) + " и " + (swapRow + 1) + " местами.");
                        steps.AppendLine(MatrixToString(matrix, n));
                    }
                }

                if (Math.Abs(matrix[k, k]) < EPS)
                {
                    steps.AppendLine("Главный элемент всё ещё равен нулю. Переходим дальше.");
                    continue;
                }

                for (int i = k + 1; i < n; i++)
                {
                    double coefficient = matrix[i, k] / matrix[k, k];

                    steps.AppendLine("Зануляем элемент в строке " + (i + 1) + ", столбце " + (k + 1));
                    steps.AppendLine("k = " + matrix[i, k].ToString("0.###") + " / " + matrix[k, k].ToString("0.###") + " = " + coefficient.ToString("0.###"));
                    steps.AppendLine("R" + (i + 1) + " = R" + (i + 1) + " - k * R" + (k + 1));

                    for (int j = k; j <= n; j++)
                    {
                        matrix[i, j] = matrix[i, j] - coefficient * matrix[k, j];
                    }

                    steps.AppendLine(MatrixToString(matrix, n));
                }
            }

            string status = CheckSystemStatus(matrix, n);

            if (status == "Нет решений")
            {
                result.IsSuccess = false;
                result.Status = "Нет решений";
                result.Steps = steps.ToString();
                return result;
            }

            if (status == "Бесконечно много решений")
            {
                result.IsSuccess = false;
                result.Status = "Бесконечно много решений";
                result.Steps = steps.ToString();
                return result;
            }

            // Обратный ход
            steps.AppendLine("Обратный ход метода Гаусса:");

            double[] answers = new double[n];

            for (int i = n - 1; i >= 0; i--)
            {
                double sum = matrix[i, n];

                for (int j = i + 1; j < n; j++)
                {
                    sum = sum - matrix[i, j] * answers[j];
                }

                if (Math.Abs(matrix[i, i]) < EPS)
                {
                    result.IsSuccess = false;
                    result.Status = "Невозможно выполнить обратный ход";
                    result.Steps = steps.ToString();
                    return result;
                }

                answers[i] = sum / matrix[i, i];

                steps.AppendLine("x" + (i + 1) + " = " + answers[i].ToString("0.###"));
            }

            result.IsSuccess = true;
            result.Status = "Единственное решение";
            result.Answers = answers;
            result.Steps = steps.ToString();

            return result;
        }

        private string CheckSystemStatus(double[,] matrix, int n)
        {
            bool hasZeroRow = false;

            for (int i = 0; i < n; i++)
            {
                bool allCoefficientsZero = true;

                for (int j = 0; j < n; j++)
                {
                    if (Math.Abs(matrix[i, j]) > EPS)
                    {
                        allCoefficientsZero = false;
                        break;
                    }
                }

                if (allCoefficientsZero && Math.Abs(matrix[i, n]) > EPS)
                {
                    return "Нет решений";
                }

                if (allCoefficientsZero && Math.Abs(matrix[i, n]) < EPS)
                {
                    hasZeroRow = true;
                }
            }

            if (hasZeroRow)
            {
                return "Бесконечно много решений";
            }

            return "Единственное решение";
        }

        private void SwapRows(double[,] matrix, int row1, int row2, int n)
        {
            for (int j = 0; j <= n; j++)
            {
                double temp = matrix[row1, j];
                matrix[row1, j] = matrix[row2, j];
                matrix[row2, j] = temp;
            }
        }

        private string MatrixToString(double[,] matrix, int n)
        {
            StringBuilder text = new StringBuilder();

            for (int i = 0; i < n; i++)
            {
                text.Append("[ ");

                for (int j = 0; j < n; j++)
                {
                    text.Append(matrix[i, j].ToString("0.###").PadLeft(8));
                }

                text.Append(" | ");
                text.Append(matrix[i, n].ToString("0.###").PadLeft(8));
                text.AppendLine(" ]");
            }

            return text.ToString();
        }
    }
}