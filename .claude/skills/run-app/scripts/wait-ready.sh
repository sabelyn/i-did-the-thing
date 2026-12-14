#!/usr/bin/env bash
port="${1:-9222}"
for _ in $(seq 1 100); do
  if curl -s -m 2 "localhost:$port/json/list" | grep -q '"title": "I Did The Thing"'; then
    echo "ready on port $port"
    exit 0
  fi
  timeout 3 tail -f /dev/null 2>/dev/null
done
echo "app did not open the debug port; check the launch log" >&2
exit 1
