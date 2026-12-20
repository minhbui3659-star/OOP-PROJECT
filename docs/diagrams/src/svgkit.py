"""Bộ vẽ SVG đơn giản, phong cách đen trắng giống báo cáo mẫu.
Dùng cho các hình vẽ tay (BFD, Use Case, DFD ngữ cảnh, kiến trúc tầng).
Xuất SVG rồi chuyển PNG bằng rsvg-convert."""
import os, subprocess
from xml.sax.saxutils import escape
from PIL import ImageFont

FONT = "Liberation Sans"
_FDIR = "/usr/share/fonts/truetype/liberation/"
_fonts = {}
GRAY = "#e6e6e6"
LIGHT = "#f4f4f4"
LABEL_BG = "#e9e9e9"


def text_w(s, size=11, bold=False):
    key = (size, bold)
    if key not in _fonts:
        name = "LiberationSans-Bold.ttf" if bold else "LiberationSans-Regular.ttf"
        _fonts[key] = ImageFont.truetype(os.path.join(_FDIR, name), size * 4)
    return _fonts[key].getlength(s) / 4


def wrap(text, width, size=11, bold=False):
    """Ngắt dòng theo bề rộng (px)."""
    out = []
    for para in text.split("\n"):
        line = ""
        for word in para.split(" "):
            t = (line + " " + word).strip()
            if text_w(t, size, bold) <= width or not line:
                line = t
            else:
                out.append(line)
                line = word
        out.append(line)
    return out


