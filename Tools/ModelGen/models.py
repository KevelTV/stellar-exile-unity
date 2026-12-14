"""Описание моделей. Единицы игры: здание занимает примерно ±0.55 по x и z, перед (+Z) смотрит на реактор.
Цвета берутся из palette.py по имени. Чтобы поправить модель: меняй числа и запускай build.py."""
import math
from kit import Mesh, box, lathe, cyl, ball, gable

MODELS = {}


def model(fn):
    MODELS[fn.__name__] = fn
    return fn


def windows(m, xs, y, z, w=0.14, h=0.12, col='win_amber', frame='hull_dark', rot=(0, 0, 0), depth=0.03):
    """Ряд окон на передней стене с рамками."""
    for x in xs:
        box(m, (x, y, z), (w + 0.05, h + 0.05, depth), frame, bevel=0.01)
        box(m, (x, y, z + 0.012), (w, h, depth), col, bevel=0.005)


# ---------------------------------------------------------------------------- реактор

@model
def reactor_base():
    m = Mesh()
    lathe(m, (0, 0, 0), [(1.3, 0), (1.3, 0.2), (1.18, 0.32), (0, 0.32)], 'hull_dark', sides=20)
    lathe(m, (0, 0, 0), [(1.02, 0.32), (1.02, 0.58), (0.92, 0.7), (0, 0.7)], 'hull', sides=20)
    lathe(m, (0, 0, 0), [(1.045, 0.5), (1.045, 0.56), (1.0, 0.56)], 'em_cyan', sides=20)
    for k in range(8):
        a = math.radians(k * 45 + 22.5)
        pos = (1.12 * math.cos(a), 0.0, 1.12 * math.sin(a))
        box(m, pos, (0.2, 0.52, 0.2), 'hull_light', rot=(0, -math.degrees(a), 0), bevel=0.04, top='metal_light')
        box(m, (pos[0], 0.52, pos[2]), (0.1, 0.05, 0.1), 'em_cyan', bevel=0.01)
    lathe(m, (0, 0, 0), [(0.34, 0.7), (0.34, 1.7), (0.42, 1.78), (0.42, 1.95), (0.3, 2.05), (0, 2.05)], 'hull', sides=16,
          cols=['hull', 'hull_dark', 'hull_dark', 'metal_light', 'metal_light'])
    for y in (1.0, 1.35):
        lathe(m, (0, 0, 0), [(0.355, y), (0.355, y + 0.05), (0.33, y + 0.05)], 'em_cyan', sides=16)
    return m


# ---------------------------------------------------------------------------- здания

@model
def scrapyard():
    m = Mesh()
    # Два контейнера со рёбрами жёсткости
    box(m, (-0.27, 0.22, -0.1), (0.56, 0.44, 0.72), 'rust', bevel=0.035, top='rust_dark')
    for i in range(5):
        box(m, (-0.27 - 0.2 + i * 0.1, 0.22, 0.268), (0.03, 0.38, 0.02), 'rust_dark', bevel=0.005)
    box(m, (-0.18, 0.63, -0.08), (0.46, 0.38, 0.58), 'hull_blue', rot=(0, 14, 0), bevel=0.035, top='hull_dark')
    # Куча лома, покрышка, бочка
    box(m, (0.28, 0.1, 0.28), (0.3, 0.2, 0.26), 'hull_dark', rot=(0, 25, 0), bevel=0.04)
    box(m, (0.38, 0.25, 0.22), (0.18, 0.14, 0.2), 'rust_dark', rot=(10, 50, 8), bevel=0.03)
    box(m, (0.15, 0.08, 0.42), (0.2, 0.12, 0.14), 'rust', rot=(0, -20, 12), bevel=0.03)
    lathe(m, (0.02, 0, 0.4), [(0.12, 0), (0.12, 0.1), (0.07, 0.1)], 'black', sides=12)
    cyl(m, (-0.45, 0, 0.35), 0.09, 0.2, 'warn', sides=10, bevel=0.015, top='warn')
    # Кран: башня, ферма, стрела, противовес, трос с магнитом
    box(m, (0.42, 0.56, -0.32), (0.09, 1.12, 0.09), 'warn', bevel=0.015)
    box(m, (0.42, 0.56, -0.32), (0.13, 0.03, 0.13), 'hull_dark', bevel=0.005)
    for k in range(4):
        box(m, (0.42, 0.18 + k * 0.24, -0.32), (0.17, 0.025, 0.025), 'warn', rot=(0, 0, 25 if k % 2 else -25), bevel=0.005)
    box(m, (0.05, 1.1, -0.32), (0.9, 0.07, 0.09), 'warn', bevel=0.012)
    box(m, (0.5, 1.07, -0.32), (0.16, 0.14, 0.14), 'hull_dark', bevel=0.02)
    box(m, (0.42, 0.9, -0.2), (0.16, 0.14, 0.14), 'hull_light', bevel=0.02)
    box(m, (0.42, 0.9, -0.12), (0.1, 0.08, 0.02), 'win_cyan', bevel=0.005)
    box(m, (-0.3, 0.92, -0.32), (0.015, 0.34, 0.015), 'black', bevel=0.0)
    cyl(m, (-0.3, 0.8, -0.32), 0.09, 0.06, 'hull_dark', sides=10)
    box(m, (0.42, 1.2, -0.32), (0.06, 0.06, 0.06), 'em_amber', bevel=0.01)
    return m


