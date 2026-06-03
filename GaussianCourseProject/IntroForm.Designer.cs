namespace GaussianCourseProject
{
    partial class IntroForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IntroForm));
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelTopic = new System.Windows.Forms.Label();
            this.richTextBoxTheory = new System.Windows.Forms.RichTextBox();
            this.labelJoke = new System.Windows.Forms.Label();
            this.buttonStart = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTitle.Location = new System.Drawing.Point(30, 25);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(253, 37);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Курсовой проект";
            // 
            // labelTopic
            // 
            this.labelTopic.AutoSize = true;
            this.labelTopic.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.labelTopic.Location = new System.Drawing.Point(30, 80);
            this.labelTopic.Name = "labelTopic";
            this.labelTopic.Size = new System.Drawing.Size(467, 63);
            this.labelTopic.TabIndex = 1;
            this.labelTopic.Text = "«Разработка программного обеспечения для решения системы\r\nалгебраических уравнени" +
    "й методом Гаусса на языке C#\r\nс использованием Windows Forms»";
            // 
            // richTextBoxTheory
            // 
            this.richTextBoxTheory.Font = new System.Drawing.Font("Consolas", 11F);
            this.richTextBoxTheory.Location = new System.Drawing.Point(30, 180);
            this.richTextBoxTheory.Name = "richTextBoxTheory";
            this.richTextBoxTheory.Size = new System.Drawing.Size(860, 340);
            this.richTextBoxTheory.TabIndex = 2;
            this.richTextBoxTheory.Text = resources.GetString("richTextBoxTheory.Text");
            // 
            // labelJoke
            // 
            this.labelJoke.AutoSize = true;
            this.labelJoke.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelJoke.Location = new System.Drawing.Point(30, 545);
            this.labelJoke.Name = "labelJoke";
            this.labelJoke.Size = new System.Drawing.Size(456, 60);
            this.labelJoke.TabIndex = 3;
            this.labelJoke.Text = "Каждый уважающий себя математик умеет считать вручную...\nно ещё больше он уважает" +
    " своё время.\nПопробуем посчитать автоматически?";
            // 
            // buttonStart
            // 
            this.buttonStart.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonStart.Location = new System.Drawing.Point(650, 560);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(230, 45);
            this.buttonStart.TabIndex = 4;
            this.buttonStart.Text = "Приступить к расчёту";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // IntroForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(934, 661);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.labelJoke);
            this.Controls.Add(this.richTextBoxTheory);
            this.Controls.Add(this.labelTopic);
            this.Controls.Add(this.labelTitle);
            this.Name = "IntroForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Курсовой проект";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelTopic;
        private System.Windows.Forms.RichTextBox richTextBoxTheory;
        private System.Windows.Forms.Label labelJoke;
        private System.Windows.Forms.Button buttonStart;
    }
}

