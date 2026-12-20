namespace InternetWinFormsApp
{
    partial class FormReport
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
            buttonOtchet = new Button();
            label1 = new Label();
            comboBoxCategory = new ComboBox();
            SuspendLayout();
            // 
            // buttonOtchet
            // 
            buttonOtchet.Location = new Point(241, 67);
            buttonOtchet.Name = "buttonOtchet";
            buttonOtchet.Size = new Size(163, 23);
            buttonOtchet.TabIndex = 0;
            buttonOtchet.Text = "Сформировать отчёт";
            buttonOtchet.UseVisualStyleBackColor = true;
            buttonOtchet.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 23);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 1;
            label1.Text = "Фамилия";
            label1.Click += label1_Click;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(46, 67);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(155, 23);
            comboBoxCategory.TabIndex = 3;
            // 
            // FormReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(433, 126);
            Controls.Add(comboBoxCategory);
            Controls.Add(label1);
            Controls.Add(buttonOtchet);
            Name = "FormReport";
            Text = "Отчёт по товарам";
            Load += FormReport_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonOtchet;
        private Label label1;
        private ComboBox comboBoxCategory;
    }
}