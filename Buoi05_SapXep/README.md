
 # Buoi05_SapXep

- Họ tên: Đỗ Văn Linh
- MSV: 12425039
- Lớp: 124251

## Bài đã làm

### Bài tập cuối chương 7

| Bài | Nội dung |
|---|---|
| 1 | Sắp xếp điểm trung bình của sinh viên: Nhập danh sách sinh viên gồm mã sinh viên, họ tên, điểm môn 1, môn 2, môn 3; tính điểm trung bình của từng sinh viên và sắp xếp từ cao xuống thấp |
| 2 | Sắp xếp theo họ tên: Nhập danh sách sinh viên và sắp xếp theo họ tên (A đến Z), so sánh hai chuỗi bằng string.CompareTo |

### Bài tập cuối sách - Bài 5: CÀI ĐẶT SẮP XẾP 

| Bài | Nội dung |
|---|---|
| 3 | Sắp xếp dãy số nguyên: Nhập một mảng số nguyên từ bàn phím, sắp xếp mảng theo thứ tự tăng dần bằng Bubble Sort, Insertion Sort hoặc Selection Sort và in kết quả ra màn hình |
| 4 | Quản lý sinh viên (sắp xếp): Xây dựng danh sách sinh viên gồm Mã sinh viên, Tên, Ngày sinh, Quê quán, Lớp, ĐiểmTB; nhập danh sách, hiển thị danh sách và sắp xếp theo Tên (alphabet), MaSV (tăng dần), ĐiểmTB (giảm dần) |

## Lệnh chạy

### Bài tập cuối chương 7

```bash
dotnet run 1
dotnet run 2
```

### Bài tập cuối sách - Bài 5: CÀI ĐẶT SẮP XẾP VÀ TÌM KIẾM

```bash
dotnet run 3
dotnet run 4
```

## Kết quả chạy

### Bài tập cuối chương 7

### Bài 1 - Sắp xếp điểm trung bình

```csharp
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
            Console.WriteLine("=== BÀI 1: SẮP XẾP ĐIỂM TRUNG BÌNH ===");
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
```

#### Kết quả 

```text
Chọn bài: 1

BÀI 1: SẮP XẾP ĐIỂM TRUNG BÌNH
Nhập số sinh viên: 2
Sinh viên thứ 1
Mã sinh viên: 12425011
Họ tên: Nguyễn Xuân Đạt
Điểm môn 1: 10
Điểm môn 2: 9.5
Điểm môn 3: 9.5
Sinh viên thứ 2
Mã sinh viên: 12425012
Họ tên: Phạm Tiến Đạt
Điểm môn 1: 8
Điểm môn 2: 8.5
Điểm môn 3: 6
Danh sách sau khi sắp xếp điểm trung bình từ cao xuống thấp:
12425011 | Nguyễn Xuân Đạt | Điểm TB: 9.67
12425012 | Phạm Tiến Đạt | Điểm TB: 7.50
```

### Bài 2 - Sắp xếp theo họ tên

```csharp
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
```

#### Kết quả

```text
Chọn bài: 2

BÀI 2: SẮP XẾP THEO HỌ TÊN
Nhập số sinh viên: 2
Sinh viên thứ 1
Mã sinh viên: 12425011
Họ tên: Nguyễn Xuân Đạt
Sinh viên thứ 2
Mã sinh viên: 12425012
Họ tên: Phạm Tiến Đạt
Danh sách sau khi sắp xếp theo họ tên:
12425011 | Nguyễn Xuân Đạt
12425012 | Phạm Tiến Đạt
```

---

### Bài tập cuối sách - Bài 5: CÀI ĐẶT SẮP XẾP 

### Bài 3 - Sắp xếp dãy số nguyên

```csharp
using System;
namespace SapXepTimKiem
{
    class Bai3
    {
        int[] NhapMang(int n)
        {
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("arr[" + i + "] = ");
                arr[i] = int.Parse(Console.ReadLine()!);
            }
            return arr;
        }
        void BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int tam = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = tam;
                    }
                }
            }
        }
        void InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int x = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > x)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = x;
            }
        }
        void SelectionSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int vtMin = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[vtMin])
                    {
                        vtMin = j;
                    }
                }
                int tam = arr[i];
                arr[i] = arr[vtMin];
                arr[vtMin] = tam;
            }
        }
        void HienThi(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
        }
        public void Chay()
        {
            Console.WriteLine("BÀI 3: SẮP XẾP DÃY SỐ NGUYÊN");
            Console.Write("Nhập số phần tử: ");
            int n = int.Parse(Console.ReadLine()!);
            int[] arr = NhapMang(n);
            Console.WriteLine("Chọn thuật toán: 1. Bubble Sort  2. Insertion Sort  3. Selection Sort");
            Console.Write("Chọn: ");
            int chon = int.Parse(Console.ReadLine()!);
            if (chon == 1) BubbleSort(arr);
            else if (chon == 2) InsertionSort(arr);
            else SelectionSort(arr);
            Console.WriteLine("Mảng sau khi sắp xếp:");
            HienThi(arr);
        }
    }
}
```