@model
def refinery():
    m = Mesh()
    # Баки с куполами и жёлтыми поясами
    lathe(m, (-0.27, 0, 0.0), [(0.29, 0), (0.29, 0.9), (0.26, 0.98), (0.16, 1.04), (0.0, 1.07)], 'tank', sides=14, cols=['tank', 'tank', 'metal_light', 'metal_light'])
    for y in (0.28, 0.66):
        lathe(m, (-0.27, 0, 0.0), [(0.3, y), (0.3, y + 0.06)], 'warn', sides=14)
    lathe(m, (0.32, 0, 0.16), [(0.25, 0), (0.25, 0.7), (0.22, 0.77), (0.13, 0.82), (0.0, 0.84)], 'tank', sides=14, cols=['tank', 'tank', 'metal_light', 'metal_light'])
    lathe(m, (0.32, 0, 0.16), [(0.26, 0.34), (0.26, 0.4)], 'warn', sides=14)
    # Трубы и вентили
    box(m, (0.03, 0.22, 0.1), (0.5, 0.08, 0.08), 'pipe', bevel=0.02)
    box(m, (0.03, 0.22, 0.1), (0.1, 0.1, 0.1), 'hull_dark', bevel=0.02)
    box(m, (-0.02, 0.5, 0.1), (0.07, 0.56, 0.07), 'pipe', bevel=0.015)
    cyl(m, (-0.02, 0.76, 0.1), 0.06, 0.03, 'red', sides=8)
    # Операторская с окнами
    box(m, (0.0, 0.15, -0.38), (0.92, 0.3, 0.3), 'hull_dark', bevel=0.035, top='hull')
    windows(m, (-0.25, 0.0, 0.25), 0.17, -0.225, w=0.16, h=0.1)
    box(m, (0.465, 0.17, -0.38), (0.03, 0.1, 0.2), 'win_amber', bevel=0.005)
    # Факельная труба с пламенем
    cyl(m, (-0.5, 0, 0.36), 0.035, 1.25, 'pipe', sides=8)
    lathe(m, (-0.5, 1.25, 0.36), [(0.06, 0), (0.04, 0.1), (0, 0.2)], 'em_orange', sides=8, smooth=True)
    return m


@model
def barracks():
    m = Mesh()
    box(m, (0, 0.25, 0), (1.15, 0.5, 0.7), 'hull', bevel=0.04, top='hull_light')
    gable(m, (0, 0.5, 0), (1.3, 0.24, 0.82), 'roof_red', ends='hull_dark')
    box(m, (0, 0.28, 0.36), (1.0, 0.07, 0.02), 'warn', bevel=0.0)
    box(m, (0.35, 0.18, 0.36), (0.22, 0.34, 0.03), 'hull_dark', bevel=0.01)
    windows(m, (-0.4, -0.12, 0.16), 0.36, 0.355, w=0.14, h=0.12)
    for z in (-0.18, 0.1):
        box(m, (0.585, 0.34, z), (0.03, 0.12, 0.14), 'win_amber', bevel=0.005)
    box(m, (0.585, 0.27, -0.2), (0.03, 0.06, 0.3), 'warn', bevel=0.0)
    # Дозорная вышка и флаг
    box(m, (-0.5, 0.5, -0.28), (0.2, 0.55, 0.2), 'hull_dark', bevel=0.03)
    gable(m, (-0.5, 0.78, -0.28), (0.3, 0.16, 0.3), 'roof_red', rot=(0, 90, 0), ends='hull_dark')
    box(m, (-0.5, 0.72, -0.17), (0.1, 0.07, 0.02), 'em_amber', bevel=0.005)
    box(m, (0.5, 0.5, -0.25), (0.035, 0.7, 0.035), 'metal_light', bevel=0.0)
    box(m, (0.58, 0.78, -0.25), (0.2, 0.14, 0.015), 'red', bevel=0.0)
    # Мешки с песком у входа
    for i in range(4):
        box(m, (0.15 + i * 0.12, 0.05, 0.48), (0.12, 0.09, 0.1), 'sand', bevel=0.025, rot=(0, (i % 2) * 8, 0))
    for i in range(2):
        box(m, (0.21 + i * 0.12, 0.13, 0.48), (0.12, 0.09, 0.1), 'sand', bevel=0.025)
    return m


