"""Hình 11: Sơ đồ lớp (16 lớp chính) – UML 3 ngăn, đen trắng."""
from svgkit import SVG, uml_class, text_w

FS = 9.5
C = {
 "IRepo": dict(name="IRepository<T>", stereo="interface", attrs=[], ops=[
   "+GetAll(): IReadOnlyList<T>", "+GetById(id): T?", "+Add(entity): void", "+Update(entity): void", "+Delete(id): void"]),
 "JsonRepo": dict(name="JsonRepository<T>", attrs=["-_filePath: string", "-_lock: object"], ops=[]),
 "IWOS": dict(name="IWorkOrderService", stereo="interface", attrs=[], ops=[
   "+GetAll(): IReadOnlyList<WorkOrder>", "+GetByTechnician(technicianId)", "+AssignTechnician(workOrderId, technicianId)",
   "+StartWorkOrder(workOrderId, technicianId)", "+CompleteWorkOrder(workOrderId,", "\u00a0\u00a0\u00a0\u00a0technicianId, usedParts)", "+CancelWorkOrder(workOrderId)"]),
 "WOS": dict(name="WorkOrderService", attrs=[
   "-_workOrders: IRepository<WorkOrder>", "-_spareParts: IRepository<SparePart>", "-_technicians: IRepository<Technician>",
   "-_schedules: IRepository<MaintenanceSchedule>", "-_equipments: IRepository<EquipmentAsset>",
   "-_strategies: IEnumerable<IScheduleCalc...>", "-_options: MaintenanceOptions"], ops=[]),
 "IStrat": dict(name="IScheduleCalculationStrategy", stereo="interface", attrs=["+CycleType: ScheduleCycleType"], ops=[
   "+CalculateNextDueDate(completedDate,", "\u00a0\u00a0\u00a0\u00a0cycleValue, equipment): DateOnly"]),
 "Equip": dict(name="EquipmentAsset", abstract=True, attrs=[
   "+Id: string", "+Name: string", "+LocationId: string", "+SupplierId: string", "+InstalledDate: DateOnly",
   "+Status: EquipmentStatus", "+OperatingHours: int", "+AverageDailyHours: double"], ops=[
   "+EnsureMaintainable(): void", "+EnsureCanReportBreakdown(): void", "+MarkAsBroken(): void", "+MarkAsActive(): void",
   "+Decommission(): void", "+GetTechnicalSummary(): string*", "+Validate(): void"]),
 "Elec": dict(name="ElectricalEquipment", attrs=["+PowerRatingKw: double", "+VoltageV: int"], ops=["+GetTechnicalSummary(): string", "+Validate(): void"]),
 "Mech": dict(name="MechanicalEquipment", attrs=["+LoadCapacityKg: double"], ops=["+GetTechnicalSummary(): string", "+Validate(): void"]),
 "WO": dict(name="WorkOrder", abstract=True, attrs=[
   "-_usedParts: List<SparePartUsage>", "+Id: string", "+EquipmentId: string", "+TechnicianId: string?", "+CreatedDate: DateOnly",
   "+DueDate: DateOnly", "+CompletedDate: DateOnly?", "+Status: WorkOrderStatus", "+UsedParts: IReadOnlyCollection<...>"], ops=[
   "+Assign(technicianId): void", "+Start(): void", "+Complete(completedDate): void", "+Cancel(): void",
   "-TransitionTo(newStatus): void", "+AddUsedPart(usage): void", "+GetTotalPartsCost(): decimal",
   "+GetSourceReference(): string*", "+GetOrderTypeName(): string*", "+Validate(): void"]),
 "Prev": dict(name="PreventiveWorkOrder", attrs=["+ScheduleId: string"], ops=["+GetSourceReference(): string", "+GetOrderTypeName(): string", "+Validate(): void"]),
 "Corr": dict(name="CorrectiveWorkOrder", attrs=["+BreakdownReportId: string"], ops=["+GetSourceReference(): string", "+GetOrderTypeName(): string", "+Validate(): void"]),
 "Usage": dict(name="SparePartUsage", attrs=["+SparePartId: string", "+Quantity: int", "+UnitPriceAtIssue: decimal", "+LineTotal: decimal"], ops=[]),
 "Tech": dict(name="Technician", attrs=["+Id: string", "+FullName: string", "+Specialty: string"], ops=[]),
 "Part": dict(name="SparePart", attrs=["+Id: string", "+Name: string", "+UnitPrice: decimal", "+StockQuantity: int",
   "+MinimumStockLevel: int", "+SupplierId: string"], ops=["+DeductStock(quantity): void", "+AddStock(quantity): void",
   "+HasEnoughStock(quantity): bool", "+IsBelowMinimum(): bool"]),
 "Sched": dict(name="MaintenanceSchedule", attrs=["+Id: string", "+EquipmentId: string", "+CycleType: ScheduleCycleType",
   "+CycleValue: int", "+NextDueDate: DateOnly"], ops=["+UpdateNextDueDate(strategy,", "\u00a0\u00a0\u00a0\u00a0completedDate, equipment): void", "+IsDue(today, daysAhead): bool"]),
 "BR": dict(name="BreakdownReport", attrs=["+Id: string", "+EquipmentId: string", "+ReportedBy: string", "+ReportedAt: DateTime",
   "+Description: string", "+Severity: BreakdownSeverity"], ops=[]),
}
def width(c):
    ls = c["attrs"] + c["ops"]
    w = max([text_w(l.rstrip("*"), FS) for l in ls] + [text_w(c["name"], FS + 1, True)])
    return int(w + 16)
