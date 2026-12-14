$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$framework = "$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$names = @{GhostText='Copiar texto de pantalla'; SmartFolder='Ordenar archivos'; TogglePresent='Modo presentación'; TecladoRaton='Desactivar teclado o ratón'}
New-Item bin -ItemType Directory -Force | Out-Null
foreach ($file in Get-ChildItem src\*\Program.cs) {
    $dir = $file.Directory.Name
    $name = $dir
    if ($names.ContainsKey($dir)) { $name = $names[$dir] }
    $refs = @('/r:System.Windows.Forms.dll','/r:System.Drawing.dll')
    if ($dir -eq 'GhostText') {
        $refs += "/r:$framework\System.Runtime.dll"
        foreach ($part in 'Media','Graphics','Foundation') {
            $refs += "/r:$env:windir\System32\WinMetadata\Windows.$part.winmd"
        }
    }
    & "$framework\csc.exe" /nologo /target:winexe /platform:x64 /unsafe /optimize+ "/win32icon:src\$dir\icono.ico" "/resource:src\$dir\icono.ico,icono.ico" "/out:bin\$name.exe" @refs $file.FullName src\Localizacion.cs src\Traducciones.cs
    if ($LASTEXITCODE) { throw "Error al compilar $dir" }
}
