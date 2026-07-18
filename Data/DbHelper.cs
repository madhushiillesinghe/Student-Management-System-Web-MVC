using Microsoft.Extensions.Configuration;
using MySqlConnector;
using WebApplication_MVC.Models;

namespace WebApplication_MVC.Data
{
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // Get All Students
        public List<Student> GetStudents()
        {
            var list = new List<Student>();
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            string query = "SELECT * FROM Students";
            using var cmd = new MySqlCommand(query, con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Student
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Name = dr["Name"].ToString(),
                    Email = dr["Email"].ToString(),
                    Course = dr["Course"].ToString(),
                    Age = Convert.ToInt32(dr["Age"])
                });
            }
            return list;
        }

        // Get Student By Id
        public Student GetStudentById(int id)
        {
            var student = new Student();
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            string query = "SELECT * FROM Students WHERE Id=@Id";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                student.Id = Convert.ToInt32(dr["Id"]);
                student.Name = dr["Name"].ToString();
                student.Email = dr["Email"].ToString();
                student.Course = dr["Course"].ToString();
                student.Age = Convert.ToInt32(dr["Age"]);
            }
            return student;
        }

        // Insert
        public void Insert(Student student)
        {
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            string query = @"INSERT INTO Students(Name, Email, Course, Age)
                             VALUES(@Name, @Email, @Course, @Age)";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Name", student.Name);
            cmd.Parameters.AddWithValue("@Email", student.Email);
            cmd.Parameters.AddWithValue("@Course", student.Course);
            cmd.Parameters.AddWithValue("@Age", student.Age);
            cmd.ExecuteNonQuery();
        }

        // Update
        public void Update(Student student)
        {
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            string query = @"UPDATE Students
                             SET Name=@Name, Email=@Email, Course=@Course, Age=@Age
                             WHERE Id=@Id";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", student.Id);
            cmd.Parameters.AddWithValue("@Name", student.Name);
            cmd.Parameters.AddWithValue("@Email", student.Email);
            cmd.Parameters.AddWithValue("@Course", student.Course);
            cmd.Parameters.AddWithValue("@Age", student.Age);
            cmd.ExecuteNonQuery();
        }

        // Delete
        public void Delete(int id)
        {
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            string query = "DELETE FROM Students WHERE Id=@Id";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        // Search
        public List<Student> Search(string keyword)
        {
            var list = new List<Student>();
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            string query = @"SELECT * FROM Students
                             WHERE Name LIKE @Keyword
                                OR Email LIKE @Keyword
                                OR Course LIKE @Keyword";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Student
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Name = dr["Name"].ToString(),
                    Email = dr["Email"].ToString(),
                    Course = dr["Course"].ToString(),
                    Age = Convert.ToInt32(dr["Age"])
                });
            }
            return list;
        }
        // ---- Exam methods ----

        // Get all exams with student names
        public List<Exam> GetExams()
        {
            var list = new List<Exam>();
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            string query = @"SELECT e.*, s.Name AS StudentName 
                     FROM Exams e 
                     INNER JOIN Students s ON e.StudentId = s.Id";
            using var cmd = new MySqlCommand(query, con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Exam
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    StudentId = Convert.ToInt32(dr["StudentId"]),
                    Subject = dr["Subject"].ToString(),
                    Score = Convert.ToInt32(dr["Score"]),
                    Date = Convert.ToDateTime(dr["Date"]),
                    StudentName = dr["StudentName"].ToString()
                });
            }
            return list;
        }

        // Get exam by Id
        public Exam GetExamById(int id)
        {
            var exam = new Exam();
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            string query = @"SELECT e.*, s.Name AS StudentName 
                     FROM Exams e 
                     INNER JOIN Students s ON e.StudentId = s.Id 
                     WHERE e.Id = @Id";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                exam.Id = Convert.ToInt32(dr["Id"]);
                exam.StudentId = Convert.ToInt32(dr["StudentId"]);
                exam.Subject = dr["Subject"].ToString();
                exam.Score = Convert.ToInt32(dr["Score"]);
                exam.Date = Convert.ToDateTime(dr["Date"]);
                exam.StudentName = dr["StudentName"].ToString();
            }
            return exam;
        }

        // Insert exam
        public void InsertExam(Exam exam)
        {
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            string query = @"INSERT INTO Exams (StudentId, Subject, Score, Date) 
                     VALUES (@StudentId, @Subject, @Score, @Date)";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@StudentId", exam.StudentId);
            cmd.Parameters.AddWithValue("@Subject", exam.Subject);
            cmd.Parameters.AddWithValue("@Score", exam.Score);
            cmd.Parameters.AddWithValue("@Date", exam.Date);
            cmd.ExecuteNonQuery();
        }

        // Update exam
        public void UpdateExam(Exam exam)
        {
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            string query = @"UPDATE Exams 
                     SET StudentId = @StudentId, Subject = @Subject, 
                         Score = @Score, Date = @Date 
                     WHERE Id = @Id";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", exam.Id);
            cmd.Parameters.AddWithValue("@StudentId", exam.StudentId);
            cmd.Parameters.AddWithValue("@Subject", exam.Subject);
            cmd.Parameters.AddWithValue("@Score", exam.Score);
            cmd.Parameters.AddWithValue("@Date", exam.Date);
            cmd.ExecuteNonQuery();
        }

        // Delete exam
        public void DeleteExam(int id)
        {
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            string query = "DELETE FROM Exams WHERE Id = @Id";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        // Get exams for a specific student (optional)
        public List<Exam> GetExamsByStudent(int studentId)
        {
            var list = new List<Exam>();
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            string query = @"SELECT e.*, s.Name AS StudentName 
                     FROM Exams e 
                     INNER JOIN Students s ON e.StudentId = s.Id 
                     WHERE e.StudentId = @StudentId";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@StudentId", studentId);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Exam
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    StudentId = Convert.ToInt32(dr["StudentId"]),
                    Subject = dr["Subject"].ToString(),
                    Score = Convert.ToInt32(dr["Score"]),
                    Date = Convert.ToDateTime(dr["Date"]),
                    StudentName = dr["StudentName"].ToString()
                });
            }
            return list;
        }

        // Get all students for dropdown (in Create/Edit)
        public List<Student> GetAllStudents()
        {
            return GetStudents(); // reuse existing method
        }
    }
}