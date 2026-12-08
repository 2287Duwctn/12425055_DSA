Node? root = null;

Node Insert(Node? r, SinhVien sv)
{
    if (r == null) return new Node(sv);
    if (sv.maSV.CompareTo(r.data.maSV) < 0) r.left = Insert(r.left, sv);
    else if (sv.maSV.CompareTo(r.data.maSV) > 0) r.right = Insert(r.right, sv);
    return r;
}
Node? Search(Node? r, string maSV)
{
    if (r == null || r.data.maSV == maSV) return r;
    if (maSV.CompareTo(r.data.maSV) < 0) return Search(r.left, maSV);
    return Search(r.right, maSV);
}
Node FindMin(Node r)
{
    while (r.left != null) r = r.left;
    return r;
}
Node? Delete(Node? r, string maSV)
{
    if (r == null) return null;
    if (maSV.CompareTo(r.data.maSV) < 0) r.left = Delete(r.left, maSV);
    else if (maSV.CompareTo(r.data.maSV) > 0) r.right = Delete(r.right, maSV);
    else
    {
        if (r.left == null) return r.right;
        if (r.right == null) return r.left;
        Node temp = FindMin(r.right);
        r.data = temp.data;
        r.right = Delete(r.right, temp.data.maSV);
    }
    return r;
}
void InOrder(Node? r)
{
    if (r == null) return;
    InOrder(r.left);
    Console.WriteLine($"{r.data.maSV} | {r.data.hoTen} | Diem TB: {r.data.diemTB}");
    InOrder(r.right);
}
Console.Write("Nhap so luong sinh vien: ");
int n = int.Parse(Console.ReadLine()!);
for (int i = 0; i < n; i++)
{
    SinhVien sv;
    Console.Write($"Ma SV [{i + 1}]: "); sv.maSV = Console.ReadLine()!;
    Console.Write($"Ho ten [{i + 1}]: "); sv.hoTen = Console.ReadLine()!;
    Console.Write($"Diem TB [{i + 1}]: "); sv.diemTB = float.Parse(Console.ReadLine()!);
    root = Insert(root, sv);
}
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("\n--- DANH SÁCH SINH VIÊN TĂNG DẦN THEO MÃ SV ---");
InOrder(root);

Console.Write("\nNhập Mã SV cần tìm: ");
Node? kq = Search(root, Console.ReadLine()!);
Console.WriteLine(kq != null ? $"Tìm thấy: {kq.data.hoTen} - Điểm TB: {kq.data.diemTB}" : "Không tìm thấy!");

Console.Write("\nNhập Mã SV cần xóa: ");
root = Delete(root, Console.ReadLine()!);
Console.WriteLine("--- DANH SÁCH SAU KHI XÓA ---");
InOrder(root);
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