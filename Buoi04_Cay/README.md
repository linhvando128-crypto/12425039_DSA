# Buoi04_CayNhiPhan

- Họ tên: Đỗ Văn Linh
- MSV: 12425039
- Lớp: 124251
## Bài đã làm

### bài tập chương (4.3. Bài tập thực hành)

| Bài | Nội dung |
|---|---|
| 3 | Đếm số nút trên cây nhị phân |
| 4 | Hiển thị giá trị các nút theo các thứ tự duyệt NLR, LNR, LRN |
| 5 | Tính tổng giá trị các nút |
| 6 | In ra các giá trị chẵn theo NLR, giữ nguyên cấu trúc cây, không dùng mảng tạm |
| 7 | Đếm số nút có giá trị chẵn |
| 8 | Hiển thị các giá trị nằm trên cây con trái của gốc |

### bài tập cuối sách (6.7.2. Bài tập áp dụng)

| Bài | Nội dung |
|---|---|
| 1 | Đếm số nút trên cây nhị phân |
| 2 | Tính tổng giá trị các nút trên cây nhị phân |
| 3 | Hiển thị giá trị các nút trên cây nhị phân |
| 4 | Hiển thị giá trị các nút có giá trị chẵn |
| 5 | Đếm giá trị các nút có giá trị chẵn |
| 6 | Đếm số con của một nút trên cây nhị phân |
| 7 | Hiển thị giá trị các nút trên cây con trái của cây nhị phân |
| 8 | Duyệt cây nhị phân theo các thứ tự NLR, LNR, LRN |

## Lệnh chạy

Chương trình có menu chọn bài, chạy bằng `dotnet run --project Buoi04_CayNhiPhan` rồi nhập số thứ tự bài (0 để thoát). Mỗi bài cho chọn cách tạo cây (1: cây mẫu, 2: cây ngẫu nhiên, 3: nhập từ bàn phím). Sau mỗi bài, nhấn phím bất kỳ để quay lại menu.

### bài tập chương

```bash
dotnet run   # nhập 1  -> Bài 3
dotnet run   # nhập 2  -> Bài 4
dotnet run   # nhập 3  -> Bài 5
dotnet run   # nhập 4  -> Bài 6
dotnet run   # nhập 5  -> Bài 7
dotnet run   # nhập 6  -> Bài 8
```

### bài tập cuối sách

```bash
dotnet run   # nhập 7  -> Bài 1
dotnet run   # nhập 8  -> Bài 2
dotnet run   # nhập 9  -> Bài 3
dotnet run   # nhập 10  -> Bài 4
dotnet run   # nhập 11  -> Bài 5
dotnet run   # nhập 12  -> Bài 6
dotnet run   # nhập 13  -> Bài 7
dotnet run   # nhập 14  -> Bài 8
```

## Cây mẫu dùng cho phần kết quả

```text
           50
        /      \
      30        70
     /  \      /  \
   20    40  60    80
  /  \     \
 10  25    45
```

Cây mẫu được tạo bằng cách chèn lần lượt: 50, 30, 70, 20, 40, 60, 80, 10, 25, 45 vào cây nhị phân tìm kiếm.

## Kết quả chạy

### Lớp dùng chung (Node, TraversalSearch, TaoCay)

```csharp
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
```

### bài tập chương

### bài3

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai03
    {
        // Count(T) = 0 nếu T rỗng, ngược lại 1 + Count(left) + Count(right)
        static int Count(Node? T)
        {
            if (T == null) return 0;
            return Count(T.left) + Count(T.right) + 1;
        }

        public static void Run()
        {
            Console.WriteLine("== ĐẾM SỐ NÚT TRÊN CÂY NHỊ PHÂN ==");
            Node? T = TaoCay.ChonCach();
            Console.WriteLine("Số nút trên cây = " + Count(T));
        }
    }
}
```

#### kết quả

```text
Chọn: 1

