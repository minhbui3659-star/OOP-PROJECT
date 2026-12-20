# Hình vẽ của báo cáo

Toàn bộ hình được vẽ bằng mã nguồn trong `src/`, theo cùng một phong cách:
đen trắng, nền xám nhạt (#e6e6e6), chữ sans-serif (Liberation Sans).
Mỗi hình có bản `.svg` (vector) và `.png` (độ phân giải gấp 3) để chèn vào Word.

Lệnh vẽ lại tất cả hình:

```bash
docs/diagrams/src/build.sh
```

| Hình | Nội dung | Tệp | Mã nguồn |
|---|---|---|---|
| 1 | Sơ đồ phân cấp chức năng (BFD) | Hinh01_BFD | src/Hinh01_BFD.py |
| 2 | Sơ đồ ca sử dụng | Hinh02_UseCase | src/Hinh02_UseCase.py |
| 3 | DFD mức ngữ cảnh | Hinh03_DFD_NguCanh | src/Hinh03_DFD_NguCanh.py |
| 4 | DFD mức 0 | Hinh04_DFD_Muc0 | src/Hinh04_DFD_Muc0.py |
| 5 | DFD mức 1, xử lý 3.0 Xử lý sự cố và lệnh công việc | Hinh05_DFD_Muc1 | src/Hinh05_DFD_Muc1.py |
| 6 | ERD tổng quan (ký pháp Chen) | Hinh06_ERD_TongQuan | src/Hinh06_ERD_TongQuan.py |
| 7 | ERD chi tiết cụm Thiết bị | Hinh07_ERD_Cum1 | src/Hinh07_ERD_Cum1.py |
| 8 | ERD chi tiết cụm Lệnh công việc | Hinh08_ERD_Cum2 | src/Hinh08_ERD_Cum2.py |
| 9 | Ranh giới 4 tầng | Hinh09_RanhGioi4Tang | src/Hinh09_RanhGioi4Tang.py |
| 10 | Sơ đồ gói (package) | Hinh10_Package | src/Hinh10_Package.py |
| 11 | Sơ đồ lớp (16 lớp) | Hinh11_Class | src/Hinh11_Class.py |
| 12 | Sơ đồ tuần tự UC-03 Báo hỏng thiết bị | Hinh12_Sequence_UC03 | src/Hinh12_Sequence_UC03.py + src/seq_UC03.mmd |
| 13 | Sơ đồ tuần tự UC-05 Hoàn thành lệnh | Hinh13_Sequence_UC05 | src/Hinh13_Sequence_UC05.py + src/seq_UC05.mmd |
| 14 | Sơ đồ trạng thái WorkOrder | Hinh14_State | src/Hinh14_State.py |
| 15 | Mẫu Strategy | Hinh15_Strategy | src/Hinh15_Strategy.py |
| 16 | Mẫu Factory Method | Hinh16_FactoryMethod | src/Hinh16_FactoryMethod.py |

Thư viện dùng chung: `src/svgkit.py` (hộp, trụ dữ liệu, tác nhân, ERD Chen,
lớp UML, gói, ghi chú) và `src/seqkit.py` (sơ đồ tuần tự từ cú pháp Mermaid rút gọn).
