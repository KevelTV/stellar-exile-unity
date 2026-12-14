"""Превью всей карты: те же координаты зданий, масштаб и камера, что в Unity (ColonyCity.Layout)."""
import sys, math, random
import numpy as np
from preview import *
from models import MODELS

LAYOUT = [(0, 0), (-5.4, 0.6), (2.4, -3.6), (5.4, -1.2), (-4.4, 3.6), (-5.2, -4.6), (-0.6, 4.6), (-2.6, -2.2), (3.0, 2.6), (7.0, 3.4)]
NAMES = ['reactor_base', 'scrapyard', 'refinery', 'barracks', 'camp', 'lab', 'infirmary', 'furnace', 'housing', 'beacon']
MODEL_SCALE = 1.7
GROW = 1.0

def build(size, w, h, focus=(0, 0), levels=None, path='/tmp/scene.png'):
    ppu = h / (2 * size)
    # центр кадра смещён: камера смотрит в focus
    fx = focus[0] * kit.dot((1, 0, 0), RIGHT) + focus[1] * kit.dot((0, 0, 1), RIGHT)
    fy = focus[0] * kit.dot((1, 0, 0), UP) + focus[1] * kit.dot((0, 0, 1), UP)
    cv = Canvas(w, h, ppu, (-fx * ppu, fy * ppu), bg=(0.02, 0.03, 0.07))
    R = 9.6
    disc(cv, 0, 0, R + 0.35, -0.25, (0.10, 0.13, 0.22))
    disc(cv, 0, 0, R, 0.0, (0.30, 0.42, 0.60))
    rnd = random.Random(5)
    for _ in range(9):
        a = rnd.uniform(0, 6.28); r = math.sqrt(rnd.random()) * (R - 2)
        disc(cv, r * math.cos(a), r * math.sin(a), rnd.uniform(1.3, 2.5), 0.03, rnd.choice([(0.35, 0.48, 0.67), (0.26, 0.37, 0.54)]))
    # дороги
    for i in range(1, len(LAYOUT)):
        x, z = LAYOUT[i]; L = math.hypot(x, z); dx, dz = x / L, z / L; px, pz = -dz * 0.4, dx * 0.4
        flat_poly(cv, [(px, 0.045, pz), (-px, 0.045, -pz), (x - px, 0.045, z - pz), (x + px, 0.045, z + pz)], (0.37, 0.50, 0.70))
        flat_poly(cv, [(px * .09, 0.05, pz * .09), (-px * .09, 0.05, -pz * .09), (x * .9 - px * .09, 0.05, z * .9 - pz * .09), (x * .9 + px * .09, 0.05, z * .9 + pz * .09)], (0.14, 0.72, 0.8))
    disc(cv, 0, 0, 2.2, 0.06, (0.45, 0.58, 0.78))
    for i in range(1, len(LAYOUT)):
        disc(cv, LAYOUT[i][0], LAYOUT[i][1], 1.6, 0.06, (0.45, 0.58, 0.78))
    # декор
    decor = ['crystal_a', 'crystal_b', 'crystal_c', 'rock_a', 'rock_b', 'crates', 'hull_chunk', 'barrels']
    placed = []
    items = []
    for _ in range(400):
        if len(items) >= 38: break
        a = rnd.uniform(0, 6.28); r = 3.4 + math.sqrt(rnd.random()) * (R - 0.9 - 3.4)
        p = (r * math.cos(a), r * math.sin(a))
        if any(math.hypot(p[0] - q[0], p[1] - q[1]) < 2.5 for q in LAYOUT): continue
        bad = False
        for (x, z) in LAYOUT[1:]:
            L = math.hypot(x, z); t = max(0, min(1, (p[0] * x + p[1] * z) / (L * L)))
            if math.hypot(p[0] - x * t, p[1] - z * t) < 1.0: bad = True
        if bad or any(math.hypot(p[0] - q[0], p[1] - q[1]) < 1.2 for q in placed): continue
        placed.append(p); items.append((p, rnd.choice(decor), rnd.uniform(0, 360)))
    objs = []
    for p, name, yaw in items:
        objs.append((p[0] + p[1], name, (p[0], 0, p[1]), yaw, 1.0, 0.7))
    for i, name in enumerate(NAMES):
        x, z = LAYOUT[i]
        lv = (levels or {}).get(i, 1)
        g = (0.85 + 0.45 * min(1, (lv - 1) / 29)) * GROW if i else 1.0
        sc = MODEL_SCALE * g if i else 1.0
        objs.append((x + z, name, (x, 0, z), 180.0 if i else 0.0, sc, 0.15 if name == 'furnace' else 0.7))
    # дальние рисуем раньше: буфер глубины всё равно решает, порядок нужен только для контуров
    for _, name, pos, yaw, sc, frost in sorted(objs, key=lambda o: -o[0]):
        draw_mesh(cv, MODELS[name](), pos, yaw=yaw, scale=(sc, sc, sc), frost=frost)
    save(cv, path)

if __name__ == '__main__':
    build(4.8, 540, 1170, (-2.0, -1.6), path='/tmp/scene_default.png')
    build(8.5, 540, 1170, (0, 0), path='/tmp/scene_far.png')
