Buổi 06 – Thuật toán Tìm kiếm

Họ tên: Vũ Đức Anh Tuấn - MSV: 12425055

Bài đã làm

Phần 1: Bài 1, 2

Phần 2: Bài 5, 6

Cách chạy

# Phần 1: Bài tập áp dụng (1 -> 2)
dotnet run --project Buoi06_TimKiem/B1
dotnet run --project Buoi06_TimKiem/B2

# Phần 2: Bài tập tự thực hành (5 -> 6)
dotnet run --project Buoi06_TimKiem/B5
dotnet run --project Buoi06_TimKiem/B6

=== Phần 1 - Bài 1: Quản lý danh bạ ===
Nhap so luong nguoi dung: 3
Ten [1]: Cuong
SDT [1]: 0912345678
Ten [2]: An
SDT [2]: 0987654321
Ten [3]: Binh
SDT [3]: 0901122334

--- DANH BA ---
Cuong - 0912345678
An - 0987654321
Binh - 0901122334

Nhap ten hoac SDT tim tuan tu: An
[Tuan tu] Tim thay: An - 0987654321 (vi tri 1)

Nhap ten tim nhi phan: Binh
[Nhi phan] Tim thay: Binh - 0901122334 (vi tri 1 sau khi sap xep)

--- THEM MOI ---
Nhap ten moi: Dung
Nhap SDT moi: 0933445566

--- DANH BA ---
An - 0987654321
Binh - 0901122334
Cuong - 0912345678
Dung - 0933445566

Nhap ten muon xoa: Cuong
Da xoa Cuong

--- DANH BA ---
An - 0987654321
Binh - 0901122334
Dung - 0933445566

=== Phần 1 - Bài 2: Quản lý sinh viên bằng Cây nhị phân tìm kiếm (BST) ===
Nhap so luong sinh vien: 3
Ma SV [1]: SV02
Ho ten [1]: Tran Thi B
Diem TB [1]: 8.0
Ma SV [2]: SV01
Ho ten [2]: Nguyen Van A
Diem TB [2]: 7.5
Ma SV [3]: SV03
Ho ten [3]: Le Van C
Diem TB [3]: 9.0

--- DANH SACH SINH VIEN TANG DAN THEO MA SV ---
SV01 | Nguyen Van A | Diem TB: 7.5
SV02 | Tran Thi B | Diem TB: 8
SV03 | Le Van C | Diem TB: 9

Nhap Ma SV can tim: SV02
Tim thay: Tran Thi B - Diem TB: 8

Nhap Ma SV can xoa: SV01
--- DANH SACH SAU KHI XOA ---
SV02 | Tran Thi B | Diem TB: 8
SV03 | Le Van C | Diem TB: 9

=== Phần 2 - Bài 5: Tìm kiếm trong dãy số ===
Nhap so phan tu: 5
arr[0] = 25
arr[1] = 10
arr[2] = 42
arr[3] = 8
arr[4] = 19
Nhap gia tri X can tim: 19
Linear Search: Tim thay tai vi tri 4
Mang sau khi sap xep: 8 10 19 25 42
Binary Search: Tim thay tai vi tri 2

=== Phần 2 - Bài 6: Quản lý sinh viên (Tìm kiếm + Cây nhị phân) ===
Nhap so luong sinh vien: 3
Ma SV [1]: SV03
Ho ten [1]: Le Van C
Diem TB [1]: 6.5
Ma SV [2]: SV01
Ho ten [2]: Nguyen Van A
Diem TB [2]: 8.5
Ma SV [3]: SV02
Ho ten [3]: Tran Thi B
Diem TB [3]: 7.8

--- SINH VIEN CO DIEM TB > 7 ---
SV01 | Nguyen Van A | Diem TB: 8.5
SV02 | Tran Thi B | Diem TB: 7.8

Nhap Ma SV can tim nhanh trong cay: SV01
Tim thay: SV01 - Nguyen Van A - Diem TB: 8.5
