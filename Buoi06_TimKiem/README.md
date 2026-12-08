
 # Buoi06_TimKiem

- Họ tên: Đỗ Văn Linh
- MSV: 12425039
- Lớp: 124251

## Bài đã làm

### Bài tập cuối chương 8

| Bài | Nội dung |
|---|---|
| 1 | Quản lý danh bạ: Nhập tên và số điện thoại của người dùng, tìm tuần tự theo số điện thoại hoặc tên, sắp xếp danh sách theo tên rồi tìm nhị phân theo tên, thêm hoặc xóa người dùng, hiển thị danh sách |
| 2 | Quản lý sinh viên bằng cây nhị phân tìm kiếm (BST): Mỗi sinh viên có mã sinh viên, tên, điểm trung bình, lấy mã sinh viên làm khóa; thêm, tìm kiếm, xóa sinh viên, hiển thị danh sách theo mã sinh viên tăng dần (duyệt LNR) |

### Bài tập cuối sách - Bài 5: CÀI ĐẶT TÌM KIẾM 

| Bài | Nội dung |
|---|---|
| 5 | Tìm kiếm trong dãy số: Nhập dãy số nguyên và giá trị X cần tìm, tìm bằng Linear Search hoặc Binary Search (nếu mảng đã sắp xếp), in ra vị trí tìm thấy hoặc thông báo không tồn tại |
| 6 | Quản lý sinh viên (tìm kiếm + cây nhị phân): Xây dựng lại danh sách sinh viên, in danh sách sinh viên có ĐiểmTB > 7, xây dựng cây nhị phân tìm kiếm (BST) theo MaSV và tìm nhanh sinh viên theo MaSV trong cây |

## Lệnh chạy

### Bài tập cuối chương 8

```bash
dotnet run 1
dotnet run 2
```

### Bài tập cuối sách - Bài 5: CÀI ĐẶT TÌM KIẾM

```bash
dotnet run 3
dotnet run 4
```

## Kết quả chạy

### Bài tập cuối chương 8

### Bài 1 - Quản lý danh bạ

```csharp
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
```

#### Kết quả 

