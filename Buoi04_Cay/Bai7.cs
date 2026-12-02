using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai7
    {
        public static void Run()
        {
            Console.WriteLine("== HIỂN THỊ GIÁ TRỊ CÁC NÚT TRÊN CÂY CON TRÁI CỦA CÂY NHỊ PHÂN ==");
            Node? T = TaoCay.ChonCach();
            if (T == null || T.left == null)
            {
                Console.WriteLine("Cây rỗng hoặc gốc không có cây con trái.");
                return;
            }
            Console.Write("Các nút trên cây con trái: ");
            TraversalSearch.Inorder(T.left);
            Console.WriteLine();
        }
    }
}
