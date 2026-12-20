"""Hình 3: DFD mức ngữ cảnh – hệ thống và 3 tác nhân ngoài."""
import math
from svgkit import SVG, GRAY

W, H = 900, 430
s = SVG(W, H)
cx, cy, r = 400, 215, 78
s.ellipse(cx, cy, r, r, "0. Hệ thống\nQuản lý bảo trì\nthiết bị", fill=GRAY, size=11, bold=True)

def ent(x, y, w, h, t):
    s.box(x, y, w, h, t, size=10.5, bold_first=True)

# Quản lý bảo trì (trái)
ent(30, cy - 32, 150, 64, "Quản lý bảo trì\n(MaintenanceManager)\nWeb PC")
s.path([(180, cy - 14), (cx - r * math.cos(math.asin(14 / r)), cy - 14)])
s.label(260, cy - 30, "danh mục, lịch bảo trì,\nphân công, phiếu nhập kho")
s.path([(cx - r * math.cos(math.asin(14 / r)), cy + 14), (180, cy + 14)])
s.label(260, cy + 32, "lịch đến hạn, cảnh báo\ntồn kho, báo cáo thống kê")

# Tác nhân bên phải: (tên, y hộp, góc ra, góc vào, nhãn ra, nhãn vào)
bx = 700
def right(name, by, a_out, a_in, lab_out, lab_in, vx_out, vx_in):
    ent(bx, by - 32, 170, 64, name)
    # luồng từ hệ thống ra tác nhân
    a = math.radians(a_out)
    p = (cx + r * math.cos(a), cy + r * math.sin(a))
    s.path([p, (vx_out, p[1]), (vx_out, by - 12), (bx, by - 12)])
    s.label((vx_out + bx) / 2, by - 24, lab_out)
    # luồng từ tác nhân vào hệ thống
    a = math.radians(a_in)
    q = (cx + r * math.cos(a), cy + r * math.sin(a))
    s.path([(bx, by + 12), (vx_in, by + 12), (vx_in, q[1]), q])
    s.label((vx_in + bx) / 2, by + 24, lab_in)

right("Nhân viên vận hành\n(Operator)\nWeb PC xưởng", 70, -35, -15,
      "trạng thái phiếu báo hỏng", "thông tin sự cố", 520, 545)
right("Kỹ thuật viên\n(Technician)\nWeb PC", 360, 15, 35,
      "lệnh công việc được giao", "tiến độ, kết quả,\nphụ tùng đã dùng", 545, 520)
s.save("../Hinh03_DFD_NguCanh")
