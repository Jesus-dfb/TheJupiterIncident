Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'
$slides = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'content.json') -Raw | ConvertFrom-Json
$ink = '#E5EDF8'; $muted = '#A2B0C7'; $panel = '#111C30'; $background = '#080F1D'
function Brush($hex) { [System.Drawing.SolidBrush]::new([System.Drawing.ColorTranslator]::FromHtml($hex)) }
function Font($size, $family='Segoe UI', $bold=$false) {
    $style = if($bold){[System.Drawing.FontStyle]::Bold}else{[System.Drawing.FontStyle]::Regular}
    [System.Drawing.Font]::new($family,[single]$size,$style,[System.Drawing.GraphicsUnit]::Pixel)
}
function Text($value,$x,$y,$size,$color,$bold=$false,$family='Segoe UI') {
    $f=Font $size $family $bold; $b=Brush $color
    $g.DrawString([string]$value,$f,$b,[single]$x,[single]$y,[System.Drawing.StringFormat]::GenericTypographic)
    $f.Dispose();$b.Dispose()
}
function Fill($x,$y,$w,$h,$color) {
    $b=Brush $color; $g.FillRectangle($b,[single]$x,[single]$y,[single]$w,[single]$h);$b.Dispose()
}
function Wrap($value,$width,$size) {
    $f=Font $size; $result=[System.Collections.Generic.List[string]]::new();$line=''
    foreach($word in ($value -split '\s+')) {
        $candidate=if($line){$line+' '+$word}else{$word}
        if($g.MeasureString($candidate,$f).Width -gt $width -and $line){$result.Add($line);$line=$word}else{$line=$candidate}
    }
    if($line){$result.Add($line)};$f.Dispose(); return $result.ToArray()
}
function Syntax($value,$x,$y,$size,$charWidth) {
    $pattern='//.*|"(?:\\.|[^"\\])*"|\b(?:if|else|return|private|public|void|bool|float|int|true|false|null|new|foreach|in)\b|\b(?:Vector3|RigidbodyConstraints|Mathf|Time|GameObject|Quaternion|PlayerShield|ParticleSystem|Transform|Mouse)\b|\b\d+(?:\.\d+)?f?\b'
    $position=0
    foreach($match in [regex]::Matches($value,$pattern)) {
        if($match.Index -gt $position){Text $value.Substring($position,$match.Index-$position) ($x+$position*$charWidth) $y $size '#D5DFF0' $false 'Consolas'}
        $color=if($match.Value.StartsWith('//')){'#7686A3'}elseif($match.Value.StartsWith('"')){'#EEC38D'}elseif($match.Value -match '^\d'){'#B8DB92'}elseif($match.Value -match '^[A-Z]'){'#53D4C0'}else{'#BAA0FF'}
        Text $match.Value ($x+$match.Index*$charWidth) $y $size $color $false 'Consolas'
        $position=$match.Index+$match.Length
    }
    if($position -lt $value.Length){Text $value.Substring($position) ($x+$position*$charWidth) $y $size '#D5DFF0' $false 'Consolas'}
}
$index=0
foreach($slide in $slides) {
    $index++
    $bitmap=[System.Drawing.Bitmap]::new(2560,1440)
    $bitmap.SetResolution(144,144)
    $g=[System.Drawing.Graphics]::FromImage($bitmap)
    $g.SmoothingMode=[System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.TextRenderingHint=[System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
    $g.Clear([System.Drawing.ColorTranslator]::FromHtml($background))
    Fill 80 65 54 7 $slide.accent
    Text 'ROCKET BOOST  /  FEATURE BREAKDOWN' 153 48 24 $muted $true
    Text $slide.tag 1750 49 23 $slide.accent $true
    Text $slide.title 80 102 66 $ink $true
    Text $slide.subtitle 84 190 30 $muted
    Fill 80 270 1460 1078 $panel
    Fill 80 270 1460 5 $slide.accent
    Fill 1580 270 900 1078 '#0D1728'
    Text 'SELECTED SOURCE CODE' 112 293 22 $muted $true
    Text 'HOW IT WORKS' 1614 293 22 $muted $true
    $codeSize=25; $lineHeight=29; $maxChars=86
    $displayLines=0
    foreach($group in $slide.groups){foreach($line in $group.lines){$displayLines += [math]::Max(1,[math]::Ceiling($line.text.Length/$maxChars))}}
    $needed=$displayLines*$lineHeight+$slide.groups.Count*51
    if($needed -gt 970){$codeSize=23;$lineHeight=27}
    $monoFont=Font $codeSize 'Consolas'
    $charWidth=$g.MeasureString('MMMMMMMMMM',$monoFont,[System.Drawing.PointF]::new(0,0),[System.Drawing.StringFormat]::GenericTypographic).Width/10
    $monoFont.Dispose()
    $maxChars=[math]::Floor(1325/$charWidth)
    $codeY=347; $used=@{}
    foreach($group in $slide.groups) {
        Text ($group.file+'  /  L'+$group.range+'  /  '+$group.label) 112 $codeY 20 $slide.accent $true
        $codeY+=35
        foreach($line in $group.lines) {
            $remaining=[string]$line.text;$first=$true
            while($remaining.Length -gt 0) {
                $chunkLength=[math]::Min($maxChars,$remaining.Length)
                if($remaining.Length -gt $maxChars){$breakAt=$remaining.LastIndexOf(' ',$chunkLength-1);if($breakAt -gt 8){$chunkLength=$breakAt+1}}
                $chunk=$remaining.Substring(0,$chunkLength)
                $marker=0
                if($first){for($n=0;$n -lt $slide.anchors.Count;$n++){if(!$used.ContainsKey($n) -and $line.text.Contains($slide.anchors[$n])){$marker=$n+1;$used[$n]=$true;break}}}
                if($marker -gt 0){Fill 98 ($codeY-1) 1430 ($lineHeight+1) '#1B2A42';Text ([string]$marker) 108 $codeY 21 $slide.accent $true}
                Text $(if($first){[string]$line.number}else{'↳'}) 141 ($codeY+1) 19 '#687D9B' $false 'Consolas'
                Syntax $chunk 197 $codeY $codeSize $charWidth
                $remaining=$remaining.Substring($chunkLength);$first=$false;$codeY+=$lineHeight
            }
        }
        $codeY+=17
    }
    if($codeY -gt 1335){throw ('Code overflow: '+$slide.slug+' at '+$codeY)}
    if($used.Count -ne 4){throw ('Missing code markers: '+$slide.slug+' ('+$used.Count+')')}
    $noteY=356
    for($n=0;$n -lt $slide.notes.Count;$n++) {
        Fill 1614 $noteY 52 46 $slide.accent
        Text ([string]($n+1)) 1629 ($noteY+4) 27 '#071321' $true
        Text $slide.notes[$n][0] 1685 ($noteY+3) 31 $ink $true
        $body=Wrap $slide.notes[$n][1] 740 28
        $bodyY=$noteY+63
        foreach($line in $body){Text $line 1614 $bodyY 28 '#BCC9DD';$bodyY+=38}
        if($bodyY -gt ($noteY+218)){throw ('Note overflow: '+$slide.slug+' / '+$n)}
        $noteY+=243
    }
    Text 'Actual project excerpts · Original line numbers · Comments and blank lines omitted' 84 1380 21 $muted
    Text ('C#  /  UNITY  /  '+$index.ToString('00')+' OF 05') 2105 1380 21 $slide.accent $true
    $bitmap.Save((Join-Path $PSScriptRoot ($slide.slug+'.png')),[System.Drawing.Imaging.ImageFormat]::Png)
    # A separate code-only PNG can be placed beside editable text in Canva.
    $codeBitmap=$bitmap.Clone([System.Drawing.Rectangle]::new(80,270,1460,1078),$bitmap.PixelFormat)
    $codeBitmap.Save((Join-Path $PSScriptRoot ($slide.slug+'-code-only.png')),[System.Drawing.Imaging.ImageFormat]::Png)
    $codeBitmap.Dispose();$g.Dispose();$bitmap.Dispose()
    Write-Output ('Rendered '+$slide.slug)
}
