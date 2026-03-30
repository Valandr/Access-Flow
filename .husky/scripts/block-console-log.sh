#!/usr/bin/env sh

set -eu

if git diff --cached --name-only --diff-filter=ACMR | grep -E '\.(js|jsx|ts|tsx|vue|mjs|cjs)$' >/dev/null 2>&1; then
  if git diff --cached -- . ':(exclude)package-lock.json' | grep 'console\.log' >/dev/null 2>&1; then
    echo "Refusing commit: console.log detected in staged changes."
    exit 1
  fi
fi
