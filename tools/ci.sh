#!/bin/sh
set -eu
cd "$(dirname "$0")/.."
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
pkg=book.sts2.reflib
ver=0.113.1-beta
curl --fail --silent --show-error --location --retry 3 "https://api.nuget.org/v3-flatcontainer/$pkg/$ver/$pkg.$ver.nupkg" -o "$tmp/ref.zip"
echo "044dd3e576a576c56b63b1ec7261c86517321903907cb18e4531af5db571de81  $tmp/ref.zip" | shasum -a 256 -c -
unzip -q "$tmp/ref.zip" 'ref/net9.0/*' -d "$tmp"
export GameData="$tmp/ref/net9.0"
dotnet format whitespace mod/VakuusAgenticAuditor.csproj --verify-no-changes
dotnet format whitespace tests/Scenarios.csproj --verify-no-changes
for s in tools/*.sh tools/Install.command; do sh -n "$s"; done
python3 -m compileall -q tools
python3 tools/audit_card_coverage.py
python3 tools/audit_relic_guide.py
python3 tools/audit_encounter_options.py
python3 -m unittest discover -s tools/playtest -p "test_*.py" -q
sh tools/package.sh -warnaserror -t:Rebuild
python3 tools/release_check.py
mkdir -p "$tmp/library/SlayTheSpire2.app/Contents/MacOS"
unzip -q dist/VakuusAgenticAuditor.zip -d "$tmp/release"
for attempt in 1 2; do "$tmp/release/Install.command" "$tmp/library"; done
cmp dist/VakuusAgenticAuditor/VakuusAgenticAuditor.dll "$tmp/library/SlayTheSpire2.app/Contents/MacOS/mods/VakuusAgenticAuditor/VakuusAgenticAuditor.dll"
# Compile the same mod against the second audited API without rebuilding the release ZIP.
ver=0.114.0-beta
curl --fail --silent --show-error --location --retry 3 "https://api.nuget.org/v3-flatcontainer/$pkg/$ver/$pkg.$ver.nupkg" -o "$tmp/ref-114.zip"
echo "5859056f34b95a0d1894c36096254292b87ff40458751e26d5108a4ddfb60dfa  $tmp/ref-114.zip" | shasum -a 256 -c -
unzip -q "$tmp/ref-114.zip" 'ref/net9.0/*' -d "$tmp/beta-114"
dotnet build mod/VakuusAgenticAuditor.csproj -c Release -warnaserror -t:Rebuild -p:GameData="$tmp/beta-114/ref/net9.0" -o "$tmp/beta-114/build"
# Compile the shared API against the public branch with the beta-only adapters omitted.
ver=0.111.1
curl --fail --silent --show-error --location --retry 3 "https://api.nuget.org/v3-flatcontainer/$pkg/$ver/$pkg.$ver.nupkg" -o "$tmp/ref-111.zip"
echo "b018b2d881767298abc98dc3b797a0b14af30f3c229f47545e60a1dcf1b676ef  $tmp/ref-111.zip" | shasum -a 256 -c -
unzip -q "$tmp/ref-111.zip" 'ref/net9.0/*' -d "$tmp/public-111"
dotnet build mod/VakuusAgenticAuditor.csproj -c Release -warnaserror -t:Rebuild -p:AuditorPublicGameApi=true -p:GameData="$tmp/public-111/ref/net9.0" -o "$tmp/public-111/build"
