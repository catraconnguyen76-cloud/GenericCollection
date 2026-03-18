using System;
using System.Collections.Generic;
using System.Linq;

class Bai3
{
    static void Main()
    {   
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Họ tên       : Đặng Thái Nguyên ");
        Console.WriteLine("MSV          : 2415053122224");
        Console.WriteLine("Lớp học phần : 225LTC#01");
        Console.WriteLine("-----------------------------------");
        List<int> numbers = new List<int> { 15, 42, 7, 89, 23 };
        Console.WriteLine("Số lớn nhất trong danh sách: " + numbers.Max());
        Console.ReadKey();
    }
}