using System;
using System.Runtime.Intrinsics.X86;
using System.Text;
namespace SapXepTimKiem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            int chon;
            do
            {
                Console.WriteLine();
                Console.WriteLine("PHẦN 1: BÀI TẬP CUỐI CHƯƠNG 7 - SẮP XẾP");
                Console.WriteLine("  1. Bài 1: Sắp xếp điểm trung bình");
                Console.WriteLine("  2. Bài 2: Sắp xếp theo họ tên");
                Console.WriteLine("PHẦN 2: BÀI 5 - CÀI ĐẶT SẮP XẾP VÀ TÌM KIẾM");
                Console.WriteLine("  3. Bài 3: Sắp xếp dãy số nguyên");
                Console.WriteLine("  4. Bài 4: Quản lý sinh viên");
                Console.WriteLine("  0. Thoát");
                Console.Write("Chọn bài: ");
                chon = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                if (chon == 1)
                {
                    Bai1 b = new Bai1();
                    b.Chay();
                }
                else if (chon == 2)
                {
                    Bai2 b = new Bai2();
                    b.Chay();
                }
                else if (chon == 3)
                {
                    Bai3 b = new Bai3();
                    b.Chay();
                }
                else if (chon == 4)
                {
                    Bai4 b = new Bai4();
                    b.Chay();
                }
            } while (chon != 0);
        }
    }
}