== ĐẾM SỐ NÚT TRÊN CÂY NHỊ PHÂN ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Số nút trên cây = 10
```

### bài4

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai04
    {
        // Hiển thị các nút theo từng thứ tự duyệt
        static void InTheoCacThuTu(Node? T)
        {
            Console.Write("NLR (Pre-order) : ");
            TraversalSearch.Preorder(T);
            Console.WriteLine();

            Console.Write("LNR (In-order)  : ");
            TraversalSearch.Inorder(T);
            Console.WriteLine();

            Console.Write("LRN (Post-order): ");
            TraversalSearch.Postorder(T);
            Console.WriteLine();
        }

        public static void Run()
        {
            Console.WriteLine("== HIỂN THỊ GIÁ TRỊ CÁC NÚT THEO CÁC THỨ TỰ DUYỆT ==");
            Node? T = TaoCay.ChonCach();
            if (T == null)
            {
                Console.WriteLine("Cây rỗng, không có gì để duyệt.");
                return;
            }
            InTheoCacThuTu(T);
        }
    }
}
```

#### kết quả

```text
Chọn: 2

== HIỂN THỊ GIÁ TRỊ CÁC NÚT THEO CÁC THỨ TỰ DUYỆT ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
NLR (Pre-order) : 50 30 20 10 25 40 45 70 60 80 
LNR (In-order)  : 10 20 25 30 40 45 50 60 70 80 
LRN (Post-order): 10 25 20 45 40 30 60 80 70 50 
```

### bài5

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai05
    {
        // Sum(T) = 0 nếu T rỗng, ngược lại T.info + Sum(left) + Sum(right)
        static long Sum(Node? T)
        {
            if (T == null) return 0;
            return T.info + Sum(T.left) + Sum(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== TÍNH TỔNG GIÁ TRỊ CÁC NÚT ==");
            Node? T = TaoCay.ChonCach();
            Console.WriteLine("Tổng giá trị các nút = " + Sum(T));
        }
    }
}
```

#### kết quả

```text
Chọn: 3

== TÍNH TỔNG GIÁ TRỊ CÁC NÚT ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Tổng giá trị các nút = 430
```

### bài6

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai06
    {
        // In các nút có info chẵn theo NLR, không dùng mảng tạm
        static void PrintEven(Node? T)
        {
            if (T == null) return;
            if (T.info % 2 == 0)
                Console.Write(T.info + " ");
            PrintEven(T.left);
            PrintEven(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== IN RA CÁC GIÁ TRỊ CHẴN (THEO NLR) ==");
            Node? T = TaoCay.ChonCach();
            Console.Write("Các giá trị chẵn: ");
            PrintEven(T);
            Console.WriteLine();
        }
    }
}
```

#### kết quả

```text
Chọn: 4

== IN RA CÁC GIÁ TRỊ CHẴN (THEO NLR) ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Các giá trị chẵn: 50 30 20 10 40 70 60 80 
```

### bài7

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai07
    {
        // Cây rỗng: 0. Ngược lại: (info chẵn ? 1 : 0) + đếm bên trái + đếm bên phải
        static int CountEven(Node? T)
        {
            if (T == null) return 0;
            return ((T.info % 2 == 0) ? 1 : 0) + CountEven(T.left) + CountEven(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== ĐẾM SỐ NÚT CÓ GIÁ TRỊ CHẴN ==");
            Node? T = TaoCay.ChonCach();
            Console.WriteLine("Số nút có giá trị chẵn = " + CountEven(T));
        }
    }
}
```

#### kết quả

```text
Chọn: 5

== ĐẾM SỐ NÚT CÓ GIÁ TRỊ CHẴN ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Số nút có giá trị chẵn = 8
```

### bài8

```csharp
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
```

#### kết quả

```text
Chọn: 6

== HIỂN THỊ CÁC GIÁ TRỊ NẰM TRÊN CÂY CON TRÁI CỦA GỐC ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Cây con trái (LNR): 10 20 25 30 40 45 
```

### bài tập cuối sách

### bài1

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai1
    {
        public static int DemNut(Node? T)
        {
            if (T == null) return 0;
            return 1 + DemNut(T.left) + DemNut(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== ĐẾM SỐ NÚT TRÊN CÂY NHỊ PHÂN ==");
            Node? T = TaoCay.ChonCach();
            Console.WriteLine("Số nút trên cây = " + DemNut(T));
        }
    }
}
```

