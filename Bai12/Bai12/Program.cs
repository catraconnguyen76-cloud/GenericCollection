using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ThuchanhCS
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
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
                new Student { Id = 1, Name = "Nguyễn Văn An" },
                new Student { Id = 2, Name = "Trần Thị Bình" },
                new Student { Id = 3, Name = "Lê Hoàng Chi" },
                new Student { Id = 4, Name = "Phạm Quốc Dũng" },
                new Student { Id = 5, Name = "Hoàng Thị Chi" }
            };
            Console.WriteLine("=== DANH SÁCH SINH VIÊN HIỆN CÓ ===");
            Console.WriteLine("{0,-10} | {1,-25}", "Mã số", "Họ và Tên");
            Console.WriteLine(new string('-', 40));
            foreach (var s in studentList)
            {
                Console.WriteLine("{0,-10} | {1,-25}", s.Id, s.Name);
            }
            Console.WriteLine("\n-------------------------------------------");
            Console.Write("Nhập tên sinh viên bạn muốn tìm: ");
            string searchName = Console.ReadLine();
            var results = studentList.Where(s => s.Name.ToLower().Contains(searchName.ToLower())).ToList();
            Console.WriteLine("\n=== KẾT QUẢ TÌM KIẾM ===");
            if (results.Any())
            {
                Console.WriteLine($"Tìm thấy {results.Count} kết quả khớp với '{searchName}':");
                Console.WriteLine("{0,-10} | {1,-25}", "ID", "Họ và Tên");
                Console.WriteLine(new string('-', 40));
                foreach (var s in results)
                {
                    Console.WriteLine("{0,-10} | {1,-25}", s.Id, s.Name);
                }
            }
            else
            {
                Console.WriteLine($"=> Không tìm thấy sinh viên nào có tên chứa '{searchName}'.");
            }

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}