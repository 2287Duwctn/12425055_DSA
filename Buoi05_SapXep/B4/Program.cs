using System;

namespace B4
{
    struct SinhVien
    {
        public string maSV;
        public string ten;
        public string ngaySinh;
        public string queQuan;
        public string lop;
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
                Console.Write("ên: "); ds[i].ten = Console.ReadLine()!;
                Console.Write("Ngày sinh: "); ds[i].ngaySinh = Console.ReadLine()!;
                Console.Write("Quê quán: "); ds[i].queQuan = Console.ReadLine()!;
                Console.Write("ớp: "); ds[i].lop = Console.ReadLine()!;
                Console.Write("Điểm TB: "); ds[i].diemTB = float.Parse(Console.ReadLine()!);
            }
        }
        static void XuatDS(SinhVien[] ds, int n)
        {
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"{ds[i].maSV} | {ds[i].ten} | {ds[i].ngaySinh} | {ds[i].queQuan} | {ds[i].lop} | Điểm TB: {ds[i].diemTB:F2}");
            }
        }
        static void HoanDoi(ref SinhVien a, ref SinhVien b)
        {
            SinhVien temp = a;
            a = b;
            b = temp;
        }
        static void SapXepTheoTen(SinhVien[] ds, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[i].ten.CompareTo(ds[j].ten) > 0)
                    {
                        HoanDoi(ref ds[i], ref ds[j]);
                    }
                }
            }
        }
        static void SapXepTheoMaSV(SinhVien[] ds, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[i].maSV.CompareTo(ds[j].maSV) > 0)
                    {
                        HoanDoi(ref ds[i], ref ds[j]);
                    }
                }
            }
        }
        static void SapXepTheoDiemTB(SinhVien[] ds, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[i].diemTB < ds[j].diemTB)
                    {
                        HoanDoi(ref ds[i], ref ds[j]);
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            SinhVien[] ds = new SinhVien[100];
            NhapDS(ds, out int n);

            Console.WriteLine("\n--- DANH SÁCH SINH VIÊN VỪA NHẬP ---");
            XuatDS(ds, n);

            Console.WriteLine("\n--- 1. SẮP XẾP THEO TÊN (ALPHABET) ---");
            SapXepTheoTen(ds, n);
            XuatDS(ds, n);

            Console.WriteLine("\n--- 2. SẮP XẾP THEO MÃ SV (TĂNG DẦN) ---");
            SapXepTheoMaSV(ds, n);
            XuatDS(ds, n);

            Console.WriteLine("\n--- 3. SẮP XẾP THEO ĐIỂM TB (GIẢM DẦN) ---");
            SapXepTheoDiemTB(ds, n);
            XuatDS(ds, n);
        }
    }
}