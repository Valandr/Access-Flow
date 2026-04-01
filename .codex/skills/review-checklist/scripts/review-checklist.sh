#!/usr/bin/env sh

set -eu

MAX_FILE_LINES="${MAX_FILE_LINES:-400}"

tmp_files="$(mktemp)"
existing_files="$(mktemp)"
trap 'rm -f "$tmp_files" "$existing_files"' EXIT INT TERM

if [ "$#" -gt 0 ]; then
  find "$@" \
    -type d \( \
      -name .git -o \
      -name node_modules -o \
      -name dist -o \
      -name coverage -o \
      -name bin -o \
      -name obj -o \
      -name TestResults \
    \) -prune -o \
    -type f \( \
      -name '*.cs' -o \
      -name '*.js' -o \
      -name '*.jsx' -o \
      -name '*.ts' -o \
      -name '*.tsx' -o \
      -name '*.vue' -o \
      -name '*.py' -o \
      -name '*.go' -o \
      -name '*.md' -o \
      -name '*.yml' -o \
      -name '*.yaml' -o \
      -name '*.json' \
    \) -print > "$tmp_files"
else
  {
    git diff --name-only
    git diff --cached --name-only
    git ls-files --others --exclude-standard
  } | awk 'NF && !seen[$0]++' > "$tmp_files"
fi

echo "== Review scope =="
if [ -s "$tmp_files" ]; then
  cat "$tmp_files"
else
  echo "none"
fi

while IFS= read -r file; do
  [ -f "$file" ] && printf '%s\n' "$file" >> "$existing_files"
done < "$tmp_files"

echo
echo "== console.log occurrences =="
console_output="$(xargs rg -n --no-heading 'console\.log' < "$existing_files" || true)"
if [ -n "$console_output" ]; then
  printf '%s\n' "$console_output"
else
  echo "none"
fi

echo
echo "== TODO / FIXME / HACK =="
todo_output="$(xargs rg -n --no-heading 'TODO|FIXME|HACK' < "$existing_files" || true)"
if [ -n "$todo_output" ]; then
  printf '%s\n' "$todo_output"
else
  echo "none"
fi

echo
echo "== Potential secrets =="
secret_output="$(xargs rg -n --no-heading '(AKIA[0-9A-Z]{16}|-----BEGIN (RSA|EC|OPENSSH|DSA) PRIVATE KEY-----|api[_-]?key\s*[:=]\s*["'\''][^"'\'']+["'\'']|secret\s*[:=]\s*["'\''][^"'\'']+["'\''])' < "$existing_files" || true)"
if [ -n "$secret_output" ]; then
  printf '%s\n' "$secret_output"
else
  echo "none"
fi

echo
echo "== Long files > $MAX_FILE_LINES lines =="
long_files=0
while IFS= read -r file; do
  lines="$(wc -l < "$file" | tr -d ' ')"
  if [ "$lines" -gt "$MAX_FILE_LINES" ]; then
    printf '%s:%s\n' "$file" "$lines"
    long_files=1
  fi
done < "$existing_files"
if [ "$long_files" -eq 0 ]; then
  echo "none"
fi
