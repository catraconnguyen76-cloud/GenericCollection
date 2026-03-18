using System;
using System.Collections.Generic;

class Bai8
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Họ tên: Đặng Thái Nguyên");
        Console.WriteLine("MSV: 2415053122224");
        Console.WriteLine("Lớp: 225LTC#01");
        Console.WriteLine("--------------------------");
        List<int> numbers = new List<int> { 1, 3, 5, 7, 9 };
        Console.WriteLine("Danh sách ban đầu:");
        Console.WriteLine("=> " + string.Join(", ", numbers));
        numbers.Reverse();
        Console.WriteLine("\nDanh sách sau khi đảo ngược:");
        Console.WriteLine("=> " + string.Join(", ", numbers));
        Console.WriteLine("\n--- Thử nghiệm với số của bản thân ---");
        Console.Write("Nhập chuỗi số (cách nhau bởi dấu phẩy, VD: 1,2,3): ");
        string input = Console.ReadLine();
        try
        {
            string[] parts = input.Split(',');
            List<int> customNumbers = new List<int>();
            foreach (var item in parts)
            {
                customNumbers.Add(int.Parse(item.Trim()));
            }

            customNumbers.Reverse();
            Console.WriteLine("Kết quả đảo ngược: " + string.Join(" ,  ", customNumbers));
        }
        catch
        {
            Console.WriteLine("Dữ liệu nhập vào không hợp lệ.");
        }

        Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
        Console.ReadKey();
    }
}