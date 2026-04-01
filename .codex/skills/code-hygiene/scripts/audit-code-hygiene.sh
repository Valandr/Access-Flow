#!/usr/bin/env sh

set -eu

MAX_FILE_LINES="${MAX_FILE_LINES:-300}"
MAX_FUNCTION_LINES="${MAX_FUNCTION_LINES:-40}"

tmp_files="$(mktemp)"
trap 'rm -f "$tmp_files"' EXIT INT TERM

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
      -name '*.go' \
    \) -print > "$tmp_files"
else
  find . \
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
    -name '*.go' \
  \) -print > "$tmp_files"
fi

echo "== Long files > $MAX_FILE_LINES lines =="
found_long_files=0
while IFS= read -r file; do
  lines="$(wc -l < "$file" | tr -d ' ')"
  if [ "$lines" -gt "$MAX_FILE_LINES" ]; then
    printf '%s:%s\n' "$file" "$lines"
    found_long_files=1
  fi
done < "$tmp_files"
if [ "$found_long_files" -eq 0 ]; then
  echo "none"
fi

echo
echo "== console.log occurrences =="
console_output="$(xargs rg -n --no-heading 'console\.log' < "$tmp_files" || true)"
if [ -n "$console_output" ]; then
  printf '%s\n' "$console_output"
else
  echo "none"
fi

echo
echo "== Long functions > $MAX_FUNCTION_LINES lines (heuristic) =="
long_function_output="$(
  xargs awk -v max_lines="$MAX_FUNCTION_LINES" '
  function start_block(file, line_no, text) {
    in_block = 1
    block_file = file
    block_start = line_no
    block_depth = 0
    block_header = text
  }

  function end_block(line_no) {
    length = line_no - block_start + 1
    if (length > max_lines) {
      printf "%s:%d:%d %s\n", block_file, block_start, length, block_header
      found = 1
    }
    in_block = 0
    block_file = ""
    block_start = 0
    block_depth = 0
    block_header = ""
  }

  FNR == 1 {
    if (NR > 1 && in_block) {
      end_block(prev_line_no)
    }
  }

  {
    prev_line_no = FNR
    line = $0
    trimmed = line
    sub(/^[[:space:]]+/, "", trimmed)

    if (!in_block) {
      if (trimmed ~ /^(public|private|protected|internal|static|async|virtual|override|sealed|partial|export|function|def)[^;]*\{/ ||
          trimmed ~ /^[A-Za-z0-9_]+[[:space:]]*\([^;]*\)[[:space:]]*\{/ ||
          trimmed ~ /^[A-Za-z0-9_]+:[[:space:]]*\([^;]*\)[[:space:]]*=>[[:space:]]*\{/ ) {
        start_block(FILENAME, FNR, trimmed)
      }
    }

    if (in_block) {
      opens = gsub(/\{/, "{", line)
      closes = gsub(/\}/, "}", line)
      block_depth += opens - closes
      if (block_depth <= 0) {
        end_block(FNR)
      }
    }
  }

  END {
    if (in_block) {
      end_block(prev_line_no)
    }
    if (!found) {
      print "none"
    }
  }
' < "$tmp_files"
)"
if [ -n "$long_function_output" ]; then
  printf '%s\n' "$long_function_output"
else
  echo "none"
fi
