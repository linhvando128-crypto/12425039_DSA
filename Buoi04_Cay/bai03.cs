using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai03
    {
        // Count(T) = 0 nếu T rỗng, ngược lại 1 + Count(left) + Count(right)
        static int Count(Node? T)
        {
            if (T == null) return 0;
            return Count(T.left) + Count(T.right) + 1;
        }

        public static void Run()
        {
            Console.WriteLine("== ĐẾM SỐ NÚT TRÊN CÂY NHỊ PHÂN ==");
            Node? T = TaoCay.ChonCach();
            Console.WriteLine("Số nút trên cây = " + Count(T));
        }
    }
}
