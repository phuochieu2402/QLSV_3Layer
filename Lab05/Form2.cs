using Lab05.BUS;
using Lab05.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Lab05
{
    public partial class Form2 : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        private readonly MajorService majorService = new MajorService();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                var listFacultys = facultyService.GetAll();
                FillFacultyCombobox(listFacultys);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FillFacultyCombobox(List<Faculty> listFacultys)
        {
            this.cmbFaculty.DataSource = listFacultys;
            this.cmbFaculty.DisplayMember = "FacultyName";
            this.cmbFaculty.ValueMember = "FacultyID";
        }

        // Sự kiện: Khi chọn Khoa -> Tự động nạp Chuyên ngành và SV chưa có chuyên ngành
        private void cmbFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ép kiểu an toàn bằng cách sử dụng SelectedValue hoặc SelectedItem
            if (cmbFaculty.SelectedValue is int facultyID)
            {
                // 1. Hiển thị chuyên ngành tương ứng của Khoa đó
                var listMajor = majorService.GetAllByFaculty(facultyID);
                FillMajorCombobox(listMajor);

                // 2. Hiển thị DS sinh viên của Khoa mà MajorID = NULL
                // (Bạn cần đảm bảo hàm này trong StudentService lọc đúng FacultyID và MajorID is null)
                var listStudents = studentService.GetAllHasNoMajor().Where(s => s.FacultyID == facultyID).ToList();
                BindGrid(listStudents);
            }
        }

        private void FillMajorCombobox(List<Major> listMajor)
        {
            this.cmbMajor.DataSource = listMajor;
            this.cmbMajor.DisplayMember = "Name";
            this.cmbMajor.ValueMember = "MajorID";
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells["dgvSelected"].Value = false; // Cột Checkbox
                dgvStudent.Rows[index].Cells[1].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[2].Value = item.FullName;
                dgvStudent.Rows[index].Cells[3].Value = item.Faculty?.FacultyName;
                dgvStudent.Rows[index].Cells[4].Value = item.AverageScore.ToString();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra đã chọn chuyên ngành ở Combobox chưa
                if (cmbMajor.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn chuyên ngành để đăng ký!", "Thông báo");
                    return;
                }

                int selectedMajorID = (int)cmbMajor.SelectedValue;
                int count = 0;

                foreach (DataGridViewRow row in dgvStudent.Rows)
                {
                    if (row.IsNewRow) continue;

                    // Kiểm tra trạng thái Checked
                    bool isChecked = row.Cells["dgvSelected"].Value != null && (bool)row.Cells["dgvSelected"].Value;

                    if (isChecked)
                    {
                        string studentID = row.Cells[1].Value.ToString(); // Giả sử MSSV ở cột index 1

                        // Gọi Service cập nhật MajorID cho sinh viên này
                        studentService.UpdateStudentMajor(studentID, selectedMajorID);
                        count++;
                    }
                }

                if (count > 0)
                {
                    MessageBox.Show($"Đã đăng ký chuyên ngành thành công cho {count} sinh viên!", "Thông báo");

                    // Tải lại danh sách (Lúc này các SV vừa được chọn sẽ biến mất khỏi danh sách NULL)
                    int facultyID = (int)cmbFaculty.SelectedValue;
                    var listStudents = studentService.GetAllHasNoMajor().Where(s => s.FacultyID == facultyID).ToList();
                    BindGrid(listStudents);
                }
                else
                {
                    MessageBox.Show("Vui lòng tích chọn sinh viên cần đăng ký!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}