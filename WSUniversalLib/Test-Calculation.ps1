$ErrorActionPreference = 'Stop'
$dll = Join-Path $PSScriptRoot 'bin/Release/WSUniversalLib.dll'
Add-Type -Path $dll
$cases = @(
    ,@(3, 1, 15, 200, 10, 5552)
    ,@(1, 1, 2, 4990, 3, 11167)
    ,@(1, 2, 2, 3244, 2, 7321)
    ,@(1, 1, 1, 100, 0, 116)
    ,@(2, 1, 1, 100, 0, 141)
    ,@(2, 2, 1, 100, 0, 141)
    ,@(3, 2, 1, 100, 0, 206)
    ,@(2, 1, 1, 997, 0, 1400)
    ,@(2, 2, 1, 2497, 0, 3500)
    ,@(1, 1, 2, 10.50, 12.5, 22)
    ,@(1, 1, 1, 500, 100, 0)
    ,@(0, 1, 1, 10, 0, -1)
    ,@(4, 1, 1, 10, 0, -1)
    ,@(1, 0, 1, 10, 0, -1)
    ,@(1, 3, 1, 10, 0, -1)
    ,@(1, 1, 0, 10, 0, -1)
    ,@(1, 1, -2, 10, 0, -1)
    ,@(1, 1, 1, 0, 0, -1)
    ,@(1, 1, 1, -1, 0, -1)
    ,@(1, 1, 1, 10, -1, -1)
    ,@(1, 1, 1, 10, 101, -1)
    ,@(1, 1, 1, [float]::NaN, 0, -1)
    ,@(1, 1, 1, 10, [float]::NaN, -1)
    ,@(1, 1, 1, [float]::PositiveInfinity, 0, -1)
    ,@(3, 2, [int]::MaxValue, 200, 10, -1)
)
foreach ($c in $cases) {
    $result = [WSUniversalLib.Calculation]::GetQuantityForOrder($c[0], $c[1], $c[2], $c[3], $c[4])
    if ($result -ne $c[5]) { throw "Expected $($c[5]), got $result for $($c[0..4] -join ', ')" }
}
Write-Output "Passed $($cases.Count) tests. Example: 5552"
