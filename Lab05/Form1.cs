using Lab05.BUS;
using Lab05.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab05
{
    public partial class Form1 : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                setGridViewStyle();
                var listFacultys = facultyService.GetAll();
                var listStudents = studentService.GetAll();
                FillFalcultyCombobox(listFacultys);
                BindGrid(listStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FillFalcultyCombobox(List<Faculty> listFacultys)
        {
            //listFacultys.Insert(0, new Faculty());
            this.cmbFaculty.DataSource = listFacultys;
            this.cmbFaculty.DisplayMember = "FacultyName";
            this.cmbFaculty.ValueMember = "FacultyID";
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;
                if (item.Faculty != null)
                    dgvStudent.Rows[index].Cells[2].Value =
                    item.Faculty.FacultyName;
                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore + "";
                if (item.MajorID != null)
                    dgvStudent.Rows[index].Cells[4].Value = item.Major.Name + "";
            }
        }

        public void setGridViewStyle()
        {
            dgvStudent.BorderStyle = BorderStyle.None;
            dgvStudent.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgvStudent.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStudent.BackgroundColor = Color.White;
            dgvStudent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private string avatarFilePath = string.Empty;
        private string targetFileName;

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    avatarFilePath = openFileDialog.FileName;
                    picAvatar.Image = Image.FromFile(avatarFilePath);
                }
            }
        }

        private void LoadAvatar(string studentID)
        {
            const string ImagesFolderName = "Images";
            string folderPath = Path.Combine(Application.StartupPath, ImagesFolderName);

            var student = studentService.FindById(studentID);
            if(student == null || string.IsNullOrEmpty(student.Avatar))
            {
                picAvatar.Image = null;
                return;
            }

            string avatarFilePath = Path.Combine(folderPath, student.Avatar);

            if(File.Exists(avatarFilePath))
            {
                try
                {
                    using (var avatarImage = Image.FromFile(avatarFilePath))
                    {
                        picAvatar.Image = new Bitmap(avatarImage);
                    }
                }
                catch (Exception ex) 
                {
                    Console.WriteLine($"Error loading avatar: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    picAvatar.Image = null;
                }
            }
            else
            {
                picAvatar.Image = null;
            }
        }

        private string SaveAvatar(string sourceFilePath, string studentID)
        {
            const string ImageFolderName = "Images";
            try
            {
                if(string.IsNullOrWhiteSpace(sourceFilePath) || string.IsNullOrWhiteSpace(studentID))
                {
                    throw new ArgumentException("Source file path and student ID must not be null or empty.");
                }
                if(!File.Exists(sourceFilePath))
                {
                    throw new FileNotFoundException($"Source file not found: {sourceFilePath}");
                }
                string folderPath = Path.Combine(Application.StartupPath, ImageFolderName);
                if(!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileExtension = Path.GetExtension(sourceFilePath);
                string targerFileName = $"{studentID}{fileExtension}";
                string targetFilePath = Path.Combine(folderPath, targerFileName);

                File.Copy(sourceFilePath, targetFilePath, overwrite: true);

                return targetFileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving avatar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }

        private void btnAddUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                var Student = studentService.FindById(txtID.Text) ?? new Student();
                Student.StudentID = txtID.Text.Trim();
                Student.FullName = txtName.Text.Trim();
                Student.AverageScore = double.Parse(txtAverage.Text);
                Student.FacultyID = Convert.ToInt32(cmbFaculty.SelectedValue.ToString());

                if(!string.IsNullOrEmpty(avatarFilePath))
                {
                    string avatarFileName = SaveAvatar(avatarFilePath, txtID.Text);
                    if(string.IsNullOrEmpty(avatarFileName))
                    {
                        Student.Avatar = avatarFileName;
                    }
                }
                studentService.InsertUpdate(Student);
                BindGrid(studentService.GetAll());
                avatarFilePath = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding data:{ex.Message}", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkUnregisterMajor_CheckedChanged(object sender, EventArgs e)
        {
            var listStudent = new List<Student>();
            if (this.chkUnregisterMajor.Checked)
                listStudent = studentService.GetAllHasNoMajor();
            else
                listStudent = studentService.GetAll();
            BindGrid(listStudent);
        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dgvStudent.Rows[e.RowIndex];
                txtID.Text = selectedRow.Cells[0].Value.ToString();
                txtName.Text = selectedRow.Cells[1].Value.ToString();
                cmbFaculty.Text = selectedRow.Cells[2].Value.ToString();
                txtAverage.Text = selectedRow.Cells[3].Value.ToString();

                LoadAvatar(txtID.Text);
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void đăngKýChuyênNgànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();

            frm.ShowDialog();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
              
                string studentID = txtID.Text.Trim();
                if (string.IsNullOrEmpty(studentID))
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần xoá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

              
                DialogResult dr = MessageBox.Show($"Bạn có chắc chắn muốn xoá sinh viên có mã {studentID} không?",
                                                  "Xác nhận xoá", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    
                    var student = studentService.FindById(studentID);
                    if (student != null)
                    {
                        // --- THÊM ĐOẠN NÀY ĐỂ XÓA FILE ẢNH ---
                        if (!string.IsNullOrEmpty(student.Avatar))
                        {
                            string folderPath = Path.Combine(Application.StartupPath, "Images");
                            string filePath = Path.Combine(folderPath, student.Avatar);
                            if (File.Exists(filePath))
                            {
                                try
                                {
                                    File.Delete(filePath);
                                }
                                catch { /* Có thể bỏ qua lỗi nếu file đang bị khóa bởi tiến trình khác */ }
                            }
                        }
                        // --------------------------------------
                        studentService.Delete(studentID); 

                       
                        MessageBox.Show("Xoá sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                      
                        BindGrid(studentService.GetAll());

                        
                        txtID.Text = "";
                        txtName.Text = "";
                        txtAverage.Text = "";
                        picAvatar.Image = null;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sinh viên để xoá!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xoá dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
