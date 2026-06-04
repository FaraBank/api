#!/usr/bin/env bash

files=(
  ".dockerignore"
  ".editorconfig"
  ".gitattributes"
  ".gitignore"
  ".version.ps1"
  ".version.sh"
)

timestamp=$(date +"%y%m%d.%H%M")

tmp=$(mktemp)
dump_file="sh_hash_input.txt"
: > "$dump_file"

for f in $(printf "%s\n" "${files[@]}" | sort); do

  content=$(sed 's/\r$//' "$f")

  # remove comment lines
  clean=$(echo "$content" | grep -v '^[[:space:]]*#')

  # append canonical input
  printf "%s\n" "$clean" >> "$dump_file"

  printf "%s\n" "$clean" >> "$tmp"

done

hash=$(cat "$tmp" | md5sum | awk '{print toupper($1)}')

formatted=$(echo "$hash" | sed 's/\(..\)/\1_/g; s/_$//')

echo "${timestamp}:${formatted}" >> .version
echo "${timestamp}:${formatted}"

rm -f "$tmp"