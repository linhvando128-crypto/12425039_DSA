using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai4
    {
        public static void HienThiChan(Node? T)
        {
            if (T == null) return;
            HienThiChan(T.left);
            if (T.info % 2 == 0)
                Console.Write(T.info + " ");
            HienThiChan(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== HIỂN THỊ GIÁ TRỊ CÁC NÚT CÓ GIÁ TRỊ CHẴN ==");
            Node? T = TaoCay.ChonCach();
            Console.Write("Các nút có giá trị chẵn: ");
            HienThiChan(T);
            Console.WriteLine();
        }
    }
}
