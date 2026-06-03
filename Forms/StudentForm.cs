using System;
using System.Data;
using System.Windows.Forms;
using SchoolManagementSystem.Database;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Forms
{
    public partial class StudentForm : Form
    {
        private readonly StudentRepository _studentRepo;

        public StudentForm()
        {
            InitializeComponent();
            _studentRepo = new StudentRepository();
        }

        void ClearFields()
        {
            txtStudentName.Clear();
            txtRollNo.Clear();
            txtAge.Clear();
            cmbClass.SelectedIndex = -1;
        }

        void LoadStudents()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = _studentRepo.GetStudentsAsTable();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentName.Text) ||
                string.IsNullOrWhiteSpace(txtRollNo.Text) ||
                string.IsNullOrWhiteSpace(cmbClass.Text))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var student = new Student
            {
                Name = txtStudentName.Text.Trim(),
                RollNo = txtRollNo.Text.Trim(),
                Age = txtAge.Text.Trim(),
                ClassName = cmbClass.Text
            };

            if (_studentRepo.AddStudent(student))
            {
                MessageBox.Show("Student Added Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStudents();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            var student = new Student
            {
                StudentId = id,
                Name = txtStudentName.Text.Trim(),
                RollNo = txtRollNo.Text.Trim(),
                Age = txtAge.Text.Trim(),
                ClassName = cmbClass.Text
            };

            if (_studentRepo.UpdateStudent(student))
            {
                MessageBox.Show("Student Updated Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStudents();
                ClearFields();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this student?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            if (_studentRepo.DeleteStudent(id))
            {
                MessageBox.Show("Student Deleted Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStudents();
                ClearFields();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtStudentName.Text = row.Cells["Name"].Value?.ToString();
                txtRollNo.Text = row.Cells["RollNo"].Value?.ToString();
                txtAge.Text = row.Cells["Age"].Value?.ToString();
                cmbClass.Text = row.Cells["Class"].Value?.ToString();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var dt = _studentRepo.GetStudentsAsTable();
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                dt.DefaultView.RowFilter = $"Name LIKE '%{txtSearch.Text}%'";
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = dt;
        }
    }
}