@model
def camp():
    m = Mesh()
    for pos, ry, col in (((-0.3, 0.02, 0.05), 12, 'olive'), ((0.33, 0.02, 0.2), -16, 'olive_dark')):
        gable(m, pos, (0.58, 0.46, 0.72), col, rot=(0, ry, 0), ends='hull_dark')
        box(m, (pos[0], 0.12, pos[2] + 0.37), (0.2, 0.22, 0.02), 'black', rot=(0, ry, 0), bevel=0.005)
    # Костёр: камни, брёвна, пламя
    for k in range(7):
        a = math.radians(k * 360 / 7)
        box(m, (0.03 + 0.14 * math.cos(a), 0.03, -0.3 + 0.14 * math.sin(a)), (0.09, 0.07, 0.09), 'rock_dark', rot=(0, k * 30, 0), bevel=0.02)
    box(m, (0.03, 0.08, -0.3), (0.22, 0.05, 0.05), 'wood', rot=(0, 30, 0), bevel=0.01)
    box(m, (0.03, 0.08, -0.3), (0.22, 0.05, 0.05), 'wood', rot=(0, -40, 0), bevel=0.01)
    lathe(m, (0.03, 0.08, -0.3), [(0.08, 0), (0.05, 0.12), (0, 0.26)], 'em_orange', sides=8, smooth=True)
    # Ящики с припасами и флажок
    box(m, (-0.4, 0.1, -0.28), (0.2, 0.2, 0.2), 'rust', bevel=0.025, top='rust_dark', rot=(0, 20, 0))
    box(m, (-0.28, 0.07, -0.34), (0.14, 0.14, 0.14), 'wood', bevel=0.02, rot=(0, -10, 0))
    box(m, (0.5, 0.3, -0.25), (0.03, 0.6, 0.03), 'metal_light', bevel=0.0)
    box(m, (0.56, 0.5, -0.25), (0.14, 0.1, 0.012), 'warn', bevel=0.0)
    return m


@model
def lab():
    m = Mesh()
    box(m, (0, 0.22, 0), (0.96, 0.44, 0.96), 'hull_light', bevel=0.045, top='roof_violet')
    box(m, (0, 0.06, 0.485), (0.96, 0.08, 0.02), 'roof_violet', bevel=0.0)
    windows(m, (-0.28, 0.0, 0.28), 0.22, 0.48, w=0.16, h=0.14, col='win_cyan')
    for z in (-0.25, 0.1):
        box(m, (0.485, 0.22, z), (0.03, 0.14, 0.18), 'win_cyan', bevel=0.005)
    # Купол: основание и стекло
    cyl(m, (0, 0.44, 0), 0.38, 0.07, 'roof_violet', sides=18, bevel=0.015)
    ball(m, (0, 0.51, 0), 0.34, 'em_cyan', sides=16, rings=6, cut=-0.0)
    lathe(m, (0, 0.51, 0), [(0.355, 0.0), (0.355, 0.04), (0.33, 0.04)], 'metal_light', sides=18)
    # Антенна-тарелка и вытяжки
    box(m, (0.4, 0.6, -0.36), (0.05, 0.34, 0.05), 'metal_light', bevel=0.0)
    lathe(m, (0.4, 0.78, -0.36), [(0.17, 0.09), (0.16, 0.06), (0.0, 0.0)], 'white', sides=12, rot=(-35, 0, 0), smooth=True)
    box(m, (-0.38, 0.5, -0.32), (0.18, 0.12, 0.18), 'hull', bevel=0.03)
    box(m, (-0.38, 0.58, -0.32), (0.1, 0.04, 0.1), 'em_cyan', bevel=0.005)
    return m


