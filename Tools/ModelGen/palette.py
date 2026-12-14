# Палитра для всех моделей. Каждая модель красится индексами из этой таблицы, а не отдельными
# текстурами: одна крошечная текстура на всю игру, тысячи цветов не нужны.
# flag: 0 обычный цвет, 1 «питаемый» свет (окна: тускнеет без энергии), 2 всегда светится
PALETTE = []
IDX = {}


def _p(name, rgb, flag=0):
    IDX[name] = len(PALETTE)
    PALETTE.append((name, rgb, flag))


# Корпуса и металл
_p('hull', 0x7C96B8)
_p('hull_dark', 0x3D506E)
_p('hull_light', 0xC3D5E8)
_p('hull_blue', 0x4F7FB5)
_p('metal_light', 0xA9B7C8)
_p('pipe', 0x58667D)
_p('tank', 0x9DB2C6)
_p('black', 0x262B35)
_p('white', 0xEAF2FA)
# Крыши и акценты
_p('roof_violet', 0x56477F)
_p('roof_red', 0xC0394B)
_p('roof_teal', 0x2AA6A0)
_p('warn', 0xFFB02E)
_p('red', 0xF0525A)
_p('red_dark', 0xB83A42)
# Земля, дерево, брезент
_p('rust', 0xD0794B)
_p('rust_dark', 0x9A5233)
_p('olive', 0x86A765)
_p('olive_dark', 0x5E7C45)
_p('wood', 0x8A6038)
_p('sand', 0xC9B48A)
_p('rock', 0x5F7396)
_p('rock_dark', 0x4D607F)
# Кристаллы
_p('crystal_cyan', 0x2FD6EA)
_p('crystal_teal', 0x1FA5C8)
_p('crystal_violet', 0x8A6CFF)
# Люди
_p('suit', 0xFF8A3D)
_p('helmet', 0xE8EEF5)
# Свет
_p('win_amber', 0xFFD54F, 1)
_p('win_cyan', 0x6FEFFF, 1)
_p('em_cyan', 0x35E6FF, 2)
_p('em_orange', 0xFF7A1A, 2)
_p('em_red', 0xFF4D4D, 2)
_p('em_amber', 0xFFD54F, 2)
_p('em_white', 0xF5FBFF, 2)

SIZE = 16   # палитра лежит в текстуре SIZE x SIZE


def uv(index):
    """Центр ячейки палитры: v растёт вверх, как в Unity."""
    return ((index % SIZE + 0.5) / SIZE, (index // SIZE + 0.5) / SIZE)
