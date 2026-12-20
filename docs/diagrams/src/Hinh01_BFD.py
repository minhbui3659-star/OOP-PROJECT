"""Hình 1: Sơ đồ phân cấp chức năng (BFD) – 5 nhóm, 15 chức năng lá."""
from svgkit import SVG, GRAY

groups = [
    ("F1.1 Quản lý danh mục", [
        "F1.1.1 Thêm, sửa, thanh lý thiết bị\n(EquipmentController)",
        "F1.1.2 Thêm, sửa kỹ thuật viên\n(TechnicianController)",
        "F1.1.3 Thêm, sửa vị trí và nhà cung cấp\n(Location/SupplierController)"]),
    ("F1.2 Quản lý bảo trì định kỳ", [
        "F1.2.1 Lập lịch bảo trì\n(ScheduleController.Create)",
        "F1.2.2 Tra cứu lịch đến hạn\n(ScheduleController.Due)",
        "F1.2.3 Sinh lệnh bảo trì từ lịch\n(GenerateWorkOrder)"]),
    ("F1.3 Xử lý sự cố và lệnh công việc", [
        "F1.3.1 Báo hỏng thiết bị\n(ReportBreakdown)",
        "F1.3.2 Giao lệnh cho kỹ thuật viên\n(WorkOrder.Assign)",
        "F1.3.3 Bắt đầu hoặc hủy lệnh\n(WorkOrder.Start/Cancel)",
        "F1.3.4 Hoàn thành lệnh, ghi phụ tùng\n(WorkOrder.Complete)"]),
    ("F1.4 Quản lý kho phụ tùng", [
        "F1.4.1 Thêm, sửa phụ tùng\n(SparePartController)",
        "F1.4.2 Nhập kho phụ tùng\n(SparePart.StockIn)",
        "F1.4.3 Cảnh báo tồn kho thấp\n(SparePart.LowStock)"]),
    ("F1.5 Lập báo cáo thống kê", [
        "F1.5.1 Thống kê thiết bị hỏng nhiều\n(MostFailedEquipment)",
        "F1.5.2 Thống kê chi phí phụ tùng theo tháng\n(MonthlySparePartCost)"]),
]

CW, GAP, M = 168, 16, 14
W = M * 2 + len(groups) * CW + (len(groups) - 1) * GAP
LH, LGAP = 52, 14
H = 108 + 64 + max(len(l) for _, l in groups) * (LH + LGAP) - LGAP + 16
s = SVG(W, H)

rw = 330
s.box(W / 2 - rw / 2, 14, rw, 50, "F1 Hệ thống Quản lý bảo trì thiết bị\n(xưởng cơ điện quy mô vừa)",
      fill=GRAY, size=12, bold_first=True)
bus_y = 88
xs = [M + i * (CW + GAP) + CW / 2 for i in range(len(groups))]
s.path([(W / 2, 64), (W / 2, bus_y)], end=None)
s.path([(xs[0], bus_y), (xs[-1], bus_y)], end=None)
gy = 108
for (g, leaves), cx in zip(groups, xs):
    s.path([(cx, bus_y), (cx, gy)])
    s.box(cx - CW / 2, gy, CW, 46, g, fill=GRAY, size=11, bold=True)
    spine_x = cx - CW / 2 + 12
    y = gy + 46 + 18
    last = y
    for leaf in leaves:
        bx = spine_x + 14
        s.box(bx, y, CW - 26, LH, leaf, size=9.5, width_pad=5)
        s.path([(spine_x, y + LH / 2), (bx, y + LH / 2)])
        last = y + LH / 2
        y += LH + LGAP
    s.path([(spine_x, gy + 46), (spine_x, last)], end=None)
s.save("../Hinh01_BFD")
