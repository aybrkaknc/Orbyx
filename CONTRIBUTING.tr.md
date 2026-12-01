# Orbyx'e Katkıda Bulunma

[English](CONTRIBUTING.md)

Yardım ettiğiniz için teşekkürler. Büyük bir değişikliğe başlamadan önce lütfen bir issue ya da Discussion açın.

## Derleme ve test

Gereksinimler: Windows 10 22H2 veya 11, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```sh
dotnet build Orbyx.slnx
dotnet test Orbyx.slnx
```

Uyarılar hata sayılır. Bastırmak yerine düzeltin.

## Kod kuralları

- Kodu modüler tutun. Her özellik kendi klasöründe yaşar ve diğerleriyle arayüzler üzerinden konuşur. Dev dosyalar yok, dosya başına tek tip.
- `Orbyx.Core` Win32'ye bağımlı değildir ve mantığı barındırır. `Orbyx.Platform` Win32 çağrılarını (CsWin32) barındırır. `Orbyx.App` arayüz ve bileşim kodunu barındırır.
- `Orbyx.Core` içindeki yeni mantık için odaklı birim testleri ekleyin.
- Kod, tanımlayıcılar ve kod yorumları İngilizcedir. Sadece mantığın belirsiz olduğu yerlere yorum yazın.
- Her kaynak dosya, mevcut dosyalardaki kısa GPL-3.0 başlığıyla başlar.
- Pencere başlıklarını ya da başka kişisel verileri loglamayın. Orbyx telemetri içermez.

## Commit'ler

Önek içeren kısa, emir kipinde bir özet kullanın: `Add:`, `Fix:`, `Change:`, `Remove:`, `Docs:`. Commit başına bir mantıksal değişiklik.

## Çeviriler

Arayüz metinleri `src/Orbyx.App/Strings/<dil-etiketi>/Resources.resw` içindedir.

1. `Strings/en-US/Resources.resw` dosyasını dil etiketiyle adlandırılmış yeni bir klasöre kopyalayın, örneğin `Strings/de-DE/`.
2. Her kaydın `<value>` değerini çevirin. Kayıt adlarını değiştirmeyin.
3. Bir metin eklerken ya da değiştirirken tüm dilleri senkron tutun.

## Pull request'ler

Neyin neden değiştiğini anlatın. Nasıl test ettiğinizi belirtin. Değişiklik monitörlere ya da pencerelere dokunuyorsa çoklu monitörlü bir kurulumda test edin.
