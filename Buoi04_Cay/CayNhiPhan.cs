using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    // Nút của cây nhị phân: info là giá trị, left/right là con trái/phải
    class Node
    {
        public int info;
        public Node? left;
        public Node? right;

        public Node(int x)
        {
            info = x;
            left = null;
            right = null;
        }
    }

    // Ba phép duyệt cây nhị phân
    static class TraversalSearch
    {
        // NLR (Pre-order): Nút - Trái - Phải
        public static void Preorder(Node? T)
        {
            if (T == null) return;
            Console.Write(T.info + " ");
            Preorder(T.left);
            Preorder(T.right);
        }

        // LNR (In-order): Trái - Nút - Phải (tăng dần với cây nhị phân tìm kiếm)
        public static void Inorder(Node? T)
        {
            if (T == null) return;
            Inorder(T.left);
            Console.Write(T.info + " ");
            Inorder(T.right);
        }

        // LRN (Post-order): Trái - Phải - Nút
        public static void Postorder(Node? T)
        {
            if (T == null) return;
            Postorder(T.left);
            Postorder(T.right);
            Console.Write(T.info + " ");
        }
    }

    // Các hàm dùng chung: tạo cây (mẫu / ngẫu nhiên / nhập tay)
    static class TaoCay
    {
        static Random rnd = new Random();

        // Chèn x vào cây nhị phân tìm kiếm, giá trị trùng thì bỏ qua
        public static Node Insert(Node? T, int x)
        {
            if (T == null) return new Node(x);
            if (x < T.info) T.left = Insert(T.left, x);
            else if (x > T.info) T.right = Insert(T.right, x);
            return T;
        }

        static Node? TaoTuMang(int[] a)
        {
            Node? T = null;
            foreach (int x in a)
                T = Insert(T, x);
            return T;
        }

        // Cây mẫu cố định:
        //            50
        //         /      \
        //       30        70
        //      /  \      /  \
        //    20    40  60    80
        //   /  \     \
        //  10  25    45
        public static Node? TaoCayMau()
        {
            return TaoTuMang(new int[] { 50, 30, 70, 20, 40, 60, 80, 10, 25, 45 });
        }

        public static Node? TaoCayNgauNhien()
        {
            int n = rnd.Next(6, 13);                // 6..12 nút
            Node? T = null;
            for (int i = 0; i < n; i++)
                T = Insert(T, rnd.Next(1, 100));    // giá trị 1..99
            return T;
        }

        public static Node? NhapTay()
        {
            Console.Write("Nhập các số nguyên (cách nhau bởi dấu cách): ");
            string s = Console.ReadLine() ?? "";
            Node? T = null;
            foreach (string p in s.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(p, out int x)) T = Insert(T, x);
                else Console.WriteLine("Bỏ qua giá trị không hợp lệ: " + p);
            }
            return T;
        }

        // Cho người dùng chọn cách tạo cây
        public static Node? ChonCach()
        {
            Console.WriteLine("Chọn cách tạo cây:");
            Console.WriteLine("  1. Cây mẫu");
            Console.WriteLine("  2. Cây ngẫu nhiên");
            Console.WriteLine("  3. Nhập từ bàn phím");
            Console.Write("Chọn: ");
            string c = (Console.ReadLine() ?? "").Trim();

            Node? T;
            if (c == "2") T = TaoCayNgauNhien();
            else if (c == "3") T = NhapTay();
            else T = TaoCayMau();

            Console.Write("Cây (LNR): ");
            if (T == null) Console.Write("(rỗng)");
            else TraversalSearch.Inorder(T);
            Console.WriteLine();
            return T;
        }
    }
}
