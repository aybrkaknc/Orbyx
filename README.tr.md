<a id="readme-top"></a>

[![Contributors][contributors-shield]][contributors-url]
[![Forks][forks-shield]][forks-url]
[![Stargazers][stars-shield]][stars-url]
[![Issues][issues-shield]][issues-url]
[![GPL-3.0 License][license-shield]][license-url]

<br />
<div align="center">
  <a href="https://github.com/aybrkaknc/Orbyx">
    <img src="assets/logo.png" alt="Orbyx logosu" width="80" height="80">
  </a>

  <h3 align="center">Orbyx</h3>

  <p align="center">
    Windows için çoklu monitör yönetimi. Her monitör kendi ekranı gibi çalışır.
    <br />
    <a href="README.md"><strong>English README »</strong></a>
    <br />
    <br />
    <a href="https://github.com/aybrkaknc/Orbyx/issues/new?template=bug_report.md">Hata Bildir</a>
    &middot;
    <a href="https://github.com/aybrkaknc/Orbyx/issues/new?template=feature_request.md">Özellik İste</a>
  </p>
</div>

<details>
  <summary>İçindekiler</summary>
  <ol>
    <li>
      <a href="#proje-hakkında">Proje Hakkında</a>
      <ul>
        <li><a href="#kullanılan-teknolojiler">Kullanılan Teknolojiler</a></li>
      </ul>
    </li>
    <li>
      <a href="#başlarken">Başlarken</a>
      <ul>
        <li><a href="#gereksinimler">Gereksinimler</a></li>
        <li><a href="#kaynaktan-derleme">Kaynaktan derleme</a></li>
      </ul>
    </li>
    <li><a href="#kullanım">Kullanım</a></li>
    <li><a href="#yol-haritası">Yol Haritası</a></li>
    <li><a href="#bilinen-sınırlamalar">Bilinen sınırlamalar</a></li>
    <li><a href="#kurtarma">Kurtarma</a></li>
    <li><a href="#katkıda-bulunma">Katkıda Bulunma</a></li>
    <li><a href="#lisans">Lisans</a></li>
    <li><a href="#iletişim">İletişim</a></li>
    <li><a href="#teşekkürler">Teşekkürler</a></li>
  </ol>
</details>

## Proje Hakkında

Orbyx, Windows 10 ve 11 için açık kaynaklı bir çoklu monitör yöneticisidir. DisplayFusion gibi araçlardan ilham alır.

İlk milestone her ikincil monitöre kendi görev çubuğunu ve kendi tray alanını verir. Böylece monitör bağımsız bir ekran gibi davranır:

* Her monitörde, sadece o monitördeki pencereleri listeleyen bir görev çubuğu
* Her barda sabitlenmiş uygulamalar, saat, küçük önizlemeler ve Orbyx tray ikonları
* Kesintisiz geçiş: ikincil monitörlerdeki yerel görev çubuğu kaldırılır, uygulama açılınca geri görünmez

Sonraki milestone'larda pencere yönetimi, monitör profilleri, monitör başına duvar kağıdı ve donanım kontrolü (DDC/CI) gelir. [Yol haritasına](ROADMAP.tr.md) bakın.

> Durum: erken geliştirme. Henüz yayınlanmış sürüm yok. Mevcut sürüm sadece bağlı monitörleri listeler.

<p align="right">(<a href="#readme-top">başa dön</a>)</p>

### Kullanılan Teknolojiler

