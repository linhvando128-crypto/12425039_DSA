using System;
namespace Buoi06_TimKiem
{
    class Bai6
    {
        struct SinhVien
        {
            public string MaSV;
            public string Ten;
            public double DiemTB;
        }
        class Node
        {
            public SinhVien Data;
            public Node Left;
            public Node Right;
        }
        SinhVien[] ds = new SinhVien[0];
        Node goc = null;
        void NhapDanhSach()
        {
            Console.Write("Nhập số sinh viên: ");
            int n = int.Parse(Console.ReadLine()!);
            ds = new SinhVien[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Sinh viên thứ " + (i + 1));
                Console.Write("Mã sinh viên: ");
                ds[i].MaSV = Console.ReadLine()!;
                Console.Write("Tên: ");
                ds[i].Ten = Console.ReadLine()!;
                Console.Write("Điểm TB: ");
                ds[i].DiemTB = double.Parse(Console.ReadLine()!);
            }
        }
        void InDiemTBLonHon7()
        {
            bool coSinhVien = false;
            for (int i = 0; i < ds.Length; i++)
            {
                if (ds[i].DiemTB > 7)
                {
                    Console.WriteLine(ds[i].MaSV + " | " + ds[i].Ten + " | " + ds[i].DiemTB);
                    coSinhVien = true;
                }
            }
            if (!coSinhVien)
            {
                Console.WriteLine("Không có sinh viên nào có điểm TB > 7");
            }
        }
        Node ChenNode(Node nut, SinhVien sv)
        {
            if (nut == null)
            {
                Node moi = new Node();
                moi.Data = sv;
                return moi;
            }
            if (sv.MaSV.CompareTo(nut.Data.MaSV) < 0)
            {
                nut.Left = ChenNode(nut.Left, sv);
            }
            else if (sv.MaSV.CompareTo(nut.Data.MaSV) > 0)
            {
                nut.Right = ChenNode(nut.Right, sv);
            }
            return nut;
        }
        void XayDungCay()
        {
            goc = null;
            for (int i = 0; i < ds.Length; i++)
            {
                goc = ChenNode(goc, ds[i]);
            }
            Console.WriteLine("Đã xây dựng cây BST từ " + ds.Length + " sinh viên.");
        }
        void DuyetCay(Node nut)
        {
            if (nut != null)
            {
                DuyetCay(nut.Left);
                Console.WriteLine(nut.Data.MaSV + " | " + nut.Data.Ten + " | " + nut.Data.DiemTB);
                DuyetCay(nut.Right);
            }
        }
        Node TimTrongCay(Node nut, string ma)
        {
            if (nut == null) return null;
            if (ma == nut.Data.MaSV) return nut;
            if (ma.CompareTo(nut.Data.MaSV) < 0) return TimTrongCay(nut.Left, ma);
            return TimTrongCay(nut.Right, ma);
        }
        public void Chay()
        {
            Console.WriteLine("BÀI 6: QUẢN LÝ SINH VIÊN (TÌM KIẾM + CÂY NHỊ PHÂN)");
            int chon;
            do
            {
                Console.WriteLine();
                Console.WriteLine("1. Nhập danh sách sinh viên");
                Console.WriteLine("2. In danh sách sinh viên có Điểm TB > 7");
                Console.WriteLine("3. Xây dựng cây nhị phân tìm kiếm (theo Mã SV)");
                Console.WriteLine("4. Duyệt cây (in theo Mã SV tăng dần)");
                Console.WriteLine("5. Tìm sinh viên theo Mã SV trong cây");
                Console.WriteLine("0. Quay lại menu chính");
                Console.Write("Chọn: ");
                chon = int.Parse(Console.ReadLine()!);
                if (chon == 1)
                {
                    NhapDanhSach();
                }
                else if (chon == 2)
                {
                    InDiemTBLonHon7();
                }
                else if (chon == 3)
                {
                    XayDungCay();
                }
                else if (chon == 4)
                {
                    if (goc == null) Console.WriteLine("Cây đang trống, hãy xây dựng cây trước!");
                    else DuyetCay(goc);
                }
                else if (chon == 5)
                {
                    if (goc == null)
                    {
                        Console.WriteLine("Cây đang trống, hãy xây dựng cây trước!");
                    }
                    else
                    {
                        Console.Write("Nhập mã sinh viên cần tìm: ");
                        string ma = Console.ReadLine()!;
                        Node kq = TimTrongCay(goc, ma);
                        if (kq == null) Console.WriteLine("Không tìm thấy!");
                        else Console.WriteLine("Tìm thấy: " + kq.Data.MaSV + " | " + kq.Data.Ten + " | " + kq.Data.DiemTB);
                    }
                }
            } while (chon != 0);
        }
    }
}