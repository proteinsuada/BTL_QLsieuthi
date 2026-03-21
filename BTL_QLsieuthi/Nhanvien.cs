using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace BTL_QLsieuthi
{
    public partial class Nhanvien : Form
    {
        public Nhanvien()
        {
            InitializeComponent();
        }
        string gioitinh;

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void themnhanvien(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateChildren()) return;

                if (!radioButton1.Checked && !radioButton2.Checked)
                {
                    errorProvider1.SetError(label8, "Vui lòng chọn giới tính");
                    MessageBox.Show("Vui lòng chọn giới tính!");
                    return;
                }

                gioitinh = radioButton1.Checked ? "Nam" : "Nữ";

                string query = @"
INSERT INTO NhanVien (MaNV, HoTen, NgaySinh, DienThoai, DiaChi, ChucVu, NgayVaoLam, GioiTinh)
VALUES (@ma, @ten, @ngaysinh, @dienthoai, @diachi, @chucvu, @ngayvaolam, @gioitinh);";

                SqlParameter[] parameters = {
            new SqlParameter("@ma", txtmanhanvien.Text),
            new SqlParameter("@ten", txthoten.Text),
            new SqlParameter("@ngaysinh", SqlDbType.Date) { Value = dateTimePicker1.Value.Date },
            new SqlParameter("@dienthoai", txtsdt.Text),
            new SqlParameter("@diachi", txtdiachi.Text),
            new SqlParameter("@chucvu", txtchucvu.Text),
            new SqlParameter("@ngayvaolam", SqlDbType.Date) { Value = dateTimePicker2.Value.Date },
            new SqlParameter("@gioitinh", gioitinh)
        };

                connection.execute(query, parameters);

                // reload grid và clear form
                connection.getdatatogridview(gridnhanvien, "SELECT * FROM NhanVien");

                txtchucvu.Clear();
                txtdiachi.Clear();
                txtmanhanvien.Clear();
                txthoten.Clear();
                txtsdt.Clear();
                radioButton1.Checked = false;
                radioButton2.Checked = false;
                errorProvider1.Clear();

                MessageBox.Show("Thêm thành công!");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtmanhanvien_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtmanhanvien.Text))
            {
                errorProvider1.SetError(txtmanhanvien, "Không được để trống");
                e.Cancel = true;
                return;

            }
            for (int i = 0; i < gridnhanvien.Rows.Count; i++)
            {
                if (gridnhanvien.Rows[i].IsNewRow) continue;

                if (gridnhanvien.CurrentRow != null && i == gridnhanvien.CurrentRow.Index)
                    continue;

                if (txtmanhanvien.Text == gridnhanvien.Rows[i].Cells[0].Value?.ToString())
                {
                    errorProvider1.SetError(txtmanhanvien, "Mã nhân viên đã tồn tại");
                    e.Cancel = true;
                    return;
                }
            }

            errorProvider1.SetError(txtmanhanvien, "");

        }



        private void txthoten_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txthoten.Text))
            {
                errorProvider1.SetError(txthoten, "Không được để trống");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txthoten, "");
            }
        }

        private void txtsdt_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtsdt.Text))
            {
                errorProvider1.SetError(txtsdt, "Không được để trống");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtsdt, "");
            }
            if (txtsdt.Text.Length != 10)
            {
                errorProvider1.SetError(txtsdt, "SĐT phải 10 số");
                e.Cancel = true;
            }
        }

        private void txtdiachi_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtdiachi.Text))
            {
                errorProvider1.SetError(txtdiachi, "Không được để trống");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtdiachi, "");
            }
        }

        private void txtchucvu_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtchucvu.Text))
            {
                errorProvider1.SetError(txtchucvu, "Không được để trống");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtchucvu, "");
            }
        }

        private void txthoten_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtsdt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {

                e.Handled = true;


            }
            if (txtsdt.Text.Length != 10)
            {
                errorProvider1.SetError(txtsdt, "SĐT phải 10 số");
                return;
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateChildren()) return;

                if (gridnhanvien.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                    return;
                }

                if (!radioButton1.Checked && !radioButton2.Checked)
                {
                    MessageBox.Show("Vui lòng chọn giới tính!");
                    return;
                }

                string gioitinh = radioButton1.Checked ? "Nam" : "Nữ";

                string query = @"UPDATE NhanVien SET
                        MaNV = @ma,
                        HoTen = @ten,
                        NgaySinh = @ngaysinh,
                        DienThoai = @sdt,
                        DiaChi = @diachi,
                        ChucVu = @chucvu,
                        NgayVaoLam = @ngayvaolam,
                        GioiTinh = @gioitinh
                        WHERE MaNV = @maNV_goc";

                SqlParameter[] parameters = {
            new SqlParameter("@maNV_goc", txtmanhanvien.Text),
            new SqlParameter("@ten", txthoten.Text),
            new SqlParameter("@ngaysinh", dateTimePicker1.Value),
            new SqlParameter("@sdt", txtsdt.Text),
            new SqlParameter("@diachi", txtdiachi.Text),
            new SqlParameter("@chucvu", txtchucvu.Text),
            new SqlParameter("@ngayvaolam", dateTimePicker2.Value),
            new SqlParameter("@gioitinh", gioitinh)
        };

                connection.execute(query, parameters);

                // reload lại grid
                connection.getdatatogridview(gridnhanvien, "SELECT * FROM NhanVien");

                MessageBox.Show("Sửa thành công!");

                // clear form
                txtchucvu.Clear();
                txtdiachi.Clear();
                txtmanhanvien.Clear();
                txthoten.Clear();
                txtsdt.Clear();
                radioButton1.Checked = false;
                radioButton2.Checked = false;
                errorProvider1.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void gridnhanvien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string query = "DELETE FROM NhanVien WHERE MaNV=@ma";

            SqlParameter[] param = {
            new SqlParameter("@ma", txtmanhanvien.Text)
};

            connection.execute(query, param);
        }

        private void btn_them_Validating(object sender, CancelEventArgs e)
        {

        }

        private void btn_xóa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtmanhanvien.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                string query = "DELETE FROM NhanVien WHERE MaNV = @ma";
                SqlParameter[] param = { new SqlParameter("@ma", txtmanhanvien.Text) };
                connection.execute(query, param);

                // refresh grid và clear form
                connection.getdatatogridview(gridnhanvien, "SELECT * FROM NhanVien");

                txtchucvu.Clear();
                txtdiachi.Clear();
                txtmanhanvien.Clear();
                txthoten.Clear();
                txtsdt.Clear();
                radioButton1.Checked = false;
                radioButton2.Checked = false;

                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Nhanvien_Load(object sender, EventArgs e)
        {
            connection.getdatatogridview(gridnhanvien, "SELECT * FROM NhanVien");
        }

        private void txthoten_TextChanged(object sender, EventArgs e)
        {

        }

        private void gridnhanvien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                String maNV_goc = gridnhanvien.Rows[i].Cells[0].Value.ToString();

                txtmanhanvien.Text = maNV_goc;
                txthoten.Text = gridnhanvien.Rows[i].Cells[1].Value.ToString();
                txtsdt.Text = gridnhanvien.Rows[i].Cells[4].Value.ToString();
                txtdiachi.Text = gridnhanvien.Rows[i].Cells[6].Value.ToString();
                txtchucvu.Text = gridnhanvien.Rows[i].Cells[5].Value.ToString();

                dateTimePicker1.Value = Convert.ToDateTime(gridnhanvien.Rows[i].Cells[2].Value);
                dateTimePicker2.Value = Convert.ToDateTime(gridnhanvien.Rows[i].Cells[7].Value);

                if (gridnhanvien.Rows[i].Cells[3].Value.ToString() == "Nam")
                    radioButton1.Checked = true;
                else
                    radioButton2.Checked = true;
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            string ma = txtTimKiem.Text.Trim();

            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên!");
                return;
            }

            string query = "SELECT * FROM NhanVien WHERE MaNV = @ma";

            SqlParameter[] parameters = {
        new SqlParameter("@ma", ma)
    };

            DataTable dt = connection.GetData(query, parameters);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy nhân viên!");
                return;
            }
            DataRow row = dt.Rows[0];

            // Đổ dữ liệu lên form
            txtmanhanvien.Text = row["MaNV"].ToString();
            txthoten.Text = row["HoTen"].ToString();
            txtsdt.Text = row["DienThoai"].ToString();
            txtdiachi.Text = row["DiaChi"].ToString();
            txtchucvu.Text = row["ChucVu"].ToString();

            dateTimePicker1.Value = Convert.ToDateTime(row["NgaySinh"]);
            dateTimePicker2.Value = Convert.ToDateTime(row["NgayVaoLam"]);

            // Giới tính
            if (row["GioiTinh"].ToString() == "Nam")
            {
                radioButton1.Checked = true;
            }
            else
            {
                radioButton2.Checked = true;
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