```text
Chọn bài: 1

BÀI 1: QUẢN LÝ DANH BẠ

1. Nhập danh sách người dùng
2. Tìm kiếm tuần tự (theo tên hoặc số điện thoại)
3. Sắp xếp theo tên
4. Tìm kiếm nhị phân (theo tên)
5. Thêm người dùng
6. Xóa người dùng
7. Hiển thị danh sách
0. Quay lại menu chính
Chọn: 1
Nhập số người dùng: 3
Người dùng thứ 1
Tên: Nguyễn Xuân Đạt
Số điện thoại: 0326127877
Người dùng thứ 2
Tên: Trần Nguyên Chương
Số điện thoại: 0327545655
Người dùng thứ 3
Tên: Trần Thị Nhi
Số điện thoại: 0323648645

1. Nhập danh sách người dùng
2. Tìm kiếm tuần tự (theo tên hoặc số điện thoại)
3. Sắp xếp theo tên
4. Tìm kiếm nhị phân (theo tên)
5. Thêm người dùng
6. Xóa người dùng
7. Hiển thị danh sách
0. Quay lại menu chính
Chọn: 2
Nhập tên hoặc số điện thoại cần tìm: Nguyễn Xuân Đạt
Tìm thấy: Nguyễn Xuân Đạt - 0326127877

1. Nhập danh sách người dùng
2. Tìm kiếm tuần tự (theo tên hoặc số điện thoại)
3. Sắp xếp theo tên
4. Tìm kiếm nhị phân (theo tên)
5. Thêm người dùng
6. Xóa người dùng
7. Hiển thị danh sách
0. Quay lại menu chính
Chọn: 3
1. Nguyễn Xuân Đạt - 0326127877
2. Trần Nguyên Chương - 0327545655
3. Trần Thị Nhi - 0323648645

1. Nhập danh sách người dùng
2. Tìm kiếm tuần tự (theo tên hoặc số điện thoại)
3. Sắp xếp theo tên
4. Tìm kiếm nhị phân (theo tên)
5. Thêm người dùng
6. Xóa người dùng
7. Hiển thị danh sách
0. Quay lại menu chính
Chọn: 4
Danh sách sau khi sắp xếp theo tên:
1. Nguyễn Xuân Đạt - 0326127877
2. Trần Nguyên Chương - 0327545655
3. Trần Thị Nhi - 0323648645
Nhập tên cần tìm: Trần Thị Nhi
Tìm thấy: Trần Thị Nhi - 0323648645

1. Nhập danh sách người dùng
2. Tìm kiếm tuần tự (theo tên hoặc số điện thoại)
3. Sắp xếp theo tên
4. Tìm kiếm nhị phân (theo tên)
5. Thêm người dùng
6. Xóa người dùng
7. Hiển thị danh sách
0. Quay lại menu chính
Chọn: 5
Tên: Lò Hào Quang
Số điện thoại: 0241265655
Đã thêm!

1. Nhập danh sách người dùng
2. Tìm kiếm tuần tự (theo tên hoặc số điện thoại)
3. Sắp xếp theo tên
4. Tìm kiếm nhị phân (theo tên)
5. Thêm người dùng
6. Xóa người dùng
7. Hiển thị danh sách
0. Quay lại menu chính
Chọn: 7
1. Nguyễn Xuân Đạt - 0326127877
2. Trần Nguyên Chương - 0327545655
3. Trần Thị Nhi - 0323648645
4. Lò Hào Quang - 0241265655

1. Nhập danh sách người dùng
2. Tìm kiếm tuần tự (theo tên hoặc số điện thoại)
3. Sắp xếp theo tên
4. Tìm kiếm nhị phân (theo tên)
5. Thêm người dùng
6. Xóa người dùng
7. Hiển thị danh sách
0. Quay lại menu chính
Chọn: 6
Nhập số điện thoại cần xóa: 0241265655
Đã xóa!

1. Nhập danh sách người dùng
2. Tìm kiếm tuần tự (theo tên hoặc số điện thoại)
3. Sắp xếp theo tên
4. Tìm kiếm nhị phân (theo tên)
5. Thêm người dùng
6. Xóa người dùng
7. Hiển thị danh sách
0. Quay lại menu chính
Chọn: 7
1. Nguyễn Xuân Đạt - 0326127877
2. Trần Nguyên Chương - 0327545655
3. Trần Thị Nhi - 0323648645

1. Nhập danh sách người dùng
2. Tìm kiếm tuần tự (theo tên hoặc số điện thoại)
3. Sắp xếp theo tên
4. Tìm kiếm nhị phân (theo tên)
5. Thêm người dùng
6. Xóa người dùng
7. Hiển thị danh sách
0. Quay lại menu chính
Chọn: 0
```

### Bài 2 - Quản lý sinh viên bằng cây nhị phân tìm kiếm

```csharp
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
```

#### Kết quả

