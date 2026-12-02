using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai5
    {
        public static int DemChan(Node? T)
        {
            if (T == null) return 0;
            int dem = (T.info % 2 == 0) ? 1 : 0;
            return dem + DemChan(T.left) + DemChan(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== ĐẾM GIÁ TRỊ CÁC NÚT CÓ GIÁ TRỊ CHẴN ==");
            Node? T = TaoCay.ChonCach();
            Console.WriteLine("Số nút có giá trị chẵn = " + DemChan(T));
        }
    }
}
