using System;
using System.Collections.Generic;
using System.Text;

namespace ThuchanhCS
{
    // Định nghĩa lớp Student
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Student(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Thông tin cá nhân của Đặng Thái Nguyên
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Họ tên: Đặng Thái Nguyên");
            Console.WriteLine("MSV: 2415053122224");
            Console.WriteLine("Lớp: 225LTC#01");
            Console.WriteLine("-------------------------------------------");
            List<Student> studentList = new List<Student>
            {
                new Student(1, "Nguyễn Văn An"),
                new Student(2, "Trần Thị Bình"),
                new Student(3, "Lê Hoàng Chi"),
                new Student(4, "Phạm Quốc Dũng")
            };
            Console.WriteLine("DANH SÁCH SINH VIÊN TRONG HỆ THỐNG:");
            Console.WriteLine("{0,-10} | {1,-25}", "Mã Số", "Họ và Tên");
            Console.WriteLine(new string('-', 40));
            foreach (Student s in studentList)
            {

                Console.WriteLine("{0,-10} | {1,-25}", s.Id, s.Name);
            }
            Console.WriteLine("\nNhấn phím bất kỳ để kết thúc...");
            Console.ReadKey();
        }
    }
}