class SVG:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.el = []
        self.defs = (
            '<marker id="arr" viewBox="0 0 10 10" refX="10" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">'
            '<path d="M0,0 L10,5 L0,10 z" fill="black"/></marker>'
            '<marker id="tri" viewBox="0 0 12 12" refX="12" refY="6" markerWidth="11" markerHeight="11" orient="auto-start-reverse">'
            '<path d="M0,0 L12,6 L0,12 z" fill="white" stroke="black"/></marker>'
            '<marker id="open" viewBox="0 0 10 10" refX="10" refY="5" markerWidth="8" markerHeight="8" orient="auto-start-reverse">'
            '<path d="M0,0 L10,5 L0,10" fill="none" stroke="black"/></marker>'
            '<marker id="dia" viewBox="0 0 16 10" refX="16" refY="5" markerWidth="14" markerHeight="9" orient="auto-start-reverse">'
            '<path d="M0,5 L8,0 L16,5 L8,10 z" fill="black" stroke="black"/></marker>'
            '<marker id="odia" viewBox="0 0 16 10" refX="16" refY="5" markerWidth="14" markerHeight="9" orient="auto-start-reverse">'
            '<path d="M0,5 L8,0 L16,5 L8,10 z" fill="white" stroke="black"/></marker>')

    # ---------- chữ ----------
    def text(self, x, y, s, size=11, bold=False, anchor="middle", italic=False, mono=False):
        fam = "Liberation Mono" if mono else FONT
        st = ' font-weight="bold"' if bold else ''
        st += ' font-style="italic"' if italic else ''
        self.el.append(f'<text x="{x:.1f}" y="{y:.1f}" font-family="{fam}" font-size="{size}"{st} '
                       f'text-anchor="{anchor}" fill="black">{escape(s)}</text>')

    def lines(self, cx, cy, lines, size=11, bold=False, lh=1.25, anchor="middle", bold_first=False):
        n = len(lines)
        y0 = cy - (n - 1) * size * lh / 2 + size * 0.35
        for i, s in enumerate(lines):
            b = bold or (bold_first and i == 0)
            x = cx
            self.text(x, y0 + i * size * lh, s, size, b, anchor)

    # ---------- hình ----------
    def rect(self, x, y, w, h, fill="white", rx=0, dash=False, sw=0.9, double=False):
        d = ' stroke-dasharray="4 3"' if dash else ''
        self.el.append(f'<rect x="{x:.1f}" y="{y:.1f}" width="{w:.1f}" height="{h:.1f}" rx="{rx}" '
                       f'fill="{fill}" stroke="black" stroke-width="{sw}"{d}/>')
        if double:
            self.el.append(f'<rect x="{x+3:.1f}" y="{y+3:.1f}" width="{w-6:.1f}" height="{h-6:.1f}" rx="{rx}" '
                           f'fill="none" stroke="black" stroke-width="{sw}"/>')

    def box(self, x, y, w, h, text, fill="white", rx=0, size=11, bold=False, bold_first=False,
            dash=False, double=False, width_pad=10):
        self.rect(x, y, w, h, fill, rx, dash, double=double)
        ls = []
        for i, part in enumerate(text.split("\n")):
            b = bold or (bold_first and i == 0)
            ls += [(l, b) for l in wrap(part, w - 2 * width_pad, size, b)]
        n = len(ls)
        lh = size * 1.25
        y0 = y + h / 2 - (n - 1) * lh / 2 + size * 0.35
        for i, (s, b) in enumerate(ls):
            self.text(x + w / 2, y0 + i * lh, s, size, b)

    def ellipse(self, cx, cy, rx, ry, text="", fill="white", size=11, bold=False):
        self.el.append(f'<ellipse cx="{cx:.1f}" cy="{cy:.1f}" rx="{rx:.1f}" ry="{ry:.1f}" fill="{fill}" '
                       f'stroke="black" stroke-width="0.9"/>')
        if text:
            ls = []
            for part in text.split("\n"):
                ls += wrap(part, rx * 1.55, size, bold)
            self.lines(cx, cy, ls, size, bold)

    def cylinder(self, x, y, w, h, text, size=11, fill=GRAY):
        e = 7
        self.el.append(f'<path d="M{x},{y+e} A{w/2},{e} 0 0 0 {x+w},{y+e} L{x+w},{y+h-e} A{w/2},{e} 0 0 1 {x},{y+h-e} Z" '
                       f'fill="{fill}" stroke="black" stroke-width="0.9"/>')
        self.el.append(f'<ellipse cx="{x+w/2}" cy="{y+e}" rx="{w/2}" ry="{e}" fill="{fill}" stroke="black" stroke-width="0.9"/>')
        self.lines(x + w / 2, y + h / 2 + e / 2, wrap(text, w - 12, size, True), size, True)

    def actor(self, cx, top, name, size=10, above=False):
        h = 46
        if above:
            n = len(name.split("\n"))
            self.lines(cx, top - 8 - (n - 1) * size * 0.62, name.split("\n"), size, True)
        self.el.append(f'<circle cx="{cx}" cy="{top+7}" r="7" fill="white" stroke="black" stroke-width="1"/>')
        self.el.append(f'<path d="M{cx},{top+14} L{cx},{top+32} M{cx-13},{top+21} L{cx+13},{top+21} '
                       f'M{cx},{top+32} L{cx-11},{top+h} M{cx},{top+32} L{cx+11},{top+h}" stroke="black" '
                       f'stroke-width="1" fill="none"/>')
        if not above:
            self.lines(cx, top + h + 8 + (len(name.split(chr(10))) - 1) * size * 0.62, name.split("\n"), size, True)

    # ---------- đường nối ----------
    def path(self, pts, end="arr", start=None, dash=False, sw=0.9):
        d = "M" + " L".join(f"{x:.1f},{y:.1f}" for x, y in pts)
        m = f' marker-end="url(#{end})"' if end else ''
        m += f' marker-start="url(#{start})"' if start else ''
        da = ' stroke-dasharray="5 3"' if dash else ''
        self.el.append(f'<path d="{d}" fill="none" stroke="black" stroke-width="{sw}"{m}{da}/>')

    def label(self, x, y, text, size=9, bg=LABEL_BG, anchor="middle"):
        ls = text.split("\n")
        w = max(text_w(s, size) for s in ls) + 6
        h = len(ls) * size * 1.2 + 3
        x0 = x - w / 2 if anchor == "middle" else (x if anchor == "start" else x - w)
        self.el.append(f'<rect x="{x0:.1f}" y="{y-h/2:.1f}" width="{w:.1f}" height="{h:.1f}" fill="{bg}"/>')
        self.lines(x0 + w / 2, y, ls, size, lh=1.2)

    # ---------- xuất ----------
    def save(self, base):
        svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{self.w}" height="{self.h}" '
               f'viewBox="0 0 {self.w} {self.h}"><defs>{self.defs}</defs>'
               f'<rect width="100%" height="100%" fill="white"/>' + "".join(self.el) + "</svg>")
        with open(base + ".svg", "w", encoding="utf-8") as f:
            f.write(svg)
        subprocess.run(["rsvg-convert", "-z", "3", "-o", base + ".png", base + ".svg"], check=True)