#### kết quả

```text
Chọn: 7

== ĐẾM SỐ NÚT TRÊN CÂY NHỊ PHÂN ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Số nút trên cây = 10
```

### bài2

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai2
    {
        public static long TinhTong(Node? T)
        {
            if (T == null) return 0;
            return T.info + TinhTong(T.left) + TinhTong(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== TÍNH TỔNG GIÁ TRỊ CÁC NÚT TRÊN CÂY NHỊ PHÂN ==");
            Node? T = TaoCay.ChonCach();
            Console.WriteLine("Tổng giá trị các nút = " + TinhTong(T));
        }
    }
}
```

#### kết quả

```text
Chọn: 8

== TÍNH TỔNG GIÁ TRỊ CÁC NÚT TRÊN CÂY NHỊ PHÂN ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Tổng giá trị các nút = 430
```

### bài3

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai3
    {
        public static void HienThi(Node? T)
        {
            if (T == null) return;
            HienThi(T.left);                    // duyệt LNR
            Console.Write(T.info + " ");
            HienThi(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== HIỂN THỊ GIÁ TRỊ CÁC NÚT TRÊN CÂY NHỊ PHÂN ==");
            Node? T = TaoCay.ChonCach();
            if (T == null)
            {
                Console.WriteLine("Cây rỗng.");
                return;
            }
            Console.Write("Các nút trên cây: ");
            HienThi(T);
            Console.WriteLine();
        }
    }
}
```

#### kết quả

```text
Chọn: 9

== HIỂN THỊ GIÁ TRỊ CÁC NÚT TRÊN CÂY NHỊ PHÂN ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Các nút trên cây: 10 20 25 30 40 45 50 60 70 80 
```

### bài4

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai4
    {
        public static void HienThiChan(Node? T)
        {
            if (T == null) return;
            HienThiChan(T.left);
            if (T.info % 2 == 0)
                Console.Write(T.info + " ");
            HienThiChan(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== HIỂN THỊ GIÁ TRỊ CÁC NÚT CÓ GIÁ TRỊ CHẴN ==");
            Node? T = TaoCay.ChonCach();
            Console.Write("Các nút có giá trị chẵn: ");
            HienThiChan(T);
            Console.WriteLine();
        }
    }
}
```

#### kết quả

```text
Chọn: 10

== HIỂN THỊ GIÁ TRỊ CÁC NÚT CÓ GIÁ TRỊ CHẴN ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Các nút có giá trị chẵn: 10 20 30 40 50 60 70 80 
```

### bài5

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai5
    {
        public static int DemChan(Node? T)
        {
            if (T == null) return 0;
            int dem = (T.info % 2 == 0) ? 1 : 0;
            return dem + DemChan(T.left) + DemChan(T.right);
        }

        public static void Run()
        {
            Console.WriteLine("== ĐẾM GIÁ TRỊ CÁC NÚT CÓ GIÁ TRỊ CHẴN ==");
            Node? T = TaoCay.ChonCach();
            Console.WriteLine("Số nút có giá trị chẵn = " + DemChan(T));
        }
    }
}
```

#### kết quả

```text
Chọn: 11

== ĐẾM GIÁ TRỊ CÁC NÚT CÓ GIÁ TRỊ CHẴN ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Số nút có giá trị chẵn = 8
```

