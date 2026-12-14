"""Мини-набор для моделей: фаски, цилиндры вращения, кровли. Чистый Python.
Система координат Unity: x вправо, y вверх, z вперёд. Передняя грань треугольника та,
куда смотрит векторное произведение (b-a)x(c-a): для такого порядка вершин Unity рисует лицо."""
import math
from palette import IDX


def add(a, b): return (a[0] + b[0], a[1] + b[1], a[2] + b[2])
def sub(a, b): return (a[0] - b[0], a[1] - b[1], a[2] - b[2])
def mul(a, k): return (a[0] * k, a[1] * k, a[2] * k)
def dot(a, b): return a[0] * b[0] + a[1] * b[1] + a[2] * b[2]
def cross(a, b): return (a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0])


def norm(a):
    l = math.sqrt(dot(a, a))
    return (0.0, 1.0, 0.0) if l < 1e-9 else (a[0] / l, a[1] / l, a[2] / l)


def rot_matrix(rx, ry, rz):
    """Порядок поворотов как в Unity: сначала Z, потом X, потом Y (углы в градусах)."""
    x, y, z = math.radians(rx), math.radians(ry), math.radians(rz)
    cx, sx, cy, sy, cz, sz = math.cos(x), math.sin(x), math.cos(y), math.sin(y), math.cos(z), math.sin(z)
    Rx = ((1, 0, 0), (0, cx, -sx), (0, sx, cx))
    Ry = ((cy, 0, sy), (0, 1, 0), (-sy, 0, cy))
    Rz = ((cz, -sz, 0), (sz, cz, 0), (0, 0, 1))

    def mm(A, B):
        return tuple(tuple(sum(A[i][k] * B[k][j] for k in range(3)) for j in range(3)) for i in range(3))
    return mm(Ry, mm(Rx, Rz))


def apply(R, v):
    return (R[0][0] * v[0] + R[0][1] * v[1] + R[0][2] * v[2],
            R[1][0] * v[0] + R[1][1] * v[1] + R[1][2] * v[2],
            R[2][0] * v[0] + R[2][1] * v[1] + R[2][2] * v[2])


class Mesh:
    def __init__(self):
        self.pos, self.nrm, self.col, self.idx = [], [], [], []

    def _v(self, p, n, c):
        self.pos.append(p)
        self.nrm.append(n)
        self.col.append(IDX[c] if isinstance(c, str) else c)
        return len(self.pos) - 1

    def polyn(self, pts, nrms, c):
        """Выпуклый многоугольник с нормалями в вершинах. Порядок вершин подбирается сам."""
        if len(pts) == 3 and len(set(pts)) < 3:
            return
        avg = norm((sum(n[0] for n in nrms), sum(n[1] for n in nrms), sum(n[2] for n in nrms)))
        if dot(cross(sub(pts[1], pts[0]), sub(pts[2], pts[0])), avg) < 0:
            pts, nrms = pts[::-1], nrms[::-1]
        ids = [self._v(p, n, c) for p, n in zip(pts, nrms)]
        for i in range(1, len(ids) - 1):
            self.idx += [ids[0], ids[i], ids[i + 1]]

    def poly(self, pts, n, c):
        self.polyn(pts, [n] * len(pts), c)

    def append(self, other, pos=(0, 0, 0), rot=(0, 0, 0)):
        R = rot_matrix(*rot)
        base = len(self.pos)
        for p, n, c in zip(other.pos, other.nrm, other.col):
            self.pos.append(add(apply(R, p), pos))
            self.nrm.append(apply(R, n))
            self.col.append(c)
        self.idx += [base + i for i in other.idx]

    def bounds(self):
        xs, ys, zs = zip(*self.pos)
        return (min(xs), min(ys), min(zs)), (max(xs), max(ys), max(zs))


# ---------------------------------------------------------------------------- примитивы

def box(m, pos, size, col, rot=(0, 0, 0), bevel=0.03, top=None, front=None):
    """Параллелепипед с фасками. Низ не строим: его закрывает земля. top/front перекрашивают грани."""
    hx, hy, hz = size[0] / 2, size[1] / 2, size[2] / 2
    b = min(bevel, hx * 0.9, hy * 0.9, hz * 0.9)
    tc = top if top is not None else col
    fc = front if front is not None else col
    t = Mesh()
    ylo, yhi = -hy, hy - b
    X, Z = hx - b, hz - b
    t.poly([(-X, hy, -Z), (X, hy, -Z), (X, hy, Z), (-X, hy, Z)], (0, 1, 0), tc)
    t.poly([(-X, ylo, hz), (X, ylo, hz), (X, yhi, hz), (-X, yhi, hz)], (0, 0, 1), fc)
    t.poly([(-X, ylo, -hz), (X, ylo, -hz), (X, yhi, -hz), (-X, yhi, -hz)], (0, 0, -1), col)
    t.poly([(hx, ylo, -Z), (hx, ylo, Z), (hx, yhi, Z), (hx, yhi, -Z)], (1, 0, 0), col)
    t.poly([(-hx, ylo, -Z), (-hx, ylo, Z), (-hx, yhi, Z), (-hx, yhi, -Z)], (-1, 0, 0), col)
    if b > 0.004:
        s2 = math.sqrt(0.5)
        t.poly([(-X, hy, Z), (X, hy, Z), (X, yhi, hz), (-X, yhi, hz)], (0, s2, s2), tc)
        t.poly([(-X, hy, -Z), (X, hy, -Z), (X, yhi, -hz), (-X, yhi, -hz)], (0, s2, -s2), tc)
        t.poly([(X, hy, -Z), (X, hy, Z), (hx, yhi, Z), (hx, yhi, -Z)], (s2, s2, 0), tc)
        t.poly([(-X, hy, -Z), (-X, hy, Z), (-hx, yhi, Z), (-hx, yhi, -Z)], (-s2, s2, 0), tc)
        for sx in (-1, 1):
            for sz in (-1, 1):
                t.poly([(sx * X, ylo, sz * hz), (sx * hx, ylo, sz * Z), (sx * hx, yhi, sz * Z), (sx * X, yhi, sz * hz)],
                       norm((sx, 0, sz)), col)
                t.poly([(sx * X, hy, sz * Z), (sx * hx, yhi, sz * Z), (sx * X, yhi, sz * hz)],
                       norm((sx, 1, sz)), tc)
    m.append(t, pos, rot)


