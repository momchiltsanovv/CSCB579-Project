using System.Windows.Forms;

namespace StudentSignUpForm.Forms
{
    /// <summary>
    /// Автор: Момчил Георгиев Цанов, фак. № F113172.
    /// Автоматично генериран файл за декларация на визуалните компоненти.
    /// </summary>
    partial class MainForm
    {
        /// <summary>
        /// Премахва неизползваните ресурси.
        /// </summary>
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
        /// Логика за създаване на контролите.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblMiddleName = new Label();
            txtMiddleName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblCourses = new Label();
            clbCourses = new CheckedListBox();
            btnRegister = new Button();
            btnClear = new Button();
            lvEnrollments = new ListView();
            colTime = new ColumnHeader();
            colName = new ColumnHeader();
            colEmail = new ColumnHeader();
            colCourses = new ColumnHeader();
            lblHistory = new Label();
            toolTip = new ToolTip(components);
            lblAuthor = new Label();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new System.Drawing.Point(28, 24);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new System.Drawing.Size(86, 15);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "Собствено име";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new System.Drawing.Point(28, 42);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "Момчил";
            txtFirstName.Size = new System.Drawing.Size(220, 23);
            txtFirstName.TabIndex = 1;
            // 
            // lblMiddleName
            // 
            lblMiddleName.AutoSize = true;
            lblMiddleName.Location = new System.Drawing.Point(28, 79);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new System.Drawing.Size(79, 15);
            lblMiddleName.TabIndex = 2;
            lblMiddleName.Text = "Бащино име";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Location = new System.Drawing.Point(28, 97);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.PlaceholderText = "Георгиев";
            txtMiddleName.Size = new System.Drawing.Size(220, 23);
            txtMiddleName.TabIndex = 3;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new System.Drawing.Point(28, 134);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new System.Drawing.Size(85, 15);
            lblLastName.TabIndex = 4;
            lblLastName.Text = "Фамилно име";
            // 
            // txtLastName
            // 
            txtLastName.Location = new System.Drawing.Point(28, 152);
            txtLastName.Name = "txtLastName";
            txtLastName.PlaceholderText = "Цанов";
            txtLastName.Size = new System.Drawing.Size(220, 23);
            txtLastName.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new System.Drawing.Point(28, 189);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new System.Drawing.Size(41, 15);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Имейл";
            // 
            // txtEmail
            // 
            txtEmail.Location = new System.Drawing.Point(28, 207);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "momchil@example.com";
            txtEmail.Size = new System.Drawing.Size(220, 23);
            txtEmail.TabIndex = 7;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new System.Drawing.Point(28, 244);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new System.Drawing.Size(54, 15);
            lblPhone.TabIndex = 8;
            lblPhone.Text = "Телефон";
            // 
            // txtPhone
            // 
            txtPhone.Location = new System.Drawing.Point(28, 262);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "+359888123456";
            txtPhone.Size = new System.Drawing.Size(220, 23);
            txtPhone.TabIndex = 9;
            // 
            // lblCourses
            // 
            lblCourses.AutoSize = true;
            lblCourses.Location = new System.Drawing.Point(278, 24);
            lblCourses.Name = "lblCourses";
            lblCourses.Size = new System.Drawing.Size(109, 15);
            lblCourses.TabIndex = 10;
            lblCourses.Text = "Изберете курсове";
            // 
            // clbCourses
            // 
            clbCourses.CheckOnClick = true;
            clbCourses.FormattingEnabled = true;
            clbCourses.Location = new System.Drawing.Point(278, 42);
            clbCourses.Name = "clbCourses";
            clbCourses.Size = new System.Drawing.Size(240, 220);
            clbCourses.TabIndex = 11;
            // 
            // btnRegister
            // 
            btnRegister.Location = new System.Drawing.Point(278, 284);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new System.Drawing.Size(114, 30);
            btnRegister.TabIndex = 12;
            btnRegister.Text = "Запиши студент";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            toolTip.SetToolTip(btnRegister, "Записва избрания студент в системата");
            // 
            // btnClear
            // 
            btnClear.Location = new System.Drawing.Point(404, 284);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(114, 30);
            btnClear.TabIndex = 13;
            btnClear.Text = "Изчисти";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            toolTip.SetToolTip(btnClear, "Изтрива полетата за нов запис");
            // 
            // lvEnrollments
            // 
            lvEnrollments.Columns.AddRange(new ColumnHeader[] { colTime, colName, colEmail, colCourses });
            lvEnrollments.FullRowSelect = true;
            lvEnrollments.GridLines = true;
            lvEnrollments.Location = new System.Drawing.Point(28, 354);
            lvEnrollments.MultiSelect = false;
            lvEnrollments.Name = "lvEnrollments";
            lvEnrollments.Size = new System.Drawing.Size(490, 180);
            lvEnrollments.TabIndex = 14;
            lvEnrollments.UseCompatibleStateImageBehavior = false;
            lvEnrollments.View = View.Details;
            // 
            // colTime
            // 
            colTime.Text = "Дата";
            colTime.Width = 90;
            // 
            // colName
            // 
            colName.Text = "Студент";
            colName.Width = 130;
            // 
            // colEmail
            // 
            colEmail.Text = "Имейл";
            colEmail.Width = 120;
            // 
            // colCourses
            // 
            colCourses.Text = "Курсове";
            colCourses.Width = 140;
            // 
            // lblHistory
            // 
            lblHistory.AutoSize = true;
            lblHistory.Location = new System.Drawing.Point(28, 336);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new System.Drawing.Size(177, 15);
            lblHistory.TabIndex = 15;
            lblHistory.Text = "История на последните записи";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new System.Drawing.Point(28, 307);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new System.Drawing.Size(302, 15);
            lblAuthor.TabIndex = 16;
            lblAuthor.Text = "Изготвил: Момчил Георгиев Цанов, фак. № F113172";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(546, 553);
            Controls.Add(lblAuthor);
            Controls.Add(lblHistory);
            Controls.Add(lvEnrollments);
            Controls.Add(btnClear);
            Controls.Add(btnRegister);
            Controls.Add(clbCourses);
            Controls.Add(lblCourses);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(txtMiddleName);
            Controls.Add(lblMiddleName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Система за записване на студенти";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.ComponentModel.IContainer components = null!;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblMiddleName;
        private TextBox txtMiddleName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblCourses;
        private CheckedListBox clbCourses;
        private Button btnRegister;
        private Button btnClear;
        private ListView lvEnrollments;
        private ColumnHeader colTime;
        private ColumnHeader colName;
        private ColumnHeader colEmail;
        private ColumnHeader colCourses;
        private Label lblHistory;
        private ToolTip toolTip;
        private Label lblAuthor;
    }
}

