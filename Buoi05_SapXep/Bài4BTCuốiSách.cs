using System;
namespace SapXepTimKiem
{
    class Bai4
    {
        struct SinhVien
        {
            public string MaSV;
            public string Ten;
            public string NgaySinh;
            public string QueQuan;
            public string Lop;
            public double DiemTB;
        }
        SinhVien[] ds = new SinhVien[0];
        void HoanDoi(int i, int j)
        {
            SinhVien tam = ds[i];
            ds[i] = ds[j];
            ds[j] = tam;
        }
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
                Console.Write("Ngày sinh: ");
                ds[i].NgaySinh = Console.ReadLine()!;
                Console.Write("Quê quán: ");
                ds[i].QueQuan = Console.ReadLine()!;
                Console.Write("Lớp: ");
                ds[i].Lop = Console.ReadLine()!;
                Console.Write("Điểm TB: ");
                ds[i].DiemTB = double.Parse(Console.ReadLine()!);
            }
        }
        void HienThi()
        {
            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine(ds[i].MaSV + " | " + ds[i].Ten + " | " + ds[i].NgaySinh + " | "
                    + ds[i].QueQuan + " | " + ds[i].Lop + " | " + ds[i].DiemTB);
            }
        }
        void SapXepTheoTen()
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[i].Ten.CompareTo(ds[j].Ten) > 0)
                    {
                        HoanDoi(i, j);
                    }
                }
            }
        }
        void SapXepTheoMaSV()
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[i].MaSV.CompareTo(ds[j].MaSV) > 0)
                    {
                        HoanDoi(i, j);
                    }
                }
            }
        }
        void SapXepTheoDiemTB()
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[i].DiemTB < ds[j].DiemTB)
                    {
                        HoanDoi(i, j);
                    }
                }
            }
        }
        public void Chay()
        {
            Console.WriteLine("BÀI 4: QUẢN LÝ SINH VIÊN");
            int chon;
            do
            {
                Console.WriteLine();
                Console.WriteLine("1. Nhập danh sách sinh viên");
                Console.WriteLine("2. Hiển thị danh sách");
                Console.WriteLine("3. Sắp xếp theo Tên (alphabet)");
                Console.WriteLine("4. Sắp xếp theo Mã SV (tăng dần)");
                Console.WriteLine("5. Sắp xếp theo Điểm TB (giảm dần)");
                Console.WriteLine("0. Quay lại menu chính");
                Console.Write("Chọn: ");
                chon = int.Parse(Console.ReadLine()!);
                if (chon == 1) NhapDanhSach();
                else if (chon == 2) HienThi();
                else if (chon == 3) { SapXepTheoTen(); HienThi(); }
                else if (chon == 4) { SapXepTheoMaSV(); HienThi(); }
                else if (chon == 5) { SapXepTheoDiemTB(); HienThi(); }
            } while (chon != 0);
        }
    }
}