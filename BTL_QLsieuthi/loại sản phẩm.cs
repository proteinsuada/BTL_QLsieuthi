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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace BTL_QLsieuthi
{
    public partial class loại_sản_phẩm : Form
    {
        public loại_sản_phẩm()
        {
            InitializeComponent();
        }

        private void textBox1_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoaiHang.Text))
            {
                errorProvider1.SetError(txtMaLoaiHang, "Không được để trống");
                return;
            }

            // Không chứa khoảng trắng
            if (txtMaLoaiHang.Text.Contains(" "))
            {
                errorProvider1.SetError(txtMaLoaiHang, "Không được chứa khoảng trắng");

                return;
            }

            errorProvider1.SetError(txtMaLoaiHang, "");

        }

        private void loại_sản_phẩm_Load(object sender, EventArgs e)
        {
            connection.getdatatogridview(grid_loai_hang, "select * from LoaiSanPham");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateChildren())
                {
                    return;
                }
                string sql = "insert into LoaiSanPham values(@MaLoaiSP,@TenLoaiSP,@MoTa)";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaLoaiSP", txtMaLoaiHang.Text),
                    new SqlParameter("@TenLoaiSP", txtTenLoaiHang.Text),
                    new SqlParameter("@MoTa", txtTenLoaiHang.Text),
                };
                connection.execute(sql, parameters);
                txtMaLoaiHang.Clear();
                txtMoTa.Clear();
                txtTenLoaiHang.Clear();
                connection.getdatatogridview(grid_loai_hang, "select * from LoaiSanPham");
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

        private void grid_loai_hang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i < 0) return; // header hoặc ngoài phạm vi

            var row = grid_loai_hang.Rows[i];

            txtMaLoaiHang.Text = row.Cells.Count > 0 ? row.Cells[0].Value?.ToString() ?? "" : "";
            txtTenLoaiHang.Text = row.Cells.Count > 1 ? row.Cells[1].Value?.ToString() ?? "" : "";
            txtMoTa.Text = row.Cells.Count > 2 ? row.Cells[2].Value?.ToString() ?? "" : "";
        }
    

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateChildren()) return;
                if (grid_loai_hang.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn loại cần sửa!");
                    return;
                }
                string sql = "update LoaiSanPham set TenLoaiSP = @TenLoaiSP, MoTa = @MoTa where MaLoaiSP = @MaLoaiSP";
                SqlParameter[] parameters = new SqlParameter[]
                {
                new SqlParameter("@MaLoaiSP", txtMaLoaiHang.Text),
                new SqlParameter("@TenLoaiSP", txtTenLoaiHang.Text),
                new SqlParameter("@MoTa", txtMoTa.Text)
                };
                connection.execute(sql, parameters);
                txtMaLoaiHang.Clear();
                txtMoTa.Clear();
                txtTenLoaiHang.Clear();
                connection.getdatatogridview(grid_loai_hang, "select * from LoaiSanPham");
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

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(txtMaLoaiHang.Text))
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;
                string sql = "delete from LoaiSanPham where MaLoaisp = @MaLoaiSP";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaLoaiSP", txtMaLoaiHang.Text)
                };
                connection.execute(sql, parameters);
                txtMaLoaiHang.Clear();
                txtMoTa.Clear();
                txtTenLoaiHang.Clear();
                connection.getdatatogridview(grid_loai_hang, "select * from LoaiSanPham");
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

        private void txtTenLoaiHang_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoaiHang.Text))
            {
                errorProvider1.SetError(txtMaLoaiHang, "Không được để trống");

                return;
            }

            // Không chứa khoảng trắng
            if (txtMaLoaiHang.Text.Contains(" "))
            {
                errorProvider1.SetError(txtMaLoaiHang, "Không được chứa khoảng trắng");

                return;
            }

            errorProvider1.SetError(txtMaLoaiHang, "");
        }

        private void txtMoTa_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoaiHang.Text))
            {
                errorProvider1.SetError(txtTenLoaiHang, "Không được để trống");

                return;
            }

            foreach (char c in txtTenLoaiHang.Text)
            {
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                {
                    errorProvider1.SetError(txtTenLoaiHang, "Chỉ được nhập chữ");
    
                    return;
                }
            }

            errorProvider1.SetError(txtTenLoaiHang, "");
        }
    }
}

