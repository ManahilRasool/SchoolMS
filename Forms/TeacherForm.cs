using System;
using System.Data;
using System.Windows.Forms;
using SchoolManagementSystem.Database;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Forms
{
    public partial class TeacherForm : Form
    {
        private readonly TeacherRepository _teacherRepo;

        public TeacherForm()
        {
            InitializeComponent();
            _teacherRepo = new TeacherRepository();
        }

        void ClearFields()
        {
            txtTeacherName.Clear();
            txtSubject.Clear();
            txtSalary.Clear();
        }

        void LoadTeacher()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = _teacherRepo.GetTeachersAsTable();
        }

        private void TeacherForm_Load(object sender, EventArgs e)
        {
            LoadTeacher();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTeacherName.Text) ||
                string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                MessageBox.Show("Please fill Name and Subject.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var teacher = new Teacher
            {
                Name = txtTeacherName.Text.Trim(),
                Subject = txtSubject.Text.Trim(),
                Salary = txtSalary.Text.Trim()
            };

            if (_teacherRepo.AddTeacher(teacher))
            {
                MessageBox.Show("Teacher Added Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTeacher();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a teacher to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            var teacher = new Teacher
            {
                TeacherId = id,
                Name = txtTeacherName.Text.Trim(),
                Subject = txtSubject.Text.Trim(),
                Salary = txtSalary.Text.Trim()
            };

            if (_teacherRepo.UpdateTeacher(teacher))
            {
                MessageBox.Show("Teacher Updated Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTeacher();
                ClearFields();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a teacher to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this teacher?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            if (_teacherRepo.DeleteTeacher(id))
            {
                MessageBox.Show("Teacher Deleted Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTeacher();
                ClearFields();
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtTeacherName.Text = row.Cells["Name"].Value?.ToString();
                txtSubject.Text = row.Cells["Subject"].Value?.ToString();
                txtSalary.Text = row.Cells["Salary"].Value?.ToString();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var dt = _teacherRepo.GetTeachersAsTable();
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                dt.DefaultView.RowFilter = $"Name LIKE '%{txtSearch.Text}%'";
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = dt;
        }
    }
}