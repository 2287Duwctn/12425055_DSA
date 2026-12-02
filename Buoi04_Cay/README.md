# Buổi 04 – Cây nhị phân tìm kiếm (Binary Search Tree)

Họ tên: Vũ Đức Anh Tuấn - MSV: 12425055

## Bài đã làm

* **Phần 1:** Bài 1, 2, 3, 4, 5, 6, 7, 8
* **Phần 2:** Bài 3, 4, 5, 6, 7, 8

## Cách chạy

```bash
# Phần 1: Bài tập áp dụng (1 -> 8)
dotnet run --project Buoi04_Cay/B1
dotnet run --project Buoi04_Cay/B2
dotnet run --project Buoi04_Cay/B3
dotnet run --project Buoi04_Cay/B4
dotnet run --project Buoi04_Cay/B5
dotnet run --project Buoi04_Cay/B6
dotnet run --project Buoi04_Cay/B7
dotnet run --project Buoi04_Cay/B8

# Phần 2: Bài tập cuối sách (3 -> 8)
dotnet run --project Buoi04_Cay/B3CuoiSach
dotnet run --project Buoi04_Cay/B4CuoiSach
dotnet run --project Buoi04_Cay/B5CuoiSach
dotnet run --project Buoi04_Cay/B6CuoiSach
dotnet run --project Buoi04_Cay/B7CuoiSach
dotnet run --project Buoi04_Cay/B8CuoiSach

=== Phần 1 - Bài 1 ===
Nhập các giá trị (cách nhau bởi dấu cách): 
Dãy: 
Số nút trên cây: 9

=== Phần 1 - Bài 2 ===
Nhập các giá trị (cách nhau bởi dấu cách): 
Dãy: 
Tổng giá trị các nút: 64

=== Phần 1 - Bài 3 ===
Nhập các giá trị (cách nhau bởi dấu cách): 
Dãy: 
Hình dạng cây (xoay ngang, gốc ở bên trái, nhánh phải ở trên):
        14
            13
    10
8
            7
        6
            4
    3
        1
Giá trị các nút (LNR): 1 3 4 6 7 8 10 13 14 

=== Phần 1 - Bài 4 ===
Nhập các giá trị (cách nhau bởi dấu cách): 
Dãy: 
Các nút có giá trị chẵn (LNR): 4 6 8 10 14 

=== Phần 1 - Bài 5 ===
Nhập các giá trị (cách nhau bởi dấu cách):
Dãy: 
Số nút có giá trị chẵn: 5

=== Phần 1 - Bài 6 ===
Nhập các giá trị (cách nhau bởi dấu cách):
Dãy: 
Nhập giá trị của nút cần đếm số con: 3
Nút 3 có 2 con
Con trái: 1
Con phải: 6

=== Phần 1 - Bài 7 ===
Nhập các giá trị (cách nhau bởi dấu cách):
Dãy: 
Các nút trên cây con trái của gốc (LNR): 1 3 4 6 7 

=== Phần 1 - Bài 8 ===
Nhập các giá trị (cách nhau bởi dấu cách): 
Dãy: 
NLR (Pre-order):  8 3 1 6 4 7 10 14 13 
LNR (In-order):   1 3 4 6 7 8 10 13 14 
LRN (Post-order): 1 4 7 6 3 13 14 10 8 

=== Phần 2 - Bài 3 ===
Nhập các giá trị (cách nhau bởi dấu cách):
Dãy: 
Tổng số nút của cây: 9

=== Phần 2 - Bài 4 ===
1. Tạo cây thủ công
2. Tạo cây ngẫu nhiên
Chọn: 1
Nhập các giá trị (cách nhau bởi dấu cách):
Dãy: 
NLR (Pre-order):  8 3 1 6 4 7 10 14 13 
LNR (In-order):   1 3 4 6 7 8 10 13 14 
LRN (Post-order): 1 4 7 6 3 13 14 10 8 

=== Phần 2 - Bài 5 ===
Nhập các giá trị (cách nhau bởi dấu cách):
Dãy: 
Tổng giá trị các nút: 64

=== Phần 2 - Bài 6 ===
Nhập các giá trị (cách nhau bởi dấu cách):
Dãy: 
Các giá trị chẵn (NLR): 8 6 4 10 14 

=== Phần 2 - Bài 7 ===
Nhập các giá trị (cách nhau bởi dấu cách):
Dãy: 
Số nút có giá trị chẵn: 5

=== Phần 2 - Bài 8 ===
Nhập các giá trị (cách nhau bởi dấu cách):
Dãy: 
Các giá trị trên cây con trái của gốc (LNR):
1 3 4 6 7