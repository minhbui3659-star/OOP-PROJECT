"""Hình 2: Biểu đồ Use Case tổng thể – 3 tác nhân, 7 ca sử dụng."""
from svgkit import SVG, GRAY

left = ["UC-01. Quản lý thiết bị\n(thêm, sửa, thanh lý)",
        "UC-02. Lập lịch bảo trì\nđịnh kỳ",
        "UC-04. Giao lệnh cho\nkỹ thuật viên",
        "UC-06. Nhập kho phụ tùng",
        "UC-07. Xem báo cáo\nthống kê"]
right = ["UC-03. Báo hỏng thiết bị",
         "UC-05. Hoàn thành lệnh và\nghi phụ tùng"]

W, H = 880, 560
s = SVG(W, H)
bx, by, bw, bh = 190, 20, 500, 520
s.rect(bx, by, bw, bh)
s.text(bx + bw / 2, by + 22, "Hệ thống Quản lý bảo trì thiết bị", 11, True)
rx, ry = 100, 30
c1, c2 = bx + 150, bx + bw - 125
ys_l = [by + 85 + i * 95 for i in range(len(left))]
ys_r = [ys_l[1] + 10, ys_l[3] - 10]
for t, y in zip(left, ys_l):
    s.ellipse(c1, y, rx, ry, t, fill=GRAY, size=10.5)
for t, y in zip(right, ys_r):
    s.ellipse(c2, y, rx, ry, t, fill=GRAY, size=10.5)

# tác nhân
mm_x, mm_y = 80, ys_l[2] - 30
s.actor(mm_x, mm_y, "Quản lý bảo trì\n(MaintenanceManager)")
bus = c1 - rx - 28
hy = mm_y + 21
s.path([(mm_x + 18, hy), (bus, hy)], end=None)
s.path([(bus, ys_l[0]), (bus, ys_l[-1])], end=None)
for y in ys_l:
    s.path([(bus, y), (c1 - rx, y)], end=None)
for (ax, name), y in zip([(800, "Nhân viên vận hành\n(Operator)"), (800, "Kỹ thuật viên\n(Technician)")], ys_r):
    s.actor(ax, y - 24, name)
    s.path([(ax - 18, y), (c2 + rx, y)], end=None)
s.save("../Hinh02_UseCase")
