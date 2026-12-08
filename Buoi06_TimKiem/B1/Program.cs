DanhBa[] ds = new DanhBa[100];
int n = 0;

void NhapDS()
{
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    Console.Write("Nhập số lượng người dùng: ");
    n = int.Parse(Console.ReadLine()!);
    for (int i = 0; i < n; i++)
    {
        Console.Write($"Ten [{i + 1}]: "); ds[i].ten = Console.ReadLine()!;
        Console.Write($"SDT [{i + 1}]: "); ds[i].sdt = Console.ReadLine()!;
    }
}
void HienThi()
{
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    Console.WriteLine("\n--- DANH BẠ ---");
    for (int i = 0; i < n; i++)
        Console.WriteLine($"{ds[i].ten} - {ds[i].sdt}");
}
void TimTuanTu(string tuKhoa)
{
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    bool thay = false;
    for (int i = 0; i < n; i++)
    {
        if (ds[i].ten == tuKhoa || ds[i].sdt == tuKhoa)
        {
            Console.WriteLine($"[Tuần tự] Tìm thấy: {ds[i].ten} - {ds[i].sdt} (vị trí {i})");
            thay = true;
        }
    }
    if (!thay) Console.WriteLine("[Tuần tự] Không tìm thấy!");
}
void SapXepTheoTen()
{
    for (int i = 0; i < n - 1; i++)
    {
        for (int j = i + 1; j < n; j++)
        {
            if (ds[i].ten.CompareTo(ds[j].ten) > 0)
            {
                DanhBa temp = ds[i];
                ds[i] = ds[j];
                ds[j] = temp;
            }
        }
    }
}
void TimNhiPhan(string tenCanTim)
{
    SapXepTheoTen();
    int left = 0, right = n - 1;
    while (left <= right)
    {
        int mid = (left + right) / 2;
        int cmp = ds[mid].ten.CompareTo(tenCanTim);
        if (cmp == 0)
        {
            Console.WriteLine($"[Nhị phân] Tìm thấy: {ds[mid].ten} - {ds[mid].sdt} (vị trí {mid} sau khi sắp xếp)");
            return;
        }
        if (cmp < 0) left = mid + 1;
        else right = mid - 1;
    }
    Console.WriteLine("[Nhị phân] Không tìm thấy!");
}
void ThemNguoiDung(string ten, string sdt)
{
    ds[n].ten = ten;
    ds[n].sdt = sdt;
    n++;
}
void XoaNguoiDung(string tenXoa)
{
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    for (int i = 0; i < n; i++)
    {
        if (ds[i].ten == tenXoa)
        {
            for (int j = i; j < n - 1; j++) ds[j] = ds[j + 1];
            n--;
            Console.WriteLine($"Đã xóa {tenXoa}");
            return;
        }
    }
    Console.WriteLine("Không tìm thấy tên để xóa!");
}
NhapDS();
HienThi();
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Write("\nNhập tên hoặc SDT tìm tuần tự: ");
TimTuanTu(Console.ReadLine()!);

Console.Write("\nNhập tên tìm nhị phân: ");
TimNhiPhan(Console.ReadLine()!);

Console.WriteLine("\n--- THEM MOI ---");
Console.Write("Nhập tên mới: "); string tenMoi = Console.ReadLine()!;
Console.Write("Nhập SDT mới: "); string sdtMoi = Console.ReadLine()!;
ThemNguoiDung(tenMoi, sdtMoi);
HienThi();

Console.Write("\nNhập tên muốn xóa: ");
XoaNguoiDung(Console.ReadLine()!);
HienThi();
struct DanhBa
{
    public string ten;
    public string sdt;
}