using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections;
using Microsoft.VisualBasic;

namespace universityapp
{
    public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}

    public partial class MainWindow : Window
    {
        string connectionString = @"Server=YOUR_SERVER_NAME;Database=UniversityApp;Trusted_Connection=True;";

        private List<Student> studentsList = new List<Student>();

        public MainWindow()
        {
            InitializeComponent();
            LoadStudents();
            LoadCourseList();
            LoadGradeOptions();
        }
        private void LoadStudents()
        {
            studentsList.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT StudentId, Name, Email FROM Students", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        studentsList.Add(new Student
                        {
                            StudentId = (int)reader["StudentId"],
                            Name = reader["Name"].ToString(),
                            Email = reader["Email"].ToString()
                        });
                    }
                }
            }

            StudentsGrid.ItemsSource = studentsList; 
        }


        private void StudentsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is Student selectedStudent)
            {
                int studentId = selectedStudent.StudentId;
                LoadEnrollmentsForStudent(studentId);
            }
        }


        private void LoadEnrollmentsForStudent(int studentId)
        {
            var enrollments = new List<EnrollmentDisplay>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                      SELECT e.CourseId, c.Title AS CourseTitle, c.Credits, e.Grade
                      FROM Enrollments e
                      INNER JOIN Courses c ON e.CourseId = c.CourseId
                      WHERE e.StudentId = @StudentId";



                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentId", studentId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            enrollments.Add(new EnrollmentDisplay
                            {
                                CourseId = Convert.ToInt32(reader["CourseId"]),
                                CourseTitle = reader["CourseTitle"].ToString(),
                                Credits = Convert.ToInt32(reader["Credits"]),
                                Grade = reader["Grade"]?.ToString()
                            });
                        }
                    }
                }
                EnrollmentGrid.ItemsSource = enrollments;
            }


        }
        private void LoadCourseList()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = " SELECT CourseId, Title From Courses";
                SqlDataAdapter adapter = new SqlDataAdapter(query,conn);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                CourseComboBox.DisplayMemberPath = "Title";
                CourseComboBox.SelectedValuePath = "CourseId";
                CourseComboBox.ItemsSource = dataTable.DefaultView;

                

            }


        }
        private void AssainCourse_Click(object sender, RoutedEventArgs e)
        {
            var selectedStudent = StudentsGrid.SelectedItem as Student;
            if (selectedStudent == null)
            {
                MessageBox.Show("Please select a student from the list.");
                return;
            }

            if (CourseComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a course.");
                return;
            }

            int studentId = selectedStudent.StudentId;
            int courseId = Convert.ToInt32(CourseComboBox.SelectedValue);
            string grade = GradeComboBox.Text;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM Enrollments WHERE StudentId = @StudentId AND CourseId = @CourseId";
                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@CourseId", courseId);

                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Student is already enrolled in this course.");
                        return;
                    }
                }

                string insertQuery = "INSERT INTO Enrollments (StudentId, CourseId) VALUES (@StudentId, @CourseId)";
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Student enrolled successfully.");
            LoadEnrollmentsForStudent(studentId);
        }


        private void UpdateGrade_Click(object sender, RoutedEventArgs e)
        {
            var selectedStudent = StudentsGrid.SelectedItem as Student;
            var selectedCourse = EnrollmentGrid.SelectedItem as EnrollmentDisplay;

            if (selectedStudent == null)
            {
                MessageBox.Show("Please select a student from the list.");
                return;
            }
            if (selectedCourse == null)
            {
                MessageBox.Show("Course is not selected.");
                return;
            }

            string grade = GradeComboBox.Text;
            int studentId = selectedStudent.StudentId;
            int courseId = selectedCourse.CourseId;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string updateQuery = @"UPDATE Enrollments SET Grade = @Grade WHERE StudentId = @StudentId AND CourseId = @CourseId";
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Grade", string.IsNullOrWhiteSpace(grade) ? DBNull.Value : (object)grade);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Grade updated successfully.");
                LoadEnrollmentsForStudent(studentId);
            }
        }

        private void LoadGradeOptions()
        {
            GradeComboBox.ItemsSource = new List<string> { "A", "B", "C", "D", "E", "F" };
        }

        public class EnrollmentDisplay
        {
            public string CourseTitle { get; set; }
            public int Credits { get; set; }
            public string Grade { get; set; }
            public int CourseId { get; set; }

        }

        private void SearchButton(object sender, RoutedEventArgs e)
        {
            string searchText = SearchText.Text.Trim();

            List<Student> filtered;

            if (string.Equals(searchText, "SHOWALL", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(searchText))
            {
                filtered = studentsList; 
            }
            else
            {
                filtered = studentsList
                    .Where(s => s.Email.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            StudentsGrid.ItemsSource = filtered;
        }


        private void EnrollStudent(object sender, RoutedEventArgs e)
        {
            string name = Interaction.InputBox("Enter student name:", "Add Student", "");
            if (string.IsNullOrWhiteSpace(name)) return;

            
            string email = Interaction.InputBox("Enter student email:", "Add Student", "");
            if (string.IsNullOrWhiteSpace(email)) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                
                string checkQuery = "SELECT COUNT(*) FROM Students WHERE Email = @Email";
                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("A student with this email already exists.");
                        return;
                    }
                }

                
                
                string insertQuery = "INSERT INTO Students (Name, Email) VALUES (@Name, @Email)";
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Student added successfully!");
            LoadStudents();

        }

    }
}
