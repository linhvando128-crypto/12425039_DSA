using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai8
    {
        public static void Run()
        {
            Console.WriteLine("== DUYỆT CÂY NHỊ PHÂN THEO CÁC THỨ TỰ ==");
            Node? T = TaoCay.ChonCach();
            if (T == null)
            {
                Console.WriteLine("Cây rỗng, không có gì để duyệt.");
                return;
            }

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
    }
}
