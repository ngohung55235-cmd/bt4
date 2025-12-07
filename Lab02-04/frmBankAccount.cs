using System.Windows.Forms;
using System;


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Lab02_04
{

    public partial class frmBankAccount : Form
    {
        public frmBankAccount()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            ThemDuLieuMau();   
            CapNhatTongTien();   
        }


        private void ThemDuLieuMau()
        {
            for (int i = 1; i <= 10; i++)
            {
        
                ListViewItem item = new ListViewItem(i.ToString());
                item.SubItems.Add("9999" + i); 
                item.SubItems.Add("Nguyen Van " + (char)('A' + i - 1)); 
                item.SubItems.Add("Quan " + i + ", TP.HCM");
                long tienAo = i * 1000000;
                item.SubItems.Add(tienAo.ToString());

                lsvTaiKhoan.Items.Add(item);
            }
        }
        private int TimKiemTaiKhoan(string soTK)
        {
            for (int i = 0; i < lsvTaiKhoan.Items.Count; i++)
            {
                if (lsvTaiKhoan.Items[i].SubItems[1].Text == soTK)
                {
                    return i;
                }
            }
            return -1;
        }
        private void CapNhatSTT()
        {
            for (int i = 0; i < lsvTaiKhoan.Items.Count; i++)
            {
                lsvTaiKhoan.Items[i].Text = (i + 1).ToString();
            }
        }
        private void CapNhatTongTien()
        {
            double tong = 0;
            foreach (ListViewItem item in lsvTaiKhoan.Items)
            {
                double tienDong;
                if (double.TryParse(item.SubItems[4].Text, out tienDong))
                {
                    tong += tienDong;
                }
            }
            txtTongTien.Text = tong.ToString("N0");
        }
        private void ResetO()
        {
            txtSoTK.Text = "";
            txtTenKH.Text = "";
            txtDiaChi.Text = "";
            txtSoTien.Text = "";
            txtSoTK.Focus(); 
        }
        private void lsvTaiKhoan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvTaiKhoan.SelectedItems.Count > 0)
            {
                ListViewItem item = lsvTaiKhoan.SelectedItems[0];
                txtSoTK.Text = item.SubItems[1].Text;   // Mã TK
                txtTenKH.Text = item.SubItems[2].Text;  // Tên
                txtDiaChi.Text = item.SubItems[3].Text; // ĐC
                txtSoTien.Text = item.SubItems[4].Text; 
            }
        }


        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            // Validate: Kiểm tra rỗng
            if (string.IsNullOrEmpty(txtSoTK.Text) || string.IsNullOrEmpty(txtTenKH.Text) ||
                string.IsNullOrEmpty(txtDiaChi.Text) || string.IsNullOrEmpty(txtSoTien.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate: Kiểm tra số tiền phải là số
            long soTien;
            if (!long.TryParse(txtSoTien.Text, out soTien))
            {
                MessageBox.Show("Số tiền phải là số nguyên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int index = TimKiemTaiKhoan(txtSoTK.Text);

            if (index == -1) // Chưa tồn tại -> THÊM MỚI
            {
                int sttMoi = lsvTaiKhoan.Items.Count + 1;
                ListViewItem item = new ListViewItem(sttMoi.ToString());
                item.SubItems.Add(txtSoTK.Text);
                item.SubItems.Add(txtTenKH.Text);
                item.SubItems.Add(txtDiaChi.Text);
                item.SubItems.Add(soTien.ToString());

                lsvTaiKhoan.Items.Add(item);
                MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo");
            }
            else // Đã tồn tại -> CẬP NHẬT
            {
                lsvTaiKhoan.Items[index].SubItems[2].Text = txtTenKH.Text;
                lsvTaiKhoan.Items[index].SubItems[3].Text = txtDiaChi.Text;
                lsvTaiKhoan.Items[index].SubItems[4].Text = soTien.ToString();
                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo");
            }

            CapNhatTongTien();
            ResetO();
        }

        // 3. Nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            int index = TimKiemTaiKhoan(txtSoTK.Text);

            if (index != -1) // Tìm thấy
            {
                DialogResult hoi = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản " + txtSoTK.Text + "?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (hoi == DialogResult.Yes)
                {
                    lsvTaiKhoan.Items.RemoveAt(index);
                    CapNhatSTT(); // Đánh lại số thứ tự
                    CapNhatTongTien();
                    ResetO();
                    MessageBox.Show("Xóa tài khoản thành công!", "Thông báo");
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy số tài khoản cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. Nút Nạp Tiền
        private void btnNap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSoTK.Text) || string.IsNullOrEmpty(txtSoTien.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản và nhập số tiền nạp!");
                return;
            }

            int index = TimKiemTaiKhoan(txtSoTK.Text);
            if (index != -1)
            {
                long tienHienTai = long.Parse(lsvTaiKhoan.Items[index].SubItems[4].Text);
                long tienNap;

                if (long.TryParse(txtSoTien.Text, out tienNap) && tienNap > 0)
                {
                    long tongMoi = tienHienTai + tienNap;
                    lsvTaiKhoan.Items[index].SubItems[4].Text = tongMoi.ToString();

                    CapNhatTongTien();
                    MessageBox.Show($"Nạp thành công {tienNap:N0}. Số dư mới: {tongMoi:N0}");
                }
                else
                {
                    MessageBox.Show("Số tiền nạp không hợp lệ!");
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy tài khoản!");
            }
        }

        // 5. Nút Rút Tiền
        private void btnRut_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSoTK.Text) || string.IsNullOrEmpty(txtSoTien.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản và nhập số tiền rút!");
                return;
            }

            int index = TimKiemTaiKhoan(txtSoTK.Text);
            if (index != -1)
            {
                long tienHienTai = long.Parse(lsvTaiKhoan.Items[index].SubItems[4].Text);
                long tienRut;

                if (long.TryParse(txtSoTien.Text, out tienRut) && tienRut > 0)
                {
                    if (tienRut > tienHienTai)
                    {
                        MessageBox.Show("Số dư không đủ để rút!");
                    }
                    else
                    {
                        long tongMoi = tienHienTai - tienRut;
                        lsvTaiKhoan.Items[index].SubItems[4].Text = tongMoi.ToString();

                        CapNhatTongTien();
                        MessageBox.Show($"Rút thành công {tienRut:N0}. Số dư còn lại: {tongMoi:N0}");
                    }
                }
                else
                {
                    MessageBox.Show("Số tiền rút không hợp lệ!");
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy tài khoản!");
            }
        }

        // 6. Nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult hoi = MessageBox.Show("Bạn có muốn thoát chương trình?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
