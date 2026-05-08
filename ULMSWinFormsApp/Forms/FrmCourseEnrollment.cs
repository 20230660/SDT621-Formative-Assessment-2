using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmCourseEnrollment : Form
    {
        private static readonly List<Enrollment> enrollments = new List<Enrollment>();

        public FrmCourseEnrollment()
        {
            InitializeComponent();
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEnrollStudentId.Text) ||
                string.IsNullOrWhiteSpace(txtEnrollStudentName.Text) ||
                string.IsNullOrWhiteSpace(cmbCourse.Text) ||
                string.IsNullOrWhiteSpace(cmbSemester.Text))
            {
                MessageBox.Show("Please complete all enrollment fields.");
                return;
            }

            string studentId = txtEnrollStudentId.Text.Trim();
            string courseName = cmbCourse.Text.Trim();

            bool duplicateExists = enrollments.Exists(eItem =>
                eItem.StudentId == studentId &&
                eItem.CourseName == courseName);

            if (duplicateExists)
            {
                MessageBox.Show("This student is already enrolled for the selected course.");
                return;
            }

            Enrollment enrollment = new Enrollment
            {
                StudentId = studentId,
                StudentName = txtEnrollStudentName.Text.Trim(),
                CourseName = courseName,
                Semester = cmbSemester.Text.Trim()
            };

            enrollments.Add(enrollment);

            txtEnrollmentOutput.Text =
                "Enrollment completed successfully!" + Environment.NewLine +
                "Student ID: " + enrollment.StudentId + Environment.NewLine +
                "Student Name: " + enrollment.StudentName + Environment.NewLine +
                "Course: " + enrollment.CourseName + Environment.NewLine +
                "Semester: " + enrollment.Semester;
        }

        private void btnClearEnrollment_Click(object sender, EventArgs e)
        {
            txtEnrollStudentId.Clear();
            txtEnrollStudentName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtEnrollmentOutput.Clear();
            txtEnrollStudentId.Focus();
        }

        private void btnBackEnrollment_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}