```text
Chọn bài: 2

BÀI 2: QUẢN LÝ SINH VIÊN BẰNG CÂY NHỊ PHÂN TÌM KIẾM

1. Thêm sinh viên
2. Tìm kiếm sinh viên (theo mã)
3. Xóa sinh viên (theo mã)
4. Hiển thị danh sách (mã sinh viên tăng dần)
0. Quay lại menu chính
Chọn: 1
Mã sinh viên: 12425011
Tên sinh viên: Nguyễn Xuân Đạt
Điểm trung bình: 9.5

1. Thêm sinh viên
2. Tìm kiếm sinh viên (theo mã)
3. Xóa sinh viên (theo mã)
4. Hiển thị danh sách (mã sinh viên tăng dần)
0. Quay lại menu chính
Chọn: 1
Mã sinh viên: 12425012
Tên sinh viên: Nguyễn Viết Đạt
Điểm trung bình: 8.5

1. Thêm sinh viên
2. Tìm kiếm sinh viên (theo mã)
3. Xóa sinh viên (theo mã)
4. Hiển thị danh sách (mã sinh viên tăng dần)
0. Quay lại menu chính
Chọn: 1
Mã sinh viên: 12425013
Tên sinh viên: Ngô Huy Đoàn
Điểm trung bình: 8.5

1. Thêm sinh viên
2. Tìm kiếm sinh viên (theo mã)
3. Xóa sinh viên (theo mã)
4. Hiển thị danh sách (mã sinh viên tăng dần)
0. Quay lại menu chính
Chọn: 1
Mã sinh viên: 12425010
Tên sinh viên: Phạm Tiến Đạt
Điểm trung bình: 9.0

1. Thêm sinh viên
2. Tìm kiếm sinh viên (theo mã)
3. Xóa sinh viên (theo mã)
4. Hiển thị danh sách (mã sinh viên tăng dần)
0. Quay lại menu chính
Chọn: 2
Nhập mã sinh viên cần tìm: 12425011
Tìm thấy: 12425011 | Nguyễn Xuân Đạt | 9.5

1. Thêm sinh viên
2. Tìm kiếm sinh viên (theo mã)
3. Xóa sinh viên (theo mã)
4. Hiển thị danh sách (mã sinh viên tăng dần)
0. Quay lại menu chính
Chọn: 3
Nhập mã sinh viên cần xóa: 12425011
Đã xóa!

1. Thêm sinh viên
2. Tìm kiếm sinh viên (theo mã)
3. Xóa sinh viên (theo mã)
4. Hiển thị danh sách (mã sinh viên tăng dần)
0. Quay lại menu chính
Chọn: 4
12425010 | Phạm Tiến Đạt | 9
12425012 | Nguyễn Viết Đạt | 8.5
12425013 | Ngô Huy Đoàn  | 8.5

1. Thêm sinh viên
2. Tìm kiếm sinh viên (theo mã)
3. Xóa sinh viên (theo mã)
4. Hiển thị danh sách (mã sinh viên tăng dần)
0. Quay lại menu chính
Chọn: 0
```

---

### Bài tập cuối sách - Bài 5: CÀI ĐẶT TÌM KIẾM 

### Bài 5: Tìm kiếm trong dãy số

```csharp
using System;
namespace Buoi06_TimKiem
{
    class Bai5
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
        int LinearSearch(int[] arr, int x)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == x)
                {
                    return i;
                }
            }
            return -1;
        }
        int BinarySearch(int[] arr, int x)
        {
            int trai = 0;
            int phai = arr.Length - 1;
            while (trai <= phai)
            {
                int giua = (trai + phai) / 2;
                if (arr[giua] == x)
                {
                    return giua;
                }
                else if (arr[giua] < x)
                {
                    trai = giua + 1;   
                }
                else
                {
                    phai = giua - 1;   
                }
            }
            return -1;
        }
        bool DaSapXep(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                if (arr[i] > arr[i + 1])
                {
                    return false;
                }
            }
            return true;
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
            Console.WriteLine("BÀI 5: TÌM KIẾM TRONG DÃY SỐ");
            Console.Write("Nhập số phần tử: ");
            int n = int.Parse(Console.ReadLine()!);
            int[] arr = NhapMang(n);
            Console.Write("Nhập giá trị X cần tìm: ");
            int x = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Chọn cách tìm: 1. Linear Search  2. Binary Search");
            Console.Write("Chọn: ");
            int chon = int.Parse(Console.ReadLine()!);
            int viTri;
            if (chon == 1)
            {
                viTri = LinearSearch(arr, x);
            }
            else
            {
                if (!DaSapXep(arr))
                {
                    Array.Sort(arr);
                    Console.WriteLine("Mảng chưa sắp xếp, đã sắp xếp lại thành:");
                    HienThi(arr);
                }
                viTri = BinarySearch(arr, x);
            }
            if (viTri == -1)
            {
                Console.WriteLine("Giá trị " + x + " không tồn tại trong dãy!");
            }
            else
            {
                Console.WriteLine("Tìm thấy " + x + " ở vị trí " + viTri + " (tính từ 0)");
            }
        }
    }
}
```

#### Kết quả

```text
Chọn bài: 3

BÀI 5: TÌM KIẾM TRONG DÃY SỐ
Nhập số phần tử: 5
arr[0] = 5
arr[1] = 2
arr[2] = 9
arr[3] = 1
arr[4] = 7
Nhập giá trị X cần tìm: 7
Chọn cách tìm: 1. Linear Search  2. Binary Search
Chọn: 1
Tìm thấy 7 ở vị trí 4 (tính từ 0)
```

