using System;
using System.Data;
using System.Windows.Forms;
using SchoolManagementSystem.Database;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Forms
{
    public partial class FeeForm : Form
    {
        private readonly FeeRepository _feeRepo;

        public FeeForm()
        {
            InitializeComponent();
            _feeRepo = new FeeRepository();
        }

        void ClearFields()
        {
            txtStudentName.Clear();
            txtMonthlyFee.Clear();
            cmbPaidStatus.SelectedIndex = -1;
        }

        void LoadFees()
        {
            dataGridView1.DataSource = null;       // clear first
            dataGridView1.Columns.Clear();         // remove designer columns
            dataGridView1.DataSource = _feeRepo.GetFeesAsTable();
        }

        private void FeeForm_Load(object sender, EventArgs e)
        {
            LoadFees();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentName.Text))
            {
                MessageBox.Show("Please enter student name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var fee = new Fee
            {
                StudentName = txtStudentName.Text.Trim(),
                MonthlyFee = txtMonthlyFee.Text.Trim(),
                PaidStatus = cmbPaidStatus.Text
            };

            if (_feeRepo.AddFee(fee))
            {
                MessageBox.Show("Fee Added Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFees();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a fee record to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            var fee = new Fee
            {
                FeeId = id,
                StudentName = txtStudentName.Text.Trim(),
                MonthlyFee = txtMonthlyFee.Text.Trim(),
                PaidStatus = cmbPaidStatus.Text
            };

            if (_feeRepo.UpdateFee(fee))
            {
                MessageBox.Show("Fee Updated Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFees();
                ClearFields();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a fee record to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Delete this fee record?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            if (_feeRepo.DeleteFee(id))
            {
                MessageBox.Show("Fee Deleted Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFees();
                ClearFields();
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtStudentName.Text = row.Cells["StudentName"].Value?.ToString();
                txtMonthlyFee.Text = row.Cells["MonthlyFee"].Value?.ToString();
                cmbPaidStatus.Text = row.Cells["PaidStatus"].Value?.ToString();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var dt = _feeRepo.GetFeesAsTable();
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                dt.DefaultView.RowFilter = $"StudentName LIKE '%{txtSearch.Text}%'";
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = dt;
        }
    }
}