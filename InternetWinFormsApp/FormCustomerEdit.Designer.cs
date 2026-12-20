namespace InternetWinFormsApp
{
    partial class FormCustomerEdit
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
            buttonCancel = new Button();
            labelpasswordhash = new Label();
            textBoxpasswordhash = new TextBox();
            labellogin = new Label();
            textBoxlogin = new TextBox();
            labelemail = new Label();
            textBoxemail = new TextBox();
            labeladdress = new Label();
            textboxaddress = new TextBox();
            labelbirthdate = new Label();
            labelmiddlename = new Label();
            textBoxmiddlename = new TextBox();
            labelfirstname = new Label();
            textBoxfirstname = new TextBox();
            labellastname = new Label();
            textBoxlastname = new TextBox();
            buttonSave = new Button();
            textBoxbirthdate = new TextBox();
            SuspendLayout();
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(115, 342);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(69, 32);
            buttonCancel.TabIndex = 36;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // labelpasswordhash
            // 
            labelpasswordhash.AutoSize = true;
            labelpasswordhash.Location = new Point(21, 296);
            labelpasswordhash.Name = "labelpasswordhash";
            labelpasswordhash.Size = new Size(49, 15);
            labelpasswordhash.TabIndex = 35;
            labelpasswordhash.Text = "Пароль";
            // 
            // textBoxpasswordhash
            // 
            textBoxpasswordhash.Location = new Point(115, 293);
            textBoxpasswordhash.Name = "textBoxpasswordhash";
            textBoxpasswordhash.Size = new Size(154, 23);
            textBoxpasswordhash.TabIndex = 34;
            // 
            // labellogin
            // 
            labellogin.AutoSize = true;
            labellogin.Location = new Point(21, 257);
            labellogin.Name = "labellogin";
            labellogin.Size = new Size(41, 15);
            labellogin.TabIndex = 33;
            labellogin.Text = "Логин";
            // 
            // textBoxlogin
            // 
            textBoxlogin.Location = new Point(115, 254);
            textBoxlogin.Name = "textBoxlogin";
            textBoxlogin.Size = new Size(154, 23);
            textBoxlogin.TabIndex = 32;
            // 
            // labelemail
            // 
            labelemail.AutoSize = true;
            labelemail.Location = new Point(21, 217);
            labelemail.Name = "labelemail";
            labelemail.Size = new Size(41, 15);
            labelemail.TabIndex = 31;
            labelemail.Text = "Почта";
            // 
            // textBoxemail
            // 
            textBoxemail.Location = new Point(115, 214);
            textBoxemail.Name = "textBoxemail";
            textBoxemail.Size = new Size(154, 23);
            textBoxemail.TabIndex = 30;
            // 
            // labeladdress
            // 
            labeladdress.AutoSize = true;
            labeladdress.Location = new Point(21, 178);
            labeladdress.Name = "labeladdress";
            labeladdress.Size = new Size(40, 15);
            labeladdress.TabIndex = 29;
            labeladdress.Text = "Адрес";
            // 
            // textboxaddress
            // 
            textboxaddress.Location = new Point(115, 175);
            textboxaddress.Name = "textboxaddress";
            textboxaddress.Size = new Size(154, 23);
            textboxaddress.TabIndex = 28;
            // 
            // labelbirthdate
            // 
            labelbirthdate.AutoSize = true;
            labelbirthdate.Location = new Point(21, 138);
            labelbirthdate.Name = "labelbirthdate";
            labelbirthdate.Size = new Size(90, 15);
            labelbirthdate.TabIndex = 27;
            labelbirthdate.Text = "Дата рождения";
            // 
            // labelmiddlename
            // 
            labelmiddlename.AutoSize = true;
            labelmiddlename.Location = new Point(21, 98);
            labelmiddlename.Name = "labelmiddlename";
            labelmiddlename.Size = new Size(58, 15);
            labelmiddlename.TabIndex = 26;
            labelmiddlename.Text = "Отчество";
            // 
            // textBoxmiddlename
            // 
            textBoxmiddlename.Location = new Point(115, 95);
            textBoxmiddlename.Name = "textBoxmiddlename";
            textBoxmiddlename.Size = new Size(154, 23);
            textBoxmiddlename.TabIndex = 25;
            // 
            // labelfirstname
            // 
            labelfirstname.AutoSize = true;
            labelfirstname.Location = new Point(21, 59);
            labelfirstname.Name = "labelfirstname";
            labelfirstname.Size = new Size(31, 15);
            labelfirstname.TabIndex = 24;
            labelfirstname.Text = "Имя";
            // 
            // textBoxfirstname
            // 
            textBoxfirstname.Location = new Point(115, 56);
            textBoxfirstname.Name = "textBoxfirstname";
            textBoxfirstname.Size = new Size(154, 23);
            textBoxfirstname.TabIndex = 23;
            // 
            // labellastname
            // 
            labellastname.AutoSize = true;
            labellastname.Location = new Point(21, 19);
            labellastname.Name = "labellastname";
            labellastname.Size = new Size(58, 15);
            labellastname.TabIndex = 22;
            labellastname.Text = "Фамилия";
            // 
            // textBoxlastname
            // 
            textBoxlastname.Location = new Point(115, 16);
            textBoxlastname.Name = "textBoxlastname";
            textBoxlastname.Size = new Size(154, 23);
            textBoxlastname.TabIndex = 21;
            textBoxlastname.TextChanged += textBoxlastname_TextChanged;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(21, 342);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(74, 32);
            buttonSave.TabIndex = 20;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click_1;
            // 
            // textBoxbirthdate
            // 
            textBoxbirthdate.Location = new Point(115, 135);
            textBoxbirthdate.Name = "textBoxbirthdate";
            textBoxbirthdate.Size = new Size(154, 23);
            textBoxbirthdate.TabIndex = 37;
            textBoxbirthdate.TextChanged += textBoxbirthdate_TextChanged_2;
            // 
            // FormCustomerEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(291, 391);
            Controls.Add(textBoxbirthdate);
            Controls.Add(buttonCancel);
            Controls.Add(labelpasswordhash);
            Controls.Add(textBoxpasswordhash);
            Controls.Add(labellogin);
            Controls.Add(textBoxlogin);
            Controls.Add(labelemail);
            Controls.Add(textBoxemail);
            Controls.Add(labeladdress);
            Controls.Add(textboxaddress);
            Controls.Add(labelbirthdate);
            Controls.Add(labelmiddlename);
            Controls.Add(textBoxmiddlename);
            Controls.Add(labelfirstname);
            Controls.Add(textBoxfirstname);
            Controls.Add(labellastname);
            Controls.Add(textBoxlastname);
            Controls.Add(buttonSave);
            Name = "FormCustomerEdit";
            Text = "Редактирование покупателя";
            Load += FormCustomerEdit_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonCancel;
        private Label labelpasswordhash;
        private TextBox textBoxpasswordhash;
        private Label labellogin;
        private TextBox textBoxlogin;
        private Label labelemail;
        private TextBox textBoxemail;
        private Label labeladdress;
        private TextBox textboxaddress;
        private Label labelbirthdate;
        private Label labelmiddlename;
        private TextBox textBoxmiddlename;
        private Label labelfirstname;
        private TextBox textBoxfirstname;
        private Label labellastname;
        private TextBox textBoxlastname;
        private Button buttonSave;
        private TextBox textBoxbirthdate;
    }
}