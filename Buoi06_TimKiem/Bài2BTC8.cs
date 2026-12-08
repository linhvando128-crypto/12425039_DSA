using System;
namespace Buoi06_TimKiem
{
    class Bai2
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
        Node goc = null;
        Node Them(Node nut, SinhVien sv)
        {
            if (nut == null)
            {
                Node moi = new Node();
                moi.Data = sv;
                return moi;
            }
            if (sv.MaSV.CompareTo(nut.Data.MaSV) < 0)
            {
                nut.Left = Them(nut.Left, sv);
            }
            else if (sv.MaSV.CompareTo(nut.Data.MaSV) > 0)
            {
                nut.Right = Them(nut.Right, sv);
            }
            else
            {
                Console.WriteLine("Mã sinh viên đã tồn tại, không thêm!");
            }
            return nut;
        }
        Node Tim(Node nut, string ma)
        {
            if (nut == null) return null;
            if (ma == nut.Data.MaSV) return nut;
            if (ma.CompareTo(nut.Data.MaSV) < 0) return Tim(nut.Left, ma);
            return Tim(nut.Right, ma);
        }
        Node Xoa(Node nut, string ma)
        {
            if (nut == null) return null;

            if (ma.CompareTo(nut.Data.MaSV) < 0)
            {
                nut.Left = Xoa(nut.Left, ma);
            }
            else if (ma.CompareTo(nut.Data.MaSV) > 0)
            {
                nut.Right = Xoa(nut.Right, ma);
            }
            else
            {
                if (nut.Left == null) return nut.Right;
                if (nut.Right == null) return nut.Left;
                Node nhoNhat = nut.Right;
                while (nhoNhat.Left != null)
                {
                    nhoNhat = nhoNhat.Left;
                }
                nut.Data = nhoNhat.Data;
                nut.Right = Xoa(nut.Right, nhoNhat.Data.MaSV);
            }
            return nut;
        }
        void HienThi(Node nut)
        {
            if (nut != null)
            {
                HienThi(nut.Left);
                Console.WriteLine(nut.Data.MaSV + " | " + nut.Data.Ten + " | " + nut.Data.DiemTB);
                HienThi(nut.Right);
            }
        }
        void ThemSinhVien()
        {
            SinhVien sv = new SinhVien();
            Console.Write("Mã sinh viên: ");
            sv.MaSV = Console.ReadLine()!;
            Console.Write("Tên sinh viên: ");
            sv.Ten = Console.ReadLine()!;
            Console.Write("Điểm trung bình: ");
            sv.DiemTB = double.Parse(Console.ReadLine()!);
            goc = Them(goc, sv);
        }
        void TimSinhVien()
        {
            Console.Write("Nhập mã sinh viên cần tìm: ");
            string ma = Console.ReadLine()!;
            Node kq = Tim(goc, ma);
            if (kq == null)
            {
                Console.WriteLine("Không tìm thấy!");
            }
            else
            {
                Console.WriteLine("Tìm thấy: " + kq.Data.MaSV + " | " + kq.Data.Ten + " | " + kq.Data.DiemTB);
            }
        }
        void XoaSinhVien()
        {
            Console.Write("Nhập mã sinh viên cần xóa: ");
            string ma = Console.ReadLine()!;
            if (Tim(goc, ma) == null)
            {
                Console.WriteLine("Không tìm thấy!");
            }
            else
            {
                goc = Xoa(goc, ma);
                Console.WriteLine("Đã xóa!");
            }
        }
        public void Chay()
        {
            Console.WriteLine("BÀI 2: QUẢN LÝ SINH VIÊN BẰNG CÂY NHỊ PHÂN TÌM KIẾM");
            int chon;
            do
            {
                Console.WriteLine();
                Console.WriteLine("1. Thêm sinh viên");
                Console.WriteLine("2. Tìm kiếm sinh viên (theo mã)");
                Console.WriteLine("3. Xóa sinh viên (theo mã)");
                Console.WriteLine("4. Hiển thị danh sách (mã sinh viên tăng dần)");
                Console.WriteLine("0. Quay lại menu chính");
                Console.Write("Chọn: ");
                chon = int.Parse(Console.ReadLine()!);
                if (chon == 1) ThemSinhVien();
                else if (chon == 2) TimSinhVien();
                else if (chon == 3) XoaSinhVien();
                else if (chon == 4)
                {
                    if (goc == null) Console.WriteLine("Cây đang trống!");
                    else HienThi(goc);
                }
            } while (chon != 0);
        }
    }
}