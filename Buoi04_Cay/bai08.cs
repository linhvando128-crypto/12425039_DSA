using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai08
    {
        // In các giá trị thuộc cây con trái của gốc theo LNR
        static void PrintLeftSubtree(Node? T)
        {
            if (T == null || T.left == null) return;   // gốc rỗng hoặc T.left rỗng thì không in
            TraversalSearch.Inorder(T.left);
        }

        public static void Run()
        {
            Console.WriteLine("== HIỂN THỊ CÁC GIÁ TRỊ NẰM TRÊN CÂY CON TRÁI CỦA GỐC ==");
            Node? T = TaoCay.ChonCach();
            if (T == null || T.left == null)
            {
                Console.WriteLine("Cây rỗng hoặc gốc không có cây con trái.");
                return;
            }
            Console.Write("Cây con trái (LNR): ");
            PrintLeftSubtree(T);
            Console.WriteLine();
        }
    }
}
