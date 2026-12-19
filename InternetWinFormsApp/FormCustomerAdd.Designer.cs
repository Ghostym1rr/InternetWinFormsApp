namespace InternetWinFormsApp
{
    partial class FormCustomerAdd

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
            buttonSave = new Button();
            textBoxlastname = new TextBox();
            labellastname = new Label();
            labelfirstname = new Label();
            textBoxfirstname = new TextBox();
            labelmiddlename = new Label();
            textBoxmiddlename = new TextBox();
            labelemail = new Label();
            textBoxemail = new TextBox();
            labeladdress = new Label();
            textboxaddress = new TextBox();
            labelbirthdate = new Label();
            labelpasswordhash = new Label();
            textBoxpasswordhash = new TextBox();
            labellogin = new Label();
            textBoxlogin = new TextBox();
            buttonCancel = new Button();
            textBoxbirthdate = new TextBox();
            SuspendLayout();
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(25, 361);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(74, 32);
            buttonSave.TabIndex = 1;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // textBoxlastname
            // 
            textBoxlastname.Location = new Point(119, 35);
            textBoxlastname.Name = "textBoxlastname";
            textBoxlastname.Size = new Size(154, 23);
            textBoxlastname.TabIndex = 2;
            textBoxlastname.TextChanged += textBoxlastname_TextChanged;
            // 
            // labellastname
            // 
            labellastname.AutoSize = true;
            labellastname.Location = new Point(25, 38);
            labellastname.Name = "labellastname";
            labellastname.Size = new Size(58, 15);
            labellastname.TabIndex = 3;
            labellastname.Text = "Фамилия";
            labellastname.Click += label1_Click;
            // 
            // labelfirstname
            // 
            labelfirstname.AutoSize = true;
            labelfirstname.Location = new Point(25, 78);
            labelfirstname.Name = "labelfirstname";
            labelfirstname.Size = new Size(31, 15);
            labelfirstname.TabIndex = 5;
            labelfirstname.Text = "Имя";
            // 
            // textBoxfirstname
            // 
            textBoxfirstname.Location = new Point(119, 75);
            textBoxfirstname.Name = "textBoxfirstname";
            textBoxfirstname.Size = new Size(154, 23);
            textBoxfirstname.TabIndex = 4;
            // 
            // labelmiddlename
            // 
            labelmiddlename.AutoSize = true;
            labelmiddlename.Location = new Point(25, 117);
            labelmiddlename.Name = "labelmiddlename";
            labelmiddlename.Size = new Size(58, 15);
            labelmiddlename.TabIndex = 7;
            labelmiddlename.Text = "Отчество";
            // 
            // textBoxmiddlename
            // 
            textBoxmiddlename.Location = new Point(119, 114);
            textBoxmiddlename.Name = "textBoxmiddlename";
            textBoxmiddlename.Size = new Size(154, 23);
            textBoxmiddlename.TabIndex = 6;
            // 
            // labelemail
            // 
            labelemail.AutoSize = true;
            labelemail.Location = new Point(25, 236);
            labelemail.Name = "labelemail";
            labelemail.Size = new Size(41, 15);
            labelemail.TabIndex = 13;
            labelemail.Text = "Почта";
            // 
            // textBoxemail
            // 
            textBoxemail.Location = new Point(119, 233);
            textBoxemail.Name = "textBoxemail";
            textBoxemail.Size = new Size(154, 23);
            textBoxemail.TabIndex = 12;
            // 
            // labeladdress
            // 
            labeladdress.AutoSize = true;
            labeladdress.Location = new Point(25, 197);
            labeladdress.Name = "labeladdress";
            labeladdress.Size = new Size(40, 15);
            labeladdress.TabIndex = 11;
            labeladdress.Text = "Адрес";
            // 
            // textBoxaddress
            // 
            textboxaddress.Location = new Point(119, 194);
            textboxaddress.Name = "textBoxaddress";
            textboxaddress.Size = new Size(154, 23);
            textboxaddress.TabIndex = 10;
            // 
            // labelbirthdate
            // 
            labelbirthdate.AutoSize = true;
            labelbirthdate.Location = new Point(25, 157);
            labelbirthdate.Name = "labelbirthdate";
            labelbirthdate.Size = new Size(90, 15);
            labelbirthdate.TabIndex = 9;
            labelbirthdate.Text = "Дата рождения";
            // 
            // labelpasswordhash
            // 
            labelpasswordhash.AutoSize = true;
            labelpasswordhash.Location = new Point(25, 315);
            labelpasswordhash.Name = "labelpasswordhash";
            labelpasswordhash.Size = new Size(49, 15);
            labelpasswordhash.TabIndex = 17;
            labelpasswordhash.Text = "Пароль";
            // 
            // textBoxpasswordhash
            // 
            textBoxpasswordhash.Location = new Point(119, 312);
            textBoxpasswordhash.Name = "textBoxpasswordhash";
            textBoxpasswordhash.Size = new Size(154, 23);
            textBoxpasswordhash.TabIndex = 16;
            textBoxpasswordhash.TextChanged += textBoxpasswordhash_TextChanged;
            // 
            // labellogin
            // 
            labellogin.AutoSize = true;
            labellogin.Location = new Point(25, 276);
            labellogin.Name = "labellogin";
            labellogin.Size = new Size(41, 15);
            labellogin.TabIndex = 15;
            labellogin.Text = "Логин";
            // 
            // textBoxlogin
            // 
            textBoxlogin.Location = new Point(119, 273);
            textBoxlogin.Name = "textBoxlogin";
            textBoxlogin.Size = new Size(154, 23);
            textBoxlogin.TabIndex = 14;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(119, 361);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(69, 32);
            buttonCancel.TabIndex = 18;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // textBoxbirthdate
            // 
            textBoxbirthdate.Location = new Point(119, 154);
            textBoxbirthdate.Name = "textBoxbirthdate";
            textBoxbirthdate.Size = new Size(154, 23);
            textBoxbirthdate.TabIndex = 19;
            textBoxbirthdate.TextChanged += textBoxbirthdate_TextChanged_1;
            // 
            // FormCustomerAdd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(299, 407);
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
            Name = "FormCustomerAdd";
            Text = "Добавление покупателя";
            Load += FormCustomerAdd_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonSave;
        private TextBox textBoxlastname;
        private Label labellastname;
        private Label labelfirstname;
        private TextBox textBoxfirstname;
        private Label labelmiddlename;
        private TextBox textBoxmiddlename;
        private Label labelemail;
        private TextBox textBoxemail;
        private Label labeladdress;
        private TextBox textboxaddress;
        private Label labelbirthdate;
        private Label labelpasswordhash;
        private TextBox textBoxpasswordhash;
        private Label labellogin;
        private TextBox textBoxlogin;
        private Button buttonCancel;
        private TextBox textBoxbirthdate;
    }
}