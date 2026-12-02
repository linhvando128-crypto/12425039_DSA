using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai2
    {
        public static long TinhTong(Node? T)
        {
            if (T == null) return 0;
            return T.info + TinhTong(T.left) + TinhTong(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== TÍNH TỔNG GIÁ TRỊ CÁC NÚT TRÊN CÂY NHỊ PHÂN ==");
            Node? T = TaoCay.ChonCach();
            Console.WriteLine("Tổng giá trị các nút = " + TinhTong(T));
        }
    }
}
