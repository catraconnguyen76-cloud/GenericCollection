using System;
using System.Collections.Generic;

class Bai1
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Họ tên: Đặng Thái Nguyên");
        Console.WriteLine("MSV: 2415053122224");
        Console.WriteLine("Lớp: 225LTC#01");
        Console.WriteLine("--------------------------");
        List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };
        Console.WriteLine("Danh sách phần tử trong List:");
        foreach (int n in numbers) Console.Write(n + " ");
        Console.ReadKey();
    }
}