using System;
using System.Windows.Forms;

namespace BTVN1._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Có thể để trống hoặc xử lý khởi tạo nếu cần
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Xử lý sự kiện click vào label nếu cần
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string thongbao = $"Tên đăng nhập là: {txtUser.Text}\n\rMật khẩu là: {txtPass.Text}";

            if (chkNho.Checked)
            {
                thongbao += "\n\rBạn có ghi nhớ.";
            }

            MessageBox.Show(thongbao, "Thông báo");

            DialogResult ketQua = MessageBox.Show(
                "Bạn có muốn dừng chương trình không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtUser.Clear();
            txtPass.Clear();
            txtUser.Focus();
        }
    }
}