### Bài 6: Quản lý sinh viên (tìm kiếm + cây nhị phân)

```csharp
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
```

#### Kết quả

```text
Chọn bài: 4

BÀI 6: QUẢN LÝ SINH VIÊN (TÌM KIẾM + CÂY NHỊ PHÂN)

1. Nhập danh sách sinh viên
2. In danh sách sinh viên có Điểm TB > 7
3. Xây dựng cây nhị phân tìm kiếm (theo Mã SV)
4. Duyệt cây (in theo Mã SV tăng dần)
5. Tìm sinh viên theo Mã SV trong cây
0. Quay lại menu chính
Chọn: 1
Nhập số sinh viên: 5
Sinh viên thứ 1
Mã sinh viên: 12425011
Tên: Nguyễn Xuân Đạt
Điểm TB: 9.5
Sinh viên thứ 2
Mã sinh viên: 12425013
Tên: Ngô Huy Đoàn
Điểm TB: 8.5
Sinh viên thứ 3
Mã sinh viên: 12425012
Tên: Phạm Tiến Đạt
Điểm TB: 9.0
Sinh viên thứ 4
Mã sinh viên: 12425010
Tên: Nguyễn Viết Đạt
Điểm TB: 8.5
Sinh viên thứ 5
Mã sinh viên: 12425014
Tên: Nguyễn Tiến Đức
Điểm TB: 9.5

1. Nhập danh sách sinh viên
2. In danh sách sinh viên có Điểm TB > 7
3. Xây dựng cây nhị phân tìm kiếm (theo Mã SV)
4. Duyệt cây (in theo Mã SV tăng dần)
5. Tìm sinh viên theo Mã SV trong cây
0. Quay lại menu chính
Chọn: 2
12425011 | Nguyễn Xuân Đạt | 9.5
12425013 | Ngô Huy Đoàn | 8.5
12425012 | Phạm Tiến Đạt | 9
12425010 | Nguyễn Viết Đạt | 8.5
12425014 | Nguyễn Tiến Đức  | 9.5

1. Nhập danh sách sinh viên
2. In danh sách sinh viên có Điểm TB > 7
3. Xây dựng cây nhị phân tìm kiếm (theo Mã SV)
4. Duyệt cây (in theo Mã SV tăng dần)
5. Tìm sinh viên theo Mã SV trong cây
0. Quay lại menu chính
Chọn: 3
Đã xây dựng cây BST từ 5 sinh viên.

1. Nhập danh sách sinh viên
2. In danh sách sinh viên có Điểm TB > 7
3. Xây dựng cây nhị phân tìm kiếm (theo Mã SV)
4. Duyệt cây (in theo Mã SV tăng dần)
5. Tìm sinh viên theo Mã SV trong cây
0. Quay lại menu chính
Chọn: 4
12425010 | Nguyễn Viết Đạt | 8.5
12425011 | Nguyễn Xuân Đạt | 9.5
12425012 | Phạm Tiến Đạt | 9
12425013 | Ngô Huy Đoàn | 8.5
12425014 | Nguyễn Tiến Đức  | 9.5

1. Nhập danh sách sinh viên
2. In danh sách sinh viên có Điểm TB > 7
3. Xây dựng cây nhị phân tìm kiếm (theo Mã SV)
4. Duyệt cây (in theo Mã SV tăng dần)
5. Tìm sinh viên theo Mã SV trong cây
0. Quay lại menu chính
Chọn: 5
Nhập mã sinh viên cần tìm: 12425011
Tìm thấy: 12425011 | Nguyễn Xuân Đạt | 9.5

1. Nhập danh sách sinh viên
2. In danh sách sinh viên có Điểm TB > 7
3. Xây dựng cây nhị phân tìm kiếm (theo Mã SV)
4. Duyệt cây (in theo Mã SV tăng dần)
5. Tìm sinh viên theo Mã SV trong cây
0. Quay lại menu chính
Chọn: 0
```







