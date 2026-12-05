# YMH219-NotepadApp

Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri uygulaması. Notlar başlık, içerik, kategori ve tarih bilgileriyle bir JSON dosyasına serileştirilir; uygulama kapatılıp yeniden açıldığında kendiliğinden geri yüklenir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler

- C# / .NET, Windows Forms
- `System.Text.Json` ile JSON serileştirme
- `System.IO` (`File`, `StreamReader`, `StreamWriter`) ile dosya işlemleri
- `List<Not>` koleksiyonu ve LINQ ile arama/filtreleme
- `RichTextBox` ile biçimli metin (RTF)
- Harici NuGet paketi kullanılmamıştır; `System.Text.Json` .NET ile birlikte gelir.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADI/YMH219-NotepadApp.git
   ```
2. `YMH219-NotepadApp.sln` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın.

Gereksinimler: Windows ve Visual Studio (.NET masaüstü geliştirme iş yükü).

## Kullanım

1. **Not ekleme:** Başlığı yazın (zorunlu), isterseniz bir kategori ve içerik girin, **Notu Ekle** düğmesine basın.
2. **Düzenleme:** Soldaki listeden notu seçin, değişikliği yapın, **Notu Güncelle** düğmesine basın.
3. **Silme:** Notu seçip **Notu Sil** düğmesine basın ve onaylayın.
4. **Arama ve filtre:** Arama kutusuna yazılan metin başlıkta ve içerikte aranır. Kategori filtresi yalnızca seçilen kategorideki notları gösterir.
5. **Biçimlendirme:** İçerikte metni seçip **K**, **İ**, **A** düğmeleriyle kalın, italik veya altı çizili yapın.
6. **Dışa aktarma:** Notu seçip **.txt Olarak Dışa Aktar** düğmesiyle düz metin dosyası olarak kaydedin.
7. **Kaydet / Yükle:** `Dosya > Kaydet` tüm notları dosyaya yazar, `Dosya > Yükle` dosyadan yeniden okur. `Dosya > Otomatik Kaydet` işaretliyken her ekleme, güncelleme ve silme işleminden sonra notlar kendiliğinden kaydedilir.

| Kısayol | İşlem |
|---|---|
| Ctrl+N | Yeni not |
| Ctrl+S | Kaydet (dosyaya yaz) |
| Ctrl+O | Yükle (dosyadan oku) |
| Ctrl+E | Notu .txt olarak dışa aktar |
| Ctrl+B / Ctrl+I / Ctrl+U | Kalın / İtalik / Altı çizili |

## Temel Özellikler

**Asgari gereksinimler**

- Başlık ve içerikten oluşan not ekleme, listeleme, düzenleme ve silme
- Notların JSON dosyasına serileştirilerek kaydedilmesi ve uygulama açılırken otomatik geri yüklenmesi
- Seçili notun düz metin (`.txt`) olarak dışa aktarılması
- Kaydet ve Yükle işlemleri; dosya bulunamadığında veya bozuk olduğunda hata yönetimi
- Notların `Not` sınıfı ve `List<Not>` koleksiyonu ile yönetilmesi
- Her not için oluşturma ve son düzenleme tarihinin tutulması

**İsteğe bağlı geliştirmeler**

- Başlığa ve içeriğe göre arama; büyük/küçük harf ayrımı yapılmaz
- Her işlemden sonra otomatik kaydetme (menüden açılıp kapatılabilir)
- Kategori desteği ve kategoriye göre filtreleme
- `RichTextBox` ile kalın, italik ve altı çizili biçimlendirme; biçim de dosyada saklanır

**Kullanıcıya geri bildirim**

- Her işlemin sonucu durum çubuğunda gösterilir; yanında not sayısı ve dosyanın güncel olup olmadığı yazar
- Kaydedilmemiş değişiklik varken başka nota geçilirse veya pencere kapatılırsa kaydetmek isteyip istemediğiniz sorulur
- Silme işlemi onay ister

## Notların Saklandığı Dosya

Notlar şu dosyada tutulur (`Dosya > Kayıt Klasörünü Aç` ile klasör açılabilir):

```
%AppData%\YMH219-NotepadApp\notlar.json
```

Dosyanın biçimi (örnek):

```json
[
  {
    "Baslik": "Sınav programı",
    "Icerik": "Vize: 12 Aralık\nFinal: 9 Ocak",
    "IcerikRtf": "{\\rtf1 ... }",
    "Kategori": "Okul",
    "OlusturmaTarihi": "2026-11-26T14:05:12.1234567+03:00",
    "DuzenlemeTarihi": "2026-11-26T14:20:40.7654321+03:00"
  }
]
```

`Icerik` notun düz metnidir; arama ve `.txt` dışa aktarma bu alanı kullanır. `IcerikRtf` aynı içeriğin kalın/italik gibi biçimleri de taşıyan RTF hâlidir.

## Hata Yönetimi

| Durum | Uygulamanın davranışı |
|---|---|
| Kayıt dosyası yok (ilk çalıştırma) | Boş listeyle açılır, durum çubuğunda bilgi verir; ilk kayıtta dosya oluşturulur |
| `Yükle` seçildiğinde dosya bulunamıyor | Uyarı penceresi gösterilir, ekrandaki notlar korunur |
| Dosya bozuk veya JSON biçiminde değil | Hata penceresi gösterilir; bozuk dosya silinmez, `notlar.bozuk-<tarih>.json` adıyla saklanır |
| Dosya okunamıyor veya yazılamıyor (izin, kilit vb.) | Hata penceresi gösterilir; uygulama kapanmaz, notlar bellekte kalır |
| Başlık boş bırakılmış | Uyarı gösterilir, not eklenmez |
| Dosyada eksik veya boş alanlar var | Eksik alanlar varsayılan değerlerle tamamlanır |

## Proje Yapısı

| Dosya | Görevi |
|---|---|
| `Not.cs` | Not sınıfı: başlık, içerik, kategori, oluşturma ve düzenleme tarihi |
| `NotDefteri.cs` | Notları `List<Not>` içinde tutar; ekleme, güncelleme, silme, arama ve kategori listesi |
| `NotDeposu.cs` | Notları JSON dosyasına kaydeder ve dosyadan yükler; bozuk dosyayı kenara alır |
| `NotDisaAktarici.cs` | Bir notu düz metin (`.txt`) dosyası olarak yazar |
| `Form1.cs` | Arayüz: liste, düzenleyici, menü, arama, biçimlendirme ve kullanıcı bildirimleri |

## Ekran Görüntüleri

![Ana ekran: not listesi, biçimlendirilmiş not ve tarih bilgisi](screenshots/ana-ekran.png)

![Arama ve kategori filtresi](screenshots/arama-filtre.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Bütün notlar tek bir JSON dosyasında tutulur ve her kayıtta dosyanın tamamı yeniden yazılır; çok sayıda not için veritabanı daha uygun olur.
- Biçimlendirme kalın, italik ve altı çizili ile sınırlıdır. `.txt` olarak dışa aktarılan dosyada biçim yer almaz.
- `Otomatik Kaydet` seçeneğinin durumu saklanmaz; uygulama her açılışta bu seçenek açık olarak başlar.
- Uygulama aynı anda iki kez açılırsa, son kaydeden pencere diğerinin değişikliklerinin üzerine yazar.
- Silinen not geri alınamaz.
- Başka bir dosyadan not içe aktarma özelliği yoktur.

## Öğrenci

Ad Soyad - Öğrenci No
