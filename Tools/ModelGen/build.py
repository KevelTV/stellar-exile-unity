"""Собирает все модели в один файл Assets/StellarExile/Resources/Models/models.bytes.
Запуск из любой папки:  python3 build.py
Формат (little-endian): 'STM1', палитра, модели. Читает его Scripts/ModelLib.cs.
  палитра: u8 число цветов, затем на цвет r,g,b,a  (a: 0 обычный, 128 питаемый свет, 255 всегда светится)
  u16 число моделей, на модель: u8 длина имени, имя, u16 вершин, u32 индексов, затем массивы:
  позиции int16*3 (в 1/4096 единицы), нормали int8*3 (в 1/127), сглаженные нормали int8*3 (для контура),
  индекс палитры u8, индексы треугольников u16."""
import os, struct, sys
from palette import PALETTE
import kit
from models import MODELS

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'StellarExile', 'Resources', 'Models', 'models.bytes')
POS_SCALE = 4096.0


def q8(v):
    return max(-127, min(127, int(round(v * 127))))


def write(path=OUT):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    out = bytearray(b'STM1')
    out += struct.pack('<B', len(PALETTE))
    for name, rgb, flag in PALETTE:
        out += struct.pack('<4B', (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255, {0: 0, 1: 128, 2: 255}[flag])
    out += struct.pack('<H', len(MODELS))
    for name, fn in MODELS.items():
        m = fn()
        sn = kit.smooth_normals(m)
        assert len(m.pos) < 65535, name
        nb = name.encode('ascii')
        out += struct.pack('<B', len(nb)) + nb
        out += struct.pack('<HI', len(m.pos), len(m.idx))
        for p in m.pos:
            for c in p:
                v = int(round(c * POS_SCALE))
                assert -32768 <= v <= 32767, (name, p)
                out += struct.pack('<h', v)
        for n in m.nrm:
            out += struct.pack('<3b', q8(n[0]), q8(n[1]), q8(n[2]))
        for n in sn:
            out += struct.pack('<3b', q8(n[0]), q8(n[1]), q8(n[2]))
        out += bytes(m.col)
        for i in m.idx:
            out += struct.pack('<H', i)
    with open(path, 'wb') as f:
        f.write(out)
    return len(out)


if __name__ == '__main__':
    size = write()
    print('models.bytes:', size, 'байт,', len(MODELS), 'моделей')
