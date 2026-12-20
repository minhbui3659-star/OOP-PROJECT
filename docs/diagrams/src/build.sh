#!/usr/bin/env bash
# Vẽ lại toàn bộ 16 hình của báo cáo: mỗi script ghi ../HinhNN_*.svg và ../HinhNN_*.png (zoom 3x).
# Cần: python3 + Pillow, rsvg-convert (gói librsvg2-bin), phông Liberation Sans.
set -euo pipefail
cd "$(dirname "$0")"
for f in Hinh*.py; do
  echo "→ $f"
  python3 "$f" > /dev/null
done
rm -rf __pycache__
