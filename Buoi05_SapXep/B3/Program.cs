using System;

namespace B3
{
    class Program
    {
        static void NhapMang(int[] arr, out int n)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Nhập số lượng phần tử: ");
            n = int.Parse(Console.ReadLine()!);
            for (int i = 0; i < n; i++)
            {
                Console.Write($"arr[{i}] = ");
                arr[i] = int.Parse(Console.ReadLine()!);
            }
        }
        static void XuatMang(int[] arr, int n)
        {
            for (int i = 0; i < n; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
        }
        static void BubbleSort(int[] arr, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            int[] arr = new int[100];
            NhapMang(arr, out int n);

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("\nMảng trước khi sắp xếp:");
            XuatMang(arr, n);

            BubbleSort(arr, n);

            Console.WriteLine("Mảng sau khi sắp xếp tăng dần (Bubble Sort):");
            XuatMang(arr, n);
        }
    }
}