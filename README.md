# 🚗 Otopark Otomasyon Sistemi

Bu proje, **C#** ve **Windows Forms (WinForms)** mimarisi kullanılarak geliştirilmiş, dinamik ve kullanıcı dostu bir otopark yönetim otomasyonudur. Araç giriş-çıkış süreçlerini, doluluk oranlarını, araç türlerine göre kategorize edilmiş istatistikleri ve finansal gelir durumunu anlık olarak takip etmek amacıyla tasarlanmıştır.

---

## 🚀 Özellikler

* **Anlık Kapasite Yönetimi:** Toplam 50 araçlık sabit kapasite kontrolü. Her giriş ve çıkış işleminde doluluk ve boş yer oranları dinamik olarak güncellenir.
* **Hızlı ve Güvenli Veri Yapısı:** Otoparka giriş yapan araçlar, plaka doğrulamalarının en yüksek performansla ($O(1)$ zaman karmaşıklığı) yapılabilmesi amacıyla `Dictionary<string, string>` koleksiyon yapısında saklanır.
* **Gelişmiş Doğrulama Mekanizmaları:** * Aynı plaka ile tekrar giriş yapılması engellenir.
    * Otopark tamamen dolduğunda sistem otomatik olarak yeni araç girişini durdurur.
    * Boş plaka veya seçilmemiş araç türü kombinasyonlarında kullanıcıya uyarı pencereleri gösterilir.
* **Dinamik Ücretlendirme Sistemi:** Çıkış yapan araçların türlerine göre yapılandırılmış `switch-case` kontrol blokları aracılığıyla otomatik ücret hesaplaması yapılır ve toplam kazanç tablosuna yansıtılır.
* **Kategori Bazlı Anlık Sayıcılar:** Otomobil, motosiklet, kamyon ve otobüs türündeki araçların otopark içerisindeki anlık sayıları ayrı ayrı izlenebilir.
* **Güvenli Veri Sıfırlama:** Tek bir butonla otoparktaki tüm verileri, istatistikleri ve kazanç geçmişini temizleme imkanı sunar. Süreç, hatalı tıklamalara karşı kullanıcı onay mekanizmalı (`DialogResult`) bir korumaya sahiptir.

---

## 📊 Fiyatlandırma Politikası

Otoparktan çıkış yapan araçlar, türlerine göre aşağıda belirtilen sabit tarifeler üzerinden ücretlendirilir:

| 🚙 Araç Türü | 💰 Birim Çıkış Ücreti |
| :--- | :--- |
| 🏍️ **MOTOSİKLET** | 25 TL |
| 🚗 **OTOMOBİL** | 50 TL |
| 🚛 **KAMYON** | 100 TL |
| 🚌 **OTOBÜS** | 150 TL |

---

## 🛠️ Teknik Altyapı ve Yapısal Kod Mimarisi

* **Platform / Çerçeve:** .NET / Windows Forms (WinForms)
* **Programlama Dili:** C#
* **Kullanılan Temel Teknolojiler:**
    * **Koleksiyonlar:** İçerideki araçların takibi için benzersiz anahtar (Key: Plaka) ve değer (Value: Araç Türü) ilişkisi sunan `Dictionary` mimarisi tercih edilmiştir.
    * **Algoritmik Akış Kontrolü:** Kod okunabilirliğini artırmak, karmaşık `if-else` bloklarının önüne geçmek ve araç türüne özel işlemleri ayırmak amacıyla yapısal **`switch-case`** blokları entegre edilmiştir.
    * **Metin Standardizasyonu:** Kullanıcı girdilerinden kaynaklanabilecek hataları önlemek adına araç plakaları `.ToUpper().Trim()` fonksiyonları ile temizlenerek işlenir.

---

## 💻 Kurulum ve Çalıştırma

1.  Bu depoda yer alan dosyaları bilgisayarınıza indirin.
2.  Proje ana dizininde bulunan `.csproj` uzantılı proje dosyasını **Visual Studio** üzerinde açın.
3.  Projenin başarıyla derlenebilmesi için `Build Solution` (Ctrl+Shift+B) işlemini gerçekleştirin.
4.  Uygulamayı çalıştırmak için **`Start`** butonuna basın veya **`F5`** tuşunu kullanın.

---

## 📝 Lisans

Bu proje, eğitim ve kişisel gelişim süreçlerine katkı sağlamak amacıyla açık kaynaklı olarak geliştirilmiştir. Dilediğiniz gibi geliştirebilir, yeni özellikler ekleyebilir veya kendi projelerinizde referans alabilirsiniz.
