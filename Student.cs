using System;

public class Student
{
    // Thuộc tính tĩnh để theo dõi tổng số sinh viên đã được tạo
    public static int TotalStudents { get; private set; } = 0;

    // Các thuộc tính của đối tượng
    public int StudentID { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateTime EnrollmentDate { get; set; }

    // Hàm khởi tạo mặc định
    public Student()
    {
        StudentID = ++TotalStudents;
        FirstName = "First Name";
        LastName = "Last Name";
        DateOfBirth = null;
        EnrollmentDate = DateTime.Now;
    }

    // Hàm khởi tạo có tham số
    public Student(string firstName, string lastName, DateTime? dateOfBirth)
    {
        StudentID = ++TotalStudents;
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        EnrollmentDate = DateTime.Now;
    }

    // Phương thức hiển thị thông tin sinh viên
    public void DisplayStudentInfo()
    {
        Console.WriteLine("------------------------------");
        Console.WriteLine($"Student ID: {StudentID}");
        Console.WriteLine($"First Name: {FirstName ?? "N/A"}");
        Console.WriteLine($"Last Name: {LastName ?? "N/A"}");
        Console.WriteLine($"Date of Birth: {(DateOfBirth.HasValue ? DateOfBirth.Value.ToShortDateString() : "N/A")}");
        Console.WriteLine($"Enrollment Date: {EnrollmentDate.ToShortDateString()}");
        Console.WriteLine($"Total Students Created: {TotalStudents}");
        Console.WriteLine("------------------------------");
    }
}