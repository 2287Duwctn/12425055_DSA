Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Write("Nhập số phần tử: ");
int n = int.Parse(Console.ReadLine()!);
int[] arr = new int[n];

for (int i = 0; i < n; i++)
{
    Console.Write($"arr[{i}] = ");
    arr[i] = int.Parse(Console.ReadLine()!);
}
Console.Write("Nhập giá trị X cần tìm: ");
int x = int.Parse(Console.ReadLine()!);

int vtLinear = -1;
for (int i = 0; i < n; i++)
{
    if (arr[i] == x) { vtLinear = i; break; }
}
Console.WriteLine(vtLinear != -1 ? $"Linear Search: Tìm thấy tại vị trí {vtLinear}" : "Linear Search: Không tồn tại");

Array.Sort(arr);
Console.WriteLine("Mảng sau khi sắp xếp: " + string.Join(" ", arr));

int left = 0, right = n - 1, vtBinary = -1;
while (left <= right)
{
    int mid = (left + right) / 2;
    if (arr[mid] == x) { vtBinary = mid; break; }
    if (arr[mid] < x) left = mid + 1;
    else right = mid - 1;
}
Console.WriteLine(vtBinary != -1 ? $"Binary Search: Tìm thấy tại vị trí {vtBinary}" : "Binary Search: Không tồn tại");