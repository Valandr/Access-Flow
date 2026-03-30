#!/usr/bin/env sh

set -eu

staged_env_files="$(git diff --cached --name-only --diff-filter=ACMR | grep -E '(^|/)\.env($|\.)' || true)"

if [ -n "$staged_env_files" ]; then
  echo "Refusing commit: .env files must not be committed."
  echo "$staged_env_files"
  exit 1
fi
