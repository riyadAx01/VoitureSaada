$images = @{
    "dacia_logan.jpg" = "https://images.unsplash.com/photo-1626002164434-6cda71077755?w=600"
    "dacia_sandero.jpg" = "https://images.unsplash.com/photo-1623497825028-56455683933c?w=600"
    "nissan_micra.jpg" = "https://images.unsplash.com/photo-1623869675785-52eaf062d98e?w=600"
    "renault_clio.jpg" = "https://images.unsplash.com/photo-1626555127027-32cc97e54f9d?w=600"
    "nissan_qashqai.jpg" = "https://images.unsplash.com/photo-1609520505218-7421dadb420f?w=600"
    "dacia_duster.jpg" = "https://images.unsplash.com/photo-1632245889029-e413cd637565?w=600"
    "peugeot_208.jpg" = "https://images.unsplash.com/photo-1541899481282-d53bffe3c35d?w=600"
    "citroen_c3.jpg" = "https://images.unsplash.com/photo-1617431525700-1c05d58f31b6?w=600"
}

$destDir = "src/VoitureSaada.Web/wwwroot/images"
if (!(Test-Path -Path $destDir)) {
    New-Item -ItemType Directory -Force -Path $destDir | Out-Null
}

foreach ($name in $images.Keys) {
    echo "Downloading $name..."
    $url = $images[$name]
    $path = Join-Path $destDir $name
    try {
        Invoke-WebRequest -Uri $url -OutFile $path
    } catch {
        echo "Failed to download $name"
    }
}

echo "Images downloaded successfully."
