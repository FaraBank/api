#!/usr/bin/env bash

files=(
    ".dockerignore"
    ".editorconfig"
    ".gitattributes"
    ".gitignore"
    ".version.ps1"
	".version.sh"
)

hash=$(
  printf '%s\n' "${files[@]}" |
  sort |
  while read -r file; do
    cat "$file"
  done |
  md5sum |
  cut -d' ' -f1 |
  tr '[:lower:]' '[:upper:]'
)

formatted_hash=$(echo "$hash" | fold -w2 | paste -sd_ -)

timestamp=$(date +"%y%m%d.%H%M")

echo "${timestamp}:${formatted_hash}" >> .version
echo "${timestamp}:${formatted_hash}"