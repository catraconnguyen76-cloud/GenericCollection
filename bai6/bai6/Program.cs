using System;
using System.Collections.Generic;
using System.Linq;

class Bai6
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Họ tên: Đặng Thái Nguyên");
        Console.WriteLine("MSV: 2415053122224");
        Console.WriteLine("Lớp: 225LTC#01");
        Console.WriteLine("--------------------------");
        List<string> languages = new List<string> { "C#", "Java", "Python", "C++", "PHP" };
        bool tiepTucChuongTrinh = true;
        while (tiepTucChuongTrinh)
        {
            Console.WriteLine("\nDanh sách hiện có: [" + string.Join(", ", languages) + "]");

            Console.Write("Nhập chuỗi cần kiểm tra: ");
            string input = Console.ReadLine();
            bool found = languages.Any(s => s.Equals(input, StringComparison.OrdinalIgnoreCase));
            if (found)
            {
                Console.WriteLine($"=> Kết quả: CHÍNH XÁC! '{input}' có trong danh sách.");
            }
            else
            {
                Console.WriteLine($"=> Kết quả: RẤT TIẾC! '{input}' không tồn tại.");
            }
            while (true)
            {
                Console.Write("\nBạn có muốn kiểm tra tiếp không? (Y: Tiếp tục / N: Thoát): ");
                string choice = Console.ReadLine()?.ToUpper();

                if (choice == "Y")
                {
                    break; 
                }
                else if (choice == "N")
                {
                    tiepTucChuongTrinh = false; 
                    break;
                }
                else
                {
                    Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chỉ nhập Y hoặc N.");
                }
            }
        }
        Console.WriteLine("\nCảm ơn bạn đã sử dụng chương trình. Tạm biệt!");
        Console.ReadKey();
    }
}