using System;
namespace SapXepTimKiem
{
    class Bai1
    {
        struct SinhVien
        {
            public string MaSV;
            public string HoTen;
            public double Diem1;
            public double Diem2;
            public double Diem3;
            public double DiemTB;
        }
        SinhVien[] NhapDanhSach(int n)
        {
            SinhVien[] ds = new SinhVien[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Sinh viên thứ " + (i + 1));
                Console.Write("Mã sinh viên: ");
                ds[i].MaSV = Console.ReadLine()!;
                Console.Write("Họ tên: ");
                ds[i].HoTen = Console.ReadLine()!;
                Console.Write("Điểm môn 1: ");
                ds[i].Diem1 = double.Parse(Console.ReadLine()!);
                Console.Write("Điểm môn 2: ");
                ds[i].Diem2 = double.Parse(Console.ReadLine()!);
                Console.Write("Điểm môn 3: ");
                ds[i].Diem3 = double.Parse(Console.ReadLine()!);
            }
            return ds;
        }
        void TinhDiemTB(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length; i++)
            {
                ds[i].DiemTB = (ds[i].Diem1 + ds[i].Diem2 + ds[i].Diem3) / 3;
            }
        }
        void SapXepGiamDan(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = 0; j < ds.Length - 1 - i; j++)
                {
                    if (ds[j].DiemTB < ds[j + 1].DiemTB)
                    {
                        SinhVien tam = ds[j];
                        ds[j] = ds[j + 1];
                        ds[j + 1] = tam;
                    }
                }
            }
        }
        void HienThi(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine(ds[i].MaSV + " | " + ds[i].HoTen + " | Điểm TB: " + ds[i].DiemTB.ToString("0.00"));
            }
        }
        public void Chay()
        {
            Console.WriteLine("BÀI 1: SẮP XẾP ĐIỂM TRUNG BÌNH");
            Console.Write("Nhập số sinh viên: ");
            int n = int.Parse(Console.ReadLine()!);
            SinhVien[] ds = NhapDanhSach(n);
            TinhDiemTB(ds);
            SapXepGiamDan(ds);
            Console.WriteLine("Danh sách sau khi sắp xếp điểm trung bình từ cao xuống thấp:");
            HienThi(ds);
        }
    }
}