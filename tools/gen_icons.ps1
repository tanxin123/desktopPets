# 生成各宠物的托盘图标（64x64 透明底，浅灰剪影）。用法：powershell -File tools/gen_icons.ps1
# 蜘蛛图标 Assets/spider.png 是手工制作的，这里不生成。
Add-Type -AssemblyName System.Drawing
$dir = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\Assets'))
$col = [System.Drawing.Color]::FromArgb(255, 235, 235, 235)
$brush = New-Object System.Drawing.SolidBrush $col
$pen = New-Object System.Drawing.Pen $col, 3
$pen.StartCap = 'Round'; $pen.EndCap = 'Round'
$thin = New-Object System.Drawing.Pen $col, 2
$thin.StartCap = 'Round'; $thin.EndCap = 'Round'

function Save-Icon($name, [scriptblock]$draw) {
    $b = New-Object System.Drawing.Bitmap 64, 64
    $g = [System.Drawing.Graphics]::FromImage($b)
    $g.SmoothingMode = 'AntiAlias'
    $g.Clear([System.Drawing.Color]::Transparent)
    & $draw $g
    $b.Save((Join-Path $dir "$name.png"), [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $b.Dispose()
}

# 蟑螂：长椭圆身体 + 小头 + 长触角 + 6 条腿
Save-Icon 'roach' {
    param($g)
    $g.FillEllipse($brush, 22, 14, 20, 40)
    $g.FillEllipse($brush, 27, 8, 10, 10)
    $g.DrawLine($thin, 31, 12, 20, 2); $g.DrawLine($thin, 33, 12, 44, 2)
    $g.DrawLine($pen, 24, 26, 8, 18); $g.DrawLine($pen, 24, 34, 6, 36); $g.DrawLine($pen, 25, 44, 10, 58)
    $g.DrawLine($pen, 40, 26, 56, 18); $g.DrawLine($pen, 40, 34, 58, 36); $g.DrawLine($pen, 39, 44, 54, 58)
}

# 甲虫：圆鼓的身体 + 头 + 棒状触角 + 6 条腿
Save-Icon 'beetle' {
    param($g)
    $g.FillEllipse($brush, 16, 16, 32, 40)
    $g.FillEllipse($brush, 25, 8, 14, 12)
    $g.DrawLine($thin, 30, 10, 24, 3); $g.DrawLine($thin, 34, 10, 40, 3)
    $g.DrawLine($pen, 18, 26, 6, 20); $g.DrawLine($pen, 16, 36, 4, 38); $g.DrawLine($pen, 18, 48, 8, 58)
    $g.DrawLine($pen, 46, 26, 58, 20); $g.DrawLine($pen, 48, 36, 60, 38); $g.DrawLine($pen, 46, 48, 56, 58)
}

# 蚂蚁：头、胸、腹三段 + 触角 + 6 条细长腿
Save-Icon 'ant' {
    param($g)
    $g.FillEllipse($brush, 27, 6, 10, 9)
    $g.FillEllipse($brush, 28, 17, 8, 12)
    $g.FillEllipse($brush, 24, 30, 16, 24)
    $g.DrawLine($thin, 30, 8, 22, 1); $g.DrawLine($thin, 34, 8, 42, 1)
    $g.DrawLine($thin, 28, 20, 10, 12); $g.DrawLine($thin, 28, 24, 8, 26); $g.DrawLine($thin, 29, 28, 12, 46)
    $g.DrawLine($thin, 36, 20, 54, 12); $g.DrawLine($thin, 36, 24, 56, 26); $g.DrawLine($thin, 35, 28, 52, 46)
}

# 蜈蚣：一串体节，每节两条短腿
Save-Icon 'centipede' {
    param($g)
    for ($i = 0; $i -lt 8; $i++) {
        $x = [int](32 + 8 * [math]::Sin($i * 0.7))
        $y = 4 + $i * 7
        $g.DrawLine($thin, $x - 5, $y + 4, $x - 14, $y + 8)
        $g.DrawLine($thin, $x + 5, $y + 4, $x + 14, $y + 8)
        $g.FillEllipse($brush, $x - 6, $y, 12, 9)
    }
}

# 瓢虫：圆身体 + 头 + 触角 + 6 条腿
Save-Icon 'ladybug' {
    param($g)
    $g.FillEllipse($brush, 20, 18, 24, 34)
    $g.FillEllipse($brush, 25, 8, 14, 12)
    $g.DrawLine($thin, 29, 10, 24, 3); $g.DrawLine($thin, 35, 10, 40, 3)
    $g.DrawLine($pen, 20, 26, 8, 20); $g.DrawLine($pen, 19, 36, 5, 38); $g.DrawLine($pen, 21, 46, 10, 56)
    $g.DrawLine($pen, 44, 26, 56, 20); $g.DrawLine($pen, 45, 36, 59, 38); $g.DrawLine($pen, 43, 46, 54, 56)
}
# 蟋蟀：细长身体 + 小头 + 两根长触角 + 6 条腿（后腿粗长）
Save-Icon 'cricket' {
    param($g)
    $g.FillEllipse($brush, 24, 18, 16, 38)
    $g.FillEllipse($brush, 26, 8, 12, 12)
    $g.DrawLine($thin, 29, 10, 16, 1); $g.DrawLine($thin, 35, 10, 48, 1)
    $g.DrawLine($pen, 24, 26, 10, 22); $g.DrawLine($pen, 24, 34, 6, 38); $g.DrawLine($pen, 25, 46, 8, 60)
    $g.DrawLine($pen, 40, 26, 54, 22); $g.DrawLine($pen, 40, 34, 58, 38); $g.DrawLine($pen, 39, 46, 56, 60)
}
'icons saved'
