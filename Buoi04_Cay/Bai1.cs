using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai1
    {
        public static int DemNut(Node? T)
        {
            if (T == null) return 0;
            return 1 + DemNut(T.left) + DemNut(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== ĐẾM SỐ NÚT TRÊN CÂY NHỊ PHÂN ==");
            Node? T = TaoCay.ChonCach();
            Console.WriteLine("Số nút trên cây = " + DemNut(T));
        }
    }
}
