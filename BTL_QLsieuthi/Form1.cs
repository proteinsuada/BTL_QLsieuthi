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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
          }

        private void danhMụcToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void quảnLýNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Nhanvien nv = new Nhanvien();
            nv.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void quảnLýLoạiSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            loại_sản_phẩm lsp = new loại_sản_phẩm();
            lsp.ShowDialog();
        }

        private void quảnLýSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SanPham sp = new SanPham();
            sp.ShowDialog();
        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var ketQua = MessageBox.Show(
               "Bạn có chắc muốn đăng xuất không?",
               "Xác nhận đăng xuất",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void phânQuyềnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmPhanQuyen())
            {
                frm.ShowDialog(this);
            }
        }

        private void tàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmTaiKhoan())
            {
                frm.ShowDialog(this);
            }
        }
    }
}