using System;
using System.Collections.Generic;
using System.Linq; 

class Bai9
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Họ tên: Đặng Thái Nguyên");
        Console.WriteLine("MSV: 2415053122224");
        Console.WriteLine("Lớp: 225LTC#01");
        Console.WriteLine("--------------------------");
        List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 4, 5, 1, 6 };
        Console.WriteLine("Danh sách ban đầu (có trùng lặp):");
        Console.WriteLine("=> " + string.Join(", ", numbers));
        List<int> uniqueNumbers = numbers.Distinct().ToList();
        Console.WriteLine("\nDanh sách sau khi loại bỏ phần tử trùng lặp:");
        Console.WriteLine("=> " + string.Join(", ", uniqueNumbers));
        int removedCount = numbers.Count - uniqueNumbers.Count;
        Console.WriteLine($"\nĐã loại bỏ: {removedCount} phần tử trùng.");
        Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
        Console.ReadKey();
    }
}