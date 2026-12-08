using System;
namespace SapXepTimKiem
{
    class Bai2
    {
        struct SinhVien
        {
            public string MaSV;
            public string HoTen;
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
            }
            return ds;
        }
        void SapXepTheoHoTen(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                int vtMin = i;
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[j].HoTen.CompareTo(ds[vtMin].HoTen) < 0)
                    {
                        vtMin = j;
                    }
                }
                SinhVien tam = ds[i];
                ds[i] = ds[vtMin];
                ds[vtMin] = tam;
            }
        }
        void HienThi(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine(ds[i].MaSV + " | " + ds[i].HoTen);
            }
        }
        public void Chay()
        {
            Console.WriteLine("BÀI 2: SẮP XẾP THEO HỌ TÊN");
            Console.Write("Nhập số sinh viên: ");
            int n = int.Parse(Console.ReadLine()!);
            SinhVien[] ds = NhapDanhSach(n);
            SapXepTheoHoTen(ds);
            Console.WriteLine("Danh sách sau khi sắp xếp theo họ tên:");
            HienThi(ds);
        }
    }
}