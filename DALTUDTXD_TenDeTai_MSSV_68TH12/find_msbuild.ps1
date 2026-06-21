$vswhere = 'C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe'
if (Test-Path $vswhere) {
    $msb = & $vswhere -latest -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe'
    if ($msb) { Write-Output $msb } else { Write-Output 'NO_MSBUILD_FOUND' }
} else {
    Write-Output 'NO_VSWHERE'
}
