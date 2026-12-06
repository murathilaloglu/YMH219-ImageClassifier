# TensorFlow "flower_photos" veri setini indirir (5 kategori, ~3600 görüntü, ~220 MB)
# Kullanım (repo kök klasöründe):  powershell -ExecutionPolicy Bypass -File scripts\download-dataset.ps1

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$dataDir = Join-Path $root "Data"
$archive = Join-Path $dataDir "flower_photos.tgz"
$url = "https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz"

New-Item -ItemType Directory -Force -Path $dataDir | Out-Null

if (-not (Test-Path $archive)) {
    Write-Host "İndiriliyor: $url"
    Invoke-WebRequest -Uri $url -OutFile $archive
}

Write-Host "Arşiv açılıyor..."
tar -xzf $archive -C $dataDir

# LICENSE.txt dosyası bir kategori değildir; alt klasörler kategori olarak kullanılır
Write-Host "Hazır: $(Join-Path $dataDir 'flower_photos')"
Get-ChildItem (Join-Path $dataDir "flower_photos") -Directory | ForEach-Object {
    $n = (Get-ChildItem $_.FullName -File).Count
    Write-Host ("  {0,-12} {1} görüntü" -f $_.Name, $n)
}