@model
def infirmary():
    m = Mesh()
    box(m, (0, 0.28, 0), (1.0, 0.56, 0.9), 'white', bevel=0.045, top='hull_light')
    box(m, (0, 0.12, 0.455), (0.4, 0.22, 0.03), 'hull_blue', bevel=0.01)
    box(m, (0, 0.14, 0.472), (0.28, 0.18, 0.02), 'win_cyan', bevel=0.005)
    windows(m, (-0.34, 0.34), 0.34, 0.455, w=0.16, h=0.12, col='win_cyan')
    for z in (-0.2, 0.15):
        box(m, (0.505, 0.34, z), (0.03, 0.14, 0.18), 'win_cyan', bevel=0.005)
    # Красный крест на крыше и на фасаде
    box(m, (0, 0.575, 0), (0.5, 0.025, 0.14), 'red', bevel=0.0)
    box(m, (0, 0.575, 0), (0.14, 0.025, 0.5), 'red', bevel=0.0)
    box(m, (0.34, 0.5, 0.456), (0.18, 0.05, 0.015), 'red', bevel=0.0)
    box(m, (0.34, 0.5, 0.456), (0.05, 0.18, 0.015), 'red', bevel=0.0)
    # Козырёк, вытяжка, вертолётная метка
    box(m, (0, 0.34, 0.52), (0.5, 0.04, 0.14), 'roof_red', bevel=0.01)
    box(m, (-0.36, 0.64, -0.28), (0.22, 0.14, 0.22), 'hull', bevel=0.03)
    box(m, (-0.36, 0.72, -0.28), (0.12, 0.03, 0.12), 'em_cyan', bevel=0.005)
    return m


@model
def furnace():
    m = Mesh()
    box(m, (0, 0.3, 0), (0.98, 0.6, 0.88), 'hull_dark', bevel=0.05, top='black')
    # Топка: светящийся зев и решётка
    box(m, (0.49, 0.3, 0.1), (0.03, 0.12, 0.4), 'em_orange', bevel=0.0)
    box(m, (0, 0.22, 0.44), (0.5, 0.3, 0.03), 'black', bevel=0.01)
    box(m, (0, 0.22, 0.455), (0.4, 0.22, 0.02), 'em_orange', bevel=0.005)
    for i in range(4):
        box(m, (-0.15 + i * 0.1, 0.22, 0.47), (0.02, 0.22, 0.012), 'black', bevel=0.0)
    box(m, (-0.36, 0.45, 0.44), (0.12, 0.05, 0.02), 'em_orange', bevel=0.0)
    box(m, (0.36, 0.45, 0.44), (0.12, 0.05, 0.02), 'em_orange', bevel=0.0)
    # Труба с поясами и огненным ободом
    lathe(m, (0.26, 0, -0.18), [(0.17, 0.55), (0.17, 1.3), (0.21, 1.36), (0.21, 1.4), (0.0, 1.4)], 'hull', sides=14,
          cols=['hull', 'hull_dark', 'hull_dark', 'black'])
    for y in (0.8, 1.05):
        lathe(m, (0.26, 0, -0.18), [(0.18, y), (0.18, y + 0.05)], 'warn', sides=14)
    lathe(m, (0.26, 1.4, -0.18), [(0.17, 0.0), (0.17, 0.02), (0.0, 0.02)], 'em_orange', sides=14)
    # Боковые баки и уголь
    cyl(m, (-0.34, 0.6, -0.2), 0.14, 0.26, 'tank', sides=10, bevel=0.02)
    box(m, (-0.3, 0.07, 0.56), (0.2, 0.14, 0.16), 'black', rot=(0, 15, 0), bevel=0.04)
    box(m, (-0.3, 0.14, 0.56), (0.07, 0.04, 0.07), 'em_orange', bevel=0.005)
    return m


