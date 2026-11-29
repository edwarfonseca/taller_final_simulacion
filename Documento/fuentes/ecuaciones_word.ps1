# Convierte las marcas de ecuación del borrador en ecuaciones NATIVAS de Word
# (objetos OMath del editor de ecuaciones) y exporta el informe a PDF.
#
#   Ecuación en bloque : párrafo completo que empieza por  ⟦eq⟧  seguido de UnicodeMath
#   Ecuación en línea  : texto UnicodeMath entre  ⟪  y  ⟫  dentro de un párrafo
#
# Uso: powershell -ExecutionPolicy Bypass -File ecuaciones_word.ps1 <borrador.docx> <salida.docx> <salida.pdf>
# Nota: Word debe guardar dentro de la carpeta del proyecto (en %TEMP% se bloquea).
param(
    [Parameter(Mandatory = $true)][string]$Borrador,
    [Parameter(Mandatory = $true)][string]$SalidaDocx,
    [Parameter(Mandatory = $true)][string]$SalidaPdf
)
$ErrorActionPreference = 'Stop'
$log = [System.IO.Path]::ChangeExtension($SalidaDocx, '.log')
function L($m) { Add-Content -Path $log -Encoding UTF8 -Value ("{0:HH:mm:ss} {1}" -f (Get-Date), $m) }
if (Test-Path $log) { Remove-Item $log }

$MARCA_BLOQUE = [string][char]0x27E6 + 'eq' + [char]0x27E7   # ⟦eq⟧
$ABRE = [char]0x27EA                                         # ⟪
$CIERRA = [char]0x27EB                                       # ⟫

$antes = @(Get-Process WINWORD -ErrorAction SilentlyContinue | ForEach-Object Id)
$word = New-Object -ComObject Word.Application
$mio = @(Get-Process WINWORD -ErrorAction SilentlyContinue | Where-Object { $antes -notcontains $_.Id } | ForEach-Object Id)
L ("Word iniciado, PID " + ($mio -join ','))
$word.Visible = $false
$word.DisplayAlerts = 0
$fallos = 0
try {
    $doc = $word.Documents.Open($Borrador, $false, $false, $false)
    $n = $doc.Paragraphs.Count
    L "Párrafos: $n"
    $bloques = 0; $enLinea = 0
    for ($i = $n; $i -ge 1; $i--) {
        $par = $doc.Paragraphs($i)
        $texto = $par.Range.Text
        if ($texto.StartsWith($MARCA_BLOQUE)) {
            $r = $par.Range
            $r.MoveEnd(1, -1) | Out-Null                       # sin la marca de párrafo
            $lineal = $texto.Substring($MARCA_BLOQUE.Length).TrimEnd("`r", "`n", [char]7)
            try {
                $r.Text = $lineal
                $om = $doc.OMaths.Add($r)
                $om.OMaths(1).BuildUp()
                $bloques++
            } catch { $fallos++; L ("FALLO bloque [$i]: $lineal :: " + $_.Exception.Message) }
            continue
        }
    }
    # Ecuaciones en línea: se localizan con Find (comodines) para no depender de
    # posiciones de carácter, que Word no cuenta igual que .NET.
    $patron = [string]$ABRE + '[!' + $CIERRA + ']@' + $CIERRA
    while ($true) {
        $r = $doc.Content
        $f = $r.Find
        $f.ClearFormatting()
        $f.Text = $patron
        $f.MatchWildcards = $true
        $f.Forward = $true
        $f.Wrap = 0
        if (-not $f.Execute()) { break }
        $txt = $r.Text
        $lineal = $txt.Substring(1, $txt.Length - 2)
        try {
            $r.Text = $lineal
            $om = $doc.OMaths.Add($r)
            $om.OMaths(1).BuildUp()
            $enLinea++
        } catch {
            $fallos++; L ("FALLO en línea: $lineal :: " + $_.Exception.Message)
            $r.Text = '[' + $lineal + ']'     # evita un bucle infinito
        }
    }
    $resto = $doc.Content.Text
    foreach ($marca in @([string]$ABRE, [string]$CIERRA, $MARCA_BLOQUE)) {
        $k = ($resto.Length - $resto.Replace($marca, '').Length) / $marca.Length
        if ($k -gt 0) { $fallos++; L "FALLO: quedan $k marcas '$marca' sin convertir" }
    }
    L "Ecuaciones en bloque: $bloques, en línea: $enLinea, fallos: $fallos"

    # Tabla de contenido (si el borrador trae el campo) y campos actualizados
    foreach ($toc in $doc.TablesOfContents) { $toc.Update() }
    $doc.Fields.Update() | Out-Null

    $doc.SaveAs2($SalidaDocx, 16)       # wdFormatDocumentDefault
    L "Guardado: $SalidaDocx"
    # PDF, calidad de impresión, todo el documento, con propiedades (autor/título),
    # marcadores desde los títulos y etiquetas de estructura (accesibilidad)
    $doc.ExportAsFixedFormat($SalidaPdf, 17, $false, 0, 0, 1, 1, 0, $true, $true, 1, $true)
    L "PDF: $SalidaPdf"
    $doc.Close(0)
}
catch { L ("ERROR: " + $_.Exception.Message); $fallos++ }
finally {
    try { $word.Quit(0) } catch { }
    [System.Runtime.InteropServices.Marshal]::ReleaseComObject($word) | Out-Null
    Start-Sleep -Seconds 2
    foreach ($id in $mio) {
        $p = Get-Process -Id $id -ErrorAction SilentlyContinue
        if ($p) { Stop-Process -Id $id -Force; L "Cerrada instancia de Word $id que quedó abierta" }
    }
}
Get-Content $log -Encoding UTF8
exit $fallos
