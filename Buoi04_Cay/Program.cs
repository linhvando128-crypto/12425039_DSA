using System;
using System.Text;

namespace BTTH04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n============ BUỔI 04: CÂY NHỊ PHÂN ============");
                Console.WriteLine("1.  Bài 3  - Đếm số nút trên cây nhị phân");
                Console.WriteLine("2.  Bài 4  - Hiển thị giá trị các nút theo các thứ tự duyệt (NLR, LNR, LRN)");
                Console.WriteLine("3.  Bài 5  - Tính tổng giá trị các nút");
                Console.WriteLine("4.  Bài 6  - In ra các giá trị chẵn (theo NLR)");
                Console.WriteLine("5.  Bài 7  - Đếm số nút có giá trị chẵn");
                Console.WriteLine("6.  Bài 8  - Hiển thị các giá trị nằm trên cây con trái của gốc");
                Console.WriteLine("--- Bài tập cuối sách ---");
                Console.WriteLine("7.  Bài 1  - Đếm số nút trên cây nhị phân");
                Console.WriteLine("8.  Bài 2  - Tính tổng giá trị các nút trên cây nhị phân");
                Console.WriteLine("9.  Bài 3  - Hiển thị giá trị các nút trên cây nhị phân");
                Console.WriteLine("10. Bài 4  - Hiển thị giá trị các nút có giá trị chẵn");
                Console.WriteLine("11. Bài 5  - Đếm giá trị các nút có giá trị chẵn");
                Console.WriteLine("12. Bài 6  - Đếm số con của một nút");
                Console.WriteLine("13. Bài 7  - Hiển thị giá trị các nút trên cây con trái");
                Console.WriteLine("14. Bài 8  - Duyệt cây nhị phân theo các thứ tự");
                Console.WriteLine("0.  Thoát");
                Console.Write("Chọn: ");

                string chon = (Console.ReadLine() ?? "").Trim();

                switch (chon)
                {
                    case "1": Bai03.Run(); break;
                    case "2": Bai04.Run(); break;
                    case "3": Bai05.Run(); break;
                    case "4": Bai06.Run(); break;
                    case "5": Bai07.Run(); break;
                    case "6": Bai08.Run(); break;
                    case "7": Bai1.Run(); break;
                    case "8": Bai2.Run(); break;
                    case "9": Bai3.Run(); break;
                    case "10": Bai4.Run(); break;
                    case "11": Bai5.Run(); break;
                    case "12": Bai6.Run(); break;
                    case "13": Bai7.Run(); break;
                    case "14": Bai8.Run(); break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }

                Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
                Console.ReadKey(true);
                Console.Clear();
            }
        }
    }
}
