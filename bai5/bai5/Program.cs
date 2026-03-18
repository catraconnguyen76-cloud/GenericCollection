using System;
using System.Collections.Generic;

class Bai5
{
    static void Main()
    {   
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Họ tên: Đặng Thái Nguyên");
        Console.WriteLine("MSV: 2415053122224");
        Console.WriteLine("Lớp: 225LTC#01");
        Console.WriteLine("--------------------------");
        List<string> students = new List<string> { "Anh", "Bình", "Chi", "Dũng", "Em" };
        Console.WriteLine("Danh sách sinh viên hiện tại:");
        for (int i = 0; i < students.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {students[i]}");
        }
        Console.Write("\nNhập chính xác tên sinh viên bạn muốn xóa: ");
        string nameToDelete = Console.ReadLine();
        bool isRemoved = students.Remove(nameToDelete);
        if (isRemoved)
        {
            Console.WriteLine($"\n=> Đã xóa thành công sinh viên: {nameToDelete}");
        }
        else
        {
            Console.WriteLine($"\n=> Không tìm thấy sinh viên có tên '{nameToDelete}' trong danh sách.");
        }
        Console.WriteLine("\nDanh sách sinh viên sau khi cập nhật:");
        if (students.Count > 0)
        {
            foreach (string s in students)
            {
                Console.WriteLine("- " + s);
            }
        }
        else
        {
            Console.WriteLine("(Danh sách trống)");
        }

        Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
        Console.ReadKey();
    }
}