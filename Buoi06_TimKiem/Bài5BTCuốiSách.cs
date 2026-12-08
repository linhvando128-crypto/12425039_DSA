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