* [WinUI 3 / Windows App SDK](https://learn.microsoft.com/windows/apps/windows-app-sdk/)
* [.NET 10](https://dotnet.microsoft.com/)
* [CsWin32](https://github.com/microsoft/CsWin32)
* [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)
* [Serilog](https://serilog.net/)

<p align="right">(<a href="#readme-top">başa dön</a>)</p>

## Başlarken

### Gereksinimler

* Windows 10 22H2 veya Windows 11 (x64)
* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Kaynaktan derleme

1. Repoyu klonlayın
   ```sh
   git clone https://github.com/aybrkaknc/Orbyx.git
   ```
2. Derleyin
   ```sh
   dotnet build Orbyx.slnx
   ```
3. Testleri çalıştırın
   ```sh
   dotnet test Orbyx.slnx
   ```
4. Uygulamayı çalıştırın
   ```sh
   dotnet run --project src/Orbyx.App
   ```

<p align="right">(<a href="#readme-top">başa dön</a>)</p>

## Kullanım

Sürümler [GitHub Releases](https://github.com/aybrkaknc/Orbyx/releases) üzerinden basit bir installer ve taşınabilir zip olarak yayınlanacak. Sürümler kod imzalı değildir, Windows SmartScreen uyarı gösterebilir.

Günlükler `%LocalAppData%\Orbyx\logs` klasörüne yazılır. Orbyx telemetri içermez. Planlanan tek ağ isteği GitHub Releases üzerinden güncelleme kontrolüdür, kapatılabilir.

<p align="right">(<a href="#readme-top">başa dön</a>)</p>

## Yol Haritası

- [x] Proje iskeleti, monitör keşfi, birim testleri
- [ ] M1: Monitör başına görev çubuğu ve tray
- [ ] M1.5: Ana monitörde Orbyx görev çubuğu, ses göstergesi
- [ ] M2: Pencere yönetimi
- [ ] M3: Pencere ve monitör profilleri
- [ ] M4: Monitör başına duvar kağıdı
- [ ] M5: Donanım kontrolü (DDC/CI)

Ayrıntılar için [ROADMAP.tr.md](ROADMAP.tr.md), önerilen özellikler için [açık issue'lara](https://github.com/aybrkaknc/Orbyx/issues) bakın.

<p align="right">(<a href="#readme-top">başa dön</a>)</p>

## Bilinen sınırlamalar

* M1'de yerel görev çubuğu ana monitörde kalır. İkincil görev çubukları kaldırılınca Windows, tüm monitörlerin pencerelerini ana görev çubuğunda gösterir. M1.5 ana monitör için isteğe bağlı bir Orbyx barı ekler.
* Orbyx normal kullanıcı yetkisiyle çalışır. Yönetici yetkili uygulamaların pencerelerinde bazı işlemler Windows tarafından engellenebilir.
* Orbyx barlarındaki tray alanı sadece Orbyx ikonlarını gösterir. Diğer uygulamaların ikonları ana görev çubuğunda kalır.

<p align="right">(<a href="#readme-top">başa dön</a>)</p>

## Kurtarma

Görev çubuğu özelliği yayınlandığında Orbyx, Windows'un "görev çubuğunu tüm ekranlarda göster" ayarını değiştirecek. Orbyx durduktan sonra yerel görev çubukları geri gelmezse:

1. `Orbyx.exe --restore` komutunu çalıştırın ya da Başlat menüsündeki "Orbyx - Görev çubuğunu sıfırla" kısayolunu kullanın.
2. Ya da ayarı terminalde elle geri alın:
   ```sh
   reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" /v MMTaskbarEnabled /t REG_DWORD /d 1 /f
   taskkill /f /im explorer.exe & start explorer.exe
   ```

<p align="right">(<a href="#readme-top">başa dön</a>)</p>

## Katkıda Bulunma

Katkılar açık kaynak topluluğunu öğrenmek, ilham almak ve üretmek için harika bir yer yapar. Yaptığınız her katkı **çok değerlidir**. Önce [CONTRIBUTING.tr.md](CONTRIBUTING.tr.md) dosyasını okuyun.

1. Projeyi fork edin
2. Özellik dalınızı oluşturun (`git checkout -b feature/HarikaOzellik`)
3. Değişikliklerinizi commit edin
4. Dalı push edin (`git push origin feature/HarikaOzellik`)
5. Pull request açın

<p align="right">(<a href="#readme-top">başa dön</a>)</p>

## Lisans

GPL-3.0 Lisansı altında dağıtılır. Ayrıntılar için [LICENSE](LICENSE) dosyasına bakın.

<p align="right">(<a href="#readme-top">başa dön</a>)</p>

## İletişim

aybrkaknc - [github.com/aybrkaknc](https://github.com/aybrkaknc)

Proje Bağlantısı: [https://github.com/aybrkaknc/Orbyx](https://github.com/aybrkaknc/Orbyx)

<p align="right">(<a href="#readme-top">başa dön</a>)</p>

## Teşekkürler

* [Best-README-Template](https://github.com/aybrkaknc/Best-README-Template)
* İlham için [DisplayFusion](https://www.displayfusion.com/)
* [Img Shields](https://shields.io)

<p align="right">(<a href="#readme-top">başa dön</a>)</p>

[contributors-shield]: https://img.shields.io/github/contributors/aybrkaknc/Orbyx.svg?style=for-the-badge
[contributors-url]: https://github.com/aybrkaknc/Orbyx/graphs/contributors
[forks-shield]: https://img.shields.io/github/forks/aybrkaknc/Orbyx.svg?style=for-the-badge
[forks-url]: https://github.com/aybrkaknc/Orbyx/network/members
[stars-shield]: https://img.shields.io/github/stars/aybrkaknc/Orbyx.svg?style=for-the-badge
[stars-url]: https://github.com/aybrkaknc/Orbyx/stargazers
[issues-shield]: https://img.shields.io/github/issues/aybrkaknc/Orbyx.svg?style=for-the-badge
[issues-url]: https://github.com/aybrkaknc/Orbyx/issues
[license-shield]: https://img.shields.io/github/license/aybrkaknc/Orbyx.svg?style=for-the-badge
[license-url]: https://github.com/aybrkaknc/Orbyx/blob/main/LICENSE
