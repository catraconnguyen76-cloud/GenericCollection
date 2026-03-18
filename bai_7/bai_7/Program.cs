using System;
using System.Collections.Generic;

class Bai7
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Họ tên   : Đặng Thái Nguyên");
        Console.WriteLine("MSV      : 2415053122224");
        Console.WriteLine("Lớp      : 225LTC#01");
        Console.WriteLine("--------------------------");
        List<int> numbers = new List<int>();
        Console.Write("Bạn muốn nhập bao nhiêu số nguyên? ");
        int n;
        while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.Write("Số lượng không hợp lệ. Vui lòng nhập lại một số nguyên dương: ");
        }
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nhập số thứ {i + 1}: ");
            int temp;
            while (!int.TryParse(Console.ReadLine(), out temp))
            {
                Console.Write("Dữ liệu không hợp lệ. Vui lòng nhập số nguyên: ");
            }
            numbers.Add(temp);
        }
        Console.WriteLine("\nDanh sách bạn đã nhập: " + string.Join(", ", numbers));
        numbers.Sort();
        Console.WriteLine("Danh sách sau khi sắp xếp tăng dần:");
        Console.WriteLine("=> " + string.Join(" -> ", numbers));
        Console.WriteLine("\nNhấn phím bất kỳ để thoát chương trình...");
        Console.ReadKey();
    }
}