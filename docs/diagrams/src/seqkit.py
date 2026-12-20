"""Vẽ sơ đồ tuần tự đen trắng (kiểu PlantUML) từ một tập con cú pháp Mermaid."""
import re
from svgkit import SVG, text_w, wrap, GRAY, LIGHT

FS = 10        # cỡ chữ nhãn thông điệp
NS = 10.5      # cỡ chữ tên đối tượng
MAXW = 160     # độ rộng tối đa một nhãn trước khi xuống dòng


def parse(src):
    parts, items = [], []
    for raw in src.splitlines():
        l = raw.strip().replace("~", "<", 1).replace("~", ">", 1) if "~" in raw else raw.strip()
        if not l or l.startswith(("sequenceDiagram", "autonumber", "%%")):
            continue
        m = re.match(r"(actor|participant)\s+(\w+)\s+as\s+(.+)", l)
        if m:
            parts.append((m[2], m[3], m[1] == "actor")); continue
        m = re.match(r"(\w+)\s*(-->>|->>)\s*(\w+)\s*:\s*(.*)", l)
        if m:
            items.append(("msg", m[1], m[3], m[4], m[2] == "-->>")); continue
        m = re.match(r"Note (right of|left of|over) ([\w,\s]+):\s*(.*)", l)
        if m:
            items.append(("note", m[1], [x.strip() for x in m[2].split(",")], m[3])); continue
        m = re.match(r"(alt|opt|loop|else)\s*(.*)", l)
        if m:
            items.append((m[1], m[2])); continue
        if l == "end":
            items.append(("end",)); continue
        raise ValueError(l)
    return parts, items


def lines_of(t, maxw=MAXW, size=FS):
    out = []
    for p in t.replace("<br/>", "\n").split("\n"):
        out += wrap(p, maxw, size)
    return out


def numbered(num, t):
    ls = lines_of(t)
    ls[0] = f"{num}. " + ls[0]
    return ls


