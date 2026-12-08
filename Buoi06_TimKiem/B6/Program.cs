Node? root = null;

Node Insert(Node? r, SinhVien sv)
{
    if (r == null) return new Node(sv);
    if (sv.maSV.CompareTo(r.data.maSV) < 0) r.left = Insert(r.left, sv);
    else if (sv.maSV.CompareTo(r.data.maSV) > 0) r.right = Insert(r.right, sv);
    return r;
}
void InDiemTren7(Node? r)
{
    if (r == null) return;
    InDiemTren7(r.left);
    if (r.data.diemTB > 7.0f)
        Console.WriteLine($"{r.data.maSV} | {r.data.hoTen} | Diem TB: {r.data.diemTB}");
    InDiemTren7(r.right);
}
Node? Search(Node? r, string maSV)
{
    if (r == null || r.data.maSV == maSV) return r;
    if (maSV.CompareTo(r.data.maSV) < 0) return Search(r.left, maSV);
    return Search(r.right, maSV);
}
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Write("Nhập số lượng sinh viên: ");
int n = int.Parse(Console.ReadLine()!);
SinhVien[] ds = new SinhVien[n];

for (int i = 0; i < n; i++)
{
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    Console.Write($"Mã SV [{i + 1}]: "); ds[i].maSV = Console.ReadLine()!;
    Console.Write($"Họ tên [{i + 1}]: "); ds[i].hoTen = Console.ReadLine()!;
    Console.Write($"Điểm TB [{i + 1}]: "); ds[i].diemTB = float.Parse(Console.ReadLine()!);
    root = Insert(root, ds[i]);
}
Console.WriteLine("\n--- SINH VIÊN CÓ ĐIỂM TB > 7 ---");
InDiemTren7(root);

Console.Write("\nNhập Mã SV cần tìm nhanh trong cây: ");
Node? kq = Search(root, Console.ReadLine()!);
Console.WriteLine(kq != null ? $"Tìm thấy: {kq.data.maSV} - {kq.data.hoTen} - Điểm TB: {kq.data.diemTB}" : "Không tìm thấy!");
struct SinhVien
{
    public string maSV;
    public string hoTen;
    public float diemTB;
}
class Node(SinhVien sv)
{
    public SinhVien data = sv;
    public Node? left = null;
    public Node? right = null;
}