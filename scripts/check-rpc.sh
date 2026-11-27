#!/usr/bin/env bash
# Godot 4 matches RPCs by the set of [Rpc] method names on a node,
# so the server and the client must declare exactly the same names on Server.
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
rpcs() { grep -rh -A1 "\[Rpc(" --include=*.cs "$ROOT/$1/Singletons" | grep -oE "void [A-Za-z]+" | sort; }
if diff <(rpcs server) <(rpcs client); then
	echo "RPC sets match: $(rpcs server | wc -l) methods"
else
	echo "RPC sets differ between server and client (< server, > client)"
	exit 1
fi
