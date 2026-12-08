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