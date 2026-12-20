"""Hình 5: DFD mức 1 cho tiến trình 3.0 Xử lý sự cố và lệnh công việc."""
from svgkit import SVG, GRAY

W, H = 1080, 680
s = SVG(W, H)
PX0, PX1 = 360, 540
SX0, SX1 = 880, 1065
procs = {"3.1": (40, 160, "3.1 Tiếp nhận\nbáo hỏng"),
         "3.2": (200, 300, "3.2 Giao lệnh\ncho KTV"),
         "3.3": (340, 420, "3.3 Bắt đầu\nhoặc hủy lệnh"),
         "3.4": (460, 625, "3.4 Hoàn thành lệnh,\nghi phụ tùng")}
for k, (y0, y1, t) in procs.items():
    s.box(PX0, y0, PX1 - PX0, y1 - y0, t, fill=GRAY, rx=10, size=11, bold=True)
stores = {"D6": (30, "D6. BreakdownReports"), "D1": (130, "D1. EquipmentAssets"),
          "D4": (240, "D4. Technicians"), "D3": (340, "D3. WorkOrders (+UsedParts)"),
          "D2": (460, "D2. MaintenanceSchedules"), "D5": (570, "D5. SpareParts")}
for k, (y, t) in stores.items():
    s.cylinder(SX0, y, SX1 - SX0, 72, t, size=10.5)

# tác nhân
s.box(20, 60, 140, 80, "Nhân viên vận hành\n(Operator)", size=10.5, bold_first=True)
s.box(20, 205, 140, 200, "Quản lý bảo trì\n(Maintenance-\nManager)", size=10.5, bold_first=True)
s.box(20, 450, 140, 150, "Kỹ thuật viên\n(Technician)", size=10.5, bold_first=True)

def flow(pts, text, lx, ly):
    s.path(pts)
    s.label(lx, ly, text)

flow([(160, 85), (PX0, 85)], "thông tin sự cố", 260, 76)
flow([(PX0, 115), (160, 115)], "trạng thái phiếu báo hỏng", 260, 106)
flow([(160, 240), (PX0, 240)], "chọn KTV", 260, 231)
flow([(160, 380), (PX0, 380)], "hủy lệnh", 260, 371)
# 3.2 -> Kỹ thuật viên (đi vòng xuống cột giữa)
flow([(PX0, 280), (300, 280), (300, 470), (160, 470)], "lệnh được giao", 212, 461)
flow([(160, 500), (270, 500), (270, 400), (PX0, 400)], "bắt đầu", 212, 491)
flow([(160, 560), (PX0, 560)], "kết quả, phụ tùng đã dùng", 260, 551)

edges = [
    ("3.1", 58, "D6", 36, 690, "phiếu báo hỏng", ">"),
    ("3.1", 85, "D1", 14, 705, "trạng thái thiết bị", "<"),
    ("3.1", 112, "D1", 30, 720, "trạng thái Broken", ">"),
    ("3.1", 140, "D3", 12, 820, "lệnh sửa chữa (New)", ">"),
    ("3.2", 218, "D4", 36, 735, "danh sách KTV", "<"),
    ("3.2", 245, "D3", 26, 750, "lệnh New, số lệnh mở", "<"),
    ("3.2", 272, "D3", 40, 765, "lệnh Assigned", ">"),
    ("3.3", 380, "D3", 52, 780, "trạng thái lệnh", "="),
    ("3.4", 478, "D5", 26, 850, "tồn kho, đơn giá", "<"),
    ("3.4", 498, "D5", 46, 865, "trừ tồn kho", ">"),
    ("3.4", 518, "D2", 28, 795, "lịch nguồn, chu kỳ", "<"),
    ("3.4", 540, "D1", 46, 835, "giờ chạy TB/ngày", "<"),
    ("3.4", 562, "D3", 64, 680, "lệnh Completed, UsedParts", ">"),
    ("3.4", 584, "D2", 48, 810, "ngày đến hạn mới", ">"),
    ("3.4", 606, "D1", 60, 670, "trạng thái Active", ">"),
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
s.save("../Hinh05_DFD_Muc1")
