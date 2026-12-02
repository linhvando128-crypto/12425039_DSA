using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai6
    {
        // Tìm nút có giá trị x trên cây nhị phân tìm kiếm
        static Node? Tim(Node? T, int x)
        {
            if (T == null) return null;
            if (x == T.info) return T;
            if (x < T.info) return Tim(T.left, x);
            return Tim(T.right, x);
        }

        // Số con của một nút: 0, 1 hoặc 2
        public static int DemSoCon(Node p)
        {
            int dem = 0;
            if (p.left != null) dem++;
            if (p.right != null) dem++;
            return dem;
        }

        public static void Run()
        {
            Console.WriteLine("== ĐẾM SỐ CON CỦA MỘT NÚT TRÊN CÂY NHỊ PHÂN ==");
            Node? T = TaoCay.ChonCach();
            if (T == null)
            {
                Console.WriteLine("Cây rỗng.");
                return;
            }

            Console.Write("Nhập giá trị của nút cần đếm số con: ");
            if (!int.TryParse(Console.ReadLine(), out int x))
            {
                Console.WriteLine("Giá trị không hợp lệ!");
                return;
            }

            Node? p = Tim(T, x);
            if (p == null)
                Console.WriteLine("Không tìm thấy nút có giá trị " + x + " trên cây.");
            else
                Console.WriteLine($"Nút {x} có {DemSoCon(p)} con " +
                    $"(con trái: {(p.left != null ? p.left.info.ToString() : "không")}, " +
                    $"con phải: {(p.right != null ? p.right.info.ToString() : "không")}).");
        }
    }
}