if __name__ == "__main__":
    for k, c in C.items():
        s = SVG(10, 10)
        print(k, width(c), round(uml_class(s, 0, 0, width(c), **{x: c[x] for x in c if x != "name"} | {"name": c["name"]}, size=FS)))

    W, H = 1000, 1110
    s = SVG(W, H)
    P = {"IWOS": (250, 20), "IRepo": (560, 20), "WOS": (242, 200), "JsonRepo": (570, 200), "IStrat": (20, 200),
         "Prev": (30, 430), "WO": (330, 380), "Corr": (620, 430), "Tech": (860, 215), "Usage": (840, 375),
         "Part": (840, 530), "Sched": (20, 720), "Equip": (330, 720), "BR": (620, 720),
         "Elec": (250, 1010), "Mech": (430, 1010)}
    B = {}
    for k, (x, y) in P.items():
        c = C[k]; w = width(c)
        h = uml_class(s, x, y, w, c["name"], c["attrs"], c["ops"], c.get("stereo"), c.get("abstract", False), FS)
        B[k] = (x, y, w, h)
    def m(x, y, t, a="middle"):
        s.text(x, y, t, 9, anchor=a)
    def bot(k): x, y, w, h = B[k]; return y + h
    def right(k): x, y, w, h = B[k]; return x + w
    # thực thi interface
    s.path([(354, 200), (354, bot("IWOS"))], end="tri", dash=True)
    s.path([(627, 200), (627, bot("IRepo"))], end="tri", dash=True)
    # phụ thuộc (DI)
    s.path([(242, 250), (right("IStrat"), 250)], end="open", dash=True); m(225, 243, "DI")
    s.path([(right("WOS"), 230), (530, 230), (530, 80), (560, 80)], end="open", dash=True); m(535, 160, "DI", "start")
    s.path([(20, 790), (8, 790), (8, 270), (20, 270)], end="open", dash=True); m(12, 640, "dùng", "start")
    # kế thừa
    s.path([(right("Prev"), 475), (330, 475)], end="tri")
    s.path([(620, 475), (right("WO"), 475)], end="tri")
    ex = B["Equip"][0] + B["Equip"][2] / 2
    for k in ("Elec", "Mech"):
        x, y, w, h = B[k]
        s.path([(x + w / 2, y), (x + w / 2, 985), (ex, 985)], end=None)
    s.path([(ex, 985), (ex, bot("Equip"))], end="tri")
    # kết hợp / thành phần
    s.path([(415, 720), (415, bot("WO"))], end=None); m(421, 712, "1", "start"); m(421, bot("WO") + 13, "0..*", "start")
    s.text(421, 692, "được bảo trì bởi", 9, anchor="start", italic=True)
    s.path([(330, 780), (right("Sched"), 780)], end=None); m(322, 774, "1", "end"); m(right("Sched") + 5, 774, "0..*", "start")
    s.text(260, 794, "có", 9, italic=True)
    s.path([(right("Equip"), 780), (620, 780)], end=None); m(right("Equip") + 5, 774, "1", "start"); m(614, 774, "0..*", "end")
    s.text(562, 794, "bị báo hỏng", 9, italic=True)
    s.path([(105, 720), (105, bot("Prev"))], end=None); m(111, 712, "1", "start"); m(111, bot("Prev") + 13, "0..*", "start")
    s.text(111, 620, "sinh ra", 9, anchor="start", italic=True)
    s.path([(690, 720), (690, bot("Corr"))], end=None); m(696, 712, "1", "start"); m(696, bot("Corr") + 13, "1", "start")
    s.text(696, 620, "kích hoạt", 9, anchor="start", italic=True)
    s.path([(840, 408), (right("WO"), 408)], end="dia"); m(right("WO") + 18, 401, "1", "start"); m(834, 401, "0..*", "end")
    s.text(670, 401, "chứa", 9, italic=True)
    s.path([(905, bot("Tech")), (905, 350), (480, 350), (480, 380)], end="odia"); m(911, bot("Tech") + 13, "0..1", "start"); m(486, 375, "0..*", "start")
    s.text(690, 344, "được thực hiện bởi", 9, italic=True)
    s.path([(900, 530), (900, bot("Usage"))], end=None); m(906, 524, "1", "start"); m(906, bot("Usage") + 13, "0..*", "start")
    s.text(895, 515, "được xuất trong", 9, anchor="end", italic=True)
    s.save("../Hinh11_Class")
