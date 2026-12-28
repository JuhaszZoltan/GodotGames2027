#!/bin/sh
# Egy rész PDF-jének elkészítése. Használat: sh tools/build.sh 1   → godot-games-part-1.pdf
set -e
cd "$(dirname "$0")/.."
P="${1:-1}"
R=$(echo "I II III" | cut -d" " -f"$P")
python3 tools/build_part.py "$P" "godot-games-part-$P.md"
sh tools/pdf/build_collection.sh "godot-games-part-$P.md" "Godot C#-ban, kis játékokon át" "$R. rész" "Godot C#-ban, kis játékokon át · $R. rész" "https://github.com/JuhaszZoltan/GodotGames2027/blob/main/"
rm -f "godot-games-part-$P.md" "godot-games-part-$P"-?.svg
echo "kész: godot-games-part-$P.pdf"
