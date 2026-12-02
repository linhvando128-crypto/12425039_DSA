using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai07
    {
        // Cây rỗng: 0. Ngược lại: (info chẵn ? 1 : 0) + đếm bên trái + đếm bên phải
        static int CountEven(Node? T)
        {
            if (T == null) return 0;
            return ((T.info % 2 == 0) ? 1 : 0) + CountEven(T.left) + CountEven(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== ĐẾM SỐ NÚT CÓ GIÁ TRỊ CHẴN ==");
            Node? T = TaoCay.ChonCach();
            Console.WriteLine("Số nút có giá trị chẵn = " + CountEven(T));
        }
    }
}