### bài6

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai6
    {
        // Tìm nút có giá trị x trên cây nhị phân tìm kiếm
        static Node? Tim(Node? T, int x)
        {
            if (T == null) return null;
            if (x == T.info) return T;
            if (x < T.info) return Tim(T.left, x);
            return Tim(T.right, x);
        }

        // Số con của một nút: 0, 1 hoặc 2
        public static int DemSoCon(Node p)
        {
            int dem = 0;
            if (p.left != null) dem++;
            if (p.right != null) dem++;
            return dem;
        }

        public static void Run()
        {
            Console.WriteLine("== ĐẾM SỐ CON CỦA MỘT NÚT TRÊN CÂY NHỊ PHÂN ==");
            Node? T = TaoCay.ChonCach();
            if (T == null)
            {
                Console.WriteLine("Cây rỗng.");
                return;
            }

            Console.Write("Nhập giá trị của nút cần đếm số con: ");
            if (!int.TryParse(Console.ReadLine(), out int x))
            {
                Console.WriteLine("Giá trị không hợp lệ!");
                return;
            }

            Node? p = Tim(T, x);
            if (p == null)
                Console.WriteLine("Không tìm thấy nút có giá trị " + x + " trên cây.");
            else
                Console.WriteLine($"Nút {x} có {DemSoCon(p)} con " +
                    $"(con trái: {(p.left != null ? p.left.info.ToString() : "không")}, " +
                    $"con phải: {(p.right != null ? p.right.info.ToString() : "không")}).");
        }
    }
}
```

#### kết quả

```text
Chọn: 12

== ĐẾM SỐ CON CỦA MỘT NÚT TRÊN CÂY NHỊ PHÂN ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Nhập giá trị của nút cần đếm số con: 30
Nút 30 có 2 con (con trái: 20, con phải: 40).

Chọn: 12

== ĐẾM SỐ CON CỦA MỘT NÚT TRÊN CÂY NHỊ PHÂN ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Nhập giá trị của nút cần đếm số con: 40
Nút 40 có 1 con (con trái: không, con phải: 45).

Chọn: 12

== ĐẾM SỐ CON CỦA MỘT NÚT TRÊN CÂY NHỊ PHÂN ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Nhập giá trị của nút cần đếm số con: 10
Nút 10 có 0 con (con trái: không, con phải: không).

Chọn: 12

== ĐẾM SỐ CON CỦA MỘT NÚT TRÊN CÂY NHỊ PHÂN ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Nhập giá trị của nút cần đếm số con: 99
Không tìm thấy nút có giá trị 99 trên cây.
```

### bài7

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai7
    {
        public static void Run()
        {
            Console.WriteLine("== HIỂN THỊ GIÁ TRỊ CÁC NÚT TRÊN CÂY CON TRÁI CỦA CÂY NHỊ PHÂN ==");
            Node? T = TaoCay.ChonCach();
            if (T == null || T.left == null)
            {
                Console.WriteLine("Cây rỗng hoặc gốc không có cây con trái.");
                return;
            }
            Console.Write("Các nút trên cây con trái: ");
            TraversalSearch.Inorder(T.left);
            Console.WriteLine();
        }
    }
}
```

#### kết quả

```text
Chọn: 13

== HIỂN THỊ GIÁ TRỊ CÁC NÚT TRÊN CÂY CON TRÁI CỦA CÂY NHỊ PHÂN ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
Các nút trên cây con trái: 10 20 25 30 40 45 
```

### bài8

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace BTTH04
{
    class Bai8
    {
        public static void Run()
        {
            Console.WriteLine("== DUYỆT CÂY NHỊ PHÂN THEO CÁC THỨ TỰ ==");
            Node? T = TaoCay.ChonCach();
            if (T == null)
            {
                Console.WriteLine("Cây rỗng, không có gì để duyệt.");
                return;
            }

            Console.Write("NLR (Pre-order) : ");
            TraversalSearch.Preorder(T);
            Console.WriteLine();

            Console.Write("LNR (In-order)  : ");
            TraversalSearch.Inorder(T);
            Console.WriteLine();

            Console.Write("LRN (Post-order): ");
            TraversalSearch.Postorder(T);
            Console.WriteLine();
        }
    }
}
```

#### kết quả

```text
Chọn: 14

== DUYỆT CÂY NHỊ PHÂN THEO CÁC THỨ TỰ ==
Chọn cách tạo cây:
  1. Cây mẫu
  2. Cây ngẫu nhiên
  3. Nhập từ bàn phím
Chọn: 1
Cây (LNR): 10 20 25 30 40 45 50 60 70 80 
NLR (Pre-order) : 50 30 20 10 25 40 45 70 60 80 
LNR (In-order)  : 10 20 25 30 40 45 50 60 70 80 
LRN (Post-order): 10 25 20 45 40 30 60 80 70 50 
```

