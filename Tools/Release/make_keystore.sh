#!/bin/sh
# Создаёт постоянный ключ подписи игры и готовит секреты для GitHub.
# Запуск (Termux): pkg install openjdk-17 && sh Tools/Release/make_keystore.sh
# Ключ создаётся у тебя на телефоне и никуда не отправляется, кроме секретов твоего репозитория.
set -e
command -v keytool >/dev/null 2>&1 || { echo "Нужна Java. В Termux: pkg install openjdk-17"; exit 1; }

OUT="${1:-$HOME/stellar_signing}"
KS="$OUT/stellar.keystore"
ALIAS="stellar"
mkdir -p "$OUT"
chmod 700 "$OUT"

if [ -f "$KS" ]; then
  echo "Ключ уже есть: $KS"
  echo "Я его не перезаписываю: с новым ключом игроки не смогут обновиться поверх старой версии."
  exit 1
fi

PASS=$(head -c 48 /dev/urandom | base64 | tr -dc 'A-Za-z0-9' | head -c 24)
keytool -genkeypair -noprompt -keystore "$KS" -alias "$ALIAS" -keyalg RSA -keysize 2048 -validity 10000 \
  -storepass "$PASS" -keypass "$PASS" -dname "CN=Stellar Exile, O=Stellar, C=RU"

base64 "$KS" | tr -d '\n' > "$OUT/keystore_base64.txt"
printf 'ANDROID_KEYSTORE_PASS=%s\nANDROID_KEYALIAS_NAME=%s\nANDROID_KEYALIAS_PASS=%s\n' "$PASS" "$ALIAS" "$PASS" > "$OUT/passwords.txt"
chmod 600 "$KS" "$OUT/keystore_base64.txt" "$OUT/passwords.txt"

echo
echo "Ключ создан: $KS"
echo "СДЕЛАЙ КОПИЮ папки $OUT в надёжное место (облако, почта себе). Потеряешь ключ, и игра перестанет обновляться поверх."
echo

if command -v gh >/dev/null 2>&1 && gh auth status >/dev/null 2>&1; then
  echo "Нашёл gh: записываю секреты в репозиторий автоматически..."
  gh secret set ANDROID_KEYSTORE_BASE64 < "$OUT/keystore_base64.txt"
  printf '%s' "$PASS" | gh secret set ANDROID_KEYSTORE_PASS
  printf '%s' "$ALIAS" | gh secret set ANDROID_KEYALIAS_NAME
  printf '%s' "$PASS" | gh secret set ANDROID_KEYALIAS_PASS
  echo "Готово: четыре секрета добавлены."
else
  echo "Добавь четыре секрета вручную: GitHub, репозиторий, Settings, Secrets and variables, Actions, New repository secret."
  echo "  ANDROID_KEYSTORE_BASE64  содержимое файла $OUT/keystore_base64.txt"
  echo "  ANDROID_KEYSTORE_PASS    пароль из $OUT/passwords.txt"
  echo "  ANDROID_KEYALIAS_NAME    $ALIAS"
  echo "  ANDROID_KEYALIAS_PASS    тот же пароль"
  echo "Показать содержимое файла для копирования: cat $OUT/keystore_base64.txt"
fi
