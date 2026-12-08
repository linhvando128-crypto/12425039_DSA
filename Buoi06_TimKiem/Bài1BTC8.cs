using System;
using System.Collections.Generic;
namespace Buoi06_TimKiem
{
    class Bai1
    {
        struct NguoiDung
        {
            public string Ten;
            public string SoDienThoai;
        }
        List<NguoiDung> ds = new List<NguoiDung>();
        void NhapDanhSach()
        {
            Console.Write("Nhập số người dùng: ");
            int n = int.Parse(Console.ReadLine()!);
            ds = new List<NguoiDung>();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Người dùng thứ " + (i + 1));
                NguoiDung nd = new NguoiDung();
                Console.Write("Tên: ");
                nd.Ten = Console.ReadLine()!;
                Console.Write("Số điện thoại: ");
                nd.SoDienThoai = Console.ReadLine()!;
                ds.Add(nd);
            }
        }
        void HienThi()
        {
            if (ds.Count == 0)
            {
                Console.WriteLine("Danh bạ đang trống!");
                return;
            }
            for (int i = 0; i < ds.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + ds[i].Ten + " - " + ds[i].SoDienThoai);
            }
        }
        void TimTuanTu()
        {
            Console.Write("Nhập tên hoặc số điện thoại cần tìm: ");
            string tuKhoa = Console.ReadLine()!;
            bool timThay = false;
            for (int i = 0; i < ds.Count; i++)
            {
                if (ds[i].Ten == tuKhoa || ds[i].SoDienThoai == tuKhoa)
                {
                    Console.WriteLine("Tìm thấy: " + ds[i].Ten + " - " + ds[i].SoDienThoai);
                    timThay = true;
                }
            }
            if (!timThay)
            {
                Console.WriteLine("Không tìm thấy!");
            }
        }
        void SapXepTheoTen()
        {
            for (int i = 0; i < ds.Count - 1; i++)
            {
                int vtMin = i;
                for (int j = i + 1; j < ds.Count; j++)
                {
                    if (ds[j].Ten.CompareTo(ds[vtMin].Ten) < 0)
                    {
                        vtMin = j;
                    }
                }
                NguoiDung tam = ds[i];
                ds[i] = ds[vtMin];
                ds[vtMin] = tam;
            }
        }
        void TimNhiPhan()
        {
            SapXepTheoTen();
            Console.WriteLine("Danh sách sau khi sắp xếp theo tên:");
            HienThi();
            Console.Write("Nhập tên cần tìm: ");
            string ten = Console.ReadLine()!;
            int trai = 0;
            int phai = ds.Count - 1;
            int viTri = -1;
            while (trai <= phai)
            {
                int giua = (trai + phai) / 2;
                int kq = ds[giua].Ten.CompareTo(ten);
                if (kq == 0)
                {
                    viTri = giua;
                    break;
                }
                else if (kq < 0)
                {
                    trai = giua + 1;
                }
                else
                {
                    phai = giua - 1;
                }
            }
            if (viTri == -1)
            {
                Console.WriteLine("Không tìm thấy!");
            }
            else
            {
                Console.WriteLine("Tìm thấy: " + ds[viTri].Ten + " - " + ds[viTri].SoDienThoai);
            }
        }
        void ThemNguoiDung()
        {
            NguoiDung nd = new NguoiDung();
            Console.Write("Tên: ");
            nd.Ten = Console.ReadLine()!;
            Console.Write("Số điện thoại: ");
            nd.SoDienThoai = Console.ReadLine()!;
            ds.Add(nd);
            Console.WriteLine("Đã thêm!");
        }
        void XoaNguoiDung()
        {
            Console.Write("Nhập số điện thoại cần xóa: ");
            string sdt = Console.ReadLine()!;
            for (int i = 0; i < ds.Count; i++)
            {
                if (ds[i].SoDienThoai == sdt)
                {
                    ds.RemoveAt(i);
                    Console.WriteLine("Đã xóa!");
                    return;
                }
            }
            Console.WriteLine("Không tìm thấy số điện thoại này!");
        }
        public void Chay()
        {
            Console.WriteLine("BÀI 1: QUẢN LÝ DANH BẠ");
            int chon;
            do
            {
                Console.WriteLine();
                Console.WriteLine("1. Nhập danh sách người dùng");
                Console.WriteLine("2. Tìm kiếm tuần tự (theo tên hoặc số điện thoại)");
                Console.WriteLine("3. Sắp xếp theo tên");
                Console.WriteLine("4. Tìm kiếm nhị phân (theo tên)");
                Console.WriteLine("5. Thêm người dùng");
                Console.WriteLine("6. Xóa người dùng");
                Console.WriteLine("7. Hiển thị danh sách");
                Console.WriteLine("0. Quay lại menu chính");
                Console.Write("Chọn: ");
                chon = int.Parse(Console.ReadLine()!);
                if (chon == 1) NhapDanhSach();
                else if (chon == 2) TimTuanTu();
                else if (chon == 3) { SapXepTheoTen(); HienThi(); }
                else if (chon == 4) TimNhiPhan();
                else if (chon == 5) ThemNguoiDung();
                else if (chon == 6) XoaNguoiDung();
                else if (chon == 7) HienThi();
            } while (chon != 0);
        }
    }
}