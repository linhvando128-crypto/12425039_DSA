using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai06
    {
        // In các nút có info chẵn theo NLR, không dùng mảng tạm
        static void PrintEven(Node? T)
        {
            if (T == null) return;
            if (T.info % 2 == 0)
                Console.Write(T.info + " ");
            PrintEven(T.left);
            PrintEven(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== IN RA CÁC GIÁ TRỊ CHẴN (THEO NLR) ==");
            Node? T = TaoCay.ChonCach();
            Console.Write("Các giá trị chẵn: ");
            PrintEven(T);
            Console.WriteLine();
        }
    }
}
