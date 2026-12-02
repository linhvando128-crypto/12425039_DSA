using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai05
    {
        // Sum(T) = 0 nếu T rỗng, ngược lại T.info + Sum(left) + Sum(right)
        static long Sum(Node? T)
        {
            if (T == null) return 0;
            return T.info + Sum(T.left) + Sum(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== TÍNH TỔNG GIÁ TRỊ CÁC NÚT ==");
            Node? T = TaoCay.ChonCach();
            Console.WriteLine("Tổng giá trị các nút = " + Sum(T));
        }
    }
}
