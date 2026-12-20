"""Hình 14: Sơ đồ trạng thái của WorkOrder."""
from svgkit import SVG, note, GRAY

W, H = 800, 640
s = SVG(W, H)
X, BW, BH = 230, 150, 44
cx = X + BW / 2
def st(y, name):
    s.box(X, y, BW, BH, name, fill=GRAY, rx=14, size=11.5, bold=True)
def init(x, y):
    s.el.append(f'<circle cx="{x}" cy="{y}" r="9" fill="black"/>')
def final(x, y):
    s.el.append(f'<circle cx="{x}" cy="{y}" r="11" fill="white" stroke="black" stroke-width="1.2"/>')
    s.el.append(f'<circle cx="{x}" cy="{y}" r="6.5" fill="black"/>')
def lab(x, y, t, a="start"):
    ls = t.split("\n")
    for i, l in enumerate(ls):
        s.text(x, y + i * 13, l, 10, anchor=a)

init(cx, 28)
ys = {"New": 80, "Assigned": 215, "InProgress": 350, "Completed": 485}
for k, y in ys.items():
    st(y, k)
CX, CY = 560, 215
s.box(CX, CY, BW, BH, "Cancelled", fill=GRAY, rx=14, size=11.5, bold=True)
final(cx, 595)

s.path([(cx, 37), (cx, 80)]); lab(cx + 10, 62, "WorkOrderCreator.Create()")
s.path([(cx, 124), (cx, 215)]); lab(cx + 10, 160, "Assign(technicianId)\n[KTV đang giữ < N lệnh mở, QT-04]")
s.path([(cx, 259), (cx, 350)]); lab(cx + 10, 300, "Start()\n[đúng KTV được giao]")
s.path([(cx, 394), (cx, 485)]); lab(cx + 10, 430, "Complete(completedDate)\n[đúng KTV, đủ tồn kho\nsau khi gộp, QT-03]")
s.path([(cx, 529), (cx, 584)])
s.path([(X + BW, 102), (CX + BW / 2, 102), (CX + BW / 2, CY)]); lab(470, 96, "Cancel()", "middle")
s.path([(X + BW, 237), (CX, 237)]); lab(470, 231, "Cancel()", "middle")
s.path([(CX + BW / 2, CY + BH), (CX + BW / 2, 595), (cx + 11, 595)])

def dash(pts):
    s.path(pts, end=None, dash=True)
note(s, 30, 78, 150, 48, "TechnicianId = null")
dash([(180, 102), (X, 102)])
note(s, 30, 213, 150, 48, "TechnicianId != null")
dash([(180, 237), (X, 237)])
note(s, 652, 320, 140, 62, "giữ TechnicianId\nlúc hủy (null nếu\nhủy từ New)")
dash([(690, CY + BH), (690, 320)])
s.save("../Hinh14_State")
