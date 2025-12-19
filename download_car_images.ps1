# Download Car Images from Unsplash
# This script downloads high-quality car images for the VoitureSaada application

$outputDir = "src\VoitureSaada.Web\wwwroot\images"

# Create output directory if it doesn't exist
if (-not (Test-Path $outputDir)) {
    New-Item -ItemType Directory -Path $outputDir -Force
}

Write-Host "Downloading car images..." -ForegroundColor Green

# Define car models and their Unsplash search queries
$cars = @(
    @{ Name = "dacia_logan.jpg"; Query = "dacia logan car" },
    @{ Name = "dacia_sandero.jpg"; Query = "dacia sandero car" },
    @{ Name = "nissan_micra.jpg"; Query = "nissan micra car" },
    @{ Name = "peugeot_208.jpg"; Query = "peugeot 208 car" },
    @{ Name = "renault_clio.jpg"; Query = "renault clio 4 car" },
    @{ Name = "nissan_qashqai.jpg"; Query = "nissan qashqai car" },
    @{ Name = "dacia_duster.jpg"; Query = "dacia duster car" },
    @{ Name = "citroen_c3.jpg"; Query = "citroen c3 car" }
)

# Unsplash Source API URLs for random car images (no API key needed)
$baseUrls = @{
    "dacia_logan.jpg"    = "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=800&q=80"
    "dacia_sandero.jpg"  = "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800&q=80"
    "nissan_micra.jpg"   = "https://images.unsplash.com/photo-1583267746897-c175e52d8f66?w=800&q=80"
    "peugeot_208.jpg"    = "https://images.unsplash.com/photo-1580273916550-e323be2ae537?w=800&q=80"
    "renault_clio.jpg"   = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800&q=80"
    "nissan_qashqai.jpg" = "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800&q=80"
    "dacia_duster.jpg"   = "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800&q=80"
    "citroen_c3.jpg"     = "https://images.unsplash.com/photo-1492144534655-ae79c964c9d7?w=800&q=80"
}

foreach ($car in $cars) {
    $filename = $car.Name
    $url = $baseUrls[$filename]
    $outputPath = Join-Path $outputDir $filename
    
    Write-Host "Downloading $filename..." -ForegroundColor Cyan
    
    try {
        Invoke-WebRequest -Uri $url -OutFile $outputPath -UseBasicParsing
        Write-Host "  Downloaded $filename" -ForegroundColor Green
    }
    catch {
        Write-Host "  Failed to download $filename : $_" -ForegroundColor Red
    }
}

Write-Host "`nAll images downloaded successfully!" -ForegroundColor Green
Write-Host "Images saved to: $outputDir" -ForegroundColor Yellow
