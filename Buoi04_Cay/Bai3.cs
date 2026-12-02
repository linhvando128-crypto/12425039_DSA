using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai3
    {
        public static void HienThi(Node? T)
        {
            if (T == null) return;
            HienThi(T.left);                    // duyệt LNR
            Console.Write(T.info + " ");
            HienThi(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== HIỂN THỊ GIÁ TRỊ CÁC NÚT TRÊN CÂY NHỊ PHÂN ==");
            Node? T = TaoCay.ChonCach();
            if (T == null)
            {
                Console.WriteLine("Cây rỗng.");
                return;
            }
            Console.Write("Các nút trên cây: ");
            HienThi(T);
            Console.WriteLine();
        }
    }
}
