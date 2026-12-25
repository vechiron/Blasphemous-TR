# Blasphemous – Türkçe Yama

Blasphemous'un bütün metni Türkçe: menüler, konuşmalar, eşya ve dua açıklamaları, öğreticiler, harita. Çeviri İngilizceden yapıldı, anlamı belirsiz yerlerde oyunun asıl dili olan İspanyolcaya bakıldı. **ğ, ş, ı, İ** harfleri oyunun kendi piksel yazı stilinde görünür. Tek dosya indirilir, tek pencereden kurulur, aynı pencereden kaldırılır.

<p align="center">
  <img src="gorseller/pencere.png" width="620" alt="Blasphemous Türkçe Yama penceresi">
</p>

<p align="center">
  <a href="https://github.com/vechiron/Blasphemous-TR/releases/latest/download/BlasphemousTR-Kurulum.exe"><img src="gorseller/dugme-indir.png" width="210" alt="Yamayı indir"></a>
</p>

<p align="center">
  BlasphemousTR-Kurulum.exe, 1 MB · <a href="https://github.com/vechiron/Blasphemous-TR/releases">Tüm sürümler</a>
</p>

<p align="center">
  Hazırlayan: <b>Vechiron</b>
</p>

<p align="center">
  <a href="https://kick.com/vechiron"><img src="gorseller/dugme-kick.png" width="104" alt="Kick"></a>
  <a href="https://www.youtube.com/@vechiron"><img src="gorseller/dugme-youtube.png" width="134" alt="YouTube"></a>
  <a href="https://discord.gg/pGhysmFGEE"><img src="gorseller/dugme-discord.png" width="128" alt="Discord"></a>
</p>

## Oyunda nasıl görünüyor?

<p align="center">
  <img src="gorseller/ana-menu.png" width="98%" alt="Ana menü: Hac Yolu, Seçenekler, Ekstralar, Çıkış">
  <img src="gorseller/envanter.png" width="49%" alt="Envanter: Diken eşyasının Türkçe açıklaması">
  <img src="gorseller/harita.png" width="49%" alt="Harita: SESSİZ KEDER KARDEŞLİĞİ">
</p>

## Gereksinimler

- Blasphemous'un Steam ya da GOG sürümü, Windows 10 ya da 11 (64 bit). Oyunun Steam'deki 4.0.67 sürümünde denendi.

Başka bir program kurmanız gerekmez.

## Kurulum

