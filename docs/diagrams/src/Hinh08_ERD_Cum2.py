"""Hình 8: ERD cụm 2 – Lệnh công việc, Kỹ thuật viên, Phụ tùng và Dòng phụ tùng (kèm thuộc tính)."""
from svgkit import SVG, Chen

W, H = 1060, 540
s = SVG(W, H)
e = Chen(s)
e.entity("WO", 470, 190, "Lệnh công việc\n(WorkOrder)", w=150)
e.entity("TE", 130, 190, "Kỹ thuật viên\n(Technician)")
e.entity("SPU", 470, 420, "Dòng phụ tùng\n(SparePartUsage)", w=150, weak=True)
e.entity("SP", 780, 420, "Phụ tùng\n(SparePart)")

e.attrs("WO", [("Id", True), ("OrderType", False), ("CreatedDate", False), ("DueDate", False),
               ("CompletedDate", False), ("Status", False)], side="top", dx=110, gap=100)
e.attrs("TE", [("Id", True), ("FullName", False), ("Specialty", False)], side="bottom", dx=80, gap=82)
e.attrs("SPU", [("Quantity", False), ("UnitPriceAtIssue", False)], side="left", dx=180, gap=32)
e.attrs("SP", [("Id", True), ("Name", False), ("UnitPrice", False), ("StockQuantity", False),
               ("MinimumStockLevel", False)], side="bottom", dx=85, gap=104, yoff=-10)

e.rel(300, 190, "Thực hiện", "TE", "WO", "0..1", "0..n")
e.rel(470, 305, "Gồm", "WO", "SPU", "1", "0..n", ident=True)
e.rel(630, 420, "Được xuất", "SP", "SPU", "1", "0..n", ident=True)
s.save("../Hinh08_ERD_Cum2")
