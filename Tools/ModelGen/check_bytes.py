"""Независимое чтение models.bytes по описанию формата: проверяет, что файл целый и совпадает с моделями."""
import struct, sys
import build, kit
from models import MODELS

data = open(build.OUT, 'rb').read()
o = 0
assert data[:4] == b'STM1'; o = 4
n = data[o]; o += 1; o += n * 4
(count,) = struct.unpack_from('<H', data, o); o += 2
assert count == len(MODELS), count
for _ in range(count):
    l = data[o]; o += 1
    name = data[o:o + l].decode(); o += l
    vc, ic = struct.unpack_from('<HI', data, o); o += 6
    pos = [struct.unpack_from('<3h', data, o + 6 * i) for i in range(vc)]; o += 6 * vc
    o += 3 * vc; o += 3 * vc; o += vc; o += 2 * ic
    ref = MODELS[name]()
    assert vc == len(ref.pos) and ic == len(ref.idx), name
    err = max(abs(pos[i][k] / 4096.0 - ref.pos[i][k]) for i in range(vc) for k in range(3))
    assert err < 0.0003, (name, err)
assert o == len(data), (o, len(data))
print('OK, файл целый:', len(data), 'байт')
