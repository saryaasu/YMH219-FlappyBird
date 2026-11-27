# YMH219 - Flappy Bird

Windows Forms ile geliştirilmiş Flappy Bird benzeri masaüstü oyunu. Nesne Tabanlı Programlama (YMH 219) ek uygulama ödevi kapsamında hazırlanmıştır.

## Kullanılan Teknolojiler
- C#
- .NET (Windows Forms)
- Visual Studio

## Kurulum ve Çalıştırma
1. Repoyu klonla: `git clone https://github.com/saryaasu/YMH219-FlappyBird.git`
2. `FlappyBird.slnx` dosyasını Visual Studio ile aç
3. **F5** ile çalıştır

## Oyun Kontrolleri
- **Space:** Kuşu zıplatır
- **R / Enter / Yeniden Başlat butonu:** Game Over sonrası oyunu baştan başlatır

## Temel Özellikler
- Space tuşu ile zıplama, yer çekimi etkisiyle düşme
- Sağdan sola hareket eden iki boru çifti; ekran dışına çıkan borular yeniden konumlandırılır
- Boruyu geçince skor artışı
- Boruya, zemine veya tavana çarpınca oyun durur ve Game Over ekranı gösterilir
- Çarpılan nesne kırmızıya boyanır, kuşun gözleri X olur
- Çizimle yapılmış kuş ve kanat çırpma animasyonu
- Pembe tonlu gökyüzü geçişi ve çiçekli zemin
- Nesne tabanlı yapı: `Player` (hız, yer çekimi, zıplama), `GameState` (skor, hız, oyun durumu) ve `Form1` (arayüz ve oyun döngüsü) sınıfları

## Ekran Görüntüleri

### Oyun Ekranı
![Oyun](screenshots/oyun.png)

### Game Over Ekranı
![Game Over](screenshots/gameover.png)

### Skor Ekranı
![Skor](screenshots/skor.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- En yüksek skor kaydedilmiyor
- Zorluk seviyesi sabit, skor arttıkça hız değişmiyor
- Ses efekti yok

## Öğrenci
Sarya Su Toğyıldız - 250542024
