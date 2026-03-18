using System;
using System.Collections.Generic;
using System.Linq; 
using System.Text;

namespace ThuchanhCS
{
    class Bai17
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Họ tên: Đặng Thái Nguyên");
            Console.WriteLine("MSV: 2415053122224");
            Console.WriteLine("Lớp: 225LTC#01");
            Console.WriteLine("-------------------------------------------");
            List<int> numbers = new List<int> { 1, 3, 5, 3, 2, 8, 3, 1, 5, 3, 9 };

            Console.WriteLine("Danh sách các số hiện có:");
            Console.WriteLine("=> " + string.Join(", ", numbers));
            var mostFrequentGroup = numbers.GroupBy(n => n)
                                           .OrderByDescending(g => g.Count())
                                           .First();
            int mostFrequentNumber = mostFrequentGroup.Key; 
            int count = mostFrequentGroup.Count();       
            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine($"==> Số xuất hiện NHIỀU NHẤT là: {mostFrequentNumber}");
            Console.WriteLine($"==> Số lần xuất hiện: {count} lần.");
            Console.WriteLine("-------------------------------------------");

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}