1. Oyunu kapatın.
2. [BlasphemousTR-Kurulum.exe](https://github.com/vechiron/Blasphemous-TR/releases/latest/download/BlasphemousTR-Kurulum.exe) dosyasını indirip açın. Nereye indirdiğiniz önemli değil.
3. Program oyunun klasörünü Steam ve GOG kayıtlarından kendisi bulur; bulamazsa **Göz At** ile gösterin (içinde `Blasphemous.exe` olan).
4. **Kur**'a basın. Birkaç saniye sürer.
5. Oyunu açın. Türkçe, oyunun İngilizce dilinin yerine geçer: yazılar Türkçe değilse **Seçenekler > Oyun** bölümünde metin dilini **Türkçe** yapın.

Eski sürümü kurduysanız kaldırmanız gerekmez: yeni program onu tanır, isterseniz **Kaldır** ile kaldırır. Oyunda başka bir Türkçe yama varsa **Kur** onu silmeden kapatır, **Kaldır** yeniden açar.

**Elle kurulum:** [BlasphemousTR.zip](https://github.com/vechiron/Blasphemous-TR/releases/latest/download/BlasphemousTR.zip) içindekilerin hepsini oyun klasörüne kopyalayın, klasörleri birleştirin. Kaldırmak için `BepInEx\plugins\BlasphemousTR` klasörünü silin.

### Windows neden "güvenli değil" diyor?

Programı ilk açışınızda Windows "Bilgisayarınızı korudu" ya da "Bilinmeyen yayımcı" uyarısı gösterebilir. **Ek bilgi > Yine de çalıştır** deyin.

Bu uyarı programda zararlı bir şey bulunduğu için değil, program dijital olarak imzalı olmadığı için çıkar. İmza sertifikası her yıl yenilenen, ücretli bir belge; ücretsiz dağıtılan bu yama için alınmadı. Programın kaynak kodu bu depoda, indirdiğiniz dosyayı da [Güvenlik](#güvenlik) bölümündeki kodla doğrulayabilirsiniz.

### Pencerede ne yazıyor?

| yazı | ne yapmalı |
|---|---|
| **Türkçe kurulu** | Oyunu açabilirsiniz. |
| **Türkçe kurulu değil** | **Kur**'a basın. |
| **Türkçe eksik** | Bazı dosyalar silinmiş, eski ya da başka bir Türkçe yama açık. **Kur**'a basınca düzelir. Yeniden eksiliyorsa antivirüs programınız dosyayı siliyor olabilir. |

### Kaldırma

Oyunu kapatın, pencerede **Kaldır**'a basın. Yalnızca bu programın kurdukları silinir: BepInEx oyununuzda önceden varsa ya da başka eklentiler kullanıyorsa yerinde kalır.

## Güvenlik

- Programın kodunda internete bağlanan hiçbir şey yoktur; yönetici izni istemez. Alttaki Kick, YouTube ve Discord düğmeleri yalnızca siz tıklarsanız sayfayı tarayıcınızda açar.
- Oyunun kendi dosyalarına dokunmaz. Oyun klasörüne çeviriyi, Türkçe harf eklentisini ve yoksa eklentileri yükleyen BepInEx'i (resmî 5.4.23.4 sürümü) ekler.
- Oyun açıkken hiçbir şey yazmaz.
- İmzasız olduğu, içinde başka program dosyaları taşıdığı ve BepInEx oyunla birlikte `winhttp.dll` üzerinden açıldığı için bazı antivirüsler uyarı verebilir.

İndirdiğiniz dosyayı PowerShell'de `Get-FileHash .\BlasphemousTR-Kurulum.exe` ile doğrulayabilirsiniz:

| dosya (sürüm 1.1.0) | SHA-256 |
|---|---|
| `BlasphemousTR-Kurulum.exe` | `0591d3504d0f7f178f3341870f08b98182bdf31411301c12f5f6c1a78cc6fe87` |
| `BlasphemousTR.zip` | `b27dde80ee2caeb4e60ad949edef61c90062a5f820636de285b8a977bf20aec8` |

## İngilizce kalanlar

- Jenerik ve ana menüdeki telif satırı (özgün hâliyle bırakıldı).
- Resmin içine çizilmiş birkaç yazı.

## Sorun bildirme

Yanlış, tuhaf ya da eksik bir metin görürseniz veya kurulumda sorun yaşarsanız [Discord sunucumdan](https://discord.gg/pGhysmFGEE), mümkünse ekran görüntüsüyle bildirin. Bu depo yorumlara ve bildirimlere kapalı.

## Destek

Yama ücretsiz olarak herkesin kullanımına açık. Beğenip destek olmak isteyenler [Kick kanalıma](https://kick.com/vechiron) abone olabilir. Yaptığım öteki Türkçe yamalar [GitHub sayfamda](https://github.com/vechiron?tab=repositories).

<details>
<summary><b>Geliştiriciler ve meraklılar için</b></summary>

### Nasıl çalışır?

- BepInEx eklentisi (`BlasphemousTR.dll`) oyun açılırken `Turkce.txt`'deki çeviriyi oyunun dil sistemine (I2 Localization) İngilizce dilinin yerine yükler.
- Oyunun büyük harfe çevirdiği başlıklarda Türkçe kuralı uygular: "ERİŞİLEBİLİRLİK" ("ERIŞILEBILIRLIK" değil).
- Türkçe harf düzeltmesi (`TurkishFontFix.dll`): oyunun fontlarında olmayan ğ, ş, ı, İ harflerini her fontun kendi harflerinden üretir (g ile kısa işareti, s ile ç'nin çengeli, i'nin noktası) ve fonta ekler.
- Oyun dosyalarına dokunmaz; her şey oyun çalışırken bellekte yapılır.
- Çalıştığını görmek için: oyunu bir kez açıp kapattıktan sonra `BepInEx\LogOutput.log` dosyasında `[Blasphemous TR]` satırları görünür.

### Depo düzeni

| yer | ne |
|---|---|
| `uygulama/` | pencerenin kaynağı (C#, WinForms); kurma ve kaldırma `Cekirdek.cs`'te |
| `src/` | eklentilerin kodu: `BlasphemousTR.cs` (çeviri yükleyici), `TurkishFontFix/` (Türkçe harf düzeltmesi) |
| `ceviri/` | çevirinin kaynağı (`Kategori/ANAHTAR = metin`); `terimce.md`: üslup kararları ve terim tablosu |
| `Turkce.txt` | eklentinin okuduğu birleşik çeviri dosyası |
| `derle.ps1`, `kurulum/BENIOKU.txt` | eklentileri ve elle kurulum zip'ini derleyen betik; zip'in içindeki BENİOKU |

`derle.ps1` Windows ile gelen `csc.exe` ile çalışır ve oyunun kurulu olmasını ister; BepInEx'i resmî sayfasından indirip karmasını denetler: `powershell -ExecutionPolicy Bypass -File derle.ps1 "<oyun klasörü>"`. Pencerenin kapak resmi ve logosu oyundan geldiği için depoda değil, yalnızca indirilen programın içindedir.

</details>

## İletişim

**Ahmet Gürkan** (Vechiron) · [vechiron@gmail.com](mailto:vechiron@gmail.com)

Oyunun yapımcıları ya da hak sahipleri bu yamayla ilgili her türlü isteği, kaldırılması dahil, bu adrese yazabilir.

*To the developers and rights holders: this is a free, non-commercial fan project. If you would like anything changed or removed, please write to the address above.*

## Lisans

- Kod (`src/`, `uygulama/`, `derle.ps1`): MIT lisanslı, © 2026 Vechiron (bkz. `LICENSE`).
- Türkçe çeviri metni (`ceviri/`, `Turkce.txt`): © 2026 Vechiron, her hakkı saklıdır. Bu yamanın parçası olarak, değiştirilmeden dağıtılabilir.
- Blasphemous, The Game Kitchen'ın eseridir; bu depo oyunun hiçbir dosyasını ve özgün metnini içermez.
- BepInEx (LGPL-2.1) ve beraberindeki HarmonyX, MonoMod, Mono.Cecil (MIT) kurulum programına değiştirilmeden gömülür: https://github.com/BepInEx/BepInEx
