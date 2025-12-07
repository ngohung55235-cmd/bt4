using System;
using System.Windows.Forms;

namespace Lab02_02
{
    public partial class frmQuanLySinhVien : Form
    {
        public frmQuanLySinhVien()
        {
            InitializeComponent();
        }
        private void frmQuanLySinhVien_Load(object sender, EventArgs e)

        {
            cmbFaculty.SelectedIndex = 0;
            optFemale.Checked = true;
            txtTotalMale.Text = "0";
            txtTotalFemale.Text = "0";
        }
        private int GetSelectedRow(string studentID)
        {
            for (int i = 0; i < dgvStudent.Rows.Count; i++)
            {

                if (dgvStudent.Rows[i].Cells[0].Value != null &&
                !string.IsNullOrEmpty(dgvStudent.Rows[i].Cells[0].Value.ToString()))

                {

                    if (dgvStudent.Rows[i].Cells[0].Value.ToString() == studentID)

                    {
                        return i;
                    }
                }
            }
            return -1;
        }
        private void InsertUpdate(int selectedRow)
        {
            dgvStudent.Rows[selectedRow].Cells[0].Value = txtStudentID.Text;
            dgvStudent.Rows[selectedRow].Cells[1].Value = txtFullName.Text;
            dgvStudent.Rows[selectedRow].Cells[2].Value = optFemale.Checked ? "Nữ" : "Nam";
            dgvStudent.Rows[selectedRow].Cells[3].Value =
            float.Parse(txtAverageScore.Text).ToString();
            dgvStudent.Rows[selectedRow].Cells[4].Value = cmbFaculty.Text;
        }
        private void ClearInputFields()
        {
            txtStudentID.Text = "";
            txtFullName.Text = "";
            txtAverageScore.Text = "";
            optFemale.Checked = true;
            cmbFaculty.SelectedIndex = 0;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtStudentID.Text == "" || txtFullName.Text == "" || txtAverageScore.Text == "")
                    throw new Exception("Vui lòng nhập đầy đủ thông tin sinh viên!");

                int selectedRow = GetSelectedRow(txtStudentID.Text);

                if (selectedRow == -1)
                {
                    selectedRow = dgvStudent.Rows.Add();
                    InsertUpdate(selectedRow);
                    MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    InsertUpdate(selectedRow);
                    MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                UpdateGenderCounts();
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            try
            {
                int selectedRow = GetSelectedRow(txtStudentID.Text);

                if (selectedRow == -1)
                {
                    throw new Exception("Không tìm thấy MSSV cần xóa!");
                }
                else
                {
                    DialogResult dr = MessageBox.Show("Bạn có muốn xóa sinh viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dr == DialogResult.Yes)
                    {
                        dgvStudent.Rows.RemoveAt(selectedRow);
                        UpdateGenderCounts();
                        MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtStudentID_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvStudent.Rows.Count - 1)
            {
                DataGridViewRow row = dgvStudent.Rows[e.RowIndex];

                txtStudentID.Text = row.Cells[0].Value?.ToString();
                txtFullName.Text = row.Cells[1].Value?.ToString();
                txtAverageScore.Text = row.Cells[3].Value?.ToString();
                cmbFaculty.Text = row.Cells[4].Value?.ToString();

                string gender = row.Cells[2].Value?.ToString();
                if (gender == "Nam")
                {
                    optMale.Checked = true;
                }
                else
                {
                    optFemale.Checked = true;
                }
            }
        }
        private void UpdateGenderCounts()
        {
            int maleCount = 0;
            int femaleCount = 0;

        
            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
             
                if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() != "")
                {
                  
                    string gender = row.Cells[2].Value.ToString();

                    if (gender == "Nam")
                    {
                        maleCount++;
                    }
                    else
                    {
                        femaleCount++;
                    }
                }
            }
            txtTotalMale.Text = maleCount.ToString(); 
            txtTotalFemale.Text = femaleCount.ToString(); 
        }

        private void cmbFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMASV_Click(object sender, EventArgs e)
        {

        }
    }
}
