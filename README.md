# 🛡️ Kule Savunma Oyunu (Tower Defense)

**Sakarya Üniversitesi - Bilişim Sistemleri Mühendisliği**
**Nesneye Dayalı Programlama (NDP) Dersi Dönem Projesi**

* **Geliştirici:** Agah Faruk Küçük
* **Öğrenci No:** B241200004

---

## 🎯 Proje Hakkında
Bu proje, **Nesneye Dayalı Programlama (OOP)** dersi kapsamında geliştirilmiştir. Amaç, **Kalıtım (Inheritance)**, **Çok Biçimlilik (Polymorphism)** ve **Soyutlama (Abstraction)** kavramlarını gerçek bir oyun mimarisinde uygulamalı olarak göstermektir.

---

## 🏗️ OOP Mimarisi

Projede **spagetti koddan kaçınılmış**, genişletilebilir bir yapı kurulmuştur:

* **Kalıtım (Inheritance):** Tüm kuleler ortak özellikleri (Hasar, Menzil, Fiyat) barındıran `Kule` isimli **Abstract (Soyut)** sınıfından türetilmiştir.
* **Çok Biçimlilik (Polymorphism):** Her kulenin saldırı mekaniği farklıdır. `Kule` sınıfındaki `Saldir()` metodu, alt sınıflarda (`TopKulesi`, `BuzKulesi` vb.) **override** edilerek ezilmiştir.
* **Interface (Arayüz):** Saldırı yeteneği olan birimler `ISaldirabilir` arayüzünü implemente eder.

---

## 🎮 Oyun Özellikleri

* **5 Farklı Kule Tipi:**
    * 🏹 **Ok Kulesi:** Tekli atış.
    * 💣 **Top Kulesi:** Alan hasarı (AOE).
    * ✨ **Büyü Kulesi:** Çoklu hedef.
    * ❄️ **Buz Kulesi:** Düşman yavaşlatma.
    * ⚡ **Lazer Kulesi:** Tek hedefe kilitlenme.
* **Dalga Sistemi:** Zorlaşan düşman dalgaları.
* **Görselleştirme:** GDI+ kütüphanesi ile özel çizimler.