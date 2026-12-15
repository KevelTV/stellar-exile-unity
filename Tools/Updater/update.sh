#!/bin/sh
# Запуск из любой папки: sh Tools/Updater/update.sh [параметры]. Параметры те же, что у update.py
cd "$(dirname "$0")/../.." || exit 1
if command -v python3 >/dev/null 2>&1; then exec python3 Tools/Updater/update.py "$@"; fi
if command -v python >/dev/null 2>&1; then exec python Tools/Updater/update.py "$@"; fi
echo "Нужен Python. В Termux: pkg install python"
exit 1
