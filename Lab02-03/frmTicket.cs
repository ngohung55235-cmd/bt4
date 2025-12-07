using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab02_03
{
    public partial class frmTicket : Form
    {
        // Mảng lưu trạng thái ghế: false = chưa bán, true = đã bán
        private bool[] soldSeats = new bool[21]; // index 1–20

        // Giá vé theo dãy
        private int GetPrice(int seatNumber)
        {
            if (seatNumber >= 1 && seatNumber <= 5) return 30000;
            if (seatNumber >= 6 && seatNumber <= 10) return 40000;
            if (seatNumber >= 11 && seatNumber <= 15) return 50000;
            if (seatNumber >= 16 && seatNumber <= 20) return 80000;
            return 0;
        }

        public frmTicket()
        {
            InitializeComponent();
            InitializeSeats();
        }

        private void InitializeSeats()
        {
            // Tạo 20 ghế tự động bằng code
            int startX = 20, startY = 20;
            int buttonWidth = 50, buttonHeight = 40;
            int spacingX = 10, spacingY = 10;

            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    int seatNumber = row * 5 + col + 1;
                    Button btn = new Button
                    {
                        Name = "btnSeat" + seatNumber,
                        Text = seatNumber.ToString(),
                        Size = new Size(buttonWidth, buttonHeight),
                        Location = new Point(startX + col * (buttonWidth + spacingX),
                                            startY + row * (buttonHeight + spacingY)),
                        BackColor = Color.White,
                        Tag = seatNumber // Lưu số ghế vào Tag
                    };
                    btn.Click += btnSeat_Click;
                    grpSeats.Controls.Add(btn);
                }
            }

            lblTotal.Text = "0đ";
        }

        private void btnSeat_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            int seatNumber = (int)btn.Tag;

            if (soldSeats[seatNumber])
            {
                // Ghế đã bán → không cho chọn
                MessageBox.Show($"Ghế số {seatNumber} đã được bán!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (btn.BackColor == Color.White)
            {
                // Chưa chọn → chọn (xanh)
                btn.BackColor = Color.LightGreen;
            }
            else if (btn.BackColor == Color.LightGreen)
            {
                // Đang chọn → bỏ chọn (trắng)
                btn.BackColor = Color.White;
            }

            UpdateTotal();
        }

        private void UpdateTotal()
        {
            int total = 0;
            foreach (Control ctrl in grpSeats.Controls)
            {
                if (ctrl is Button btn && btn.BackColor == Color.LightGreen)
                {
                    int seat = (int)btn.Tag;
                    total += GetPrice(seat);
                }
            }
            lblTotal.Text = total.ToString("N0") + "đ";
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            bool hasSelected = false;

            foreach (Control ctrl in grpSeats.Controls)
            {
                if (ctrl is Button btn && btn.BackColor == Color.LightGreen)
                {
                    int seat = (int)btn.Tag;
                    soldSeats[seat] = true; // Đánh dấu đã bán
                    btn.BackColor = Color.Yellow;
                    hasSelected = true;
                }
            }

            if (hasSelected)
            {
                MessageBox.Show("Đặt vé thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            lblTotal.Text = "0đ";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Trả lại tất cả ghế đang chọn về trạng thái trắng
            foreach (Control ctrl in grpSeats.Controls)
            {
                if (ctrl is Button btn && btn.BackColor == Color.LightGreen)
                {
                    btn.BackColor = Color.White;
                }
            }
            lblTotal.Text = "0đ";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void grpSeats_Enter(object sender, EventArgs e)
        {

        }
    }
}