@model
def housing():
    m = Mesh()
    box(m, (0, 0.3, 0), (1.02, 0.6, 0.9), 'hull', bevel=0.045, top='hull_light')
    box(m, (0.04, 0.8, 0), (0.88, 0.4, 0.8), 'hull_light', bevel=0.04, top='hull')
    box(m, (0.1, 1.14, 0), (0.62, 0.3, 0.72), 'hull', bevel=0.04, top='hull_light')
    box(m, (0.1, 1.31, 0), (0.7, 0.05, 0.8), 'roof_teal', bevel=0.015)
    # Окна: три яруса, тёплый свет
    windows(m, (-0.3, -0.1, 0.1, 0.3), 0.38, 0.455, w=0.13, h=0.13)
    for z in (-0.25, 0.0, 0.25):
        box(m, (0.515, 0.38, z), (0.03, 0.13, 0.13), 'win_amber', bevel=0.005)
    windows(m, (-0.22, 0.0, 0.22, 0.44), 0.82, 0.405, w=0.13, h=0.13)
    windows(m, (-0.04, 0.16, 0.36), 1.16, 0.365, w=0.11, h=0.11)
    box(m, (-0.3, 0.12, 0.465), (0.2, 0.22, 0.03), 'hull_dark', bevel=0.01)
    box(m, (-0.3, 0.27, 0.5), (0.32, 0.04, 0.1), 'roof_teal', bevel=0.01)
    # Бак с водой и антенна на крыше
    cyl(m, (0.3, 1.36, -0.15), 0.11, 0.18, 'tank', sides=10, bevel=0.02)
    box(m, (-0.1, 1.46, -0.1), (0.03, 0.34, 0.03), 'metal_light', bevel=0.0)
    box(m, (-0.1, 1.64, -0.1), (0.05, 0.05, 0.05), 'em_red', bevel=0.005)
    return m


@model
def beacon():
    m = Mesh()
    lathe(m, (0, 0, 0), [(0.48, 0), (0.48, 0.14), (0.4, 0.22), (0.0, 0.22)], 'hull_dark', sides=16)
    # Четыре наклонные опоры и центральная мачта
    for k in range(4):
        a = math.radians(k * 90 + 45)
        box(m, (0.17 * math.cos(a), 0.62, 0.17 * math.sin(a)), (0.05, 0.9, 0.05), 'hull',
            rot=(-math.degrees(math.sin(a)) * 0.12, 0, math.degrees(math.cos(a)) * 0.12), bevel=0.01)
    cyl(m, (0, 0.2, 0), 0.1, 1.5, 'hull', sides=10)
    for y in (0.5, 0.95):
        lathe(m, (0, 0, 0), [(0.2, y), (0.2, y + 0.05), (0.1, y + 0.05)], 'metal_light', sides=12)
    lathe(m, (0, 0, 0), [(0.125, 1.12), (0.125, 1.16)], 'em_cyan', sides=10)
    # Верхняя площадка, лампа, тарелки и солнечные панели
    cyl(m, (0, 1.65, 0), 0.22, 0.08, 'hull_dark', sides=12, bevel=0.015)
    ball(m, (0, 1.82, 0), 0.17, 'em_cyan', sides=12, rings=6)
    for sx in (-1, 1):
        box(m, (sx * 0.3, 1.48, 0), (0.28, 0.03, 0.2), 'hull_blue', rot=(0, 0, sx * -22), bevel=0.005)
    box(m, (0.0, 1.69, 0.22), (0.1, 0.08, 0.1), 'white', bevel=0.02)
    return m


# ---------------------------------------------------------------------------- рабочий

@model
def worker():
    m = Mesh()
    for sx in (-1, 1):
        box(m, (sx * 0.05, 0.0, 0.0), (0.07, 0.17, 0.08), 'hull_dark', bevel=0.015)
    box(m, (0, 0.17, 0), (0.2, 0.2, 0.13), 'suit', bevel=0.03, top='warn')
    box(m, (0, 0.2, -0.09), (0.15, 0.17, 0.06), 'hull', bevel=0.02)
    for sx in (-1, 1):
        box(m, (sx * 0.12, 0.2, 0.0), (0.05, 0.14, 0.06), 'suit', bevel=0.015)
    ball(m, (0, 0.46, 0), 0.1, 'helmet', sides=10, rings=5)
    box(m, (0, 0.46, 0.07), (0.13, 0.07, 0.04), 'em_cyan', bevel=0.01)
    return m


# ---------------------------------------------------------------------------- декор

def _spire(m, pos, h, w, tilt, c0, c1='em_cyan'):
    lathe(m, pos, [(w, 0), (w, h * 0.72), (0.0, h)], c0, sides=6, rot=tilt, faceted=True, cols=[c0, c1])


