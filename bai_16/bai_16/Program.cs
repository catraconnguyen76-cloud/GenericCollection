using System;
using System.Collections.Generic;
using System.Text;

namespace ThuchanhCS
{
    class Bai16
    {
        static void Main(string[] args)
        {
            // Thông tin cá nhân của Đặng Thái Nguyên
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Họ tên: Đặng Thái Nguyên");
            Console.WriteLine("MSV: 2415053122224");
            Console.WriteLine("Lớp: 225LTC#01");
            Console.WriteLine("-------------------------------------------");

            Console.Write("Nhập một chuỗi bất kỳ: ");
            string input = Console.ReadLine();

            // 1. Khởi tạo Dictionary để lưu trữ (Ký tự -> Số lần)
            Dictionary<char, int> charCounts = new Dictionary<char, int>();

            // 2. Thuật toán đếm
            foreach (char c in input)
            {
                // Bỏ qua khoảng trắng để kết quả sạch hơn (tùy chọn)
                if (c == ' ') continue;

                if (charCounts.ContainsKey(c))
                {
                    // Nếu ký tự đã có trong Dictionary, tăng giá trị lên 1
                    charCounts[c]++;
                }
                else
                {
                    // Nếu chưa có, thêm mới với giá trị bắt đầu là 1
                    charCounts[c] = 1;
                }
            }

            // 3. Hiển thị kết quả
            Console.WriteLine("\nKết quả đếm số lần xuất hiện:");
            Console.WriteLine("{0,-10} | {1,-10}", "Ký tự", "Số lần");
            Console.WriteLine(new string('-', 25));

            foreach (var pair in charCounts)
            {
                Console.WriteLine("{0,-10} | {1,-10}", $"'{pair.Key}'", pair.Value);
            }

            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine("Nhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}