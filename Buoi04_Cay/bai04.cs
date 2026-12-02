using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai04
    {
        // Hiển thị các nút theo từng thứ tự duyệt
        static void InTheoCacThuTu(Node? T)
        {
            Console.Write("NLR (Pre-order) : ");
            TraversalSearch.Preorder(T);
            Console.WriteLine();

            Console.Write("LNR (In-order)  : ");
            TraversalSearch.Inorder(T);
            Console.WriteLine();

            Console.Write("LRN (Post-order): ");
            TraversalSearch.Postorder(T);
            Console.WriteLine();
        }

        public static void Run()
        {
            Console.WriteLine("== HIỂN THỊ GIÁ TRỊ CÁC NÚT THEO CÁC THỨ TỰ DUYỆT ==");
            Node? T = TaoCay.ChonCach();
            if (T == null)
            {
                Console.WriteLine("Cây rỗng, không có gì để duyệt.");
                return;
            }
            InTheoCacThuTu(T);
        }
    }
}
