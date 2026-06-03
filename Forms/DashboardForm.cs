using System;
using System.Windows.Forms;
using SchoolManagementSystem.Database;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly User _currentUser;
        private readonly StudentRepository _studentRepo;
        private readonly TeacherRepository _teacherRepo;
        private readonly ClassRepository _classRepo;

        public DashboardForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _studentRepo = new StudentRepository();
            _teacherRepo = new TeacherRepository();
            _classRepo = new ClassRepository();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            this.Text = $"School Management System — {_currentUser.FullName}";
            LoadStats();
        }

        private void LoadStats()
        {
            try
            {
                int students = _studentRepo.GetStudentCount();
                int teachers = _teacherRepo.GetTeacherCount();
                int classes = _classRepo.GetClassCount();

                // If you add stat labels to your Designer, uncomment these:
                // lblTotalStudents.Text = students.ToString();
                // lblTotalTeachers.Text = teachers.ToString();
                // lblTotalClasses.Text  = classes.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading stats: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTeacher_Click(object sender, EventArgs e)
        {
            new TeacherForm().Show();
        }

        private void btnFee_Click(object sender, EventArgs e)
        {
            new FeeForm().Show();
        }

        private void btnClass_Click(object sender, EventArgs e)
        {
            new ClassForm().Show();
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            new StudentForm().Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?",
                "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                new LoginForm().Show();
                this.Close();
            }
        }
    }
}