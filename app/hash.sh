#!/bin/bash

# Parse arguments
paths=()
excludes=()
exclude_mode=false

for arg in "$@"; do
    if [[ "$arg" == "--exclude" ]]; then
        exclude_mode=true
    elif [[ "$exclude_mode" == true ]]; then
        excludes+=("$arg")
    else
        paths+=("$arg")
    fi
done

if [ ${#paths[@]} -eq 0 ]; then
    paths=(".")
fi

echo "=== Files in hashing order ==="
echo ""

exclude_args=()
for exclude in "${excludes[@]}"; do
    exclude_args+=(-not -path "*/$exclude/*" -not -path "*/$exclude")
done

export LC_ALL=C

# Create temp file to store hashes
temp_file=$(mktemp)

# Get all files with their basename, sort by basename, then hash
find "${paths[@]}" -type f "${exclude_args[@]}" -print0 | while IFS= read -r -d '' file; do
    filename=$(basename "$file")
    echo "$filename|$file"
done | sort -t'|' -k1,1 | while IFS='|' read -r filename fullpath; do
    hash=$(sha256sum "$fullpath" | awk '{print $1}')
    echo -e "$hash\t$filename"
    echo "$hash" >> "$temp_file"
done

echo ""
echo "=== Generating final hash ==="
final_hash=$(sha256sum "$temp_file" | awk '{print $1}')

echo ""
echo "Final combined hash: $final_hash"

rm -f "$temp_file"