@model
def crystal_a():
    m = Mesh()
    _spire(m, (0, 0, 0), 1.6, 0.24, (4, 0, -5), 'crystal_cyan')
    _spire(m, (0.3, 0, 0.12), 1.05, 0.18, (-6, 30, 12), 'crystal_teal')
    _spire(m, (-0.28, 0, 0.1), 0.8, 0.16, (8, 10, -14), 'crystal_cyan')
    _spire(m, (0.05, 0, -0.3), 0.7, 0.14, (-10, 50, 6), 'crystal_violet')
    return m


@model
def crystal_b():
    m = Mesh()
    _spire(m, (0, 0, 0), 1.3, 0.22, (-5, 20, 6), 'crystal_violet')
    _spire(m, (0.28, 0, 0.0), 0.95, 0.18, (6, 0, -12), 'crystal_cyan')
    _spire(m, (-0.25, 0, 0.18), 0.6, 0.14, (-8, 40, 14), 'crystal_teal')
    return m


@model
def crystal_c():
    m = Mesh()
    _spire(m, (0, 0, 0), 1.9, 0.2, (0, 0, 4), 'crystal_teal')
    _spire(m, (0.25, 0, 0.1), 0.9, 0.17, (5, 0, -10), 'crystal_cyan')
    _spire(m, (-0.2, 0, -0.15), 1.1, 0.17, (-5, 0, 9), 'crystal_cyan')
    _spire(m, (0.0, 0, 0.3), 0.5, 0.13, (10, 0, 0), 'crystal_violet')
    _spire(m, (-0.35, 0, 0.2), 0.45, 0.12, (6, 40, 18), 'crystal_teal')
    return m


@model
def rock_a():
    m = Mesh()
    box(m, (0, 0.25, 0), (1.0, 0.5, 0.8), 'rock', rot=(3, 20, 2), bevel=0.14, top='rock')
    box(m, (0.42, 0.17, 0.22), (0.46, 0.34, 0.4), 'rock_dark', rot=(0, 42, 4), bevel=0.1)
    box(m, (-0.44, 0.13, -0.16), (0.36, 0.26, 0.4), 'rock', rot=(-3, -22, 0), bevel=0.09)
    return m


@model
def rock_b():
    m = Mesh()
    box(m, (0, 0.2, 0), (0.7, 0.4, 0.62), 'rock_dark', rot=(0, -15, -4), bevel=0.12)
    box(m, (-0.3, 0.12, 0.2), (0.4, 0.24, 0.34), 'rock', rot=(2, 30, 0), bevel=0.08)
    return m


@model
def crates():
    m = Mesh()
    box(m, (0, 0.24, 0), (0.5, 0.48, 0.5), 'rust', rot=(0, 10, 0), bevel=0.03, top='rust_dark')
    box(m, (0, 0.24, 0), (0.52, 0.07, 0.52), 'warn', rot=(0, 10, 0), bevel=0.01)
    box(m, (0.46, 0.18, 0.1), (0.4, 0.36, 0.4), 'olive', rot=(0, -20, 0), bevel=0.03, top='olive_dark')
    box(m, (0.2, 0.62, 0.02), (0.36, 0.34, 0.36), 'wood', rot=(0, 35, 0), bevel=0.03)
    return m


@model
def hull_chunk():
    m = Mesh()
    box(m, (0, 0.38, 0), (1.6, 0.14, 0.95), 'hull', rot=(-8, 20, 5), bevel=0.03, top='hull_light')
    box(m, (0, 0.4, 0), (1.62, 0.145, 0.16), 'warn', rot=(-8, 20, 5), bevel=0.01)
    box(m, (0.5, 0.2, -0.1), (0.14, 0.4, 0.14), 'hull_dark', rot=(0, 20, 0), bevel=0.02)
    box(m, (-0.5, 0.14, 0.2), (0.12, 0.28, 0.12), 'hull_dark', rot=(0, 20, 6), bevel=0.02)
    return m


@model
def barrels():
    m = Mesh()
    for (x, z) in ((0, 0), (0.34, 0.1), (0.12, 0.36)):
        cyl(m, (x, 0, z), 0.17, 0.5, 'rust', sides=10, bevel=0.025, top='rust_dark')
        lathe(m, (x, 0, z), [(0.178, 0.12), (0.178, 0.17)], 'hull_dark', sides=10)
        lathe(m, (x, 0, z), [(0.178, 0.33), (0.178, 0.38)], 'hull_dark', sides=10)
    return m
