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

namespace BTL_QLsieuthi
{
    public partial class SanPham : Form
    {
        public SanPham()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

       
        private void button3_Click(object sender, EventArgs e)
        {
            try {
                if (gridSanPham.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                    return;
                }

                string masp = gridSanPham.CurrentRow.Cells[0].Value.ToString();

                DialogResult kq = MessageBox.Show(
                    "Bạn có chắc muốn xóa?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (kq == DialogResult.No) return;

                string query = "DELETE FROM SanPham WHERE MaSP = @MaSP";
                SqlParameter[] parameters =
                {
                    new SqlParameter("@MaSP", masp) // tên param phải khớp @MaSP
                };
                connection.execute(query, parameters);

                MessageBox.Show("Xóa thành công!");

                connection.getdatatogridview(gridSanPham, "SELECT * FROM SanPham");

                txtThuongHieu.Clear();
                txKichThuoc.Clear();
                txtDonGIa.Clear();
                txtMoTa.Clear();
                txtMauSac.Clear();
                txtTenSp.Clear();
                txtMaSP.Clear();
                txtMaSP.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateChildren()) return;

                if (gridSanPham.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!");
                    return;
                }

                string query = @"UPDATE SanPham SET
            TenSP = @TenSP,
            MaLoaiSP = @MaLoaiSP,
            ThuongHieu = @ThuongHieu,
            SoLuongTon = @SoLuongTon,
            MauSac = @MauSac,
            KichThuoc = @KichThuoc,
            DonGiaBan = @DonGiaBan,
            NgaySX = @NgaySX,
            MoTa = @MoTa
            WHERE MaSP = @MaSP";

                SqlParameter[] parameters =
                {
            new SqlParameter("@MaSP", txtMaSP.Text),
            new SqlParameter("@TenSP", txtTenSp.Text),
            new SqlParameter("@MaLoaiSP", comboBox1.SelectedValue),
            new SqlParameter("@ThuongHieu", txtThuongHieu.Text),
            new SqlParameter("@SoLuongTon", (int)numericUpDown1.Value),
            new SqlParameter("@MauSac", txtMauSac.Text),
            new SqlParameter("@KichThuoc", txKichThuoc.Text),
            new SqlParameter("@DonGiaBan", decimal.Parse(txtDonGIa.Text)),
            new SqlParameter("@NgaySX", dateTimePicker1.Value),
            new SqlParameter("@MoTa", txtMoTa.Text)
        };

                connection.execute(query, parameters);

                MessageBox.Show("Sửa thành công!");

                connection.getdatatogridview(gridSanPham, "SELECT * FROM SanPham");

                txtThuongHieu.Clear();
                txKichThuoc.Clear();
                txtDonGIa.Clear();
                txtMoTa.Clear();
                txtMauSac.Clear();
                txtTenSp.Clear();
                txtMaSP.Clear();
                txtMaSP.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SanPham_Load(object sender, EventArgs e)
        {
            connection.getdatatogridview(gridSanPham,"Select * from SanPham");
            var dtLoai = connection.getdatatable("SELECT MaLoaiSP AS MaLoaiSP, TenLoaiSP AS TenLoaiSP FROM LoaiSanPham");
            comboBox1.DataSource = dtLoai;
            comboBox1.DisplayMember = "TenLoaiSP";
            comboBox1.ValueMember = "MaLoaiSP";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateChildren()) return;
                string command = @"INSERT INTO SanPham
(MaSP, TenSP, MaLoaiSP, ThuongHieu, SoLuongTon,
 MauSac, KichThuoc, DonGiaBan, NgaySX, MoTa)
VALUES
(@MaSP, @TenSP, @MaLoaiSP, @ThuongHieu, @SoLuongTon,
 @MauSac, @KichThuoc, @DonGiaBan, @NgaySX, @MoTa)";
                SqlParameter[] parameter =
{
    new SqlParameter("@MaSP", txtMaSP.Text),
    new SqlParameter("@TenSP", txtTenSp.Text),
    new SqlParameter("@MaLoaiSP", comboBox1.SelectedValue),
    new SqlParameter("@ThuongHieu", txtThuongHieu.Text),
    new SqlParameter("@SoLuongTon", (int)numericUpDown1.Value),
    new SqlParameter("@MauSac", txtMauSac.Text),
    new SqlParameter("@KichThuoc", txKichThuoc.Text),
    new SqlParameter("@DonGiaBan", decimal.Parse(txtDonGIa.Text)),
    new SqlParameter("@NgaySX", dateTimePicker1.Value),
    new SqlParameter("@MoTa", txtMoTa.Text)
};


                connection.execute(command, parameter);

                MessageBox.Show("Thêm sản phẩm thành công!");

                // reload grid
                connection.getdatatogridview(gridSanPham, "SELECT * FROM SanPham");
                ;
                txtThuongHieu.Clear();
                txKichThuoc.Clear();
                txtDonGIa.Clear();
                txtMoTa.Clear();
                txtMauSac.Clear();
                txtTenSp.Clear();
                txtMaSP.Clear();
                txtMaSP.Clear();
                
            
            
            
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

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void gridSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                txtMaSP.Text = gridSanPham.Rows[i].Cells["MaSP"].Value.ToString();
                txtTenSp.Text = gridSanPham.Rows[i].Cells["TenSP"].Value.ToString();
                comboBox1.SelectedValue = gridSanPham.Rows[i].Cells["MaLoaiSP"].Value;

                txtThuongHieu.Text = gridSanPham.Rows[i].Cells["ThuongHieu"].Value.ToString();
                numericUpDown1.Value = Convert.ToInt32(gridSanPham.Rows[i].Cells["SoLuongTon"].Value);
                txtMauSac.Text = gridSanPham.Rows[i].Cells["MauSac"].Value.ToString();
                txKichThuoc.Text = gridSanPham.Rows[i].Cells["KichThuoc"].Value.ToString();
                txtDonGIa.Text = gridSanPham.Rows[i].Cells["DonGiaBan"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(gridSanPham.Rows[i].Cells["NgaySX"].Value);
                txtMoTa.Text = gridSanPham.Rows[i].Cells["MoTa"].Value.ToString();
            }
        }

        private void txtMaSP_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                errorProvider1.SetError(txtMaSP, "Mã sản phẩm không được để trống");
                
                return;
            }