def lathe(m, pos, profile, col, sides=14, rot=(0, 0, 0), smooth=False, faceted=False, cols=None):
    """Тело вращения по профилю [(радиус, высота), ...] снизу вверх.
    smooth: сгладить нормали вдоль профиля (купола). faceted: плоские грани вокруг (кристаллы)."""
    t = Mesh()
    segs = len(profile) - 1
    seg_n = []
    for i in range(segs):
        (r0, y0), (r1, y1) = profile[i], profile[i + 1]
        n = norm((y1 - y0, -(r1 - r0), 0))   # (радиальная, вертикальная) компоненты наружу
        seg_n.append((n[0], n[1]))

    def point_normal(j):
        if not smooth or j == 0:
            return seg_n[min(j, segs - 1)]
        if j == segs:
            return seg_n[segs - 1]
        a, b = seg_n[j - 1], seg_n[j]
        n = norm((a[0] + b[0], a[1] + b[1], 0))
        return (n[0], n[1])

    def P(r, y, a):
        return (r * math.cos(a), y, r * math.sin(a))

    def N(nr, a):
        return (nr[0] * math.cos(a), nr[1], nr[0] * math.sin(a))

    for i in range(segs):
        (r0, y0), (r1, y1) = profile[i], profile[i + 1]
        c = cols[i] if cols else col
        nb = point_normal(i) if smooth else seg_n[i]
        nt = point_normal(i + 1) if smooth else seg_n[i]
        for k in range(sides):
            a0 = 2 * math.pi * k / sides
            a1 = 2 * math.pi * (k + 1) / sides
            am = (a0 + a1) / 2
            if faceted:
                n = [N(seg_n[i], am)] * 4
            else:
                n = [N(nb, a0), N(nb, a1), N(nt, a1), N(nt, a0)]
            pts = [P(r0, y0, a0), P(r0, y0, a1), P(r1, y1, a1), P(r1, y1, a0)]
            if r0 < 1e-6:
                pts, n = pts[1:], n[1:]
            elif r1 < 1e-6:
                pts, n = pts[:3], n[:3]
            t.polyn(pts, n, c)
    m.append(t, pos, rot)


def cyl(m, pos, radius, height, col, sides=14, bevel=0.0, top=None, rot=(0, 0, 0)):
    """Цилиндр с основанием в pos.y. bevel скругляет верхнюю кромку."""
    tc = top if top is not None else col
    if bevel > 0.003:
        prof = [(radius, 0), (radius, height - bevel), (radius - bevel, height), (0, height)]
        lathe(m, pos, prof, col, sides, rot, cols=[col, tc, tc])
    else:
        lathe(m, pos, [(radius, 0), (radius, height), (0, height)], col, sides, rot, cols=[col, tc])


def ball(m, pos, radius, col, sides=12, rings=6, rot=(0, 0, 0), cut=0.0):
    """Шар (или купол при cut>0: отрезается нижняя часть) с центром в pos."""
    prof = []
    for i in range(rings + 1):
        a = -math.pi / 2 + math.pi * i / rings
        r, y = radius * math.cos(a), radius * math.sin(a)
        if y >= -radius + cut:
            prof.append((max(r, 0.0), y))
    lathe(m, pos, prof, col, sides, rot, smooth=True)


def gable(m, pos, size, col, rot=(0, 0, 0), ends=None):
    """Двускатная крыша: ширина x, высота конька y, длина z. Основание в pos.y."""
    w, h, l = size[0] / 2, size[1], size[2] / 2
    ec = ends if ends is not None else col
    t = Mesh()
    ns = norm((h, w, 0))
    t.poly([(-w, 0, -l), (-w, 0, l), (0, h, l), (0, h, -l)], (-ns[0], ns[1], 0), col)
    t.poly([(w, 0, -l), (w, 0, l), (0, h, l), (0, h, -l)], (ns[0], ns[1], 0), col)
    t.poly([(-w, 0, l), (w, 0, l), (0, h, l)], (0, 0, 1), ec)
    t.poly([(-w, 0, -l), (w, 0, -l), (0, h, -l)], (0, 0, -1), ec)
    m.append(t, pos, rot)


# ---------------------------------------------------------------------------- сохранение

def smooth_normals(mesh):
    """Сглаженная нормаль для контура: общая для всех вершин в одной точке, иначе на рёбрах будут щели."""
    acc = {}
    for p, n in zip(mesh.pos, mesh.nrm):
        key = (round(p[0], 3), round(p[1], 3), round(p[2], 3))
        a = acc.get(key, (0, 0, 0))
        acc[key] = add(a, n)
    return [norm(acc[(round(p[0], 3), round(p[1], 3), round(p[2], 3))]) for p in mesh.pos]
