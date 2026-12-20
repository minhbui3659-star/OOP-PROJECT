"""Hình 10: Sơ đồ gói (package) của mã nguồn và quan hệ phụ thuộc."""
from svgkit import SVG, package, note

W, H = 1000, 600
s = SVG(W, H)
s.box(400, 15, 140, 36, "Trình duyệt", size=11, bold=True, rx=6)
# Tầng 1
package(s, 90, 100, 170, 50, "Views", "*.cshtml (Razor)")
package(s, 280, 100, 160, 50, "ViewModels", "dữ liệu form / trang")
package(s, 680, 100, 160, 50, "wwwroot", "CSS, JS, Bootstrap 5")
# Tầng 2
package(s, 360, 215, 220, 60, "Controllers", "10 Controller\n[Authorize(Roles = ...)]")
note(s, 700, 205, 270, 62, "Program.cs (Composition Root):\nđăng ký DI, nối interface\nvới lớp thực thi")
# Tầng 3
package(s, 30, 360, 250, 70, "Interfaces", "8 IService, IRepository<T>,\nIScheduleCalculationStrategy,\nIEntity, IValidatable")
package(s, 350, 360, 220, 70, "Services", "8 Service\n+ Strategies/, Factories/")
package(s, 640, 360, 170, 70, "Models", "lớp thực thể\n+ Enums/, Exceptions/")
package(s, 840, 360, 140, 70, "Options", "MaintenanceOptions")
# Tầng 4
package(s, 300, 520, 220, 50, "Repositories", "JsonRepository<T>")
s.cylinder(40, 505, 160, 66, "Data/*.json")

# --- quan hệ ---
def dep(pts, txt=None, at=None, real=False):
    s.path(pts, end=("tri" if real else "open"), dash=True)
    if txt:
        s.label(at[0], at[1], txt)

s.path([(470, 51), (470, 215)])
s.label(470, 68, "HTTP GET/POST")
dep([(420, 195), (420, 150)], "dùng", (420, 172))
s.path([(360, 245), (175, 245), (175, 150)])
s.label(260, 245, "trả View")
s.path([(115, 80), (115, 33), (400, 33)])
s.label(260, 33, "HTML")
s.path([(710, 80), (710, 33), (540, 33)])
s.label(625, 33, "tệp tĩnh")
dep([(380, 275), (380, 305), (250, 305), (250, 360)], "gọi IService", (315, 305))
dep([(350, 385), (280, 385)], real=True)
s.label(315, 375, "thực thi")
dep([(350, 412), (280, 412)])
s.label(315, 422, "dùng")
dep([(570, 395), (640, 395)], "dùng", (605, 395))
dep([(520, 360), (520, 318), (910, 318), (910, 360)], "đọc cấu hình", (715, 318))
dep([(340, 500), (340, 462), (155, 462), (155, 430)], real=True)
s.label(245, 462, "thực thi IRepository<T>\n(phụ thuộc ngược lên)")
dep([(480, 520), (480, 462), (725, 462), (725, 430)], "đọc/ghi lớp Model", (600, 462))
dep([(520, 545), (910, 545), (910, 430)], "đường dẫn dữ liệu", (715, 545))
s.path([(300, 545), (200, 545)], start="arr")
s.label(250, 545, "đọc / ghi")
s.save("../Hinh10_Package")
