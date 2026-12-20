namespace InternetWinFormsApp
{
    partial class FormProductadd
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
            labellastname = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBoxprice = new TextBox();
            textBoxspecs = new TextBox();
            textBoxmanufacturer = new TextBox();
            textBoxcategory = new TextBox();
            textBoxName = new TextBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labellastname
            // 
            labellastname.AutoSize = true;
            labellastname.Location = new Point(12, 65);
            labellastname.Name = "labellastname";
            labellastname.Size = new Size(63, 15);
            labellastname.TabIndex = 23;
            labellastname.Text = "Категория";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 24;
            label1.Text = "Название";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 180);
            label2.Name = "label2";
            label2.Size = new Size(35, 15);
            label2.TabIndex = 25;
            label2.Text = "Цена";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 143);
            label3.Name = "label3";
            label3.Size = new Size(94, 15);
            label3.TabIndex = 26;
            label3.Text = "характеристики";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 104);
            label4.Name = "label4";
            label4.Size = new Size(92, 15);
            label4.TabIndex = 27;
            label4.Text = "Производитель";
            // 
            // textBoxprice
            // 
            textBoxprice.Location = new Point(110, 180);
            textBoxprice.Name = "textBoxprice";
            textBoxprice.Size = new Size(154, 23);
            textBoxprice.TabIndex = 28;
            // 
            // textBoxspecs
            // 
            textBoxspecs.Location = new Point(112, 143);
            textBoxspecs.Name = "textBoxspecs";
            textBoxspecs.Size = new Size(154, 23);
            textBoxspecs.TabIndex = 29;
            // 
            // textBoxmanufacturer
            // 
            textBoxmanufacturer.Location = new Point(110, 104);
            textBoxmanufacturer.Name = "textBoxmanufacturer";
            textBoxmanufacturer.Size = new Size(154, 23);
            textBoxmanufacturer.TabIndex = 30;
            // 
            // textBoxcategory
            // 
            textBoxcategory.Location = new Point(110, 62);
            textBoxcategory.Name = "textBoxcategory";
            textBoxcategory.Size = new Size(154, 23);
            textBoxcategory.TabIndex = 31;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(110, 22);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(154, 23);
            textBoxName.TabIndex = 32;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(12, 217);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(74, 32);
            buttonSave.TabIndex = 33;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(195, 217);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(69, 32);
            buttonCancel.TabIndex = 37;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormProductadd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(283, 268);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(textBoxName);
            Controls.Add(textBoxcategory);
            Controls.Add(textBoxmanufacturer);
            Controls.Add(textBoxspecs);
            Controls.Add(textBoxprice);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(labellastname);
            Name = "FormProductadd";
            Text = "Добавить товар";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labellastname;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBoxprice;
        private TextBox textBoxspecs;
        private TextBox textBoxmanufacturer;
        private TextBox textBoxcategory;
        private TextBox textBoxName;
        private Button buttonSave;
        private Button buttonCancel;
    }
}