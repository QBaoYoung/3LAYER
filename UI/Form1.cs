using BLL;
using DAL;
using DAL.Models;

namespace UI
{
    public partial class Form1 : Form
    {
        StudentService sv = new StudentService(new StudentRepository());

        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            List<Students> students = await sv.LayDanhSachAsync();
            dgvSinhVien.DataSource = students;
        }

        private void txtGrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private async void  btnThem_Click(object sender, EventArgs e)
        {
            if(!double.TryParse(txtGrade.Text, out double grade))
            {
                MessageBox.Show("Vui lòng nhập điểm hợp lệ.");
                txtGrade.Focus();
                return;
            }
            try
            {
                await sv.ThemAsync(txtFullName.Text, grade);
                txtFullName.Clear();
                txtGrade.Clear();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Students chon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }
            if (!double.TryParse(txtGrade.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }
            try
            {
                await sv.SuaAsync(chon.Id, txtFullName.Text, diem);
              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Students chon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!");
                return;
            }
            var kq = MessageBox.Show($"Xóa \"{chon.FullName}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            try
            {
                await sv.XoaAsync(chon.Id);
                txtFullName.Clear();
                txtGrade.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    }
