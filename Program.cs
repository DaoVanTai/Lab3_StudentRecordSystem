using System;

class Program
{
    static void Main()
    {
        // Tạo một đối tượng Student bằng hàm khởi tạo mặc định
        var student1 = new Student();
        Console.WriteLine("--- Student 1 (Default Constructor) ---");
        student1.DisplayStudentInfo();

        // Tạo một đối tượng Student bằng hàm khởi tạo có tham số
        var student2 = new Student("Alice", "Smith", new DateTime(2000, 5, 15));
        Console.WriteLine("\n--- Student 2 (Parameterized Constructor) ---");
        student2.DisplayStudentInfo();

        // Tạo thêm một đối tượng khác để kiểm tra thuộc tính tĩnh
        var student3 = new Student("Bob", "Johnson", null); // DateOfBirth là null
        Console.WriteLine("\n--- Student 3 (Another Student) ---");
        student3.DisplayStudentInfo();
    }
}