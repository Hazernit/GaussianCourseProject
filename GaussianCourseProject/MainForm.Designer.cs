namespace GaussianCourseProject
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelSize = new System.Windows.Forms.Label();
            this.numericSize = new System.Windows.Forms.NumericUpDown();
            this.buttonCreateTable = new System.Windows.Forms.Button();
            this.dataGridViewMatrix = new System.Windows.Forms.DataGridView();
            this.buttonSolve = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.labelDatabase = new System.Windows.Forms.Label();
            this.buttonCreateDatabase = new System.Windows.Forms.Button();
            this.buttonChooseDatabase = new System.Windows.Forms.Button();
            this.buttonHistory = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            this.richTextBoxResult = new System.Windows.Forms.RichTextBox();
            this.labelSteps = new System.Windows.Forms.Label();
            this.richTextBoxSteps = new System.Windows.Forms.RichTextBox();
            this.labelCurrentDatabase = new System.Windows.Forms.Label();
            this.buttonGenerateExample = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrix)).BeginInit();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.labelTitle.Location = new System.Drawing.Point(25, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(752, 30);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Решение системы линейных алгебраических уравнений методом Гаусса";
            // 
            // labelSize
            // 
            this.labelSize.AutoSize = true;
            this.labelSize.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelSize.Location = new System.Drawing.Point(25, 75);
            this.labelSize.Name = "labelSize";
            this.labelSize.Size = new System.Drawing.Size(115, 19);
            this.labelSize.TabIndex = 1;
            this.labelSize.Text = "Размер системы:";
            // 
            // numericSize
            // 
            this.numericSize.Location = new System.Drawing.Point(150, 72);
            this.numericSize.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.numericSize.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericSize.Name = "numericSize";
            this.numericSize.Size = new System.Drawing.Size(60, 20);
            this.numericSize.TabIndex = 2;
            this.numericSize.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // buttonCreateTable
            // 
            this.buttonCreateTable.Location = new System.Drawing.Point(230, 70);
            this.buttonCreateTable.Name = "buttonCreateTable";
            this.buttonCreateTable.Size = new System.Drawing.Size(140, 30);
            this.buttonCreateTable.TabIndex = 3;
            this.buttonCreateTable.Text = "Создать таблицу";
            this.buttonCreateTable.UseVisualStyleBackColor = true;
            this.buttonCreateTable.Click += new System.EventHandler(this.buttonCreateTable_Click);
            // 
            // dataGridViewMatrix
            // 
            this.dataGridViewMatrix.AllowUserToAddRows = false;
            this.dataGridViewMatrix.AllowUserToDeleteRows = false;
            this.dataGridViewMatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMatrix.Location = new System.Drawing.Point(25, 115);
            this.dataGridViewMatrix.Name = "dataGridViewMatrix";
            this.dataGridViewMatrix.Size = new System.Drawing.Size(531, 300);
            this.dataGridViewMatrix.TabIndex = 4;
            // 
            // buttonSolve
            // 
            this.buttonSolve.Location = new System.Drawing.Point(25, 430);
            this.buttonSolve.Name = "buttonSolve";
            this.buttonSolve.Size = new System.Drawing.Size(120, 35);
            this.buttonSolve.TabIndex = 5;
            this.buttonSolve.Text = "Решить";
            this.buttonSolve.UseVisualStyleBackColor = true;
            this.buttonSolve.Click += new System.EventHandler(this.buttonSolve_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(160, 430);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(120, 35);
            this.buttonClear.TabIndex = 6;
            this.buttonClear.Text = "Очистить";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(295, 430);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(140, 35);
            this.buttonSave.TabIndex = 7;
            this.buttonSave.Text = "Сохранить в БД";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // labelDatabase
            // 
            this.labelDatabase.AutoSize = true;
            this.labelDatabase.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.labelDatabase.Location = new System.Drawing.Point(25, 490);
            this.labelDatabase.Name = "labelDatabase";
            this.labelDatabase.Size = new System.Drawing.Size(106, 19);
            this.labelDatabase.TabIndex = 8;
            this.labelDatabase.Text = "База данных:";
            // 
            // buttonCreateDatabase
            // 
            this.buttonCreateDatabase.Location = new System.Drawing.Point(25, 520);
            this.buttonCreateDatabase.Name = "buttonCreateDatabase";
            this.buttonCreateDatabase.Size = new System.Drawing.Size(150, 35);
            this.buttonCreateDatabase.TabIndex = 9;
            this.buttonCreateDatabase.Text = "Создать новую БД";
            this.buttonCreateDatabase.UseVisualStyleBackColor = true;
            this.buttonCreateDatabase.Click += new System.EventHandler(this.buttonCreateDatabase_Click);
            // 
            // buttonChooseDatabase
            // 
            this.buttonChooseDatabase.Location = new System.Drawing.Point(190, 520);
            this.buttonChooseDatabase.Name = "buttonChooseDatabase";
            this.buttonChooseDatabase.Size = new System.Drawing.Size(120, 35);
            this.buttonChooseDatabase.TabIndex = 10;
            this.buttonChooseDatabase.Text = "Выбрать БД";
            this.buttonChooseDatabase.UseVisualStyleBackColor = true;
            this.buttonChooseDatabase.Click += new System.EventHandler(this.buttonChooseDatabase_Click);
            // 
            // buttonHistory
            // 
            this.buttonHistory.Location = new System.Drawing.Point(325, 520);
            this.buttonHistory.Name = "buttonHistory";
            this.buttonHistory.Size = new System.Drawing.Size(110, 35);
            this.buttonHistory.TabIndex = 11;
            this.buttonHistory.Text = "История";
            this.buttonHistory.UseVisualStyleBackColor = true;
            this.buttonHistory.Click += new System.EventHandler(this.buttonHistory_Click);
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelResult.Location = new System.Drawing.Point(590, 75);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(78, 17);
            this.labelResult.TabIndex = 12;
            this.labelResult.Text = "Результат:";
            // 
            // richTextBoxResult
            // 
            this.richTextBoxResult.Font = new System.Drawing.Font("Consolas", 11F);
            this.richTextBoxResult.Location = new System.Drawing.Point(590, 100);
            this.richTextBoxResult.Name = "richTextBoxResult";
            this.richTextBoxResult.Size = new System.Drawing.Size(450, 130);
            this.richTextBoxResult.TabIndex = 13;
            this.richTextBoxResult.Text = "";
            // 
            // labelSteps
            // 
            this.labelSteps.AutoSize = true;
            this.labelSteps.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelSteps.Location = new System.Drawing.Point(590, 250);
            this.labelSteps.Name = "labelSteps";
            this.labelSteps.Size = new System.Drawing.Size(98, 17);
            this.labelSteps.TabIndex = 14;
            this.labelSteps.Text = "Ход решения:";
            // 
            // richTextBoxSteps
            // 
            this.richTextBoxSteps.Font = new System.Drawing.Font("Consolas", 10F);
            this.richTextBoxSteps.Location = new System.Drawing.Point(590, 275);
            this.richTextBoxSteps.Name = "richTextBoxSteps";
            this.richTextBoxSteps.Size = new System.Drawing.Size(450, 380);
            this.richTextBoxSteps.TabIndex = 15;
            this.richTextBoxSteps.Text = "";
            // 
            // labelCurrentDatabase
            // 
            this.labelCurrentDatabase.AutoSize = true;
            this.labelCurrentDatabase.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelCurrentDatabase.Location = new System.Drawing.Point(27, 687);
            this.labelCurrentDatabase.Name = "labelCurrentDatabase";
            this.labelCurrentDatabase.Size = new System.Drawing.Size(89, 15);
            this.labelCurrentDatabase.TabIndex = 16;
            this.labelCurrentDatabase.Text = "БД не выбрана";
            // 
            // buttonGenerateExample
            // 
            this.buttonGenerateExample.Location = new System.Drawing.Point(386, 70);
            this.buttonGenerateExample.Name = "buttonGenerateExample";
            this.buttonGenerateExample.Size = new System.Drawing.Size(170, 30);
            this.buttonGenerateExample.TabIndex = 17;
            this.buttonGenerateExample.Text = "Сгенерировать пример";
            this.buttonGenerateExample.UseVisualStyleBackColor = true;
            this.buttonGenerateExample.Click += new System.EventHandler(this.buttonGenerateExample_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1084, 711);
            this.Controls.Add(this.buttonGenerateExample);
            this.Controls.Add(this.labelCurrentDatabase);
            this.Controls.Add(this.richTextBoxSteps);
            this.Controls.Add(this.labelSteps);
            this.Controls.Add(this.richTextBoxResult);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.buttonHistory);
            this.Controls.Add(this.buttonChooseDatabase);
            this.Controls.Add(this.buttonCreateDatabase);
            this.Controls.Add(this.labelDatabase);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonSolve);
            this.Controls.Add(this.dataGridViewMatrix);
            this.Controls.Add(this.buttonCreateTable);
            this.Controls.Add(this.numericSize);
            this.Controls.Add(this.labelSize);
            this.Controls.Add(this.labelTitle);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Решение системы методом Гаусса";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.numericSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrix)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSize;
        private System.Windows.Forms.NumericUpDown numericSize;
        private System.Windows.Forms.Button buttonCreateTable;
        private System.Windows.Forms.DataGridView dataGridViewMatrix;
        private System.Windows.Forms.Button buttonSolve;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Label labelDatabase;
        private System.Windows.Forms.Button buttonCreateDatabase;
        private System.Windows.Forms.Button buttonChooseDatabase;
        private System.Windows.Forms.Button buttonHistory;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.RichTextBox richTextBoxResult;
        private System.Windows.Forms.Label labelSteps;
        private System.Windows.Forms.RichTextBox richTextBoxSteps;
        private System.Windows.Forms.Label labelCurrentDatabase;
        private System.Windows.Forms.Button buttonGenerateExample;
    }
}