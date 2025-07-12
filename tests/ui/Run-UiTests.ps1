# Runs every Test-*.ps1 in this folder against the Debug build and prints a summary.
# Usage (from the repository root, after building the solution in Debug):
#   powershell -ExecutionPolicy Bypass -File tests\ui\Run-UiTests.ps1
# The forms open on screen while the tests run. Don't use the mouse or keyboard until it finishes.
# Exit code 0 when every check passes, 1 otherwise.

$total = 0
$failed = 0
foreach ($test in Get-ChildItem -Path $PSScriptRoot -Filter 'Test-*.ps1' | Sort-Object Name) {
    Write-Host "=== $($test.BaseName)" -ForegroundColor Cyan
    $output = & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $test.FullName
    $output | Where-Object { $_ -notmatch '^RESULT ' } | Write-Host
    $summary = $output | Where-Object { $_ -match '^RESULT pass=(\d+) fail=(\d+)' } | Select-Object -Last 1
    if ($summary -match 'pass=(\d+) fail=(\d+)') {
        $total += [int]$Matches[1] + [int]$Matches[2]
        $failed += [int]$Matches[2]
    } else {
        Write-Host "No result line from $($test.Name)" -ForegroundColor Red
        $failed++
    }
}

$colour = 'Green'
if ($failed -gt 0) { $colour = 'Red' }
Write-Host ("{0} of {1} checks passed" -f ($total - $failed), $total) -ForegroundColor $colour
if ($failed -gt 0) { exit 1 }
exit 0
