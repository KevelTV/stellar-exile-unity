#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Собирает пакет обновления: только изменившиеся файлы и список удалений.

  python3 make_update.py --new ПАПКА_С_НОВОЙ_ВЕРСИЕЙ --base ПАПКА_ИЛИ_tree.json --id v8 --from v7 \
      --note "что нового" --note "ещё пункт"

--base: папка прежней версии или файл с хешами (tree.json релиза, либо отчёт --report у пользователя).
Если base это отчёт пользователя, лишние файлы не удаляются (кроме явных --delete).
Результат: stellar_update_<id>.zip в папке --out.
"""
import argparse
import datetime
import json
import sys
import zipfile
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from update import FORMAT, tree_hashes  # noqa: E402


def load_base(arg):
    p = Path(arg)
    if p.is_dir():
        return tree_hashes(p), 'release'
    data = json.loads(p.read_text(encoding='utf-8'))
    tree = data.get('tree') or data.get('files')
    if not isinstance(tree, dict):
        raise SystemExit('в %s нет дерева хешей' % arg)
    return tree, data.get('kind', 'release')


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--new', required=True)
    ap.add_argument('--base', required=True)
    ap.add_argument('--id', required=True)
    ap.add_argument('--from', dest='from_id', required=True, help='версия, после которой ставится пакет (или any)')
    ap.add_argument('--out', default='.')
    ap.add_argument('--note', action='append', default=[])
    ap.add_argument('--delete', action='append', default=[], help='явно удалить файл')
    ap.add_argument('--no-base', action='store_true', help='не писать прежние хеши (пакет синхронизации: предупреждений о правках не будет)')
    args = ap.parse_args()

    new_root = Path(args.new)
    new_tree = tree_hashes(new_root)
    base_tree, kind = load_base(args.base)

    changed = sorted(r for r in new_tree if base_tree.get(r) != new_tree[r])
    deletes = set(args.delete)
    if kind == 'release':
        deletes |= {r for r in base_tree if r not in new_tree}
    deletes = sorted(d for d in deletes if d not in new_tree)

    # Состояние установщика (installed.json, tree.json, config.json) в пакет не кладём: оно у каждого своё
    files = {r: new_tree[r] for r in changed}

    manifest = {
        'format': FORMAT, 'id': args.id, 'from': args.from_id,
        'created': datetime.date.today().isoformat(), 'notes': args.note,
        'files': files,
        'base': {} if args.no_base else {r: base_tree[r] for r in changed if r in base_tree},
        'delete': deletes,
        'tree': new_tree,
    }
    out = Path(args.out)
    out.mkdir(parents=True, exist_ok=True)
    zpath = out / ('stellar_update_%s.zip' % args.id)
    with zipfile.ZipFile(str(zpath), 'w', zipfile.ZIP_DEFLATED) as zf:
        zf.writestr('manifest.json', json.dumps(manifest, indent=2, ensure_ascii=False, sort_keys=True))
        for rel in sorted(files):
            zf.write(str(new_root / rel), 'payload/' + rel)
    size = zpath.stat().st_size
    print('Пакет %s: файлов %d, удалений %d, размер %.1f КБ -> %s' % (args.id, len(files), len(deletes), size / 1024, zpath))


if __name__ == '__main__':
    main()
