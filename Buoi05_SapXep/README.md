# Buổi 05 – Thuật toán Sắp xếp (Sorting)

Họ tên: Vũ Đức Anh Tuấn - MSV: 12425055

## Bài đã làm

* **Phần 1:** Bài 1, 2
* **Phần 2:** Bài 3, 4

## Cách chạy

```bash
# Phần 1: Bài tập áp dụng (1 -> 2)
dotnet run --project Buoi05_SapXep/B1
dotnet run --project Buoi05_SapXep/B2

# Phần 2: Bài tập tự thực hành (3 -> 4)
dotnet run --project Buoi05_SapXep/B3
dotnet run --project Buoi05_SapXep/B4

=== Phần 1 - Bài 1 ===
Nhap so luong sinh vien: 3

Sinh vien thu 1:
Ma SV: SV01
Ho ten: Nguyen Van A
Diem mon 1: 7
Diem mon 2: 8
Diem mon 3: 7.5

Sinh vien thu 2:
Ma SV: SV02
Ho ten: Tran Thi B
Diem mon 1: 9
Diem mon 2: 8.5
Diem mon 3: 9.5

Sinh vien thu 3:
Ma SV: SV03
Ho ten: Le Van C
Diem mon 1: 6
Diem mon 2: 6.5
Diem mon 3: 7

--- DANH SACH SAU KHI SAP XEP DIEM TB GIAM DAN ---
SV02 | Tran Thi B | Diem TB: 9.00
SV01 | Nguyen Van A | Diem TB: 7.50
SV03 | Le Van C | Diem TB: 6.50

=== Phần 1 - Bài 2 ===
Nhap so luong sinh vien: 3

Sinh vien thu 1:
Ma SV: SV01
Ho ten: Tran Van C
Diem mon 1: 7
Diem mon 2: 8
Diem mon 3: 7

Sinh vien thu 2:
Ma SV: SV02
Ho ten: Le Thi A
Diem mon 1: 8
Diem mon 2: 9
Diem mon 3: 8

Sinh vien thu 3:
Ma SV: SV03
Ho ten: Nguyen Van B
Diem mon 1: 7.5
Diem mon 2: 7.5
Diem mon 3: 8

--- DANH SACH SAU KHI SAP XEP THEO HO TEN ---
SV02 | Le Thi A | Diem TB: 8.33
SV03 | Nguyen Van B | Diem TB: 7.67
SV01 | Tran Van C | Diem TB: 7.33

=== Phần 2 - Bài 3 ===
Nhap so luong phan tu: 5
arr[0] = 34
arr[1] = 12
arr[2] = 56
arr[3] = 5
arr[4] = 29

Mang truoc khi sap xep:
34 12 56 5 29 
Mang sau khi sap xep tang dan (Bubble Sort):
5 12 29 34 56 

=== Phần 2 - Bài 4 ===
Nhap so luong sinh vien: 3

Sinh vien thu 1:
Ma SV: SV03
Ten: Cuong
Ngay sinh: 12/05/2006
Que quan: Ha Noi
Lop: CNTT1
Diem TB: 7.5

Sinh vien thu 2:
Ma SV: SV01
Ten: An
Ngay sinh: 20/08/2006
Que quan: Hung Yen
Lop: CNTT1
Diem TB: 8.8

Sinh vien thu 3:
Ma SV: SV02
Ten: Binh
Ngay sinh: 03/11/2006
Que quan: Hai Duong
Lop: CNTT2
Diem TB: 8.1

--- DANH SACH SINH VIEN VUA NHAP ---
SV03 | Cuong | 12/05/2006 | Ha Noi | CNTT1 | Diem TB: 7.50
SV01 | An | 20/08/2006 | Hung Yen | CNTT1 | Diem TB: 8.80
SV02 | Binh | 03/11/2006 | Hai Duong | CNTT2 | Diem TB: 8.10

--- 1. SAP XEP THEO TEN (ALPHABET) ---
SV01 | An | 20/08/2006 | Hung Yen | CNTT1 | Diem TB: 8.80
SV02 | Binh | 03/11/2006 | Hai Duong | CNTT2 | Diem TB: 8.10
SV03 | Cuong | 12/05/2006 | Ha Noi | CNTT1 | Diem TB: 7.50

--- 2. SAP XEP THEO MA SV (TANG DAN) ---
SV01 | An | 20/08/2006 | Hung Yen | CNTT1 | Diem TB: 8.80
SV02 | Binh | 03/11/2006 | Hai Duong | CNTT2 | Diem TB: 8.10
SV03 | Cuong | 12/05/2006 | Ha Noi | CNTT1 | Diem TB: 7.50

--- 3. SAP XEP THEO DIEM TB (GIAM DAN) ---
SV01 | An | 20/08/2006 | Hung Yen | CNTT1 | Diem TB: 8.80
SV02 | Binh | 03/11/2006 | Hai Duong | CNTT2 | Diem TB: 8.10
SV03 | Cuong | 12/05/2006 | Ha Noi | CNTT1 | Diem TB: 7.50