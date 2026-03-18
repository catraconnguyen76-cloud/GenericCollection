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
                new Student { Id = 101, Name = "Nguyễn Văn An" },
                new Student { Id = 102, Name = "Trần Thị Bình" },
                new Student { Id = 103, Name = "Lê Hoàng Chi" },
                new Student { Id = 104, Name = "Phạm Quốc Dũng" }
            };
            Console.WriteLine("DANH SÁCH SINH VIÊN TRƯỚC KHI XÓA:");
            foreach (var s in studentList)
            {
                Console.WriteLine($"- ID: {s.Id} | Tên: {s.Name}");
            }
            Console.WriteLine("\n-------------------------------------------");
            Console.Write("Nhập mã ID sinh viên cần xóa: ");
            int idXoa;
            while (!int.TryParse(Console.ReadLine(), out idXoa))
            {
                Console.Write("ID không hợp lệ! Vui lòng nhập lại số nguyên: ");
            }
            int soLuongDaXoa = studentList.RemoveAll(s => s.Id == idXoa);
            if (soLuongDaXoa > 0)
            {
                Console.WriteLine($"\n=> THÀNH CÔNG: Đã xóa sinh viên có ID {idXoa}.");
            }
            else
            {
                Console.WriteLine($"\n=> THẤT BẠI: Không tìm thấy sinh viên nào có ID {idXoa}.");
            }
            Console.WriteLine("\nDANH SÁCH SINH VIÊN SAU KHI CẬP NHẬT:");
            if (studentList.Count > 0)
            {
                foreach (var s in studentList)
                {
                    Console.WriteLine($"- ID: {s.Id} | Tên: {s.Name}");
                }
            }
            else
            {
                Console.WriteLine("(Danh sách hiện đang trống)");
            }

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}