# GenIcons.ps1 - Sinh 6 icon 32x32 (PNG trong suốt) cho Ribbon
# Mau sac: xanh duong chuyen nghiep #1F4E79
Add-Type -AssemblyName System.Drawing

$iconDir = Join-Path $PSScriptRoot ""
$color   = [System.Drawing.Color]::FromArgb(255, 31, 78, 121)   # #1F4E79
$accent  = [System.Drawing.Color]::FromArgb(255, 46, 117, 182)  # #2E75B6
$white   = [System.Drawing.Color]::White
$size    = 32

function New-Canvas {
    $bmp = New-Object System.Drawing.Bitmap($size, $size)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode    = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.PixelOffsetMode  = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $g.InterpolationMode= [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.Clear([System.Drawing.Color]::Transparent)
    return $bmp, $g
}

function Save-Png($bmp, $name) {
    $path = Join-Path $iconDir $name
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    Write-Output "Saved: $name"
}

$penMain  = New-Object System.Drawing.Pen($color, 2.2)
$penThin  = New-Object System.Drawing.Pen($color, 1.6)
$brushMain= New-Object System.Drawing.SolidBrush($color)
$brushAcc = New-Object System.Drawing.SolidBrush($accent)
$brushWht = New-Object System.Drawing.SolidBrush($white)

# ---------- 1. VAT LIEU (Material): 3 vien gach xep chong ----------
$bmp, $g = New-Canvas
# Lop 1 (tren)
$g.FillRectangle($brushMain, 4, 6, 24, 5)
# Lop 2 (giua)
$g.FillRectangle($brushAcc,  6, 13, 20, 5)
# Lop 3 (duoi)
$g.FillRectangle($brushMain, 8, 20, 16, 5)
$g.Dispose()
Save-Png $bmp "VatLieu.png"

# ---------- 2. KICH THUOC (Dimensions): hinh chu nhat + mui ten do dai ----------
$bmp, $g = New-Canvas
# Hinh tru (bieu tuong cot) - hinh chu nhat
$g.DrawRectangle($penMain, 12, 4, 8, 24)
# Duong do dai ben ngoai + mui ten hai dau
$g.DrawLine($penThin, 3, 30, 29, 30)
#Mui ten trai
$g.DrawLine($penThin, 3, 30, 6, 27)
$g.DrawLine($penThin, 3, 30, 6, 33)
# Mui ten phai
$g.DrawLine($penThin, 29, 30, 26, 27)
$g.DrawLine($penThin, 29, 30, 26, 33)
$g.Dispose()
Save-Png $bmp "KichThuoc.png"

# ---------- 3. NOI LUC (Internal forces): mui ten luc hoi tu vao cot ----------
$bmp, $g = New-Canvas
# Cot o giua
$g.FillRectangle($brushAcc, 14, 11, 4, 10)
# Mui ten luc trai -> cot
$g.DrawLine($penMain, 3, 16, 12, 16)
$g.DrawLine($penMain, 12, 16, 9, 13)
$g.DrawLine($penMain, 12, 16, 9, 19)
# Mui ten luc phai -> cot
$g.DrawLine($penMain, 29, 16, 20, 16)
$g.DrawLine($penMain, 20, 16, 23, 13)
$g.DrawLine($penMain, 20, 16, 23, 19)
# Mui ten luc tren xuong
$g.DrawLine($penMain, 16, 4, 16, 9)
$g.DrawLine($penMain, 16, 9, 13, 6)
$g.DrawLine($penMain, 16, 9, 19, 6)
$g.Dispose()
Save-Png $bmp "NoiLuc.png"

# ---------- 4. KET NOI ETABS (Connect): 2 hop noi nhau bang day lien ket ----------
$bmp, $g = New-Canvas
# Hop 1 (trai)
$g.FillRectangle($brushMain, 2, 10, 10, 12)
$g.DrawRectangle($penThin, 2, 10, 10, 12)
# Hop 2 (phai)
$g.FillRectangle($brushAcc, 20, 10, 10, 12)
$g.DrawRectangle($penThin, 20, 10, 10, 12)
# Day lien ket (3 doan goc nhin)
$g.DrawLine($penMain, 12, 16, 16, 12)
$g.DrawLine($penMain, 16, 12, 16, 20)
$g.DrawLine($penMain, 16, 20, 20, 16)
$g.Dispose()
Save-Png $bmp "KetNoiEtabs.png"

# ---------- 5. TINH TOAN (Calculate): bo may tinh bo tui / luoi phim ----------
$bmp, $g = New-Canvas
# Than may tinh
$g.FillRectangle($brushMain, 4, 3, 24, 26)
# Man hinh
$g.FillRectangle($brushWht, 7, 6, 18, 11)
# Luoi phim (3x3)
$keyColor = [System.Drawing.Color]::FromArgb(255, 31, 78, 121)
$keyBrush = New-Object System.Drawing.SolidBrush($keyColor)
for ($row=0; $row -lt 3; $row++) {
    for ($col=0; $col -lt 3; $col++) {
        $x = 8 + ($col * 5)
        $y = 20 + ($row * 2)
        $r = New-Object System.Drawing.Rectangle($x, $y, 3, 1)
        $g.FillRectangle($keyBrush, $r)
    }
}
$g.Dispose()
Save-Png $bmp "TinhToan.png"

# ---------- 6. TRO GIUP (Help): dau cham hoi trong vong tron ----------
$bmp, $g = New-Canvas
# Vong tron
$g.DrawEllipse($penMain, 3, 3, 26, 26)
# Dau cham hoi (?)
$font = New-Object System.Drawing.Font("Segoe UI", 18, [System.Drawing.FontStyle]::Bold)
$fmt = New-Object System.Drawing.StringFormat
$fmt.Alignment     = [System.Drawing.StringAlignment]::Center
$fmt.LineAlignment = [System.Drawing.StringAlignment]::Center
$rect = New-Object System.Drawing.RectangleF(3, 2, 26, 28)
$g.DrawString("?", $font, $brushMain, $rect, $fmt)
$g.Dispose()
Save-Png $bmp "TroGiup.png"

Write-Output "Done."
