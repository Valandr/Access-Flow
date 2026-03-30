#!/bin/sh

set -eu

repo_root="$(CDPATH= cd -- "$(dirname -- "$0")/.." && pwd)"
output_dir="$repo_root/docs/generated"
output_file="$output_dir/backend-inventory.md"
generated_at="$(date -u '+%Y-%m-%dT%H:%M:%SZ')"

mkdir -p "$output_dir"

controller_count="$(find "$repo_root/src/backend/AccessFlow.API/Controllers" -name '*.cs' | wc -l | tr -d ' ')"
application_service_count="$(find "$repo_root/src/backend/AccessFlow.Application" -maxdepth 2 -name '*Service.cs' | wc -l | tr -d ' ')"
domain_entity_count="$(find "$repo_root/src/backend/AccessFlow.Domain/Entities" -name '*.cs' | wc -l | tr -d ' ')"
test_project_count="$(find "$repo_root/src/backend" -maxdepth 2 -name '*.Tests.csproj' | wc -l | tr -d ' ')"

cat > "$output_file" <<EOF
# Backend Inventory

Document genere automatiquement par \`make update-docs\`.

- generated_at: \`$generated_at\`
- api_controllers: \`$controller_count\`
- application_services: \`$application_service_count\`
- domain_entities: \`$domain_entity_count\`
- test_projects: \`$test_project_count\`

## API Controllers
EOF

find "$repo_root/src/backend/AccessFlow.API/Controllers" -name '*.cs' | sort | while IFS= read -r file
do
  printf '%s\n' "- \`${file#$repo_root/}\`" >> "$output_file"
done

cat >> "$output_file" <<EOF

## Application Services
EOF

find "$repo_root/src/backend/AccessFlow.Application" -maxdepth 2 -name '*Service.cs' | sort | while IFS= read -r file
do
  printf '%s\n' "- \`${file#$repo_root/}\`" >> "$output_file"
done

cat >> "$output_file" <<EOF

## Test Projects
EOF

find "$repo_root/src/backend" -maxdepth 2 -name '*.Tests.csproj' | sort | while IFS= read -r file
do
  printf '%s\n' "- \`${file#$repo_root/}\`" >> "$output_file"
done

printf 'Updated %s\n' "$output_file"