            errorProvider1.SetError(txtMaSP, "");
        
        }

        private void txtDonGIa_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenSp.Text))
            {
                errorProvider1.SetError(txtTenSp, "Tên sản phẩm không được để trống");
                
            }
            else
            {
                errorProvider1.SetError(txtTenSp, "");
            }
        }

        private void txtChatLieu_Validating(object sender, CancelEventArgs e)
        {

        }

        private void txKichThuoc_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txKichThuoc.Text))
    {
                errorProvider1.SetError(txKichThuoc, "Không được để trống");
                
            }
    else
            {
                errorProvider1.SetError(txKichThuoc, "");
            }
        }

        private void txtTenSp_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenSp.Text))
            {
                errorProvider1.SetError(txtTenSp, "Tên sản phẩm không được để trống");
                
            }
            else
            {
                errorProvider1.SetError(txtTenSp, "");
            }
        }

        private void txtThuongHieu_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txKichThuoc.Text))
    {
                errorProvider1.SetError(txKichThuoc, "Không được để trống");
                
            }
    else
            {
                errorProvider1.SetError(txKichThuoc, "");
            }
        }

        private void txtMauSac_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtThuongHieu.Text))
            {
                errorProvider1.SetError(txtThuongHieu, "Không được để trống");
                
            }
            else
            {
                errorProvider1.SetError(txtThuongHieu, "");
            }
        }

        private void txtMoTa_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMauSac.Text))
            {
                errorProvider1.SetError(txtMauSac, "Không được để trống");
                
            }
            else
            {
                errorProvider1.SetError(txtMauSac, "");
            }
        }
    }
}
