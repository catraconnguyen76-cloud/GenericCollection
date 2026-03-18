using System;
using System.Collections.Generic;

namespace ThuchanhCS
{
    class Student
    {
        public int Id;
        public string Name;
          public Student(int id, string name)
        {
            this.Id = id;
            this.Name = name;
        }
    }
    class Bai11
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Họ tên: Đặng Thái Nguyên");
            Console.WriteLine("MSV: 2415053122224");
            Console.WriteLine("Lớp: 225LTC#01");
            Console.WriteLine("--------------------------");
            List<Student> studentList = new List<Student>();
            studentList.Add(new Student(1, "Nguyễn Long Thành"));
            studentList.Add(new Student(2, "Trần Văn Lực"));
            studentList.Add(new Student(3, "Lê Hoàng Chi"));
            studentList.Add(new Student(4, "Phạm Quốc Dũng"));
            Console.WriteLine("DANH SÁCH SINH VIÊN ĐÃ LƯU:");
            Console.WriteLine("{0,-10} | {1,-20}", "Mã số (ID)", "Họ và Tên");
            Console.WriteLine(new string('-', 35));
            foreach (Student s in studentList)
            {
                Console.WriteLine("{0,-10} | {1,-20}", s.Id, s.Name);
            }
            Console.WriteLine("\nTổng số lượng sinh viên trong danh sách: " + studentList.Count);
            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}