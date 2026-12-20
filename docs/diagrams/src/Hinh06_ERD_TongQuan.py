"""Hình 6: ERD tổng quan theo ký pháp Chen – 9 thực thể, 11 liên kết."""
from svgkit import SVG, Chen

W, H = 900, 540
s = SVG(W, H)
e = Chen(s)
c = [80, 250, 440, 630, 805]
r = [45, 150, 255, 360, 470]
e.entity("LOC", c[0], r[0], "Vị trí\n(Location)")
e.entity("EQ", c[2], r[0], "Thiết bị\n(EquipmentAsset)", w=140)
e.entity("SUP", c[4], r[0], "Nhà cung cấp\n(Supplier)")
e.entity("SCH", c[1], r[2], "Lịch bảo trì\n(MaintenanceSchedule)", w=150)
e.entity("BR", c[2], r[2], "Phiếu báo hỏng\n(BreakdownReport)", w=140)
e.entity("SP", c[4], r[2], "Phụ tùng\n(SparePart)")
e.entity("TE", c[0], r[4], "Kỹ thuật viên\n(Technician)")
e.entity("WO", c[2], r[4], "Lệnh công việc\n(WorkOrder)", w=140)
e.entity("SPU", c[4], r[4], "Dòng phụ tùng\n(SparePartUsage)", w=140, weak=True)

e.rel((c[0] + c[2]) / 2 - 10, r[0], "Đặt tại", "LOC", "EQ", "1", "0..n")
e.rel((c[2] + c[4]) / 2 + 10, r[0], "Cung cấp", "EQ", "SUP", "0..n", "1")
e.rel(c[1], r[1], "Có lịch", "EQ", "SCH", "1", "0..n")
e.rel(c[2], r[1], "Bị báo hỏng", "EQ", "BR", "1", "0..n")
e.rel(c[3], r[2], "Được bảo trì", "EQ", "WO", "1", "0..n")
e.rel(c[4], r[1], "Cung ứng", "SUP", "SP", "1", "0..n")
e.rel(c[1], r[3] + 10, "Sinh ra", "SCH", "WO", "0..1", "0..n")
e.rel(c[2], r[3], "Kích hoạt", "BR", "WO", "0..1", "1")
e.rel(c[1], r[4], "Thực hiện", "TE", "WO", "0..1", "0..n")
e.rel(c[3], r[4], "Gồm", "WO", "SPU", "1", "0..n", ident=True)
e.rel(c[4], r[3], "Được xuất", "SP", "SPU", "1", "0..n", ident=True)
s.save("../Hinh06_ERD_TongQuan")
