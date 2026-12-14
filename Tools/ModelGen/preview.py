"""Превью моделей без Unity: программный рендер с той же камерой и тем же освещением, что в игре.
Нужен numpy и Pillow. Показывает, как модели будут выглядеть: контур, иней, тона, окна."""
import math
import numpy as np
from PIL import Image
from palette import PALETTE
import kit

PITCH, YAW = 58.0, 45.0
FWD = kit.norm((math.cos(math.radians(PITCH)) * math.sin(math.radians(YAW)), -math.sin(math.radians(PITCH)),
                math.cos(math.radians(PITCH)) * math.cos(math.radians(YAW))))
RIGHT = (math.cos(math.radians(YAW)), 0.0, -math.sin(math.radians(YAW)))
UP = kit.norm(kit.cross(FWD, RIGHT))
UP = UP if UP[1] > 0 else kit.mul(UP, -1)

LIGHT = kit.norm((-0.15, 0.8, 0.55))
SHADOW_COL = np.array([0.42, 0.48, 0.70])
LIGHT_COL = np.array([1.08, 1.06, 1.0])
FROST_COL = np.array([0.91, 0.945, 0.98])
OUTLINE_COL = np.array([0.04, 0.07, 0.14])


def smoothstep(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


class Canvas:
    def __init__(self, w, h, scale, center, bg=(0.02, 0.03, 0.06)):
        self.w, self.h, self.s = w, h, scale
        self.cx, self.cy = w / 2 + center[0], h / 2 + center[1]
        self.color = np.zeros((h, w, 3)) + np.array(bg)
        self.depth = np.full((h, w), 1e9)

    def project(self, p):
        return (self.cx + kit.dot(p, RIGHT) * self.s, self.cy - kit.dot(p, UP) * self.s, kit.dot(p, FWD))

    def tri(self, sp, shade, cull_front=False):
        """sp: три вершины (x, y, глубина); shade(bary, depth) -> rgb."""
        (x0, y0, z0), (x1, y1, z1), (x2, y2, z2) = sp
        minx = max(int(math.floor(min(x0, x1, x2))), 0)
        maxx = min(int(math.ceil(max(x0, x1, x2))), self.w - 1)
        miny = max(int(math.floor(min(y0, y1, y2))), 0)
        maxy = min(int(math.ceil(max(y0, y1, y2))), self.h - 1)
        if minx > maxx or miny > maxy:
            return
        den = (y1 - y2) * (x0 - x2) + (x2 - x1) * (y0 - y2)
        if abs(den) < 1e-9:
            return
        xs, ys = np.meshgrid(np.arange(minx, maxx + 1) + 0.5, np.arange(miny, maxy + 1) + 0.5)
        a = ((y1 - y2) * (xs - x2) + (x2 - x1) * (ys - y2)) / den
        b = ((y2 - y0) * (xs - x2) + (x0 - x2) * (ys - y2)) / den
        c = 1 - a - b
        inside = (a >= -1e-6) & (b >= -1e-6) & (c >= -1e-6)
        if not inside.any():
            return
        z = a * z0 + b * z1 + c * z2
        d = self.depth[miny:maxy + 1, minx:maxx + 1]
        ok = inside & (z < d)
        if not ok.any():
            return
        rgb = shade(a[ok], b[ok], c[ok], z[ok])
        self.color[miny:maxy + 1, minx:maxx + 1][ok] = rgb
        d[ok] = z[ok]


def draw_mesh(cv, mesh, origin, yaw=0.0, scale=(1, 1, 1), frost=0.85, outline_px=2.5):
    R = kit.rot_matrix(0, yaw, 0)
    world, wn, sn = [], [], kit.smooth_normals(mesh)
    for p, n in zip(mesh.pos, mesh.nrm):
        q = kit.apply(R, (p[0] * scale[0], p[1] * scale[1], p[2] * scale[2]))
        world.append(kit.add(q, origin))
        wn.append(kit.norm(kit.apply(R, (n[0] / scale[0], n[1] / scale[1], n[2] / scale[2]))))
    swn = [kit.norm(kit.apply(R, (n[0] / scale[0], n[1] / scale[1], n[2] / scale[2]))) for n in sn]
    proj = [cv.project(p) for p in world]
    tris = [(mesh.idx[i], mesh.idx[i + 1], mesh.idx[i + 2]) for i in range(0, len(mesh.idx), 3)]

    # Контур: задние грани, вершины сдвинуты по экранной нормали
    for (i, j, k) in tris:
        n = kit.cross(kit.sub(world[j], world[i]), kit.sub(world[k], world[i]))
        if kit.dot(n, FWD) < 0:
            continue   # Cull Front: рисуем только то, что смотрит от камеры
        sp = []
        for v in (i, j, k):
            x, y, z = proj[v]
            dx, dy = kit.dot(swn[v], RIGHT), -kit.dot(swn[v], UP)
            l = math.hypot(dx, dy) or 1
            sp.append((x + dx / l * outline_px, y + dy / l * outline_px, z))
        cv.tri(sp, lambda a, b, c, z: OUTLINE_COL)

    for (i, j, k) in tris:
        n = kit.cross(kit.sub(world[j], world[i]), kit.sub(world[k], world[i]))
        if kit.dot(n, FWD) >= 0:
            continue   # Cull Back
        P = (proj[i], proj[j], proj[k])
        cols = [mesh.col[i], mesh.col[j], mesh.col[k]]
        nrms = (wn[i], wn[j], wn[k])
        wy = (world[i][1], world[j][1], world[k][1])

        def shade(a, b, c, z, cols=cols, nrms=nrms, wy=wy):
            idx = cols[0]
            name, rgb, flag = PALETTE[idx]
            base = np.array([(rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255]) / 255.0
            if flag == 2:
                return np.tile(base, (len(a), 1))
            if flag == 1:
                return np.tile(base * 0.95, (len(a), 1))
            nx = a * nrms[0][0] + b * nrms[1][0] + c * nrms[2][0]
            ny = a * nrms[0][1] + b * nrms[1][1] + c * nrms[2][1]
            nz = a * nrms[0][2] + b * nrms[1][2] + c * nrms[2][2]
            l = np.sqrt(nx * nx + ny * ny + nz * nz) + 1e-9
            nx, ny, nz = nx / l, ny / l, nz / l
            ndl = nx * LIGHT[0] + ny * LIGHT[1] + nz * LIGHT[2]
            lit = smoothstep(-0.2, 0.45, ndl)[:, None]
            toon = SHADOW_COL * (1 - lit) + LIGHT_COL * lit
            y = a * wy[0] + b * wy[1] + c * wy[2]
            ao = (0.72 + 0.28 * np.clip(y * 0.8 + 0.3, 0, 1))[:, None]
            sat = base.max() - base.min()
            keep = 1.0 - float(smoothstep(0.25, 0.6, sat))   # яркие акценты иней не закрывает
            up = smoothstep(0.7, 0.92, ny)[:, None] * frost * keep
            alb = base * (1 - up) + FROST_COL * up
            return np.clip(alb * toon * ao, 0, 1)
        cv.tri(P, shade)


def flat_poly(cv, pts, rgb, light=True):
    base = np.array(rgb)
    for i in range(1, len(pts) - 1):
        sp = [cv.project(pts[0]), cv.project(pts[i]), cv.project(pts[i + 1])]
        col = np.clip(base * (SHADOW_COL * (1 - smoothstep(-0.2, 0.45, LIGHT[1])) + LIGHT_COL * smoothstep(-0.2, 0.45, LIGHT[1])) * 0.9, 0, 1)
        cv.tri(sp, lambda a, b, c, z, col=col: np.tile(col, (len(a), 1)))


def disc(cv, cx, cz, r, y, rgb, n=48):
    pts = [(cx + r * math.cos(2 * math.pi * k / n), y, cz + r * math.sin(2 * math.pi * k / n)) for k in range(n)]
    flat_poly(cv, pts, rgb)


def save(cv, path, upscale=1):
    img = Image.fromarray((np.clip(cv.color, 0, 1) * 255).astype(np.uint8))
    if upscale != 1:
        img = img.resize((img.width * upscale, img.height * upscale), Image.LANCZOS)
    img.save(path)
