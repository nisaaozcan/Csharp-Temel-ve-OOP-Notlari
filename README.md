# Temel ve Nesne Yönelimli Programlama (OOP) Notları

Bu repozitör; C# dilinin temel yapılarını, dizileri, koleksiyonları ve Nesne Yönelimli Programlama (OOP) prensiplerini pekiştirmek amacıyla geliştirilmiş pratik konsol uygulamalarını içerir.

## Proje Hiyerarşisi

* **01-OgrenciKayitSistemi-OOP:** OOP prensipleri, LINQ sorguları ve custom konsol arayüzü ile yapılmış öğrenci kayıt/takip sistemi.
* **02-MatrisHesaplayici:** Çok boyutlu diziler ve matris işlemleri uygulaması.
* **03-NotTakipSistemi:** Temel döngüler ve dizi yapıları ile not hesaplama.
* **04-OturumYonetimiEncapsulation:** Kapsulleme (Encapsulation) ve erişim belirleyicileri pratikleri.
* **05-CalisanYonetimiInheritance:** Kalıtım (Inheritance) ve Polimorfizm (Polymorphism) mimarisi.

---

## Öne Çıkan Proje: Öğrenci Kayıt Sistemi (`01-OgrenciKayitSistemi-OOP`)

Ayrıştırılmış paralel diziler yerine, Sınıf (Class) mimarisi ve Kapsulleme (Encapsulation) kullanılarak geliştirilmiş modüler konsol uygulaması.

### Öne Çıkan Özellikler & Teknik Detaylar:
* **Kapsulleme (Encapsulation):** 'Öğrenci' sınıfı içerisinde 'Ortalama' ve 'Durum' özellikleri read-only olarak tanımlanmış, dinamik hesaplama sınıf iç fonksiyonlarına devredilmiştir.
* **Koleksiyon Yönetimi:** Sabit boyutlu diziler ('Array') yerine 'List' yapısı kullanılarak dinamik bellek yönetimi sağlanmıştır.
* **LINQ Sorguları:** Sınıf ortalaması, başarılı/başarısız öğrenci sayıları ve en başarılı öğrenci analizi için 'Average', 'Count', 'Max' ve 'Where' LINQ metotları entegre edilmiştir.
* **Dinamik Konsol UI:** `Console.SetCursorPosition` ile derli toplu ve hızlı bir tablo görünümü sunulmuştur.
