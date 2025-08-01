using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace mssa_4._2
{
    public partial class MainForm : Form
    {
        private List<Student> students = new List<Student>();

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            var student = new Student
            {
                StudentId = txtStudentId.Text,
                StudentFirstName = txtFirstName.Text,
                StudentLastName = txtLastName.Text,
                GPA = double.TryParse(txtGPA.Text, out double gpa) ? gpa : 0
            };
            students.Add(student);
            RefreshStudentList();
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (lstStudents.SelectedItem is Student selected)
            {
                students.Remove(selected);
                RefreshStudentList();
            }
        }

        private void btnSaveHighestGPA_Click(object sender, EventArgs e)
        {
            if (students.Count == 0) return;
            var topStudent = students.OrderByDescending(s => s.GPA).First();
            File.WriteAllText("HighestGPAStudent.txt",
                $"ID: {topStudent.StudentId}, Name: {topStudent.StudentFirstName} {topStudent.StudentLastName}, GPA: {topStudent.GPA}");
            MessageBox.Show("Saved highest GPA student to file.");
        }

        private void RefreshStudentList()
        {
            lstStudents.DataSource = null;
            lstStudents.DataSource = students;
            lstStudents.DisplayMember = "DisplayInfo";
        }
    }
}