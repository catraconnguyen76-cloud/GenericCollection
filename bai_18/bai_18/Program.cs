using System;
using System.Collections.Generic;
using System.Linq; 
using System.Text;

namespace ThuchanhCS
{
    class Student
    {
        public string Name { get; set; }
        public double Score { get; set; }

        public Student(string name, double score)
        {
            Name = name;
            Score = score;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Họ tên: Đặng Thái Nguyên");
            Console.WriteLine("MSV: 2415053122224");
            Console.WriteLine("Lớp: 225LTC#01");
            Console.WriteLine("-------------------------------------------");
            List<Student> studentList = new List<Student>
            {
                new Student("Nguyễn Văn An", 8.5),
                new Student("Trần Thị Bình", 9.2),
                new Student("Lê Hoàng Chi", 7.8),
                new Student("Phạm Quốc Dũng", 9.5),
                new Student("Hoàng Thị Em", 8.9)
            };
            Console.WriteLine("DANH SÁCH ĐIỂM SINH VIÊN:");
            Console.WriteLine("{0,-20} | {1,-10}", "Họ và Tên", "Điểm số");
            Console.WriteLine(new string('-', 35));
            foreach (var s in studentList)
            {
                Console.WriteLine("{0,-20} | {1,-10}", s.Name, s.Score);
            }
            var topStudent = studentList.OrderByDescending(s => s.Score).First();
            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine("==> SINH VIÊN CÓ ĐIỂM CAO NHẤT LÀ:");
            Console.WriteLine($"Tên: {topStudent.Name}");
            Console.WriteLine($"Điểm: {topStudent.Score}");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("Nhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}