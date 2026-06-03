using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GaussianCourseProject
{
    public partial class MainForm : Form
    {

        private DatabaseManager databaseManager = new DatabaseManager();
        private GaussianResult lastResult = null;
        private Random random = new Random();

        public MainForm()
        {
            InitializeComponent();
        }

        private void buttonCreateTable_Click(object sender, EventArgs e)
        {
            int size = (int)numericSize.Value;

            dataGridViewMatrix.Columns.Clear();
            dataGridViewMatrix.Rows.Clear();

            for (int i = 0; i < size; i++)
            {
                dataGridViewMatrix.Columns.Add("x" + (i + 1), "x" + (i + 1));
            }

            dataGridViewMatrix.Columns.Add("b", "b");

            dataGridViewMatrix.RowCount = size;

            for (int i = 0; i < size; i++)
            {
                dataGridViewMatrix.Rows[i].HeaderCell.Value = "Ур. " + (i + 1);
            }

            dataGridViewMatrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            dataGridViewMatrix.Rows.Clear();
            dataGridViewMatrix.Columns.Clear();

            richTextBoxResult.Clear();
            richTextBoxSteps.Clear();

            lastResult = null;
        }

        private void buttonSolve_Click(object sender, EventArgs e)
        {
            try
            {
                int size = (int)numericSize.Value;

                if (dataGridViewMatrix.ColumnCount != size + 1 || dataGridViewMatrix.RowCount < size)
                {
                    MessageBox.Show("Сначала создайте таблицу нужного размера.");
                    return;
                }

                double[,] matrix = ReadMatrixFromGrid(size);

                GaussianSolver solver = new GaussianSolver();
                GaussianResult result = solver.Solve(matrix);
                lastResult = result;

                richTextBoxResult.Clear();
                richTextBoxSteps.Clear();

                richTextBoxResult.AppendText("Статус: " + result.Status + "\n\n");

                if (result.IsSuccess)
                {
                    for (int i = 0; i < result.Answers.Length; i++)
                    {
                        richTextBoxResult.AppendText("x" + (i + 1) + " = " + result.Answers[i].ToString("0.###") + "\n");
                    }
                }

                richTextBoxSteps.Text = result.Steps;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private double[,] ReadMatrixFromGrid(int size)
        {
            double[,] matrix = new double[size, size + 1];

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size + 1; j++)
                {
                    object cellValue = dataGridViewMatrix.Rows[i].Cells[j].Value;

                    if (cellValue == null || string.IsNullOrWhiteSpace(cellValue.ToString()))
                    {
                        throw new Exception("Пустая ячейка: строка " + (i + 1) + ", столбец " + (j + 1));
                    }

                    string text = cellValue.ToString().Trim();
                    text = text.Replace(',', '.');

                    double number;

                    bool isCorrect = double.TryParse(
                        text,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out number
                    );

                    if (!isCorrect)
                    {
                        throw new Exception("Некорректное число: строка " + (i + 1) + ", столбец " + (j + 1));
                    }

                    matrix[i, j] = number;
                }
            }

            return matrix;
        }

        private void buttonCreateDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                databaseManager.CreateNewDatabase();
                labelCurrentDatabase.Text = "Текущая БД: " + databaseManager.DatabasePath;

                MessageBox.Show(
                    "Новая база данных создана:\n" + databaseManager.DatabasePath,
                    "База данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при создании базы данных:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (lastResult == null)
                {
                    MessageBox.Show("Сначала решите систему.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(databaseManager.DatabasePath))
                {
                    MessageBox.Show("Сначала создайте или выберите базу данных.");
                    return;
                }

                int size = (int)numericSize.Value;

                CalculationRecord record = new CalculationRecord();
                record.Size = size;
                record.MatrixText = GetMatrixTextFromGrid(size);
                record.ResultText = richTextBoxResult.Text;
                record.Status = lastResult.Status;
                record.CreatedAt = DateTime.Now;

                databaseManager.SaveCalculation(record);

                MessageBox.Show(
                    "Расчёт успешно сохранён в базу данных.",
                    "Сохранение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при сохранении:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private string GetMatrixTextFromGrid(int size)
        {
            StringBuilder text = new StringBuilder();

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size + 1; j++)
                {
                    object value = dataGridViewMatrix.Rows[i].Cells[j].Value;

                    if (value == null)
                    {
                        text.Append("0");
                    }
                    else
                    {
                        text.Append(value.ToString());
                    }

                    if (j == size - 1)
                    {
                        text.Append(" | ");
                    }
                    else if (j < size)
                    {
                        text.Append("   ");
                    }
                }

                text.AppendLine();
            }

            return text.ToString();
        }

        private void buttonHistory_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(databaseManager.DatabasePath))
                {
                    MessageBox.Show("Сначала создайте или выберите базу данных.");
                    return;
                }

                HistoryForm historyForm = new HistoryForm(databaseManager);
                historyForm.StartPosition = FormStartPosition.CenterParent;

                if (historyForm.ShowDialog(this) == DialogResult.OK)
                {
                    if (historyForm.SelectedRecord != null)
                    {
                        LoadRecordFromHistory(historyForm.SelectedRecord);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при открытии истории:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadRecordFromHistory(CalculationRecord record)
        {
            numericSize.Value = record.Size;

            dataGridViewMatrix.Columns.Clear();
            dataGridViewMatrix.Rows.Clear();

            for (int i = 0; i < record.Size; i++)
            {
                dataGridViewMatrix.Columns.Add("x" + (i + 1), "x" + (i + 1));
            }

            dataGridViewMatrix.Columns.Add("b", "b");
            dataGridViewMatrix.RowCount = record.Size;
            dataGridViewMatrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            string matrixText = record.MatrixText.Replace("|", " ");
            string[] numbers = matrixText.Split(new char[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            int index = 0;

            for (int i = 0; i < record.Size; i++)
            {
                for (int j = 0; j < record.Size + 1; j++)
                {
                    if (index < numbers.Length)
                    {
                        dataGridViewMatrix.Rows[i].Cells[j].Value = numbers[index];
                        index++;
                    }
                }
            }

            richTextBoxResult.Text = record.ResultText;
            richTextBoxSteps.Text = "Запись загружена из истории.\n\nХод решения в базу данных не сохранялся.";

            lastResult = new GaussianResult();
            lastResult.Status = record.Status;
            lastResult.IsSuccess = record.Status == "Единственное решение";
        }

        private void buttonChooseDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();

                openFileDialog.Title = "Выберите базу данных";
                openFileDialog.Filter = "SQLite database (*.db)|*.db|All files (*.*)|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    databaseManager.SelectDatabase(openFileDialog.FileName);
                    labelCurrentDatabase.Text = "Текущая БД: " + databaseManager.DatabasePath;

                    MessageBox.Show(
                        "База данных выбрана:\n" + databaseManager.DatabasePath,
                        "База данных",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при выборе базы данных:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void buttonGenerateExample_Click(object sender, EventArgs e)
        {
            int size = (int)numericSize.Value;

            CreateMatrixTable(size);

            double[,] matrix = GenerateRandomExample(size);

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size + 1; j++)
                {
                    dataGridViewMatrix.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }

            richTextBoxResult.Clear();
            richTextBoxSteps.Clear();
            lastResult = null;

            MessageBox.Show(
                "Случайный пример сгенерирован.\nТеперь нажмите кнопку \"Решить\".",
                "Генерация примера",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void CreateMatrixTable(int size)
        {
            dataGridViewMatrix.Columns.Clear();
            dataGridViewMatrix.Rows.Clear();

            for (int i = 0; i < size; i++)
            {
                dataGridViewMatrix.Columns.Add("x" + (i + 1), "x" + (i + 1));
            }

            dataGridViewMatrix.Columns.Add("b", "b");

            dataGridViewMatrix.RowCount = size;

            for (int i = 0; i < size; i++)
            {
                dataGridViewMatrix.Rows[i].HeaderCell.Value = "Ур. " + (i + 1);
            }

            dataGridViewMatrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMatrix.AllowUserToAddRows = false;
            dataGridViewMatrix.AllowUserToDeleteRows = false;
        }

        private double[,] GenerateRandomExample(int size)
        {
            while (true)
            {
                double[] answers = new double[size];

                for (int i = 0; i < size; i++)
                {
                    answers[i] = random.Next(-5, 6);

                    if (answers[i] == 0)
                    {
                        answers[i] = 1;
                    }
                }

                double[,] matrix = new double[size, size + 1];

                for (int i = 0; i < size; i++)
                {
                    double b = 0;

                    for (int j = 0; j < size; j++)
                    {
                        int coefficient = random.Next(-5, 6);

                        if (coefficient == 0)
                        {
                            coefficient = 1;
                        }

                        matrix[i, j] = coefficient;
                        b += coefficient * answers[j];
                    }

                    matrix[i, size] = b;
                }

                GaussianSolver solver = new GaussianSolver();
                GaussianResult result = solver.Solve(CopyMatrix(matrix, size));

                if (result.Status == "Единственное решение")
                {
                    return matrix;
                }
            }
        }

        private double[,] CopyMatrix(double[,] matrix, int size)
        {
            double[,] copy = new double[size, size + 1];

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size + 1; j++)
                {
                    copy[i, j] = matrix[i, j];
                }
            }

            return copy;
        }
    }
}
