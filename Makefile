SHELL := /bin/sh

.PHONY: help lint typecheck test ci update-docs check-no-console check-no-secrets check-env-example check-docs check-skills frontend-lint frontend-typecheck frontend-build backend-restore backend-build backend-migrate backend-publish docker-migrate docker-build

help:
	@printf "%s\n" \
		"Available targets:" \
		"  make lint              Run repository lint checks" \
		"  make typecheck         Run repository type checks" \
		"  make test              Run repository tests (requires local IPC support for dotnet test)" \
		"  make frontend-build    Build the Vue frontend" \
		"  make backend-restore   Restore backend projects" \
		"  make backend-migrate   Apply backend SQL migrations explicitly" \
		"  make backend-publish   Publish the ASP.NET Core API" \
		"  make docker-migrate    Apply SQL migrations through Docker Compose" \
		"  make docker-build      Build production Docker images" \
		"  make ci                Run the full quality gate" \
		"  make update-docs       Regenerate generated documentation" \
		"  make check-no-console  Fail if console.log is committed" \
		"  make check-no-secrets  Fail on obvious committed secrets" \
		"  make check-env-example Ensure .env.example exists" \
		"  make check-docs        Ensure required docs exist" \
		"  make check-skills      Ensure required Codex skills exist"

lint: check-no-console check-no-secrets check-docs check-skills check-env-example frontend-lint
	@echo "lint checks passed"

typecheck: frontend-typecheck backend-build
	@echo "typecheck checks passed"

test:
	@if command -v dotnet >/dev/null 2>&1; then \
		echo "Running backend tests with dotnet test. In sandboxed terminals, allow unsandboxed execution if local IPC sockets are blocked."; \
		DOTNET_CLI_HOME=/tmp DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 dotnet restore src/backend/AccessFlow.sln --disable-build-servers; \
		DOTNET_CLI_HOME=/tmp DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 dotnet test src/backend/AccessFlow.sln --no-restore --disable-build-servers --nologo --verbosity minimal --results-directory TestResults --logger "trx;LogFilePrefix=backend-tests" --blame-hang-timeout 2m; \
	else \
		echo "backend tests skipped: dotnet SDK not installed"; \
	fi

ci: lint typecheck test
	@echo "ci passed"

update-docs:
	@./scripts/update-docs.sh

frontend-lint:
	@if [ -d src/frontend/node_modules ]; then \
		npm --prefix src/frontend run lint -- --max-warnings=0; \
	else \
		echo "frontend lint skipped: dependencies not installed"; \
	fi

frontend-typecheck:
	@if [ -d src/frontend/node_modules ]; then \
		npm --prefix src/frontend run typecheck; \
	else \
		echo "frontend typecheck skipped: dependencies not installed"; \
	fi

frontend-build:
	@if [ -d src/frontend/node_modules ]; then \
		npm --prefix src/frontend run build; \
	else \
		echo "frontend build skipped: dependencies not installed"; \
	fi

backend-restore:
	@if command -v dotnet >/dev/null 2>&1; then \
		DOTNET_CLI_HOME=/tmp DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 dotnet restore src/backend/AccessFlow.sln; \
	else \
		echo "backend restore skipped: dotnet SDK not installed"; \
	fi

backend-build:
	@if command -v dotnet >/dev/null 2>&1; then \
		DOTNET_CLI_HOME=/tmp DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 dotnet restore src/backend/AccessFlow.sln --disable-build-servers; \
		DOTNET_CLI_HOME=/tmp DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 dotnet build src/backend/AccessFlow.API/AccessFlow.API.csproj --no-restore --disable-build-servers --nologo --verbosity minimal /p:UseSharedCompilation=false; \
	else \
		echo "backend build skipped: dotnet SDK not installed"; \
	fi

backend-migrate:
	@if command -v dotnet >/dev/null 2>&1; then \
		DOTNET_CLI_HOME=/tmp DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 dotnet run --project src/backend/AccessFlow.API -- --migrate-only; \
	else \
		echo "backend migrate skipped: dotnet SDK not installed"; \
	fi

backend-publish:
	@if command -v dotnet >/dev/null 2>&1; then \
		DOTNET_CLI_HOME=/tmp DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 dotnet restore src/backend/AccessFlow.sln --disable-build-servers; \
		DOTNET_CLI_HOME=/tmp DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 dotnet publish src/backend/AccessFlow.API/AccessFlow.API.csproj -c Release -o /tmp/accessflow-api-publish --no-restore --disable-build-servers --nologo --verbosity minimal /p:UseAppHost=false; \
	else \
		echo "backend publish skipped: dotnet SDK not installed"; \
	fi

docker-migrate:
	@if command -v docker >/dev/null 2>&1; then \
		docker compose up -d postgres redis; \
		docker compose run --rm migrate; \
	else \
		echo "docker migrate skipped: docker not installed"; \
	fi

docker-build:
	@if command -v docker >/dev/null 2>&1; then \
		docker compose -f docker-compose.prod.yml build; \
	else \
		echo "docker build skipped: docker not installed"; \
	fi

check-no-console:
	@if rg -n --hidden \
		--glob '!node_modules/**' \
		--glob '!src/frontend/node_modules/**' \
		--glob '!dist/**' \
		--glob '!src/frontend/dist/**' \
		--glob '*.js' \
		--glob '*.jsx' \
		--glob '*.ts' \
		--glob '*.tsx' \
		--glob '*.mjs' \
		--glob '*.cjs' \
		--glob '*.vue' \
		--glob '*.py' \
		--glob '*.go' \
		--glob '*.java' \
		--glob '*.kt' \
		'console\.log' .; then \
		echo "console.log detected"; \
		exit 1; \
	else \
		echo "no console.log found"; \
	fi

check-no-secrets:
	@if rg -n --hidden \
		--glob '!node_modules/**' \
		--glob '!src/frontend/node_modules/**' \
		--glob '!dist/**' \
		--glob '!src/frontend/dist/**' \
		--glob '!.env.example' \
		'(AKIA[0-9A-Z]{16}|-----BEGIN (RSA|EC|OPENSSH|DSA) PRIVATE KEY-----|api[_-]?key\s*[:=]\s*["'\''][^"'\'']+["'\'']|secret\s*[:=]\s*["'\''][^"'\'']+["'\''])' .; then \
		echo "potential secret detected"; \
		exit 1; \
	else \
		echo "no obvious committed secret found"; \
	fi

check-env-example:
	@test -f .env.example
	@echo ".env.example present"

check-docs:
	@test -f README.md
	@test -f docs/architecture.md
	@test -f docs/operations.md
	@test -f docs/production-readiness.md
	@test -f docs/release-flow.md
	@echo "required documentation present"

check-skills:
	@test -f .codex/skills/review-code/SKILL.md
	@test -f .codex/skills/quality-gate/SKILL.md
	@test -f .codex/skills/update-docs/SKILL.md
	@test -f .codex/skills/prod-readiness/SKILL.md
	@echo "required Codex skills present"
