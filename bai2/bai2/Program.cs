using System;
using System.Collections.Generic;
using System.Linq;

class Bai2
{
    static void Main()
    {   Console.OutputEncoding=System.Text.Encoding.UTF8;
        Console.WriteLine("Họ tên   : Đặng Thái Nguyên ");
        Console.WriteLine("MSV      : 2415053122224");
        Console.WriteLine("Lớp      : 225LTC#01");
        Console.WriteLine("------------------------------");
        List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };
        Console.WriteLine("Tổng các phần tử: " + numbers.Sum());
        Console.ReadKey();
    }
}