import sys, math
import numpy as np
from preview import *
from models import MODELS
import kit

names = sys.argv[1:] or list(MODELS)
# Контактный лист: каждая модель крупно
cols = 4
tile = 420
rows = (len(names) + cols - 1) // cols
sheet = Image.new('RGB', (cols * tile, rows * tile))
for n, name in enumerate(names):
    m = MODELS[name]()
    cv = Canvas(tile, tile, 160, (0, 95))
    disc(cv, 0, 0, 1.5, 0.0, (0.28, 0.36, 0.5))
    draw_mesh(cv, m, (0, 0, 0), yaw=180.0, scale=(1, 1, 1), frost=0.15 if name in ('furnace',) else 0.7)
    sheet.paste(Image.fromarray((np.clip(cv.color, 0, 1) * 255).astype(np.uint8)), ((n % cols) * tile, (n // cols) * tile))
    lo, hi = m.bounds()
    print(f"{name:14s} verts={len(m.pos):5d} tris={len(m.idx)//3:5d} h={hi[1]:.2f} size=({hi[0]-lo[0]:.2f},{hi[2]-lo[2]:.2f})")
sheet.save('/tmp/models_sheet.png')
