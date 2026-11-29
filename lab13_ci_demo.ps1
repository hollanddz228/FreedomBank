# ЛР13 — Регрессионное тестирование и CI (GitHub Actions)
# Запуск из терминала VS Code в папке FreedomBank:
#   powershell -ExecutionPolicy Bypass -File .\lab13_ci_demo.ps1 -RepoUrl https://github.com/<логин>/FreedomBank.git
#
# Скрипт делает три коммита и после каждого push ждет, пока вы сделаете скриншот вкладки Actions:
#   1) проект + тесты с категориями + конвейер CI      -> ожидается ЗЕЛЕНЫЙ запуск
#   2) "рефакторинг" с регрессией (> заменен на >=)     -> ожидается КРАСНЫЙ запуск (падает smoke)
#   3) исправление + тесты REG-001                      -> ожидается ЗЕЛЕНЫЙ запуск + артефакт покрытия

param(
    [Parameter(Mandatory = $true)][string]$RepoUrl
)

$ErrorActionPreference = 'Continue'
Set-Location $PSScriptRoot
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

function Invoke-Git {
    & git.exe @args
    if ($LASTEXITCODE -ne 0) { throw "Команда 'git $($args -join ' ')' завершилась с ошибкой ($LASTEXITCODE)." }
}

function Replace-InFile([string]$Path, [string]$From, [string]$To) {
    $full = (Resolve-Path $Path).Path
    $text = [IO.File]::ReadAllText($full)
    if (-not $text.Contains($From)) { throw "В файле $Path не найден фрагмент: $From" }
    [IO.File]::WriteAllText($full, $text.Replace($From, $To), (New-Object System.Text.UTF8Encoding $false))
}

function Wait-Step([string]$Message) {
    Write-Host ""
    Write-Host $Message -ForegroundColor Yellow
    Write-Host "Откройте: $($RepoUrl -replace '\.git$','')/actions" -ForegroundColor Cyan
    Read-Host "Когда запуск завершится и скриншот сделан, нажмите Enter"
}

$service    = 'FreedomBank\FreedomBankService.cs'
$regTests   = 'FreedomBank.Tests\FreedomBankRegressionBugTests.cs'
$correct    = 'if (sender.SpentToday + totalDeduction > sender.DailyLimit)'
$regression = 'if (sender.SpentToday + totalDeduction >= sender.DailyLimit)'

# --- Проверки окружения --------------------------------------------------------
if (-not (Get-Command git.exe -ErrorAction SilentlyContinue)) { throw "Invoke-Git не установлен: https://git-scm.com/download/win" }
if (-not (& git.exe config user.name))  { $n = Read-Host "Введите имя для коммитов (git user.name)";  Invoke-Git config --global user.name  $n }
if (-not (& git.exe config user.email)) { $e = Read-Host "Введите e-mail GitHub (git user.email)";    Invoke-Git config --global user.email $e }

# Конвейер хранится в ci\tests.yml; GitHub читает его только из .github\workflows\
New-Item -ItemType Directory -Force -Path '.github\workflows' | Out-Null
Copy-Item 'ci\tests.yml' '.github\workflows\tests.yml' -Force

if (-not (Test-Path .git)) { Invoke-Git init; Invoke-Git checkout -b main }
& git.exe remote remove origin 2>$null
Invoke-Git remote add origin $RepoUrl

# --- Шаг 1. Исходный рабочий проект ---------------------------------------------
Invoke-Git add -A
& git.exe reset -q -- $regTests 2>$null          # тесты REG-001 добавим только в шаге 3
Invoke-Git commit -m "ЛР13: проект FreedomBank, категории Smoke/Regression, конвейер GitHub Actions + Coverlet"
Invoke-Git push -u origin main
Wait-Step "ШАГ 1 отправлен. Ожидается зеленый запуск (smoke 14/14, regression 110/110). Скриншот №1."

# --- Шаг 2. Вносим регрессию ----------------------------------------------------
Replace-InFile $service $correct $regression
Invoke-Git add $service
Invoke-Git commit -m "refactor: упрощена проверка суточного лимита в ExecuteTransfer"
Invoke-Git push
Wait-Step "ШАГ 2 отправлен. Ожидается КРАСНЫЙ запуск: падает тест '8. Лимит: Перевод ровно 500 000 KZT'. Откройте журнал шага 'Smoke tests' и сделайте скриншоты №2 и №3."

# --- Шаг 3. Исправление + тест, воспроизводящий регрессию -----------------------
Replace-InFile $service $regression $correct
Invoke-Git add $service $regTests
Invoke-Git commit -m "fix(REG-001): граница суточного лимита включительно; добавлены регрессионные тесты"
Invoke-Git push
Wait-Step "ШАГ 3 отправлен. Ожидается зеленый запуск (smoke 15/15, regression 114/114) и артефакт coverage-report. Скриншоты №4 и №5."

Write-Host "`nГотово. История коммитов:" -ForegroundColor Green
& git.exe log --oneline -n 5
