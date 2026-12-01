# M1 spike: yerel ikincil görev çubuklarını kaldırma

[English](m1-taskbar-spike.md)

Durum: henüz çalıştırılmadı. Bir sistem ayarını değiştirdiği için açık onay ve iki ya da daha fazla monitörlü bir makine gerekir.

## Sorular

1. `HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced\MMTaskbarEnabled = 0` ayarı anında uygulanıyor mu (`WM_SETTINGCHANGE` sonrası), yoksa Explorer yeniden başlatılmalı mı?
2. Ayar uygulandıktan sonra uygulama açılınca, bildirim gelince ya da ekranlar değişince yerel ikincil görev çubukları geri geliyor mu?
3. Bir WinUI 3 penceresi ikincil monitörde app bar olarak kaydedilip (`SHAppBarMessage`: `ABM_NEW`, `ABM_QUERYPOS`, `ABM_SETPOS`) çalışma alanını ayırabiliyor mu?
4. Kullanıcı kapsamlı bir oturum açılışı görevi yönetici yetkisi olmadan oluşturulabiliyor mu? Olmuyorsa `HKCU\...\Run` anahtarına dönülür.
5. Windows App SDK 2.7 ile .NET 10, unpackaged ve self-contained bir uygulama için kararlı mı? (İskelet derleniyor ve açılıyor. Daha uzun test gerekir.)

## Yöntem

Spike kodunu geçici bir `Orbyx.Spikes` projesinden çalıştırın. Herhangi bir değişiklikten önce özgün değeri kaydedin ve sonunda geri yazın. Sonuçları buraya yazın, kanıtlanan kodu `Orbyx.Platform`'a taşıyın, sonra spike projesini silin.

## Yedek plan

1. veya 2. soru başarısız olursa: plana uygun olarak kurulumda Explorer'ı bir kez yeniden başlatın. O da başarısız olursa yerel görev çubuğu penceresini gizleyin, kesintisiz geçiş garantisinin zayıflamasını kabul ederek.

## Sonuçlar

_Spike sonrası doldurulacak._
