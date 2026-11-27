namespace StudentRegistration
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TreeNode treeNode7 = new TreeNode("Мэдээллийн технологи");
            TreeNode treeNode8 = new TreeNode("Программ хангамж");
            TreeNode treeNode9 = new TreeNode("Компьютерын ухаан", new TreeNode[] { treeNode7, treeNode8 });
            TreeNode treeNode10 = new TreeNode("Математик");
            TreeNode treeNode11 = new TreeNode("Физик");
            TreeNode treeNode12 = new TreeNode("Байгалийн ухааны сургууль", new TreeNode[] { treeNode10, treeNode11 });
            txtCode = new TextBox();
            lnkClear = new LinkLabel();
            chkScholarship = new CheckBox();
            rdoDay = new RadioButton();
            clbCourses = new CheckedListBox();
            numAge = new NumericUpDown();
            cmbDepartment = new ComboBox();
            txtPhone = new TextBox();
            dtpBirth = new DateTimePicker();
            btnRegister = new Button();
            lstLanguage = new ListBox();
            picPhoto = new PictureBox();
            lvStudents = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            tvSchool = new TreeView();
            rtbInfo = new RichTextBox();
            progressBar1 = new ProgressBar();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
            SuspendLayout();
            // 
            // txtCode
            // 
            txtCode.Location = new Point(9, 14);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(153, 27);
            txtCode.TabIndex = 0;
            // 
            // lnkClear
            // 
            lnkClear.AutoSize = true;
            lnkClear.Location = new Point(378, 17);
            lnkClear.Name = "lnkClear";
            lnkClear.Size = new Size(73, 20);
            lnkClear.TabIndex = 2;
            lnkClear.TabStop = true;
            lnkClear.Text = "Цэвэрлэх";
            lnkClear.LinkClicked += lnkClear_LinkClicked;
            // 
            // chkScholarship
            // 
            chkScholarship.AutoSize = true;
            chkScholarship.Location = new Point(12, 57);
            chkScholarship.Name = "chkScholarship";
            chkScholarship.Size = new Size(108, 24);
            chkScholarship.TabIndex = 3;
            chkScholarship.Text = "Тэтгэлэгтэй";
            chkScholarship.UseVisualStyleBackColor = true;
            // 
            // rdoDay
            // 
            rdoDay.AutoSize = true;
            rdoDay.Location = new Point(12, 87);
            rdoDay.Name = "rdoDay";
            rdoDay.Size = new Size(140, 24);
            rdoDay.TabIndex = 4;
            rdoDay.TabStop = true;
            rdoDay.Text = "Өдрийн сургалт";
            rdoDay.UseVisualStyleBackColor = true;
            // 
            // clbCourses
            // 
            clbCourses.CheckOnClick = true;
            clbCourses.FormattingEnabled = true;
            clbCourses.Items.AddRange(new object[] { "Программчлал", "Өгөгдлийн бүтэц", "Алгоритм", "Өгөгдлийн сан", "Сүлжээ" });
            clbCourses.Location = new Point(12, 132);
            clbCourses.Name = "clbCourses";
            clbCourses.Size = new Size(150, 114);
            clbCourses.TabIndex = 5;
            // 
            // numAge
            // 
            numAge.Location = new Point(11, 263);
            numAge.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            numAge.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
            numAge.Name = "numAge";
            numAge.Size = new Size(151, 27);
            numAge.TabIndex = 6;
            numAge.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // cmbDepartment
            // 
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Items.AddRange(new object[] { "Компьютерын ухаан", "Мэдээллийн технологи", "Программ хангамж" });
            cmbDepartment.Location = new Point(11, 307);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(151, 28);
            cmbDepartment.TabIndex = 7;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(12, 341);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(150, 27);
            txtPhone.TabIndex = 8;
            // 
            // dtpBirth
            // 
            dtpBirth.Format = DateTimePickerFormat.Short;
            dtpBirth.Location = new Point(11, 374);
            dtpBirth.Name = "dtpBirth";
            dtpBirth.Size = new Size(180, 27);
            dtpBirth.TabIndex = 9;
            dtpBirth.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // btnRegister
            // 
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.Blue;
            btnRegister.Location = new Point(11, 420);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(180, 64);
            btnRegister.TabIndex = 10;
            btnRegister.Text = "Бүртгэх";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // lstLanguage
            // 
            lstLanguage.FormattingEnabled = true;
            lstLanguage.Items.AddRange(new object[] { "Монгол", "Англи", "Орос", "Хятад", "Япон", "Солонгос" });
            lstLanguage.Location = new Point(197, 57);
            lstLanguage.Name = "lstLanguage";
            lstLanguage.Size = new Size(161, 104);
            lstLanguage.TabIndex = 11;
            // 
            // picPhoto
            // 
            picPhoto.BorderStyle = BorderStyle.FixedSingle;
            picPhoto.Image = Properties.Resources._846156067_2526991337780542_2112944270184067182_n__1_;
            picPhoto.Location = new Point(197, 186);
            picPhoto.Name = "picPhoto";
            picPhoto.Size = new Size(161, 178);
            picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            picPhoto.TabIndex = 12;
            picPhoto.TabStop = false;
            // 
            // lvStudents
            // 
            lvStudents.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            lvStudents.FullRowSelect = true;
            lvStudents.GridLines = true;
            lvStudents.Location = new Point(378, 57);
            lvStudents.Name = "lvStudents";
            lvStudents.Size = new Size(225, 113);
            lvStudents.TabIndex = 13;
            lvStudents.UseCompatibleStateImageBehavior = false;
            lvStudents.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Овог нэр";
            columnHeader1.Width = 90;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Утас";
            columnHeader2.Width = 90;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Нас";
            columnHeader3.Width = 40;
            // 
            // tvSchool
            // 
            tvSchool.Location = new Point(378, 186);
            tvSchool.Name = "tvSchool";
            treeNode7.Name = "Node1";
            treeNode7.Text = "Мэдээллийн технологи";
            treeNode8.Name = "Node2";
            treeNode8.Text = "Программ хангамж";
            treeNode9.Name = "Node0";
            treeNode9.Text = "Компьютерын ухаан";
            treeNode10.Name = "Node4";
            treeNode10.Text = "Математик";
            treeNode11.Name = "Node5";
            treeNode11.Text = "Физик";
            treeNode12.Name = "Node3";
            treeNode12.Text = "Байгалийн ухааны сургууль";
            tvSchool.Nodes.AddRange(new TreeNode[] { treeNode9, treeNode12 });
            tvSchool.Size = new Size(225, 178);
            tvSchool.TabIndex = 14;
            // 
            // rtbInfo
            // 
            rtbInfo.BackColor = Color.White;
            rtbInfo.Location = new Point(197, 420);
            rtbInfo.Name = "rtbInfo";
            rtbInfo.ReadOnly = true;
            rtbInfo.Size = new Size(406, 196);
            rtbInfo.TabIndex = 15;
            rtbInfo.Text = "";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(11, 622);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(592, 29);
            progressBar1.TabIndex = 16;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(197, 21);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(59, 20);
            lblTotal.TabIndex = 17;
            lblTotal.Text = "Нийт: 0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 663);
            Controls.Add(lblTotal);
            Controls.Add(progressBar1);
            Controls.Add(rtbInfo);
            Controls.Add(tvSchool);
            Controls.Add(lvStudents);
            Controls.Add(picPhoto);
            Controls.Add(lstLanguage);
            Controls.Add(btnRegister);
            Controls.Add(dtpBirth);
            Controls.Add(txtPhone);
            Controls.Add(cmbDepartment);
            Controls.Add(numAge);
            Controls.Add(clbCourses);
            Controls.Add(rdoDay);
            Controls.Add(chkScholarship);
            Controls.Add(lnkClear);
            Controls.Add(txtCode);
            Name = "Form1";
            Text = "Оюутны бүртгэлийн программ";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPhoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCode;
        private LinkLabel lnkClear;
        private CheckBox chkScholarship;
        private RadioButton rdoDay;
        private CheckedListBox clbCourses;
        private NumericUpDown numAge;
        private ComboBox cmbDepartment;
        private TextBox txtPhone;
        private DateTimePicker dtpBirth;
        private Button btnRegister;
        private ListBox lstLanguage;
        private PictureBox picPhoto;
        private ListView lvStudents;
        private TreeView tvSchool;
        private RichTextBox rtbInfo;
        private ProgressBar progressBar1;
        private Label lblTotal;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
    }
}
