"""Hình 9: Ranh giới giữa giao diện Web và tầng nghiệp vụ – luồng gọi một chiều qua 4 tầng."""
from svgkit import SVG, layer, vlink

W, H = 860, 720
s = SVG(W, H)
X, LW = 20, 820
s.box(330, 15, 200, 40, "Trình duyệt (người dùng)", size=11, bold=True, rx=6)
# Tầng 1
layer(s, X, 90, LW, 110, "1. Giao diện · Views, ViewModels, wwwroot")
s.box(45, 125, 360, 58, "Views/*.cshtml\n(Razor View + Bootstrap 5 cục bộ)", rx=6, size=10.5)
s.box(455, 125, 360, 58, "ViewModels/\nReportBreakdownViewModel, CompleteWorkOrderViewModel, ...", rx=6, size=10.5)
vlink(s, 430, 55, 90, "HTTP GET/POST  ·  trang HTML", both=True)
# Tầng 2
layer(s, X, 245, LW, 100, "2. Điều khiển · Controllers")
s.box(150, 275, 560, 52, "Controllers/  BreakdownController, WorkOrderController, ...\n[Authorize(Roles = ...)], bắt DomainValidationException", rx=6, size=10.5)
vlink(s, 430, 200, 245, "nhận dữ liệu form qua ViewModel  ·  trả View(vm)", both=True)
# Tầng 3
layer(s, X, 390, LW, 165, "3. Nghiệp vụ · Interfaces, Services, Models")
s.box(45, 425, 275, 70, "Interfaces/\nIBreakdownService, IWorkOrderService,\nIRepository<T>", rx=6, size=10)
s.box(375, 425, 205, 70, "Services/\nBreakdownService, WorkOrderService,\nStrategies/, Factories/", rx=6, size=10)
s.box(625, 425, 190, 70, "Models/ + Enums/ + Exceptions/\nEquipmentAsset, WorkOrder,\nSparePart, ...", rx=6, size=10)
s.path([(375, 448), (320, 448)], end="tri", dash=True)
s.text(347, 441, "thực thi", 9)
s.path([(580, 460), (625, 460)])
s.text(602, 452, "gọi", 9)
s.path([(375, 478), (320, 478)])
s.text(347, 491, "gọi", 9)
s.text(430, 535, "Service chỉ phụ thuộc vào interface; không đọc HttpContext hay cookie", 9.5, italic=True)
vlink(s, 285, 345, 425)
s.text(293, 371, "gọi qua IService (DI)", 9.5, anchor="start")
# Tầng 4
layer(s, X, 600, LW, 100, "4. Dữ liệu · Repositories, Data")
s.box(150, 632, 260, 50, "Repositories/  JsonRepository<T>\nđọc/ghi file tạm rồi thay file thật", rx=6, size=10)
s.box(500, 632, 230, 50, "Data/*.json\n8 tệp dữ liệu (D1–D6 + 2 danh mục)", rx=6, size=10)
s.path([(410, 657), (500, 657)], start="arr")
s.text(455, 649, "đọc / ghi", 8.5)
s.path([(260, 632), (260, 578), (130, 578), (130, 495)], end="tri", dash=True)
s.text(268, 594, "thực thi IRepository<T> (phụ thuộc ngược lên tầng 3)", 9.5, anchor="start")
s.save("../Hinh09_RanhGioi4Tang")
