#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Установщик обновлений Stellar Exile.

Пакет обновления это zip с manifest.json и папкой payload/: в нём только изменённые файлы и
список удалений. Установщик проверяет целостность, сохраняет прежние файлы в .update_backup,
применяет пакет и умеет откатить его.

Примеры (из папки проекта):
  python3 Tools/Updater/update.py              найти новый пакет в Загрузках и применить
  python3 Tools/Updater/update.py пакет.zip    применить конкретный архив
  python3 Tools/Updater/update.py --dry-run    показать, что изменится, ничего не трогая
  python3 Tools/Updater/update.py --git --push применить, закоммитить и отправить
  python3 Tools/Updater/update.py --rollback   откатить последнее обновление
  python3 Tools/Updater/update.py --verify     сверить проект с ожидаемой версией
"""
import argparse
import datetime
import hashlib
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
import urllib.request
import zipfile
from pathlib import Path

FORMAT = 1
UPDATER_DIR = 'Tools/Updater'
STATE_FILE = UPDATER_DIR + '/installed.json'
TREE_FILE = UPDATER_DIR + '/tree.json'
CONFIG_FILE = UPDATER_DIR + '/config.json'
BACKUP_DIR = '.update_backup'
PACKAGE_GLOB = 'stellar_update_*.zip'

# Не входят в сверку и в пакеты: служебное, сборка и кэш редактора
IGNORE_DIRS = {'.git', 'Library', 'Temp', 'Logs', 'obj', 'Obj', 'Build', 'Builds', 'UserSettings',
               BACKUP_DIR, '__pycache__', '.idea', '.vs', '.gradle'}
IGNORE_FILES = {'.DS_Store'}
IGNORE_SUFFIXES = ('.csproj', '.sln', '.apk', '.aab', '.pyc')
SKIP_IN_TREE = {STATE_FILE, TREE_FILE, CONFIG_FILE}


class UpdateError(Exception):
    pass


# ---------------------------------------------------------------- файлы и хеши

def sha_bytes(data):
    return hashlib.sha256(data).hexdigest()


def sha_file(path):
    h = hashlib.sha256()
    with open(str(path), 'rb') as f:
        for chunk in iter(lambda: f.read(1 << 20), b''):
            h.update(chunk)
    return h.hexdigest()


def tree_hashes(root):
    """Хеши всех файлов проекта (путь через / -> sha256), без служебных папок."""
    root = Path(root)
    out = {}
    for dirpath, dirnames, filenames in os.walk(str(root)):
        dirnames[:] = [d for d in dirnames if d not in IGNORE_DIRS]
        for name in filenames:
            if name in IGNORE_FILES or name.endswith(IGNORE_SUFFIXES):
                continue
            full = Path(dirpath) / name
            rel = full.relative_to(root).as_posix()
            if rel in SKIP_IN_TREE:
                continue
            out[rel] = sha_file(full)
    return out


def target_path(root, rel):
    """Путь внутри проекта. Пакет не должен выходить за его пределы."""
    bad = (not rel or rel.startswith('/') or '\\' in rel or re.match(r'^[A-Za-z]:', rel)
           or any(p in ('', '.', '..') for p in rel.split('/')))
    if bad:
        raise UpdateError('небезопасный путь в пакете: ' + repr(rel))
    p = Path(root).joinpath(*rel.split('/'))
    try:
        p.resolve().relative_to(Path(root).resolve())
    except ValueError:
        raise UpdateError('путь выходит за пределы проекта: ' + rel)
    return p


def write_atomic(path, data):
    path.parent.mkdir(parents=True, exist_ok=True)
    tmp = path.with_name(path.name + '.upd')
    with open(str(tmp), 'wb') as f:
        f.write(data)
    os.replace(str(tmp), str(path))


def backup_file(src, dst):
    dst.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(str(src), str(dst))


def prune_empty_dirs(root, start):
    p = start.parent
    root = Path(root).resolve()
    while p.resolve() != root and p.is_dir() and not any(p.iterdir()):
        p.rmdir()
        p = p.parent


def now():
    return datetime.datetime.now().strftime('%Y-%m-%d %H:%M:%S')


# ---------------------------------------------------------------- состояние

def load_json(path, default):
    try:
        return json.loads(Path(path).read_text(encoding='utf-8'))
    except (OSError, ValueError):
        return default


def save_json(path, data):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(data, indent=2, ensure_ascii=False, sort_keys=True) + '\n', encoding='utf-8')


def load_state(root):
    state = load_json(root / STATE_FILE, None)
    if not isinstance(state, dict):
        state = {}
    state.setdefault('version', None)
    state.setdefault('history', [])
    return state


def ensure_git_exclude(root):
    """Бэкапы обновлений не должны попадать в коммиты. Пишем в локальный .git/info/exclude:
    это не правка репозитория, файл не отслеживается."""
    info = root / '.git' / 'info'
    if not (root / '.git').is_dir():
        return
    try:
        info.mkdir(parents=True, exist_ok=True)
        ex = info / 'exclude'
        text = ex.read_text(encoding='utf-8') if ex.exists() else ''
        if BACKUP_DIR + '/' not in text:
            ex.write_text(text + ('' if text.endswith('\n') or not text else '\n') + BACKUP_DIR + '/\n', encoding='utf-8')
    except OSError:
        pass


# ---------------------------------------------------------------- пакеты

def id_key(version):
    return [int(x) for x in re.findall(r'\d+', str(version))] or [0]


def read_manifest(zf):
    try:
        man = json.loads(zf.read('manifest.json').decode('utf-8'))
    except KeyError:
        raise UpdateError('в архиве нет manifest.json: это не пакет обновления')
    except ValueError:
        raise UpdateError('manifest.json повреждён')
    if man.get('format') != FORMAT:
        raise UpdateError('пакет сделан для другой версии установщика (format=%r)' % man.get('format'))
    for key in ('id', 'from', 'files'):
        if key not in man:
            raise UpdateError('в manifest.json нет поля ' + key)
    return man


def search_dirs(root, extra):
    home = Path.home()
    cfg = load_json(root / CONFIG_FILE, {})
    dirs = [Path.cwd(), root] + [Path(d).expanduser() for d in list(extra) + list(cfg.get('search_dirs', []))]
    dirs += [home / 'storage' / 'downloads', home / 'storage' / 'shared' / 'Download', Path('/sdcard/Download'),
             Path('/storage/emulated/0/Download'), home / 'Downloads', home / 'Download']
    seen, out = set(), []
    for d in dirs:
        try:
            rd = d.resolve()
        except OSError:
            continue
        if rd not in seen and rd.is_dir():
            seen.add(rd)
            out.append(rd)
    return out


def collect_pending(dirs, state):
    """Пакеты из папок, которые ещё не применены. Одинаковые id: берём самый свежий файл."""
    done = {h['id'] for h in state['history']}
    best = {}
    for d in dirs:
        for z in d.glob(PACKAGE_GLOB):
            try:
                with zipfile.ZipFile(str(z)) as zf:
                    man = read_manifest(zf)
            except (UpdateError, zipfile.BadZipFile, OSError) as e:
                print('  пропуск %s: %s' % (z.name, e))
                continue
            if man['id'] in done or man['id'] == state['version']:
                continue
            if man['id'] not in best or z.stat().st_mtime > best[man['id']][1].stat().st_mtime:
                best[man['id']] = (man, z)
    return sorted(best.values(), key=lambda t: id_key(t[0]['id']))


def apply_package(root, zpath, dry_run=False):
    """Применяет один пакет. Возвращает (manifest, действия)."""
    with zipfile.ZipFile(str(zpath)) as zf:
        man = read_manifest(zf)
        files, base, deletes = man['files'], man.get('base', {}), man.get('delete', [])
        blobs = {}
        for rel, want in files.items():
            target_path(root, rel)
            try:
                data = zf.read('payload/' + rel)
            except KeyError:
                raise UpdateError('в пакете нет файла ' + rel)
            if sha_bytes(data) != want:
                raise UpdateError('файл повреждён при скачивании: %s. Скачай архив заново' % rel)
            blobs[rel] = data
        for rel in deletes:
            target_path(root, rel)

    state = load_state(root)
    bdir = root / BACKUP_DIR / man['id']
    act = {'id': man['id'], 'from': man['from'], 'prev_version': state['version'],
           'replaced': [], 'created': [], 'deleted': [], 'conflicts': [], 'same': 0}

    for rel, data in sorted(blobs.items()):
        p = target_path(root, rel)
        if p.exists():
            cur = sha_file(p)
            if cur == files[rel]:
                act['same'] += 1
                continue
            if base.get(rel) and cur != base[rel]:
                act['conflicts'].append(rel)   # файл правили руками: прежняя версия уйдёт в бэкап
            act['replaced'].append(rel)
            if not dry_run:
                backup_file(p, bdir / 'files' / rel)
        else:
            act['created'].append(rel)
        if not dry_run:
            write_atomic(p, data)

    for rel in deletes:
        p = target_path(root, rel)
        for q, name in ((p, rel), (Path(str(p) + '.meta'), rel + '.meta')):
            if q.exists() and name not in act['deleted']:
                act['deleted'].append(name)
                if not dry_run:
                    backup_file(q, bdir / 'files' / name)
                    q.unlink()
                    prune_empty_dirs(root, q)

    if not dry_run:
        bdir.mkdir(parents=True, exist_ok=True)
        old_tree = root / TREE_FILE
        if old_tree.exists():
            shutil.copy2(str(old_tree), str(bdir / 'tree.json.prev'))
        save_json(bdir / 'actions.json', act)
        state['version'] = man['id']
        state['history'].append({'id': man['id'], 'from': man['from'], 'prev': act['prev_version'], 'at': now(),
                                 'files': len(act['replaced']) + len(act['created']), 'deleted': len(act['deleted'])})
        save_json(root / STATE_FILE, state)
        if man.get('tree'):
            save_json(root / TREE_FILE, {'id': man['id'], 'tree': man['tree']})
        ensure_git_exclude(root)
    return man, act


def describe(man, act, dry_run):
    tag = ' (проверка, ничего не изменено)' if dry_run else ''
    print('Пакет %s (после %s)%s' % (man['id'], man['from'], tag))
    for n in man.get('notes', []):
        print('  · ' + n)
    print('  новых файлов: %d, заменено: %d, удалено: %d, уже актуально: %d'
          % (len(act['created']), len(act['replaced']), len(act['deleted']), act['same']))
    if act['conflicts']:
        print('  ВНИМАНИЕ: эти файлы вы меняли сами, их прежняя версия сохранена в %s/%s/files:'
              % (BACKUP_DIR, man['id']))
        for rel in act['conflicts']:
            print('    ' + rel)


def check_tree(root, man):
    """После обновления сверяем проект с ожидаемым деревом версии."""
    expected = man.get('tree')
    if not expected:
        return
    diff = compare_tree(root, expected)
    if not any(diff.values()):
        print('Проект полностью совпадает с версией %s.' % man['id'])
        return
    print('Проект отличается от версии %s (возможно, это ваши правки):' % man['id'])
    print_diff(diff)


def compare_tree(root, expected):
    cur = tree_hashes(root)
    return {'changed': sorted(r for r in expected if r in cur and cur[r] != expected[r]),
            'missing': sorted(r for r in expected if r not in cur),
            'extra': sorted(r for r in cur if r not in expected)}


def print_diff(diff, limit=15):
    names = {'changed': 'изменены', 'missing': 'отсутствуют', 'extra': 'лишние'}
    for key in ('changed', 'missing', 'extra'):
        items = diff[key]
        if not items:
            continue
        print('  %s (%d):' % (names[key], len(items)))
        for rel in items[:limit]:
            print('    ' + rel)
        if len(items) > limit:
            print('    ... и ещё %d' % (len(items) - limit))


# ---------------------------------------------------------------- откат и git

def rollback(root):
    state = load_state(root)
    if not state['history']:
        raise UpdateError('нечего откатывать: обновлений не было')
    last = state['history'][-1]
    bdir = root / BACKUP_DIR / last['id']
    act = load_json(bdir / 'actions.json', None)
    if act is None:
        raise UpdateError('нет бэкапа обновления %s (папка %s удалена?)' % (last['id'], bdir))
    for rel in act['replaced'] + act['deleted']:
        src = bdir / 'files' / rel
        if src.exists():
            backup_file(src, target_path(root, rel))
    for rel in act['created']:
        p = target_path(root, rel)
        if p.exists():
            p.unlink()
            prune_empty_dirs(root, p)
    prev_tree = bdir / 'tree.json.prev'
    if prev_tree.exists():
        shutil.copy2(str(prev_tree), str(root / TREE_FILE))
    state['history'].pop()
    state['version'] = act.get('prev_version') or last.get('prev')
    save_json(root / STATE_FILE, state)
    print('Откат обновления %s выполнен. Версия: %s' % (last['id'], state['version']))


def git_commit(root, message, push):
    if not (root / '.git').exists():
        print('git: в проекте нет репозитория, коммит пропущен')
        return
    def run(*args):
        return subprocess.run(['git'] + list(args), cwd=str(root), stdout=subprocess.PIPE,
                              stderr=subprocess.STDOUT, universal_newlines=True)
    try:
        run('add', '-A')
        if not run('status', '--porcelain').stdout.strip():
            print('git: изменений нет, коммит не нужен')
            return
        r = run('commit', '-m', message)
        print('git: ' + (r.stdout.strip().splitlines() or ['коммит создан'])[0])
        if push:
            r = run('push')
            print('git push: ' + ('готово' if r.returncode == 0 else 'ошибка\n' + r.stdout.strip()))
    except OSError:
        print('git: программа git не найдена (в Termux: pkg install git)')


def download(url, dest_dir):
    """Скачивает пакет или индекс по ссылке. Индекс это json {"id","url","sha256"}."""
    print('Загрузка ' + url)
    try:
        with urllib.request.urlopen(url, timeout=60) as r:
            data = r.read()
    except Exception as e:
        raise UpdateError('не удалось скачать: %s' % e)
    if data[:2] == b'PK':
        path = dest_dir / ('stellar_update_%s.zip' % sha_bytes(data)[:8])
        path.write_bytes(data)
        return path
    try:
        index = json.loads(data.decode('utf-8'))
    except ValueError:
        raise UpdateError('по ссылке не пакет и не индекс обновлений')
    zip_url = index.get('url')
    if not zip_url:
        raise UpdateError('в индексе обновлений нет поля url')
    with urllib.request.urlopen(zip_url, timeout=120) as r:
        zdata = r.read()
    if index.get('sha256') and sha_bytes(zdata) != index['sha256']:
        raise UpdateError('контрольная сумма скачанного пакета не совпала')
    path = dest_dir / ('stellar_update_%s.zip' % index.get('id', 'online'))
    path.write_bytes(zdata)
    return path


# ---------------------------------------------------------------- команды

def find_root(arg):
    if arg:
        return Path(arg).resolve()
    here = Path(__file__).resolve().parent.parent.parent
    for cand in (here, Path.cwd()):
        if (cand / 'Assets').is_dir():
            return cand
    return here


def run_chain(root, pending, dry_run, force):
    """Применяет пакеты по цепочке: каждый должен идти после установленной версии."""
    applied = []
    while pending:
        state = load_state(root)
        cur = state['version']
        nxt = next((p for p in pending if p[0]['from'] in ('any', cur) or force), None)
        if nxt is None:
            for man, z in pending:
                print('Пакет %s требует версию %s, а установлена %s. Пропущен.' % (man['id'], man['from'], cur))
            print('Нужен пакет, идущий сразу после %s, или запуск с --force.' % cur)
            break
        pending.remove(nxt)
        man, z = nxt
        man, act = apply_package(root, z, dry_run)
        describe(man, act, dry_run)
        applied.append(man)
        if dry_run:
            break   # цепочку при проверке не моделируем: версия не меняется
    return applied


def main():
    ap = argparse.ArgumentParser(description='Установщик обновлений Stellar Exile', add_help=True)
    ap.add_argument('package', nargs='?', help='архив обновления (если не указан, ищется в Загрузках)')
    ap.add_argument('--root', help='папка проекта (по умолчанию рядом со скриптом)')
    ap.add_argument('--dry-run', action='store_true', help='только показать, что изменится')
    ap.add_argument('--force', action='store_true', help='применить пакет, даже если он не идёт сразу после текущей версии')
    ap.add_argument('--git', action='store_true', help='после обновления сделать коммит')
    ap.add_argument('--push', action='store_true', help='после коммита отправить (git push)')
    ap.add_argument('--rollback', action='store_true', help='откатить последнее обновление')
    ap.add_argument('--verify', action='store_true', help='сверить проект с ожидаемой версией')
    ap.add_argument('--report', nargs='?', const='stellar_tree_report.json', help='сохранить хеши вашего проекта в файл')
    ap.add_argument('--list', action='store_true', help='показать версию, историю и найденные пакеты')
    ap.add_argument('--url', help='скачать пакет или индекс обновлений по ссылке')
    ap.add_argument('--online', action='store_true', help='взять ссылку из Tools/Updater/config.json (online_index)')
    ap.add_argument('--search', action='append', default=[], help='дополнительная папка для поиска пакетов')
    args = ap.parse_args()

    root = find_root(args.root)
    if not (root / 'Assets').is_dir():
        print('Не найден проект Unity (нет папки Assets) в ' + str(root))
        return 2
    try:
        return dispatch(root, args)
    except UpdateError as e:
        print('Ошибка: ' + str(e))
        return 1
    except (OSError, zipfile.BadZipFile) as e:
        print('Ошибка чтения: ' + str(e))
        return 1


def dispatch(root, args):
    if args.rollback:
        rollback(root)
        return 0

    if args.report:
        out = Path(args.report)
        save_json(out, {'kind': 'report', 'version': load_state(root)['version'], 'created': now(), 'tree': tree_hashes(root)})
        print('Отчёт о файлах проекта сохранён: ' + str(out.resolve()))
        return 0

    if args.verify:
        tree = load_json(root / TREE_FILE, None)
        if not tree:
            print('Нет ожидаемого дерева (Tools/Updater/tree.json): сверять не с чем.')
            return 1
        diff = compare_tree(root, tree['tree'])
        if not any(diff.values()):
            print('Проект полностью совпадает с версией %s.' % tree.get('id'))
        else:
            print('Расхождения с версией %s:' % tree.get('id'))
            print_diff(diff)
        return 0

    state = load_state(root)
    tmp = None
    dirs = search_dirs(root, args.search)

    if args.url or args.online:
        url = args.url or load_json(root / CONFIG_FILE, {}).get('online_index')
        if not url:
            raise UpdateError('ссылка не задана: укажите --url или online_index в Tools/Updater/config.json')
        tmp = Path(tempfile.mkdtemp(prefix='stellar_upd_'))
        download(url, tmp)
        dirs = [tmp]

    try:
        if args.list:
            print('Установлена версия: %s' % (state['version'] or 'неизвестно'))
            for h in state['history'][-5:]:
                print('  %s  %s: файлов %d, удалено %d' % (h['at'], h['id'], h['files'], h['deleted']))
            pending = collect_pending(dirs, state)
            print('Найдено новых пакетов: %d' % len(pending))
            for man, z in pending:
                print('  %s (после %s): %s' % (man['id'], man['from'], z))
            return 0

        if args.package:
            z = Path(args.package).expanduser()
            if not z.exists():
                raise UpdateError('архив не найден: ' + str(z))
            with zipfile.ZipFile(str(z)) as zf:
                man = read_manifest(zf)
            pending = [(man, z)]
        else:
            print('Поиск пакетов обновления...')
            pending = collect_pending(dirs, state)
            if not pending:
                print('Новых пакетов не найдено. Версия: %s.' % (state['version'] or 'неизвестно'))
                print('Положите stellar_update_*.zip в Загрузки (в Termux один раз: termux-setup-storage).')
                return 0

        applied = run_chain(root, pending, args.dry_run, args.force)
    finally:
        if tmp:
            shutil.rmtree(str(tmp), ignore_errors=True)

    if applied and not args.dry_run:
        check_tree(root, applied[-1])
        print('Установлена версия %s. Откат: python3 Tools/Updater/update.py --rollback' % applied[-1]['id'])
        if args.git or args.push:
            git_commit(root, 'Обновление %s' % applied[-1]['id'], args.push)
        else:
            print('Дальше: git add -A && git commit -m "Обновление %s" && git push' % applied[-1]['id'])
    return 0


if __name__ == '__main__':
    sys.exit(main())
