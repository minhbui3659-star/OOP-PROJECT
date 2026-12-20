"""Hình 4: DFD mức 0 – 3 tác nhân, 5 tiến trình, 6 kho dữ liệu D1–D6.
Bố cục 3 cột (tác nhân | tiến trình | kho), đường nối gấp khúc vuông góc."""
from svgkit import SVG, GRAY

W, H = 1160, 760
s = SVG(W, H)
PX0, PX1 = 420, 600            # cột tiến trình
SX0, SX1 = 950, 1140           # cột kho
procs = {"P1": (40, 100, "1.0 Quản lý danh mục"),
         "P2": (140, 225, "2.0 Quản lý bảo trì\nđịnh kỳ"),
         "P3": (285, 470, "3.0 Xử lý sự cố và\nlệnh công việc"),
         "P4": (525, 590, "4.0 Quản lý kho\nphụ tùng"),
         "P5": (635, 715, "5.0 Lập báo cáo\nthống kê")}
for k, (y0, y1, t) in procs.items():
    s.box(PX0, y0, PX1 - PX0, y1 - y0, t, fill=GRAY, rx=10, size=11, bold=True)

stores = {"D4": (40, "D4. Technicians"), "D1": (135, "D1. EquipmentAssets"),
          "D2": (265, "D2. MaintenanceSchedules"), "D6": (380, "D6. BreakdownReports"),
          "D3": (495, "D3. WorkOrders (+UsedParts)"), "D5": (625, "D5. SpareParts")}
SH = 70
for k, (y, t) in stores.items():
    s.cylinder(SX0, y, SX1 - SX0, SH, t, size=10.5)

# ---- tác nhân ----
s.box(20, 40, 110, 675, "Quản lý bảo trì\n(Maintenance-\nManager)", size=11, bold_first=True)
s.box(165, 300, 125, 55, "Nhân viên vận hành\n(Operator)", size=10, bold_first=True)
s.box(165, 400, 125, 55, "Kỹ thuật viên\n(Technician)", size=10, bold_first=True)

def hflow(x0, x1, y, text, lx=None):
    s.path([(x0, y), (x1, y)])
    s.label(lx if lx else (x0 + x1) / 2, y - 9, text)

hflow(130, PX0, 70, "thông tin thiết bị, KTV")
hflow(130, PX0, 170, "chu kỳ bảo trì")
hflow(PX0, 130, 200, "lịch đến hạn")
hflow(130, PX0, 380, "phân công, hủy lệnh", lx=230)
hflow(130, PX0, 545, "thẻ kho, phiếu nhập")
hflow(PX0, 130, 572, "cảnh báo tồn thấp")
hflow(PX0, 130, 680, "báo cáo thống kê")
hflow(290, PX0, 315, "thông tin sự cố")
hflow(PX0, 290, 342, "trạng thái phiếu")
hflow(PX0, 290, 415, "lệnh được giao")
s.path([(290, 442), (PX0, 442)])
s.label(355, 455, "tiến độ, kết quả,\nphụ tùng đã dùng")

# ---- tiến trình ↔ kho: (tiến trình, y cổng, kho, y lệch trong kho, lane, nhãn, kiểu) ----
# kiểu: '>' tiến trình→kho, '<' kho→tiến trình, '=' hai chiều
edges = [
    ("P1", 58, "D4", 30, 690, "hồ sơ KTV", ">"),
    ("P1", 84, "D1", 14, 705, "hồ sơ thiết bị", ">"),
    ("P2", 160, "D1", 28, 720, "thiết bị", "<"),
    ("P2", 185, "D2", 28, 735, "lịch bảo trì", ">"),
    ("P2", 210, "D3", 18, 870, "lệnh định kỳ", ">"),
    ("P3", 300, "D4", 52, 885, "KTV", "<"),
    ("P3", 322, "D1", 44, 900, "trạng thái, giờ chạy /\nBroken, Active", "="),
    ("P3", 352, "D2", 48, 750, "ngày đến hạn mới", ">"),
    ("P3", 380, "D6", 35, 765, "phiếu báo hỏng", ">"),
    ("P3", 410, "D3", 33, 780, "lệnh công việc", "="),
    ("P3", 445, "D5", 22, 915, "tồn kho, đơn giá /\ntrừ tồn kho", "="),
    ("P4", 558, "D5", 46, 795, "tồn kho", "="),
    ("P5", 652, "D6", 55, 930, "phiếu báo hỏng", "<"),
    ("P5", 675, "D3", 55, 855, "lệnh, phụ tùng", "<"),
    ("P5", 700, "D1", 60, 840, "thiết bị", "<"),
]
for p, py, d, off, lane, text, kind in edges:
    sy = stores[d][0] + off
    pts = [(PX1, py), (lane, py), (lane, sy), (SX0, sy)]
    if kind == ">":
        s.path(pts)
    elif kind == "<":
        s.path(pts[::-1])
    else:
        s.path(pts, start="arr")
    s.label(PX1 + 62, py - 9, text, size=8.5)
s.save("../Hinh04_DFD_Muc0")
