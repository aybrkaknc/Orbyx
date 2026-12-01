# Yol Haritası

[English](ROADMAP.md)

Orbyx milestone'lar halinde geliştirilir. Her milestone bir sürüm olarak yayınlanır.

## M1: Monitör başına görev çubuğu ve tray (0.1.0)

- [x] Solution iskeleti, monitör keşfi, kararlı monitör kimliği, birim testleri
- [ ] Spike: yerel ikincil görev çubuklarını geri görünmeden kaldırma ([docs/spikes](docs/spikes/m1-taskbar-spike.tr.md))
- [ ] Her ikincil monitörde app bar penceresi (üst, alt, sol, sağ)
- [ ] Pencere butonları: sadece o monitördeki pencereler, gruplama, barlar arası sürükleme
- [ ] Sabitlenmiş uygulamalar, saat ve takvim, küçük önizleme ve peek
- [ ] Orbyx tray ikonları, masaüstünü göster köşesi, bar sağ tık menüsü
- [ ] Çökme güvenliği: watchdog süreci, `--restore`, çıkışta geri yükleme
- [ ] Tam ekran, monitör takma/çıkarma, kilit ekranı, uyku, uzak masaüstü, Explorer yeniden başlaması
- [ ] Installer, Görev Zamanlayıcı ile Windows'la başlama, güncelleme kontrolü

Bilinen sınırlama: M1'de yerel görev çubuğu ana monitörde kalır, bu yüzden tüm monitörlerin pencerelerini listeler.

## M1.5

- [ ] Ana monitörde isteğe bağlı Orbyx görev çubuğu, yerel olan gizlenir
- [ ] Pencere butonlarında ses göstergesi
- [ ] Araştırma: diğer uygulamaların görev çubuğu ilerleme ve rozetleri (public API yok)

## M2: Pencere yönetimi

- [ ] Pencereyi başka monitöre taşıyan kısayol, DPI uyumlu
- [ ] Snapping ve özel bölge düzenleri
- [ ] Başlık çubuğu butonları
- [ ] Monitör bazlı Alt+Tab alternatifi

## M3: Profiller

- [ ] Pencere konumlarını ve monitör düzenini kaydet ve geri yükle
- [ ] Ekranlar değişince profili otomatik uygula

## M4: Duvar kağıdı

- [ ] Monitör başına resim, klasör slayt gösterisi, tüm monitörlere yayılan resim

## M5: Donanım kontrolü

- [ ] DDC/CI ile harici monitör parlaklık, kontrast, giriş ve güç kontrolü

## Şimdilik kapsam dışı

Çoklu monitör ekran koruyucusu, oturum açma arka planı, uzaktan kontrol, yerel tray ikonlarını okuma, dokunmatik ve kalem iyileştirmeleri.
