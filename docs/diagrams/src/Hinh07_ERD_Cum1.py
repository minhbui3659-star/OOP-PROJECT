"""Hình 7: ERD cụm 1 – Thiết bị, Vị trí, Nhà cung cấp, Lịch bảo trì, Phiếu báo hỏng (kèm thuộc tính)."""
from svgkit import SVG, Chen

W, H = 960, 700
s = SVG(W, H)
e = Chen(s)
e.entity("EQ", 470, 350, "Thiết bị\n(EquipmentAsset)", w=150)
e.entity("LOC", 140, 140, "Vị trí\n(Location)")
e.entity("SUP", 800, 140, "Nhà cung cấp\n(Supplier)")
e.entity("SCH", 200, 570, "Lịch bảo trì\n(MaintenanceSchedule)", w=160)
e.entity("BR", 720, 570, "Phiếu báo hỏng\n(BreakdownReport)", w=150)

e.attrs("EQ", [("Id", True), ("Name", False), ("AssetType", False), ("InstalledDate", False), ("Status", False)],
        side="left", dx=165, gap=27)
e.attrs("EQ", [("OperatingHours", False), ("AverageDailyHours", False), ("PowerRatingKw", False),
               ("VoltageV", False), ("LoadCapacityKg", False)], side="right", dx=175, gap=27)
e.attrs("LOC", [("Id", True), ("Name", False), ("Department", False)], side="top", dx=78, gap=92)
e.attrs("SUP", [("Id", True), ("Name", False), ("PhoneNumber", False)], side="top", dx=78, gap=96)
e.attrs("SCH", [("Id", True), ("CycleType", False), ("CycleValue", False), ("NextDueDate", False)],
        side="bottom", dx=68, gap=92)
e.attrs("BR", [("Id", True), ("ReportedBy", False), ("ReportedAt", False), ("Description", False),
               ("Severity", False)], side="bottom", dx=68, gap=92)

e.rel(300, 235, "Đặt tại", "LOC", "EQ", "1", "0..n")
e.rel(640, 235, "Cung cấp", "SUP", "EQ", "1", "0..n")
e.rel(330, 470, "Có lịch", "EQ", "SCH", "1", "0..n")
e.rel(610, 470, "Bị báo hỏng", "EQ", "BR", "1", "0..n")
s.save("../Hinh07_ERD_Cum1")
