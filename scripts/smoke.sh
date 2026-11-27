#!/usr/bin/env bash
# End-to-end check: a headless server and two bot clients shoot each other.
# Passes when the server log shows that each of the two peers hit the other.
# Usage: scripts/smoke.sh [seconds]   (GODOT=/path/to/godot-mono to override the binary)
set -euo pipefail

GODOT="${GODOT:-godot-mono}"
SECONDS_TO_RUN="${1:-30}"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
LOGS="$(mktemp -d)"
trap 'kill $(jobs -p) 2>/dev/null || true' EXIT

"$GODOT" --headless --path "$ROOT/server" > "$LOGS/server.log" 2>&1 &
sleep 3
"$GODOT" --headless --path "$ROOT/client" -- --bot > "$LOGS/client1.log" 2>&1 &
"$GODOT" --headless --path "$ROOT/client" -- --bot > "$LOGS/client2.log" 2>&1 &
sleep "$SECONDS_TO_RUN"
kill $(jobs -p) 2>/dev/null || true
wait 2>/dev/null || true

echo "--- server log (game events)"
grep -E "listening|connected|Spawned|hit peer|destroyed" "$LOGS/server.log" | head -20 || true

# Engine leak reports on a killed process are noise; script errors and C# exceptions are not.
errors=$(cat "$LOGS"/*.log | grep -E "ERROR|Exception" | grep -vE "at exit|Unreferenced static string|Pages in use" || true)

shooters=$(grep -oE "^Peer [0-9]+ hit peer" "$LOGS/server.log" | sort -u | wc -l)
hits=$(grep -c " hit peer " "$LOGS/server.log" || true)
client_hits=$(cat "$LOGS"/client*.log | grep -c " health " || true)
echo "--- hits on server: $hits, distinct shooters: $shooters, health updates on clients: $client_hits"
echo "--- logs: $LOGS"
if [[ -n "$errors" ]]; then
	echo "$errors" | head -20
	echo "SMOKE FAILED: errors in logs"
	exit 1
fi
if [[ "$shooters" -ge 2 && "$client_hits" -ge 2 ]]; then
	echo "SMOKE OK"
else
	echo "SMOKE FAILED"
	exit 1
fi
