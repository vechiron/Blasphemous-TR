# Blasphemous – Türkçe Yama

Blasphemous'un bütün metni Türkçe: menüler, konuşmalar, eşya ve dua açıklamaları, öğreticiler, harita. Çeviri İngilizceden yapıldı, anlamı belirsiz yerlerde oyunun asıl dili olan İspanyolcaya bakıldı. **ğ, ş, ı, İ** harfleri oyunun kendi piksel yazı stilinde görünür.

<p align="center">
  <a href="https://github.com/vechiron/Blasphemous-TR/releases/latest/download/BlasphemousTR-Kurulum.exe"><img src="gorseller/dugme-indir.png" width="210" alt="Yamayı indir"></a>
</p>

<p align="center">
  BlasphemousTR-Kurulum.exe, 2 MB · <a href="https://github.com/vechiron/Blasphemous-TR/releases">Tüm sürümler</a>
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
  <img src="gorseller/envanter.png" width="49%" alt="Envanter: Diken eşyasının Türkçe açıklaması">
  <img src="gorseller/harita.png" width="49%" alt="Harita: SESSİZ KEDER KARDEŞLİĞİ">
</p>

## Gereksinimler

- Blasphemous, Windows (test edilen sürüm: 4.0.67, Steam)

Başka bir şey gerekmez. Eklentileri oyuna yükleyen BepInEx oyununuzda yoksa kurulum aracı onu da kurar.

## Kurulum (3 adım)

