using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace ThuchanhCS
{
    class Bai15
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Họ tên: Đặng Thái Nguyên");
            Console.WriteLine("MSV: 2415053122224");
            Console.WriteLine("Lớp: 225LTC#01");
            Console.WriteLine("-------------------------------------------");
            Dictionary<string, string> tuDien = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Hello", "Xin chào" },
                { "Computer", "Máy tính" },
                { "Student", "Sinh viên" },
                { "Teacher", "Giáo viên" },
                { "School", "Trường học" }
            };

            bool tiepTuc = true;

            while (tiepTuc)
            {
                Console.WriteLine("\n=== CHƯƠNG TRÌNH TRA TỪ ĐIỂN ANH - VIỆT ===");
                Console.WriteLine("Danh sách từ hiện có: " + string.Join(", ", tuDien.Keys));
                Console.Write("Nhập từ tiếng Anh bạn muốn dịch: ");
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("=> Bạn chưa nhập từ nào!");
                }
                else if (tuDien.TryGetValue(input, out string nghiaViet))
                {
                    Console.WriteLine($"=> Kết quả: '{input}' có nghĩa là: {nghiaViet}");
                }
                else
                {
                    Console.WriteLine($"=> Rất tiếc, từ '{input}' chưa có trong từ điển này.");
                }
                while (true)
                {
                    Console.Write("\nBạn có muốn tra từ khác không? (Y: Tiếp tục / N: Thoát): ");
                    string choice = Console.ReadLine()?.ToUpper();
                    if (choice == "Y")
                    {
                        Console.Clear();
                        Console.WriteLine("Họ tên: Đặng Thái Nguyên | MSV: 2415053122224");
                        Console.WriteLine("-------------------------------------------");
                        break;
                    }
                    else if (choice == "N")
                    {
                        tiepTuc = false;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chỉ nhập Y hoặc N.");
                    }
                }
            }

            Console.WriteLine("\nCảm ơn Nguyên đã sử dụng từ điển. Chúc bạn học tốt!");
            Console.ReadKey();
        }
    }
}