# ================= Ký pháp Chen cho ERD =================
class Chen:
    """Thực thể: hình chữ nhật (kép = thực thể yếu/kết hợp).
    Liên kết: hình thoi (kép = liên kết xác định). Thuộc tính: elip (khóa: nền xám, gạch chân)."""

    def __init__(self, svg):
        self.s = svg
        self.ent = {}

    def entity(self, key, cx, cy, text, w=130, h=46, weak=False):
        x, y = cx - w / 2, cy - h / 2
        fill = "#ededed" if weak else "white"
        self.s.box(x, y, w, h, text, fill=fill, size=11, bold_first=True, double=weak)
        self.ent[key] = (cx, cy, w, h)

    def _edge_pt(self, key, tx, ty):
        """Giao điểm đoạn tâm→(tx,ty) với cạnh hình chữ nhật."""
        cx, cy, w, h = self.ent[key]
        dx, dy = tx - cx, ty - cy
        if dx == 0 and dy == 0:
            return cx, cy
        sx = (w / 2) / abs(dx) if dx else 1e9
        sy = (h / 2) / abs(dy) if dy else 1e9
        k = min(sx, sy)
        return cx + dx * k, cy + dy * k

    def rel(self, cx, cy, text, a, b, ca, cb, w=96, h=48, ident=False):
        """Liên kết giữa thực thể a và b; ca, cb là bản số ghi ở phía a, b."""
        s = self.s
        pts = f"{cx},{cy-h/2} {cx+w/2},{cy} {cx},{cy+h/2} {cx-w/2},{cy}"
        fill = "#ededed" if ident else "white"
        s.el.append(f'<polygon points="{pts}" fill="{fill}" stroke="black" stroke-width="0.9"/>')
        if ident:
            k = 0.78
            p2 = f"{cx},{cy-h/2*k} {cx+w/2*k},{cy} {cx},{cy+h/2*k} {cx-w/2*k},{cy}"
            s.el.append(f'<polygon points="{p2}" fill="none" stroke="black" stroke-width="0.9"/>')
        s.lines(cx, cy, wrap(text, w * 0.62, 9.5), 9.5)
        for key, card in ((a, ca), (b, cb)):
            ex, ey = self._edge_pt(key, cx, cy)
            # điểm trên hình thoi hướng về thực thể
            dx, dy = ex - cx, ey - cy
            t = 1 / (abs(dx) / (w / 2) + abs(dy) / (h / 2))
            px, py = cx + dx * t, cy + dy * t
            s.path([(px, py), (ex, ey)], end=None)
            mx, my = ex + (px - ex) * 0.32, ey + (py - ey) * 0.32
            s.label(mx, my, card, size=9, bg="#f0f0f0")

    def line_to(self, key, pts_from):
        pass

    def attrs(self, key, items, side="left", dx=150, gap=27, rx=None, yoff=0):
        """Vẽ các thuộc tính thành một cột elip ở bên trái/phải/trên/dưới thực thể.
        items: danh sách (tên, là_khóa)."""
        s = self.s
        cx, cy, w, h = self.ent[key]
        n = len(items)
        for i, (name, pk) in enumerate(items):
            ew = (rx or (text_w(name, 9.5, pk) / 2 + 11))
            if side in ("left", "right"):
                ax = cx - dx if side == "left" else cx + dx
                ay = cy + yoff + (i - (n - 1) / 2) * gap
                bx = cx - w / 2 if side == "left" else cx + w / 2
                by = cy + (i - (n - 1) / 2) * min(gap, h / max(n, 1) * 0.9) * 0.35
                ex = ax + ew if side == "left" else ax - ew
                s.path([(ex, ay), (bx, by)], end=None, sw=0.6)
            else:
                ax = cx + yoff + (i - (n - 1) / 2) * gap
                ay = cy - dx if side == "top" else cy + dx
                by = cy - h / 2 if side == "top" else cy + h / 2
                s.path([(ax, ay + (11 if side == "top" else -11)), (cx + (i - (n - 1) / 2) * 6, by)], end=None, sw=0.6)
            fill = "#e3e3e3" if pk else "white"
            s.el.append(f'<ellipse cx="{ax:.1f}" cy="{ay:.1f}" rx="{ew:.1f}" ry="11" fill="{fill}" '
                        f'stroke="black" stroke-width="0.8"/>')
            s.text(ax, ay + 3.4, name, 9.5, bold=pk)
            if pk:
                tw = text_w(name, 9.5, True)
                s.el.append(f'<line x1="{ax-tw/2:.1f}" y1="{ay+5.5:.1f}" x2="{ax+tw/2:.1f}" y2="{ay+5.5:.1f}" '
                            f'stroke="black" stroke-width="0.8"/>')