1. **[BlasphemousTR-Kurulum.exe](https://github.com/vechiron/Blasphemous-TR/releases/latest/download/BlasphemousTR-Kurulum.exe)** dosyasını indirin.
2. Çalıştırın. Windows "Bilinmeyen yayımcı" (SmartScreen) uyarısı verirse **Ek bilgi > Yine de çalıştır** deyin; uygulama dijital olarak imzalı olmadığı için bu uyarı normaldir.
3. **Kur**'a basın. Oyun klasörü otomatik bulunur (başka sürücüdeki Steam kütüphaneleri ve GOG dahil); bulunamazsa **Gözat** ile `Blasphemous.exe`'nin bulunduğu klasörü seçin. Oyunu başlatın, hepsi bu.

Aynı araçla güncelleyebilir ya da **Kaldır**'a basarak kaldırabilirsiniz. Kaldır yalnızca kurulumun yaptığını geri alır: BepInEx'i kendisi kurduysa onu da kaldırır, önceden varsa dokunmaz.

**Yazılar Türkçe görünmüyorsa:** Türkçe, oyunun İngilizce dilinin yerine geçer. Oyun başka bir dilde açılıyorsa **Seçenekler > Oyun** bölümündeki metin dili satırını **Türkçe** yapın.

**Daha önce başka bir Türkçe yama kurduysanız:** iki çeviri aynı anda çalışamaz. Kurulum aracı öteki yamayı silmeden kapatır; Kaldır'a basınca yeniden açılır.

**Elle kurulum:** [BlasphemousTR.zip](https://github.com/vechiron/Blasphemous-TR/releases/latest/download/BlasphemousTR.zip) içindekilerin hepsini oyun klasörüne kopyalayın (Steam'de: **Yönet > Yerel dosyalara göz at**), klasörleri birleştirin. Kaldırmak için `BepInEx\plugins\BlasphemousTR` klasörünü silin.

Kurulum aracı komut satırından da kullanılabilir: `BlasphemousTR-Kurulum.exe /sessiz /kur` veya `/sessiz /kaldir` (isteğe bağlı olarak sonuna oyun klasörü).

## Antivirüs uyarısı

Bazı antivirüsler, özellikle az bilinen ve tahmine dayalı çalışanlar, kurulum aracını "şüpheli" ya da "trojan" olarak işaretleyebilir. Bu bir yanlış alarmdır. Kurulum aracının yaptığı iş, antivirüslerin gözünde zararlı yazılımlara benzer:

- BepInEx'i ve eklentileri içinde taşır ve oyun klasörüne yazar. İçinde başka program dosyaları taşıyan programlar antivirüslere şüpheli görünür.
- BepInEx, oyun klasörüne koyduğu `winhttp.dll` ile oyunla birlikte açılır ve eklentilerin oyunun kodunu çalışırken değiştirmesini sağlar. Mod yükleyiciler böyle çalışır.
- Dijital olarak imzalı değildir.

Kurulum aracının içindeki BepInEx dosyaları resmî 5.4.23.4 sürümüyle bayt bayt aynıdır. Eklentilerin ve kurulum aracının kaynak kodu bu depodadır.

İndirdiğiniz dosyanın buradaki sürüm olduğunu karmasıyla doğrulayabilirsiniz: dosyanın bulunduğu klasörde PowerShell'e `Get-FileHash .\BlasphemousTR-Kurulum.exe` yazın. Çıkan değer aşağıdakiyle aynı olmalıdır (büyük/küçük harf fark etmez).

| dosya (v1.0.0) | SHA-256 |
|---|---|
| `BlasphemousTR-Kurulum.exe` | `22d6e1a805c39dbc028b05fd528296498d46aa6ebf273597f7714ded555dca0b` |
| `BlasphemousTR.zip` | `b27dde80ee2caeb4e60ad949edef61c90062a5f820636de285b8a977bf20aec8` |

Güncel VirusTotal sonucu: [BlasphemousTR-Kurulum.exe](https://www.virustotal.com/gui/file/22d6e1a805c39dbc028b05fd528296498d46aa6ebf273597f7714ded555dca0b)

## İngilizce kalanlar

- Jenerik ve ana menüdeki telif satırı (özgün hâliyle bırakıldı).
- Resmin içine çizilmiş birkaç yazı.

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
| `ceviri/` | çevirinin kaynağı, kategori başına bir dosya (`Kategori/ANAHTAR = metin`); `terimce.md`: üslup kararları ve terim tablosu |
| `Turkce.txt` | eklentinin okuduğu birleşik çeviri dosyası (`ceviri/`'den biçim denetimiyle üretilir) |
| `src/` | eklentilerin kodu: `BlasphemousTR.cs` (çeviri yükleyici), `TurkishFontFix/` (Türkçe harf düzeltmesi) |
| `kurulum/` | kurulum aracının kodu ve oyuncu için BENİOKU |
| `derle.ps1` | derleme betiği |

### Derleme

Windows ile gelen .NET Framework 4 derleyicisi (`csc.exe`) yeterlidir. Oyunun kurulu olması gerekir, çünkü eklenti oyunun kendi kütüphanelerine karşı derlenir. Betik BepInEx 5.4.23.4'ü resmî sürüm sayfasından indirir ve karmasını denetler.

```bat
powershell -ExecutionPolicy Bypass -File derle.ps1 "C:\Program Files (x86)\Steam\steamapps\common\Blasphemous"
```

Çıktı: `bin\BlasphemousTR-Kurulum.exe` (her şeyi içine gömülü taşıyan kurulum aracı), `bin\BlasphemousTR.zip` (elle kurulum), `bin\BlasphemousTR.dll` ve `bin\TurkishFontFix.dll` (eklentiler)

### Yeni sürüm yayınlama (geliştiriciler için)

1. Sürüm numarasını güncelleyin: `src/BlasphemousTR.cs` (`VERSION`), `kurulum/Kurulum.cs` (`Surum`, `AssemblyVersion`, `AssemblyFileVersion`) ve `kurulum/BENIOKU.txt` (ilk satır).
2. `derle.ps1` ile derleyin.
3. **Antivirüs uyarısı** bölümünde sürüm numarasını, karmaları (`Get-FileHash bin\BlasphemousTR-Kurulum.exe, bin\BlasphemousTR.zip`) ve VirusTotal bağlantısını yeni dosyalara göre güncelleyin. Bağlantının sonuç göstermesi için exe'yi VirusTotal'a bir kez yükleyin.
4. Değişiklikleri gönderip sürümü [GitHub CLI](https://cli.github.com/) ile yayınlayın:

   ```bat
   gh release create vX.Y.Z bin\BlasphemousTR-Kurulum.exe bin\BlasphemousTR.zip --title "Blasphemous TR vX.Y.Z" --notes "Değişiklikler..."
   ```

   Dosya adlarını değiştirmeyin; README'deki "en son sürümü indir" bağlantıları bu adlara göre çalışır.

</details>

## Sorun bildirme

Yanlış, tuhaf ya da eksik bir metin görürseniz veya kurulumda sorun yaşarsanız [Discord sunucumdan](https://discord.gg/pGhysmFGEE), mümkünse ekran görüntüsüyle bildirin. Bu depo yorumlara ve bildirimlere kapalı.

## Destek

Yama ücretsiz olarak herkesin kullanımına açık. Beğenip destek olmak isteyenler [Kick kanalıma](https://kick.com/vechiron) abone olabilir. Yaptığım öteki Türkçe yamalar [GitHub sayfamda](https://github.com/vechiron?tab=repositories).

## İletişim

**Ahmet Gürkan** (Vechiron) · [vechiron@gmail.com](mailto:vechiron@gmail.com)

Oyunun yapımcıları ya da hak sahipleri bu yamayla ilgili her türlü isteği, kaldırılması dahil, bu adrese yazabilir.

*To the developers and rights holders: this is a free, non-commercial fan project. If you would like anything changed or removed, please write to the address above.*

## Lisans

- Kod (`src/`, `kurulum/`, `derle.ps1`): MIT lisanslı, © 2026 Vechiron (bkz. `LICENSE`).
- Türkçe çeviri metni (`ceviri/`, `Turkce.txt`): © 2026 Vechiron, her hakkı saklıdır. Bu yamanın parçası olarak, değiştirilmeden dağıtılabilir.
- Blasphemous, The Game Kitchen'ın eseridir; bu depo oyunun hiçbir dosyasını ve özgün metnini içermez.
- BepInEx (LGPL-2.1) ve beraberindeki HarmonyX, MonoMod, Mono.Cecil (MIT) kurulum aracına değiştirilmeden gömülür: https://github.com/BepInEx/BepInEx
