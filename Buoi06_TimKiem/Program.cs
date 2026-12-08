using System;
using System.Text;
namespace Buoi06_TimKiem
{
    class Program
    {
        static void ChayBai(int so)
        {
            if (so == 1)
            {
                Bai1 b = new Bai1();
                b.Chay();
            }
            else if (so == 2)
            {
                Bai2 b = new Bai2();
                b.Chay();
            }
            else if (so == 3)
            {
                Bai5 b = new Bai5();
                b.Chay();
            }
            else if (so == 4)
            {
                Bai6 b = new Bai6();
                b.Chay();
            }
            else
            {
                Console.WriteLine("Không có bài số " + so);
            }
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            if (args.Length > 0)
            {
                ChayBai(int.Parse(args[0]));
                return;
            }
            int chon;
            do
            {
                Console.WriteLine();
                Console.WriteLine("PHẦN 1: BÀI TẬP CUỐI CHƯƠNG 8 - TÌM KIẾM");
                Console.WriteLine("  1. Bài 1: Quản lý danh bạ");
                Console.WriteLine("  2. Bài 2: Quản lý sinh viên bằng cây nhị phân tìm kiếm (BST)");
                Console.WriteLine("PHẦN 2: BÀI 5 - CÀI ĐẶT SẮP XẾP VÀ TÌM KIẾM");
                Console.WriteLine("  3. Bài 5: Tìm kiếm trong dãy số");
                Console.WriteLine("  4. Bài 6: Quản lý sinh viên (tìm kiếm + cây nhị phân)");
                Console.WriteLine("  0. Thoát");
                Console.Write("Chọn bài: ");
                chon = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                if (chon != 0)
                {
                    ChayBai(chon);
                }
            } while (chon != 0);
        }
    }
}