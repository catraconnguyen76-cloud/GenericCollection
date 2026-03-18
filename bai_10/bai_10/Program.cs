using System;
using System.Collections.Generic;
using System.Linq; 

class Bai10
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Họ tên: Đặng Thái Nguyên");
        Console.WriteLine("MSV: 2415053122224");
        Console.WriteLine("Lớp: 225LTC#01");
        Console.WriteLine("--------------------------");
        List<int> numbers = new List<int> { 45, 12, 67, 8, 99, 31 };
        Console.WriteLine("Danh sách số nguyên hiện tại:");
        Console.WriteLine("=> " + string.Join(", ", numbers));
        int minLINQ = numbers.Min();
        Console.WriteLine("\nKết quả tìm kiếm:");
        Console.WriteLine($"- Giá trị nhỏ nhất: {minLINQ}");
        Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
        Console.ReadKey();
    }
}