def layer(s, x, y, w, h, title):
    """Khung một tầng: nền xám nhạt, bo góc, tiêu đề đậm ở góc trái."""
    s.rect(x, y, w, h, fill=LIGHT, rx=8)
    s.text(x + 14, y + 20, title, 11.5, True, anchor="start")


def vlink(s, x, y0, y1, text=None, both=False, dash=False, end="arr"):
    s.path([(x, y0), (x, y1)], end=end, start=("arr" if both else None), dash=dash)
    if text:
        s.text(x + 8, (y0 + y1) / 2 + 4, text, 9.5, anchor="start")


def package(s, x, y, w, h, name, body="", size=10.5, fill="white"):
    """Gói UML: thẻ tên xám ở góc trái phía trên + thân hình chữ nhật."""
    tw = text_w(name, size, True) + 18
    s.rect(x, y - 20, tw, 20, fill=GRAY)
    s.text(x + tw / 2, y - 6, name, size, True)
    s.rect(x, y, w, h, fill=fill)
    if body:
        s.lines(x + w / 2, y + h / 2, body.split("\n"), size - 0.5)


def note(s, x, y, w, h, text, size=10):
    """Ghi chú UML: hình chữ nhật gấp góc."""
    f = 12
    s.el.append(f'<path d="M{x},{y} L{x+w-f},{y} L{x+w},{y+f} L{x+w},{y+h} L{x},{y+h} Z" fill="{LIGHT}" '
                f'stroke="black" stroke-width="0.9"/>')
    s.el.append(f'<path d="M{x+w-f},{y} L{x+w-f},{y+f} L{x+w},{y+f}" fill="none" stroke="black" stroke-width="0.9"/>')
    s.lines(x + w / 2, y + h / 2, text.split("\n"), size)


def uml_class(s, x, y, w, name, attrs=(), ops=(), stereo=None, abstract=False, size=9.5):
    """Lớp UML 3 ngăn: ngăn tên nền xám; trả về chiều cao để nối cạnh."""
    lh = size * 1.32
    hh = 24 + (13 if stereo else 0)
    ha = max(1, len(attrs)) * lh + 8 if attrs else 10
    ho = max(1, len(ops)) * lh + 8 if ops else 10
    H = hh + ha + ho
    s.rect(x, y, w, H)
    s.rect(x, y, w, hh, fill=GRAY)
    ty = y + 16
    if stereo:
        s.text(x + w / 2, ty, f"«{stereo}»", size - 0.5)
        ty += 13
    s.text(x + w / 2, ty, name, size + 1, True, italic=abstract)
    s.path([(x, y + hh + ha), (x + w, y + hh + ha)], end=None)
    for i, a in enumerate(attrs):
        s.text(x + 6, y + hh + 4 + (i + 0.8) * lh, a, size, anchor="start", italic=a.endswith("*"))
    for i, o in enumerate(ops):
        s.text(x + 6, y + hh + ha + 4 + (i + 0.8) * lh, o.rstrip("*"), size, anchor="start", italic=o.endswith("*"))
    return H