#### Kết quả

```text
Chọn bài: 3

BÀI 3: SẮP XẾP DÃY SỐ NGUYÊN
Nhập số phần tử: 5
arr[0] = 5
arr[1] = 2
arr[2] = 9
arr[3] = 1
arr[4] = 7
Chọn thuật toán: 1. Bubble Sort  2. Insertion Sort  3. Selection Sort
Chọn: 1
Mảng sau khi sắp xếp:
1 2 5 7 9
```

### Bài 4 - Quản lý sinh viên

```csharp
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
```

#### Kết quả

```text
Chọn bài: 4

BÀI 4: QUẢN LÝ SINH VIÊN

1. Nhập danh sách sinh viên
2. Hiển thị danh sách
3. Sắp xếp theo Tên (alphabet)
4. Sắp xếp theo Mã SV (tăng dần)
5. Sắp xếp theo Điểm TB (giảm dần)
0. Quay lại menu chính
Chọn: 1
Nhập số sinh viên: 3
Sinh viên thứ 1
Mã sinh viên: 12425010
Tên: Nguyễn Viết Đạt
Ngày sinh: 12/03/2007
Quê quán: Hưng Yên
Lớp: 124251
Điểm TB: 8.5
Sinh viên thứ 2
Mã sinh viên: 12425011
Tên: Nguyễn Xuân Đạt
Ngày sinh: 17/06/2007
Quê quán: Hà Nội
Lớp: 124251
Điểm TB: 9.0
Sinh viên thứ 3
Mã sinh viên: 12425012
Tên: Phạm Tiến Đạt
Ngày sinh: 14/05/2007
Quê quán: Hưng Yên
Lớp: 124251
Điểm TB: 9.0

1. Nhập danh sách sinh viên
2. Hiển thị danh sách
3. Sắp xếp theo Tên (alphabet)
4. Sắp xếp theo Mã SV (tăng dần)
5. Sắp xếp theo Điểm TB (giảm dần)
0. Quay lại menu chính
Chọn: 2
12425010 | Nguyễn Viết Đạt | 12/03/2007 | Hưng Yên  | 124251 | 8.5
12425011 | Nguyễn Xuân Đạt | 17/06/2007 | Hà Nội | 124251 | 9
12425012 | Phạm Tiến Đạt | 14/05/2007 | Hưng Yên | 124251 | 9

1. Nhập danh sách sinh viên
2. Hiển thị danh sách
3. Sắp xếp theo Tên (alphabet)
4. Sắp xếp theo Mã SV (tăng dần)
5. Sắp xếp theo Điểm TB (giảm dần)
0. Quay lại menu chính
Chọn: 3
12425010 | Nguyễn Viết Đạt | 12/03/2007 | Hưng Yên  | 124251 | 8.5
12425011 | Nguyễn Xuân Đạt | 17/06/2007 | Hà Nội | 124251 | 9
12425012 | Phạm Tiến Đạt | 14/05/2007 | Hưng Yên | 124251 | 9

1. Nhập danh sách sinh viên
2. Hiển thị danh sách
3. Sắp xếp theo Tên (alphabet)
4. Sắp xếp theo Mã SV (tăng dần)
5. Sắp xếp theo Điểm TB (giảm dần)
0. Quay lại menu chính
Chọn: 4
12425010 | Nguyễn Viết Đạt | 12/03/2007 | Hưng Yên  | 124251 | 8.5
12425011 | Nguyễn Xuân Đạt | 17/06/2007 | Hà Nội | 124251 | 9
12425012 | Phạm Tiến Đạt | 14/05/2007 | Hưng Yên | 124251 | 9

1. Nhập danh sách sinh viên
2. Hiển thị danh sách
3. Sắp xếp theo Tên (alphabet)
4. Sắp xếp theo Mã SV (tăng dần)
5. Sắp xếp theo Điểm TB (giảm dần)
0. Quay lại menu chính
Chọn: 5
12425011 | Nguyễn Xuân Đạt | 17/06/2007 | Hà Nội | 124251 | 9
12425012 | Phạm Tiến Đạt | 14/05/2007 | Hưng Yên | 124251 | 9
12425010 | Nguyễn Viết Đạt | 12/03/2007 | Hưng Yên  | 124251 | 8.5
```







