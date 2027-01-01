#!/bin/sh
# Egy kiadás letölthető fájljai a release mappába: a kész részek PDF-jei és a játékok projektjei egy zipben.
# Használat: sh tools/release.sh 0.5.0
# A zip a legutóbbi commitból készül (git archive), ezért commit után futtasd.
set -e
cd "$(dirname "$0")/.."
V="$1"
if [ -z "$V" ]; then echo "Használat: sh tools/release.sh <verzió, például 0.5.0>"; exit 1; fi
mkdir -p release
for P in 1:One 2:Two 3:Three; do
  N="${P%%:*}"
  [ -f "tools/part-$N.md" ] || continue
  sh tools/build.sh "$N"
  mv "godot-games-part-$N.pdf" "release/GodotGamesNotesPart${P##*:}2027ByJZv$V.pdf"
done
git archive --format=zip -o "release/GodotGamesFiles2027ByJZv$V.zip" HEAD \
  $(git ls-files '*/project.godot' '*-tests/*.csproj' | xargs -n1 dirname) FIRST-STEPS/open-in-visual-studio.cmd SHARE-YOUR-GAME/licenses SHARE-YOUR-GAME/trimming README.md LICENSE
ls -l release
