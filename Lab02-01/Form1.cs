using System;
using System.Globalization;
using System.Windows.Forms;
namespace Lab02_01
{
    using System.Collections.Generic;
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            btnCong.Click += PhepTinh_Click;
            btnTru.Click +=  PhepTinh_Click;
            btnNhan.Click += PhepTinh_Click;
            btnChia.Click += PhepTinh_Click;
        }

        private void PhepTinh_Click(object? sender, EventArgs e)
        {
            string s1Text = txtSo1.Text.Trim();
            string s2Text = txtSo2.Text.Trim();

            // 1. Kiểm tra rỗng
            if (string.IsNullOrEmpty(s1Text) || string.IsNullOrEmpty(s2Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ 2 số!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                if (string.IsNullOrEmpty(s1Text))
                    txtSo1.Focus();
                else
                    txtSo2.Focus();
                return;
            }

            // 2. Kiểm tra định dạng số (hỗ trợ cả dấu chấm và dấu phẩy thập phân)
            bool ok1 = double.TryParse(s1Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double so1)
                       || double.TryParse(s1Text, NumberStyles.Float, CultureInfo.InvariantCulture, out so1);
            if (!ok1)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo1.Focus();
                txtSo1.SelectAll();
                return;
            }

            bool ok2 = double.TryParse(s2Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double so2)
                       || double.TryParse(s2Text, NumberStyles.Float, CultureInfo.InvariantCulture, out so2);
            if (!ok2)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo2.Focus();
                txtSo2.SelectAll();
                return;
            }

            // 3. Xác định nút bấm từ sender
            Button? btn = sender as Button;
            string kyHieuPhepTinh;
            double ketQua;

            if (btn == btnCong)
            {
                kyHieuPhepTinh = "+";
                ketQua = so1 + so2;
            }
            else if (btn == btnTru)
            {
                kyHieuPhepTinh = "-";
                ketQua = so1 - so2;
            }
            else if (btn == btnNhan)
            {
                kyHieuPhepTinh = "×"; // Có thể đổi thành "x" hoặc "*" nếu đề yêu cầu ký tự cụ thể
                ketQua = so1 * so2;
            }
            else if (btn == btnChia)
            {
                if (so2 == 0)
                {
                    MessageBox.Show("Không thể chia cho 0!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSo2.Focus();
                    txtSo2.SelectAll();
                    return;
                }
                kyHieuPhepTinh = "÷"; // Có thể đổi thành "/" nếu đề yêu cầu
                ketQua = so1 / so2;
            }
            else
            {
                return;
            }

            // 4. Hiển thị kết quả và thêm vào đầu ListBox
            string bieuThuc = $"{so1} {kyHieuPhepTinh} {so2} = {ketQua}";
            lblKetQua.Text = $"Kết quả: {bieuThuc}";
            lstLichSu.Items.Insert(0, bieuThuc);
        }
        private void btnXoaLichSu_Click(object? sender, EventArgs e)
        {
            if (lstLichSu.Items.Count == 0)
            {
                MessageBox.Show("Chưa có lịch sử để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult chon = MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ lịch sử tính toán không?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (chon == DialogResult.Yes)
            {
                lstLichSu.Items.Clear();
            }
        }
    }
}
