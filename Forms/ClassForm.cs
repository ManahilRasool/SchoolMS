using System;
using System.Data;
using System.Windows.Forms;
using SchoolManagementSystem.Database;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Forms
{
    public partial class ClassForm : Form
    {
        private readonly ClassRepository _classRepo;

        public ClassForm()
        {
            InitializeComponent();
            _classRepo = new ClassRepository();
           
        }

        void ClearFields()
        {
            txtClassName.Clear();
            txtSection.Clear();
            txtClassTeacher.Clear();
        }

        void LoadClasses()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = _classRepo.GetClassesAsTable();

        }

        private void ClassForm_Load(object sender, EventArgs e)
        {
            LoadClasses();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClassName.Text))
            {
                MessageBox.Show("Please enter a class name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cls = new Class
            {
                ClassName = txtClassName.Text.Trim(),
                Section = txtSection.Text.Trim(),
                ClassTeacher = txtClassTeacher.Text.Trim()
            };

            if (_classRepo.AddClass(cls))
            {
                MessageBox.Show("Class Added Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClasses();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a class to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            var cls = new Class
            {
                ClassId = id,
                ClassName = txtClassName.Text.Trim(),
                Section = txtSection.Text.Trim(),
                ClassTeacher = txtClassTeacher.Text.Trim()
            };

            if (_classRepo.UpdateClass(cls))
            {
                MessageBox.Show("Class Updated Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClasses();
                ClearFields();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a class to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Delete this class?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            if (_classRepo.DeleteClass(id))
            {
                MessageBox.Show("Class Deleted Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClasses();
                ClearFields();
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtClassName.Text = row.Cells["ClassName"].Value?.ToString();
                txtSection.Text = row.Cells["Section"].Value?.ToString();
                txtClassTeacher.Text = row.Cells["ClassTeacher"].Value?.ToString();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var dt = _classRepo.GetClassesAsTable();
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                dt.DefaultView.RowFilter = $"ClassName LIKE '%{txtSearch.Text}%'";
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = dt;
        }
    }
}