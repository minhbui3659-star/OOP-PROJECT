"""Hình 16: Mẫu Factory Method – tạo lệnh công việc phòng ngừa / khắc phục."""
from svgkit import SVG, uml_class, text_w

FS = 9.5
NB = "\u00a0" * 4
def w_of(name, rows):
    return int(max([text_w(r.rstrip("*"), FS) for r in rows] + [text_w(name, FS + 1, True)]) + 16)

W, H = 1000, 560
s = SVG(W, H)
B = {}
def cls(key, x, y, name, attrs, ops, stereo=None, role=None, abstract=False, cx=False):
    w = w_of(name, attrs + ops)
    if cx:
        x = x - w / 2
    h = uml_class(s, x, y, w, name, attrs, ops, stereo, abstract, FS)
    if role:
        s.el.append(f'<rect x="{x-1}" y="{y-17}" width="{text_w(role, 9.5)+4}" height="13" fill="white"/>')
        s.text(x, y - 6, role, 9.5, italic=True, anchor="start")
    B[key] = (x, y, w, h)

cls("WC", 250, 40, "WorkOrderCreator", [], ["+Create(newId, equipment, today): WorkOrder",
    "#CreateWorkOrder(newId, equipmentId,*", NB + "today): WorkOrder*"], abstract=True, role="Creator", cx=True)
cls("WO", 750, 40, "WorkOrder", [], ["+GetSourceReference(): string*", "+GetOrderTypeName(): string*", "+Validate(): void"],
    abstract=True, role="Product", cx=True)
cls("PC", 135, 250, "PreventiveWorkOrderCreator", ["-_schedule: MaintenanceSchedule"],
    ["+PreventiveWorkOrderCreator(schedule)", "#CreateWorkOrder(newId, equipmentId,", NB + "today): WorkOrder"],
    role="ConcreteCreator", cx=True)
cls("CC", 390, 250, "CorrectiveWorkOrderCreator", ["-_report: BreakdownReport"],
    ["+CorrectiveWorkOrderCreator(report)", "#CreateWorkOrder(newId, equipmentId,", NB + "today): WorkOrder",
     "-GetDueDays(severity): int  {static}"], cx=True)
cls("PW", 865, 250, "PreventiveWorkOrder", ["+ScheduleId: string"], [], cx=True)
cls("CW", 655, 250, "CorrectiveWorkOrder", ["+BreakdownReportId: string"], [], role="ConcreteProduct", cx=True)
cls("SS", 135, 455, "ScheduleService", [], ["+GeneratePreventiveWorkOrder(scheduleId): string"], role="Client", cx=True)
cls("BS", 450, 455, "BreakdownService", [], ["+SubmitBreakdownReport(equipmentId, reportedBy,",
    NB + "description, severity): BreakdownSubmissionResult"], role="Client", cx=True)

def bot(k): x, y, w, h = B[k]; return y + h
def mid(k): x, y, w, h = B[k]; return x + w / 2
def tree(parent, kids, yb):
    for k in kids:
        s.path([(mid(k), B[k][1]), (mid(k), yb), (mid(parent), yb)], end=None)
    s.path([(mid(parent), yb), (mid(parent), bot(parent))], end="tri")
tree("WC", ["PC", "CC"], 215)
tree("WO", ["CW", "PW"], 215)
# Creator ..> Product
x, y, w, h = B["WC"]
s.path([(x + w, y + 40), (B["WO"][0], y + 40)], end="open", dash=True)
s.label((x + w + B["WO"][0]) / 2, y + 40, "trả về")
# ConcreteCreator ..> ConcreteProduct (đi vòng dưới)
yP = bot("CC") + 18
s.path([(mid("PC") + 60, bot("PC")), (mid("PC") + 60, yP + 12), (mid("PW"), yP + 12), (mid("PW"), bot("PW"))], end="open", dash=True)
s.label(700, yP + 12, "tạo")
s.path([(B["CC"][0] + B["CC"][2], 285), (B["CW"][0], 285)], end="open", dash=True)
s.label((B["CC"][0] + B["CC"][2] + B["CW"][0]) / 2, 285, "tạo")
# Client ..> ConcreteCreator
s.path([(mid("SS") - 40, B["SS"][1] - 18), (mid("SS") - 40, bot("PC"))], end="open", dash=True)
s.label(mid("SS") - 40, (B["SS"][1] + bot("PC")) / 2 - 10, "new … (schedule)")
s.path([(mid("BS") - 60, B["BS"][1] - 18), (mid("BS") - 60, bot("CC"))], end="open", dash=True)
s.label(mid("BS") - 60, (B["BS"][1] + bot("CC")) / 2 - 10, "new … (report)")
s.save("../Hinh16_FactoryMethod")
