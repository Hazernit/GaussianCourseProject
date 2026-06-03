using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GaussianCourseProject
{
    public partial class HistoryForm : Form
    {
        private DatabaseManager databaseManager;
        public CalculationRecord SelectedRecord { get; private set; }

        public HistoryForm(DatabaseManager manager)
        {
            InitializeComponent();

            databaseManager = manager;

            LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                List<CalculationRecord> records = databaseManager.GetAllCalculations();

                dataGridViewHistory.DataSource = records;

                if (dataGridViewHistory.Columns["MatrixText"] != null)
                {
                    dataGridViewHistory.Columns["MatrixText"].Visible = false;
                }

                if (dataGridViewHistory.Columns["ResultText"] != null)
                {
                    dataGridViewHistory.Columns["ResultText"].Visible = false;
                }

                if (dataGridViewHistory.Columns["Id"] != null)
                {
                    dataGridViewHistory.Columns["Id"].HeaderText = "Id";
                }

                if (dataGridViewHistory.Columns["Size"] != null)
                {
                    dataGridViewHistory.Columns["Size"].HeaderText = "Размер";
                }

                if (dataGridViewHistory.Columns["Status"] != null)
                {
                    dataGridViewHistory.Columns["Status"].HeaderText = "Статус";
                }

                if (dataGridViewHistory.Columns["CreatedAt"] != null)
                {
                    dataGridViewHistory.Columns["CreatedAt"].HeaderText = "Дата расчёта";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке истории:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            if (dataGridViewHistory.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для загрузки.");
                return;
            }

            CalculationRecord record = dataGridViewHistory.CurrentRow.DataBoundItem as CalculationRecord;

            if (record == null)
            {
                MessageBox.Show("Не удалось получить выбранную запись.");
                return;
            }

            SelectedRecord = record;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewHistory.CurrentRow == null)
                {
                    MessageBox.Show("Выберите запись для удаления.");
                    return;
                }

                CalculationRecord record = dataGridViewHistory.CurrentRow.DataBoundItem as CalculationRecord;

                if (record == null)
                {
                    MessageBox.Show("Не удалось получить выбранную запись.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Удалить выбранную запись?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.No)
                {
                    return;
                }

                databaseManager.DeleteCalculation(record.Id);

                LoadHistory();

                MessageBox.Show(
                    "Запись удалена.",
                    "Удаление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при удалении записи:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}