using System;
using System.Collections.Generic;
using System.Linq;

class Bai4
{
    static void Main()
    {   
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Họ tên       : Đặng Thái Nguyên");
        Console.WriteLine("MSV          : 2415053122224");
        Console.WriteLine("Lớp học phần : 225LTC#01");
        Console.WriteLine("-----------------------------------");
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        int count = numbers.Count(n => n % 2 == 0);
        Console.WriteLine("Số lượng số chẵn: " + count);
        Console.ReadKey();
    }
}