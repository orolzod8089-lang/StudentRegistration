namespace StudentRegistration
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tvSchool.Nodes.Clear();

            TreeNode it = tvSchool.Nodes.Add("Мэдээллийн технологийн сургууль");
            it.Nodes.Add("Компьютерын ухаан");
            it.Nodes.Add("Мэдээллийн технологи");
            it.Nodes.Add("Программ хангамж");

            TreeNode science = tvSchool.Nodes.Add("Байгалийн ухааны сургууль");
            science.Nodes.Add("Математик");
            science.Nodes.Add("Физик");

            tvSchool.ExpandAll();
        }
        
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim() == "" || txtPhone.Text.Trim() == "" || cmbDepartment.SelectedIndex == -1)
            {
                MessageBox.Show("Код, утас, тэнхимээ оруулна уу.");
                return;
            }

            ListViewItem item = new ListViewItem(txtCode.Text);
            item.SubItems.Add(txtPhone.Text);
            item.SubItems.Add(numAge.Value.ToString());
            lvStudents.Items.Add(item);
            lblTotal.Text = "Нийт: " + lvStudents.Items.Count;

            rtbInfo.Clear();
            rtbInfo.SelectionFont = new Font(rtbInfo.Font.FontFamily, 12, FontStyle.Bold);
            rtbInfo.SelectionColor = Color.DarkBlue;
            rtbInfo.AppendText("ОЮУТНЫ БҮРТГЭЛ\n\n");

            AddLine("Код", txtCode.Text);
            AddLine("Утас", txtPhone.Text);
            AddLine("Нас", numAge.Value.ToString());
            AddLine("Төрсөн өдөр", dtpBirth.Value.ToString("yyyy-MM-dd"));
            AddLine("Сургалт", rdoDay.Checked ? "Өдрийн" : "Сонгоогүй");
            AddLine("Тэнхим", cmbDepartment.Text);
            AddLine("Тэтгэлэг", chkScholarship.Checked ? "Тийм" : "Үгүй");
            AddLine("Хичээл", string.Join(", ", clbCourses.CheckedItems.Cast<object>()));
            AddLine("Хэл", lstLanguage.SelectedItem?.ToString() ?? "Сонгоогүй");

            progressBar1.Value = 100;
        }

        private void AddLine(string title, string value)
        {
            rtbInfo.SelectionFont = new Font(rtbInfo.Font, FontStyle.Bold);
            rtbInfo.SelectionColor = Color.Black;
            rtbInfo.AppendText(title + ": ");

            rtbInfo.SelectionFont = new Font(rtbInfo.Font, FontStyle.Regular);
            rtbInfo.SelectionColor = Color.Green;
            rtbInfo.AppendText(value + "\n");
        }

        private void lnkClear_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtCode.Clear();
            txtPhone.Clear();
            chkScholarship.Checked = false;
            rdoDay.Checked = false;

            for (int i = 0; i < clbCourses.Items.Count; i++)
                clbCourses.SetItemChecked(i, false);

            clbCourses.ClearSelected();
            lstLanguage.ClearSelected();
            cmbDepartment.SelectedIndex = -1;
            numAge.Value = numAge.Minimum;
            dtpBirth.Value = DateTime.Today;
            rtbInfo.Clear();
            progressBar1.Value = 0;
        }
    }
}
