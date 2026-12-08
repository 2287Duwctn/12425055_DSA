using System;

namespace B2
{
    struct SinhVien
    {
        public string maSV;
        public string hoTen;
        public float diem1, diem2, diem3;
        public float diemTB;
    }
    class Program
    {
        static void NhapDS(SinhVien[] ds, out int n)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Nhập số lượng sinh viên: ");
            n = int.Parse(Console.ReadLine()!);
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nSinh viên thứ {i + 1}:");
                Console.Write("Mã SV: "); ds[i].maSV = Console.ReadLine()!;
                Console.Write("Họ tên: "); ds[i].hoTen = Console.ReadLine()!;
                Console.Write("Điểm môn 1: "); ds[i].diem1 = float.Parse(Console.ReadLine()!);
                Console.Write("Điểm môn 2: "); ds[i].diem2 = float.Parse(Console.ReadLine()!);
                Console.Write("Điểm môn 3: "); ds[i].diem3 = float.Parse(Console.ReadLine()!);
                ds[i].diemTB = (ds[i].diem1 + ds[i].diem2 + ds[i].diem3) / 3.0f;
            }
        }
        static void XuatDS(SinhVien[] ds, int n)
        {
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"{ds[i].maSV} | {ds[i].hoTen} | Điểm TB: {ds[i].diemTB:F2}");
            }
        }
        static void SapXepTheoHoTen(SinhVien[] ds, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (ds[j].hoTen.CompareTo(ds[j + 1].hoTen) > 0)
                    {
                        SinhVien temp = ds[j];
                        ds[j] = ds[j + 1];
                        ds[j + 1] = temp;
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            SinhVien[] ds = new SinhVien[100];
            NhapDS(ds, out int n);
            SapXepTheoHoTen(ds, n);
            Console.WriteLine("\n--- DANH SÁCH SAU KHI SẮP XẾP THEO HO TÊN ---");
            XuatDS(ds, n);
        }
    }
}