def render(src, base, gap_min=40):
    parts, items = parse(src)
    idx = {k: i for i, (k, _, _) in enumerate(parts)}
    n = len(parts)
    def split_name(nm):
        if text_w(nm, NS, True) > 120 and "<" in nm:
            i = nm.index("<")
            return [nm[:i + 1], nm[i + 1:]]
        return [nm]
    names = [split_name(nm) for _, nm, _ in parts]
    pw = [max(max(text_w(l, NS, True) for l in ls) + 20, 60) for ls in names]
    # khoảng cách tối thiểu giữa hai cột liền kề
    need = [max((pw[i] + pw[i + 1]) / 2 + 14, 0) for i in range(n - 1)]
    cons = []
    num = 0
    for it in items:
        if it[0] == "msg":
            num += 1
            a, b = idx[it[1]], idx[it[2]]
            w = max(text_w(l, FS) for l in numbered(num, it[3])) + 24
            if a == b:
                if a < n - 1:
                    cons.append((a, a + 1, w * 0.55))
            else:
                cons.append((min(a, b), max(a, b), w))
        elif it[0] == "note" and it[1] == "right of":
            a = idx[it[2][0]]
            w = max(text_w(l, FS) for l in lines_of(it[3], 230)) + 30
            if a < n - 1:
                cons.append((a, a + 1, w))
    for _ in range(50):
        for a, b, w in sorted(cons, key=lambda c: c[1] - c[0]):
            cur = sum(need[a:b])
            if cur < w:
                add = (w - cur) / (b - a)
                for k in range(a, b):
                    need[k] += add
    xs = [pw[0] / 2 + 20]
    for g in need:
        xs.append(xs[-1] + g)
    # độ rộng phần ghi chú bên phải cột cuối
    extra = 0
    for it in items:
        if it[0] == "msg" and idx[it[1]] == idx[it[2]] == n - 1:
            extra = max(extra, max(text_w(l, FS) for l in lines_of(it[3])) + 60)
        if it[0] == "note" and it[1] == "right of" and idx[it[2][0]] == n - 1:
            extra = max(extra, max(text_w(l, FS) for l in lines_of(it[3], 230)) + 40)
    W = int(xs[-1] + max(pw[-1] / 2, extra) + 20)

    # ---- lượt 1: tính toạ độ dọc ----
    top = 20
    head_h = 40 if any(len(x) > 1 for x in names) else 30
    y = top + head_h + 62 + 18   # chừa chỗ cho hình người
    ops = []  # (kind, y, data)
    stack = []
    num = 0
    for it in items:
        k = it[0]
        if k == "msg":
            num += 1
            ls = numbered(num, it[3])
            a, b = idx[it[1]], idx[it[2]]
            y += len(ls) * FS * 1.2 + 4
            if a == b:
                ops.append(("self", y, (a, ls, it[4]))); y += 26
            else:
                ops.append(("msg", y, (a, b, ls, it[4]))); y += 14
            for fr in stack:
                fr["cols"].update({a, b})
        elif k == "note":
            ls = lines_of(it[3], 420 if it[1] == "over" else 230)
            h = len(ls) * FS * 1.25 + 10
            cols = [idx[c] for c in it[2]]
            ops.append(("note", y, (it[1], cols, ls, h))); y += h + 14
            for fr in stack:
                fr["cols"].update(cols)
        elif k in ("alt", "opt", "loop"):
            y += 8
            fr = {"kind": k, "y0": y, "labels": [(y, it[1])], "cols": set()}
            stack.append(fr); y += 26
        elif k == "else":
            y += 6
            stack[-1]["labels"].append((y, it[1])); y += 22
        elif k == "end":
            fr = stack.pop(); y += 8
            fr["y1"] = y; fr["depth"] = len(stack)
            for p in stack:
                p["cols"].update(fr["cols"])
            ops.append(("frame", fr["y0"], fr)); y += 8
    bottom = y + 16
    H = int(bottom + head_h + 20)
    s = SVG(W, H)

    # ---- khung (vẽ trước để nằm dưới) ----
    for kind, yy, d in ops:
        if kind != "frame":
            continue
        c0, c1 = min(d["cols"]), max(d["cols"])
        inset = 12 + 0 * d["depth"]
        x0 = xs[c0] - 70 + 8 * d["depth"]
        x1 = xs[c1] + 70 - 8 * d["depth"]
        if c1 == n - 1:
            x1 = max(x1, W - 10 - 8 * d["depth"])
        x1 = min(x1, W - 10 - 8 * d["depth"])
        x0 = max(x0, 8 + 8 * d["depth"])
        s.rect(x0, d["y0"], x1 - x0, d["y1"] - d["y0"], fill="none")
        t = d["kind"]
        tw = text_w(t, FS, True) + 16
        s.el.append(f'<path d="M{x0},{d["y0"]} L{x0+tw},{d["y0"]} L{x0+tw},{d["y0"]+12} L{x0+tw-7},{d["y0"]+19} '
                    f'L{x0},{d["y0"]+19} Z" fill="{GRAY}" stroke="black" stroke-width="0.9"/>')
        s.text(x0 + tw / 2 - 3, d["y0"] + 14, t, FS, True)
        for i, (ly, lab) in enumerate(d["labels"]):
            if i > 0:
                s.el.append(f'<line x1="{x0}" y1="{ly}" x2="{x1}" y2="{ly}" stroke="black" stroke-width="0.9" stroke-dasharray="5 3"/>')
            s.text((x0 + tw + 8) if i == 0 else (x0 + 8), ly + 14, f"[{lab}]", FS, True, anchor="start")

    # ---- đầu / đuôi đối tượng + đường đời ----
    for i, (k, nm, actor) in enumerate(parts):
        x = xs[i]
        s.el.append(f'<line x1="{x}" y1="{top+head_h+62}" x2="{x}" y2="{bottom}" stroke="black" stroke-width="0.8" stroke-dasharray="5 4"/>')
        for yy in (top + 62, bottom):
            if actor:
                pass
            s.rect(x - pw[i] / 2, yy, pw[i], head_h, fill=GRAY, rx=3)
            s.lines(x, yy + head_h / 2, names[i], NS, True, lh=1.15)
        if actor:
            s.actor(x, top, "", 10)

    # ---- thông điệp / ghi chú ----
    for kind, yy, d in ops:
        if kind == "msg":
            a, b, ls, ret = d
            xa, xb = xs[a], xs[b]
            s.path([(xa, yy), (xb, yy)], end=("open" if ret else "arr"), dash=ret)
            cx = (xa + xb) / 2
            lw = max(text_w(l, FS) for l in ls) + 6
            lh = len(ls) * FS * 1.2
            s.el.append(f'<rect x="{cx-lw/2:.1f}" y="{yy-3-lh:.1f}" width="{lw:.1f}" height="{lh:.1f}" fill="white"/>')
            for j, l in enumerate(ls):
                s.text(cx, yy - 5 - (len(ls) - 1 - j) * FS * 1.2, l, FS)
        elif kind == "self":
            a, ls, ret = d
            x = xs[a]
            s.path([(x, yy), (x + 34, yy), (x + 34, yy + 18), (x, yy + 18)], end="arr")
            lw = max(text_w(l, FS) for l in ls) + 6
            lh = len(ls) * FS * 1.2
            s.el.append(f'<rect x="{x+5:.1f}" y="{yy-3-lh:.1f}" width="{lw:.1f}" height="{lh:.1f}" fill="white"/>')
            for j, l in enumerate(ls):
                s.text(x + 8, yy - 5 - (len(ls) - 1 - j) * FS * 1.2, l, FS, anchor="start")
        elif kind == "note":
            pos, cols, ls, h = d
            if pos == "over":
                x0 = xs[min(cols)] - 60; x1 = xs[max(cols)] + 60
                w = max(x1 - x0, max(text_w(l, FS) for l in ls) + 20)
                x0 = (xs[min(cols)] + xs[max(cols)]) / 2 - w / 2
            else:
                w = max(text_w(l, FS) for l in ls) + 20
                x0 = xs[cols[0]] + 12
            f = 9
            s.el.append(f'<path d="M{x0},{yy} L{x0+w-f},{yy} L{x0+w},{yy+f} L{x0+w},{yy+h} L{x0},{yy+h} Z" '
                        f'fill="{LIGHT}" stroke="black" stroke-width="0.9"/>')
            s.el.append(f'<path d="M{x0+w-f},{yy} L{x0+w-f},{yy+f} L{x0+w},{yy+f}" fill="none" stroke="black" stroke-width="0.9"/>')
            for j, l in enumerate(ls):
                s.text(x0 + 10, yy + 5 + (j + 0.85) * FS * 1.25, l, FS, anchor="start")
    s.save(base)
    return W, H
