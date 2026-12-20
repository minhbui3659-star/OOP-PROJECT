"""Hình 15: Mẫu Strategy – tính ngày bảo trì kế tiếp theo loại chu kỳ."""
from svgkit import SVG, uml_class, text_w

FS = 9.5
NB = "\u00a0" * 4
CALC = ["+CalculateNextDueDate(completedDate,", NB + "cycleValue, equipment): DateOnly"]
def w_of(name, rows):
    return int(max([text_w(r, FS) for r in rows] + [text_w(name, FS + 1, True)]) + 16)

W, H = 960, 440
s = SVG(W, H)
B = {}
def cls(key, x, y, name, attrs, ops, stereo=None, role=None, abstract=False):
    w = w_of(name, attrs + ops)
    h = uml_class(s, x, y, w, name, attrs, ops, stereo, abstract, FS)
    if role:
        s.el.append(f'<rect x="{x-1}" y="{y-17}" width="{text_w(role, 9.5)+4}" height="13" fill="white"/>')
        s.text(x, y - 6, role, 9.5, italic=True, anchor="start")
    B[key] = (x, y, w, h)
    return B[key]

cls("WOS", 30, 50, "WorkOrderService", ["-_strategies: IEnumerable<", NB + "IScheduleCalculationStrategy>"], [], role="Client")
cls("MS", 30, 250, "MaintenanceSchedule", ["+CycleType: ScheduleCycleType", "+CycleValue: int", "+NextDueDate: DateOnly"],
    ["+UpdateNextDueDate(strategy,", NB + "completedDate, equipment): void"], role="Context")
cls("IS", 470, 50, "IScheduleCalculationStrategy", ["+CycleType: ScheduleCycleType"], CALC, stereo="interface", role="Strategy")
xs = [320, 535, 750]
names = [("CalendarDaysStrategy", None), ("OperatingHoursStrategy", None), ("CalendarMonthsStrategy", "mở rộng C12")]
for i, (nm, st) in enumerate(names):
    cls(f"C{i}", xs[i], 330, nm, ["+CycleType: ScheduleCycleType"], CALC, stereo=st, role="ConcreteStrategy" if i == 0 else None)

ix, iy, iw, ih = B["IS"]
icx = ix + iw / 2
# cây thực thi
yb = 300
for i in range(3):
    x, y, w, h = B[f"C{i}"]
    s.path([(x + w / 2, y), (x + w / 2, yb), (icx, yb)], end=None, dash=True)
s.path([(icx, yb), (icx, iy + ih)], end="tri", dash=True)
s.text(icx + 8, yb - 8, "thực thi", 9, anchor="start", italic=True)
# phụ thuộc
x, y, w, h = B["WOS"]
s.path([(x + w, y + 30), (ix, y + 30)], end="open", dash=True)
s.label((x + w + ix) / 2, y + 30, "chọn theo CycleType")
s.path([(x + 60, y + h), (x + 60, B["MS"][1] - 16)], end="open", dash=True)
s.label(x + 60, (y + h + B["MS"][1]) / 2 - 8, "truyền strategy vào")
mx, my, mw, mh = B["MS"]
s.path([(mx + mw, my + 40), (430, my + 40), (430, iy + ih - 20), (ix, iy + ih - 20)], end="open", dash=True)
s.label(430, (my + 40 + iy + ih) / 2 + 10, "ủy quyền\ntính ngày")
s.save("../Hinh15_Strategy")
