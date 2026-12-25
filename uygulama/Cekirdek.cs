// Blasphemous'un kurulum çekirdeği. Pencere, exe'yi "--arac durum|kur|geri-al --yuk <klasör> --oyun <klasör>" ile yeniden
// çalıştırır; yazılan satırlar: ADIM <söz> · ILERLEME <şimdi> <hedef> <saniye> · en sonda JSON {…}
// <yuk>/bepinex: BepInEx 5.4.23.4 (yalnızca oyunda BepInEx yoksa kurulur) · <yuk>/eklenti: çeviri ve Türkçe harf eklentisi.
// Ne yapıldığı BepInEx\plugins\BlasphemousTR\kurulum-kaydi.txt'ye yazılır (1.0.0 ile aynı kayıt: onun kurduğu da buradan
// kaldırılır). Kaldır yalnızca bu programın yaptığını geri alır: önceden var olan BepInEx'e dokunmaz, font eklentisi
// önceden varsa kurarken yenilenir ama kaldırırken yerinde kalır;
// kapattığı öteki Türkçe yamayı yeniden açar. Oyunun kendi dosyalarına dokunulmaz.
// Durumlar: yol · ozgun · kurulu · eksik. --sahte-oyun-acik <dosya> yalnızca sınama içindir.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace TurkceYama {
  static class Cekirdek {
    class Sorun : Exception { public Sorun(string s) : base(s) { } } // oyuncuya olduğu gibi gösterilen
    class Kayit { public bool BepInEx, Font; public List<string> Kapatilan = new List<string>(); }
    const string BIZIM = @"BepInEx\plugins\BlasphemousTR", FONT = @"BepInEx\plugins\TurkishFontFix", KAPALI = ".kapali";
    static readonly string[] FONT_AYAR = { "com.vechiron.blasphemous.turkishfontfix.cfg", "com.blasphemous.turkishfontfix.cfg" };
    static string oyun, yuk, sahte; static TextWriter cik;

    static void Adim(string s) { cik.WriteLine("ADIM " + s); }
    static void Ilerle(int a, int b, int sn) { cik.WriteLine("ILERLEME " + a + " " + b + " " + sn); }
    static string Y(string goreli) { return Path.Combine(oyun, goreli); }
    static IEnumerable<string> Dosyalar(string kume) { var k = Path.Combine(yuk, kume); return Directory.GetFiles(k, "*", SearchOption.AllDirectories).Select(f => f.Substring(k.Length + 1)); }
    static bool Ayni(string kume, string g) { return File.Exists(Y(g)) && File.ReadAllBytes(Y(g)).SequenceEqual(File.ReadAllBytes(Path.Combine(yuk, kume, g))); }
    static bool OyunAcik() { return sahte != null ? File.Exists(sahte) : Process.GetProcessesByName("Blasphemous").Length > 0; }
    static bool BepInExVar() { return File.Exists(Y(@"BepInEx\core\BepInEx.dll")); }

    /// Oyuncunun önceden kurduğu başka Türkçe yama (TurkishPatch*.dll); oyuna göre yol
    static List<string> OtekiYamalar() {
      var p = Y(@"BepInEx\plugins"); if (!Directory.Exists(p)) return new List<string>();
      return Directory.GetFiles(p, "TurkishPatch*", SearchOption.AllDirectories).Where(f => f.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)).Select(f => f.Substring(oyun.Length + 1)).ToList();
    }

    static string KayitYolu { get { return Y(BIZIM + @"\kurulum-kaydi.txt"); } }
    static Kayit KayitOku() {
      if (!File.Exists(KayitYolu)) return null;
      var k = new Kayit();
      foreach (var s in File.ReadAllLines(KayitYolu, Encoding.UTF8)) {
        int i = s.IndexOf('='); if (s.StartsWith("#") || i < 0) continue;
        string ad = s.Substring(0, i).Trim(), d = s.Substring(i + 1).Trim();
        if (ad == "bepinex") k.BepInEx = d == "kurdu"; else if (ad == "font") k.Font = d == "kurdu"; else if (ad == "kapatilan" && d != "" && Icinde(d)) k.Kapatilan.Add(d);
      }
      return k;
    }
    static bool Icinde(string g) { try { return Path.GetFullPath(Y(g)).StartsWith(oyun + "\\", StringComparison.OrdinalIgnoreCase); } catch { return false; } }
    static void KayitYaz(Kayit k) {
      var s = "# Blasphemous TR kurulum kaydı - kurulum aracının Kaldır düğmesi bu dosyaya göre geri alır. Elle değiştirmeyin.\r\nbepinex=" + (k.BepInEx ? "kurdu" : "vardi") + "\r\nfont=" + (k.Font ? "kurdu" : "vardi") + "\r\n" + string.Concat(k.Kapatilan.Select(y => "kapatilan=" + y + "\r\n"));
      Yaz(KayitYolu, new UTF8Encoding(false).GetBytes(s));
    }
    static void Yaz(string hedef, byte[] veri) {
      Directory.CreateDirectory(Path.GetDirectoryName(hedef)); File.WriteAllBytes(hedef + ".tmp", veri);
      if (File.Exists(hedef)) File.Delete(hedef); File.Move(hedef + ".tmp", hedef);
    }

    static string Olc() {
      var k = KayitOku(); var bizim = Dosyalar("eklenti").ToList();
      if (k == null && !bizim.Any(g => g.StartsWith(BIZIM) && File.Exists(Y(g)))) return "ozgun";
      bool tam = bizim.All(g => Ayni("eklenti", g));
      if (!BepInExVar() || (k != null && k.BepInEx && Dosyalar("bepinex").Any(g => g.EndsWith(".dll") && !File.Exists(Y(g))))) tam = false;
      return tam && OtekiYamalar().Count == 0 ? "kurulu" : "eksik";
    }

    static Dictionary<string, object> Durum() {
      var r = new Dictionary<string, object> { { "tamam", true }, { "oyunAcik", new string[0] } };
      if (!OyunYolu.OyunMu(oyun)) { r["durum"] = "yol"; r["aciklama"] = "Bu klasörde Blasphemous yok. Göz At ile Blasphemous.exe'nin bulunduğu klasörü seçin."; return r; }
      string d = Olc(); r["durum"] = d;
      r["aciklama"] = d == "kurulu" ? "Oyunu açın. Yazılar Türkçe değilse Seçenekler > Oyun bölümünde metin dilini Türkçe yapın."
        : d == "ozgun" ? "Oyun hazır. Kur'a basın, oyun Türkçe olsun." : "Türkçenin bazı parçaları yerinde değil ya da eski. Tamamlamak için Kur'a basın.";
      if (OtekiYamalar().Count > 0) r["ayrinti"] = "Oyunda başka bir Türkçe yama da var. Kur onu silmeden kapatır, Kaldır yeniden açar.";
      if (d == "kurulu" && File.Exists(KayitYolu)) r["tarih"] = File.GetLastWriteTimeUtc(KayitYolu).ToString("o");
      if (OyunAcik()) r["oyunAcik"] = new[] { "Blasphemous.exe" };
      return r;
    }

    static string Kur() {
      if (Olc() == "kurulu") { Ilerle(100, 100, 1); return "Türkçe zaten kurulu, dosyaları yerinde. Oyunu açabilirsiniz."; }
      bool vardi = BepInExVar(); var k = KayitOku() ?? new Kayit { BepInEx = !vardi, Font = !File.Exists(Y(FONT + @"\TurkishFontFix.dll")) };
      KayitYaz(k); // önce kayıt: yarıda kalan kurulum da Kaldır ile temizlenebilsin
      Ilerle(5, 90, 2);
      // BepInEx'i biz kurduysak yalnızca eksilen dosyaları yerine konur; oyuncununkine dokunulmaz
      var bep = Dosyalar("bepinex").Where(g => !vardi || (k.BepInEx && !File.Exists(Y(g)))).ToList();
      if (bep.Count > 0) { Adim("Eklenti yükleyicisi (BepInEx) kuruluyor …"); foreach (var g in bep) Yaz(Y(g), File.ReadAllBytes(Path.Combine(yuk, "bepinex", g))); }
      Adim("Çeviri ve Türkçe harfler yazılıyor …");
      foreach (var g in Dosyalar("eklenti")) Yaz(Y(g), File.ReadAllBytes(Path.Combine(yuk, "eklenti", g)));
      foreach (var y in OtekiYamalar()) { // iki çeviri aynı dilin yerine yazar: öteki silinmez, kapatılır
        if (File.Exists(Y(y) + KAPALI)) File.Delete(Y(y) + KAPALI);
        if (!k.Kapatilan.Contains(y)) { k.Kapatilan.Add(y); KayitYaz(k); }
        File.Move(Y(y), Y(y) + KAPALI); Adim("Öteki Türkçe yama kapatıldı: " + Path.GetFileName(y));
      }
      if (Olc() != "kurulu") throw new Sorun("Dosyalar yazıldı ama denetimden geçmedi. Antivirüs programınız bir dosyayı silmiş olabilir; izin verip yeniden Kur'a basın.");
      Ilerle(100, 100, 1); Adim("Dosyalar yazıldı ve denetlendi.");
      return "Türkçe kuruldu. Oyunu açın; yazılar Türkçe değilse Seçenekler > Oyun bölümünde metin dilini Türkçe yapın.";
    }

    static string GeriAl() {
      if (Olc() == "ozgun") return "Türkçe zaten kurulu değil.";
      Adim("Türkçe kaldırılıyor …"); Ilerle(10, 90, 1);
      var k = KayitOku() ?? new Kayit(); // kayıt yoksa (elle kurulum) yalnızca kendi klasörümüz silinir
      if (k.Font) { if (Directory.Exists(Y(FONT))) Directory.Delete(Y(FONT), true); foreach (var a in FONT_AYAR) if (File.Exists(Y(@"BepInEx\config\" + a))) File.Delete(Y(@"BepInEx\config\" + a)); }
      foreach (var y in k.Kapatilan) if (File.Exists(Y(y) + KAPALI) && !File.Exists(Y(y))) File.Move(Y(y) + KAPALI, Y(y));
      foreach (var g in Dosyalar("eklenti")) if (g.StartsWith(BIZIM) && File.Exists(Y(g))) File.Delete(Y(g));
      // BepInEx'i biz kurduysak ve başka eklenti yoksa o da gider
      bool baska = new[] { "plugins", "patchers" }.Select(a => Y("BepInEx\\" + a)).Where(Directory.Exists).SelectMany(a => Directory.GetFiles(a, "*", SearchOption.AllDirectories)).Any(f => !f.StartsWith(Y(BIZIM) + "\\", StringComparison.OrdinalIgnoreCase));
      if (k.BepInEx && !baska) {
        foreach (var g in Dosyalar("bepinex").Where(g => !g.Contains("\\"))) if (File.Exists(Y(g))) File.Delete(Y(g));
        if (Directory.Exists(Y("BepInEx"))) Directory.Delete(Y("BepInEx"), true);
      }
      if (Directory.Exists(Y(BIZIM))) Directory.Delete(Y(BIZIM), true); // kayıt en son: yarıda kalırsa yeniden denenebilir
      if (Olc() != "ozgun") throw new Exception("dosyalar silinemedi");
      Ilerle(100, 100, 1);
      return "Türkçe kaldırıldı. Oyun eski diline döndü." + (k.BepInEx && baska ? " BepInEx yerinde bırakıldı, başka eklentiler onu kullanıyor." : "");
    }

    public static int Calis(string[] a) {
      cik = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" };
      Func<string, string> sec = ad => { int i = Array.IndexOf(a, ad); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; };
      string komut = a[1]; oyun = Path.GetFullPath(sec("--oyun") ?? ".").TrimEnd('\\'); yuk = Path.GetFullPath(sec("--yuk") ?? ".").TrimEnd('\\'); sahte = sec("--sahte-oyun-acik");
      Dictionary<string, object> r;
      try {
        if (komut == "durum") r = Durum();
        else {
          if (!OyunYolu.OyunMu(oyun)) throw new Sorun("Bu klasörde Blasphemous yok. Göz At ile Blasphemous.exe'nin bulunduğu klasörü seçin.");
          if (OyunAcik()) throw new Sorun("Oyun açık. Önce oyunu kapatın.");
          r = new Dictionary<string, object> { { "tamam", true }, { "mesaj", komut == "kur" ? Kur() : GeriAl() } };
        }
      } catch (Exception e) {
        string s = e is Sorun ? e.Message : e is UnauthorizedAccessException ? "Oyunun klasörüne yazılamadı. Programa sağ tıklayıp \"Yönetici olarak çalıştır\" ile yeniden deneyin."
          : e is IOException ? "Bir dosyaya yazılamadı: oyun ya da başka bir program açık olabilir. Kapatıp yeniden deneyin. (" + e.Message + ")" : "Beklenmeyen bir hata: " + e.Message;
        r = new Dictionary<string, object> { { "tamam", false }, { "hata", s } };
      }
      cik.WriteLine("JSON " + new JavaScriptSerializer().Serialize(r));
      return (bool)r["tamam"] ? 0 : 1;
    }
  }
}
