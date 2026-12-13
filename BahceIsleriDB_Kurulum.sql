-- ============================================================================
-- PROJE: Bahçe İşleri Veritabanı Yönetim ve Sipariş Otomasyonu
-- Veritabanı, Tablolar, İlişkiler, Örnek Veriler ve Dashboard VIEW Kurulum Scripti
-- ============================================================================

USE master;
GO

IF DB_ID(N'BahceIsleriDB') IS NOT NULL
BEGIN
    ALTER DATABASE BahceIsleriDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BahceIsleriDB;
END
GO

CREATE DATABASE BahceIsleriDB;
GO

USE BahceIsleriDB;
GO

CREATE TABLE Kategoriler (
    KategoriID INT IDENTITY(1,1) PRIMARY KEY,
    KategoriAdi NVARCHAR(100) NOT NULL UNIQUE,
    Aciklama NVARCHAR(250) NULL
);
GO

CREATE TABLE Saticilar (
    SaticiID INT IDENTITY(1,1) PRIMARY KEY,
    FirmaAdi NVARCHAR(120) NOT NULL,
    YetkiliKisi NVARCHAR(100) NULL,
    Telefon NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NULL,
    Sehir NVARCHAR(50) NULL
);
GO

CREATE TABLE Musteriler (
    MusteriID INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad NVARCHAR(100) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NULL,
    Adres NVARCHAR(250) NOT NULL,
    Sehir NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Calisanlar (
    CalisanID INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad NVARCHAR(100) NOT NULL,
    Unvan NVARCHAR(80) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NULL,
    IseGirisTarihi DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE)
);
GO

CREATE TABLE Nakliyeciler (
    NakliyeciID INT IDENTITY(1,1) PRIMARY KEY,
    FirmaAdi NVARCHAR(120) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL,
    Bolge NVARCHAR(100) NULL
);
GO

CREATE TABLE Urunler (
    UrunID INT IDENTITY(1,1) PRIMARY KEY,
    UrunAdi NVARCHAR(150) NOT NULL,
    KategoriID INT NOT NULL,
    SaticiID INT NOT NULL,
    BirimFiyat DECIMAL(10, 2) NOT NULL CHECK (BirimFiyat >= 0),
    StokMiktari INT NOT NULL DEFAULT 0 CHECK (StokMiktari >= 0),
    Birim NVARCHAR(30) NOT NULL DEFAULT N'Adet',
    CONSTRAINT FK_Urunler_Kategoriler FOREIGN KEY (KategoriID) REFERENCES Kategoriler(KategoriID) ON DELETE NO ACTION,
    CONSTRAINT FK_Urunler_Saticilar FOREIGN KEY (SaticiID) REFERENCES Saticilar(SaticiID) ON DELETE NO ACTION
);
GO

CREATE TABLE Siparisler (
    SiparisNo INT IDENTITY(1001,1) PRIMARY KEY,
    MusteriID INT NOT NULL,
    CalisanID INT NOT NULL,
    NakliyeciID INT NOT NULL,
    SiparisTarihi DATETIME NOT NULL DEFAULT GETDATE(),
    TeslimatAdresi NVARCHAR(250) NULL,
    Durum NVARCHAR(30) NOT NULL DEFAULT N'Hazırlanıyor',
    CONSTRAINT FK_Siparisler_Musteriler FOREIGN KEY (MusteriID) REFERENCES Musteriler(MusteriID) ON DELETE NO ACTION,
    CONSTRAINT FK_Siparisler_Calisanlar FOREIGN KEY (CalisanID) REFERENCES Calisanlar(CalisanID) ON DELETE NO ACTION,
    CONSTRAINT FK_Siparisler_Nakliyeciler FOREIGN KEY (NakliyeciID) REFERENCES Nakliyeciler(NakliyeciID) ON DELETE NO ACTION
);
GO

CREATE TABLE SiparisDetaylari (
    DetayID INT IDENTITY(1,1) PRIMARY KEY,
    SiparisNo INT NOT NULL,
    UrunID INT NOT NULL,
    BirimFiyat DECIMAL(10, 2) NOT NULL CHECK (BirimFiyat >= 0),
    Adet INT NOT NULL CHECK (Adet > 0),
    Indirim DECIMAL(5, 2) NOT NULL DEFAULT 0 CHECK (Indirim >= 0 AND Indirim <= 100),
    CONSTRAINT FK_SiparisDetaylari_Siparisler FOREIGN KEY (SiparisNo) REFERENCES Siparisler(SiparisNo) ON DELETE NO ACTION,
    CONSTRAINT FK_SiparisDetaylari_Urunler FOREIGN KEY (UrunID) REFERENCES Urunler(UrunID) ON DELETE NO ACTION
);
GO

INSERT INTO Kategoriler (KategoriAdi, Aciklama) VALUES
(N'Fidan ve Bitkiler', N'Meyve fidanları, süs bitkileri ve çalı grupları'),
(N'Bahçe Makineleri', N'Çim biçme, motorlu tırpan ve budama makineleri'),
(N'Gübre ve Toprak', N'Organik gübreler, torf ve bitki besinleri'),
(N'Sulama Sistemleri', N'Damla sulama, fıskiye, hortum ve zamanlayıcılar'),
(N'El Aletleri', N'Budama makası, kürek, çapa ve tırmık çeşitleri'),
(N'Saksı ve Peyzaj', N'Seramik saksılar, çim halı ve bahçe bordürleri');
GO

INSERT INTO Saticilar (FirmaAdi, YetkiliKisi, Telefon, Email, Sehir) VALUES
(N'Ege Fidancılık A.Ş.', N'Ahmet Yılmaz', N'0232 411 22 33', N'satis@egefidancilik.com', N'İzmir'),
(N'Anadolu Bahçe Makineleri', N'Mehmet Kaya', N'0216 522 34 45', N'info@anadolumakine.com', N'İstanbul'),
(N'Yeşil Toprak Tarım Ltd.', N'Ayşe Demir', N'0224 333 45 56', N'siparis@yesiltoprak.com', N'Bursa'),
(N'Akdeniz Sulama Sistemleri', N'Fatma Şahin', N'0242 244 56 67', N'destek@akdenizsulama.com', N'Antalya'),
(N'Marmara Peyzaj ve Alet', N'Mustafa Çelik', N'0266 255 67 78', N'info@marmarapeyzaj.com', N'Balıkesir');
GO

INSERT INTO Musteriler (AdSoyad, Telefon, Email, Adres, Sehir) VALUES
(N'Kerem Aydın', N'0532 111 22 33', N'kerem.aydin@email.com', N'Atatürk Mah. Çiçek Sok. No:14', N'Balıkesir'),
(N'Zeynep Arslan', N'0533 222 33 44', N'zeynep.arslan@email.com', N'Karşıyaka Mah. Sahil Blv. No:42', N'İzmir'),
(N'Emre Koç', N'0535 333 44 55', N'emre.koc@email.com', N'Nilüfer Mah. Park Cad. No:8', N'Bursa'),
(N'Selin Öztürk', N'0542 444 55 66', N'selin.ozturk@email.com', N'Çankaya Mah. Bahçe Sok. No:21', N'Ankara'),
(N'Burak Yıldız', N'0544 555 66 77', N'burak.yildiz@email.com', N'Konyaaltı Mah. Palmiye Cad. No:5', N'Antalya'),
(N'Elif Kılıç', N'0555 666 77 88', N'elif.kilic@email.com', N'Kadıköy Mah. Bağdat Cad. No:110', N'İstanbul');
GO

INSERT INTO Calisanlar (AdSoyad, Unvan, Telefon, Email, IseGirisTarihi) VALUES
(N'Hakan Polat', N'Ziraat Mühendisi', N'0530 701 11 22', N'hakan.polat@bahceisleri.com', '2022-03-15'),
(N'Merve Aksoy', N'Satış Uzmanı', N'0531 702 22 33', N'merve.aksoy@bahceisleri.com', '2023-06-01'),
(N'Caner Doğan', N'Peyzaj Danışmanı', N'0532 703 33 44', N'caner.dogan@bahceisleri.com', '2021-09-10'),
(N'Derya Kurt', N'Sipariş Sorumlusu', N'0533 704 44 55', N'derya.kurt@bahceisleri.com', '2024-01-20');
GO

INSERT INTO Nakliyeciler (FirmaAdi, Telefon, Bolge) VALUES
(N'Hızlı Tarım Lojistik', N'0850 200 10 10', N'Marmara ve Ege'),
(N'Yeşil Kargo Taşımacılık', N'0850 300 20 20', N'Tüm Türkiye'),
(N'Güvenli Fidan Nakliyat', N'0850 400 30 30', N'İç Anadolu ve Akdeniz'),
(N'Ekspres Bahçe Kurye', N'0850 500 40 40', N'Şehir İçi ve Yakın İller');
GO

INSERT INTO Urunler (UrunAdi, KategoriID, SaticiID, BirimFiyat, StokMiktari, Birim) VALUES
(N'Aşılı Gemlik Zeytin Fidanı (2 Yaş)', 1, 1, 185.00, 120, N'Adet'),
(N'Yediveren Bodur Limon Fidanı', 1, 1, 240.00, 75, N'Adet'),
(N'Leylandi Çit Bitkisi (100 cm)', 1, 1, 150.00, 200, N'Adet'),
(N'Benzinli Çim Biçme Makinesi 46 cm', 2, 2, 12500.00, 15, N'Adet'),
(N'Akülü Çit Budama Makinesi', 2, 2, 4250.00, 25, N'Adet'),
(N'Organik Solucan Gübresi 20 Kg', 3, 3, 390.00, 90, N'Çuval'),
(N'İthal Bahçe Torfu 70 Litre', 3, 3, 210.00, 150, N'Paket'),
(N'100 Metre Damla Sulama Seti', 4, 4, 1450.00, 45, N'Set'),
(N'Dijital Otomatik Sulama Zamanlayıcısı', 4, 4, 1180.00, 35, N'Adet'),
(N'Çelik Profesyonel Budama Makası', 5, 5, 480.00, 80, N'Adet'),
(N'Ahşap Saplı Bahçe Bel Küreği', 5, 5, 360.00, 60, N'Adet'),
(N'Antrasit Dekoratif Büyük Saksı (50 Lt)', 6, 5, 620.00, 50, N'Adet');
GO

INSERT INTO Siparisler (MusteriID, CalisanID, NakliyeciID, SiparisTarihi, TeslimatAdresi, Durum) VALUES
(1, 1, 1, DATEADD(DAY, -12, GETDATE()), N'Atatürk Mah. Çiçek Sok. No:14, Balıkesir', N'Teslim Edildi'),
(2, 2, 2, DATEADD(DAY, -9, GETDATE()), N'Karşıyaka Mah. Sahil Blv. No:42, İzmir', N'Teslim Edildi'),
(3, 3, 1, DATEADD(DAY, -6, GETDATE()), N'Nilüfer Mah. Park Cad. No:8, Bursa', N'Kargoda'),
(4, 1, 3, DATEADD(DAY, -4, GETDATE()), N'Çankaya Mah. Bahçe Sok. No:21, Ankara', N'Kargoda'),
(5, 4, 3, DATEADD(DAY, -2, GETDATE()), N'Konyaaltı Mah. Palmiye Cad. No:5, Antalya', N'Hazırlanıyor'),
(6, 2, 4, DATEADD(DAY, -1, GETDATE()), N'Kadıköy Mah. Bağdat Cad. No:110, İstanbul', N'Hazırlanıyor');
GO

INSERT INTO SiparisDetaylari (SiparisNo, UrunID, BirimFiyat, Adet, Indirim) VALUES
(1001, 1, 185.00, 10, 10.00),
(1001, 6, 390.00, 4, 0.00),
(1002, 4, 12500.00, 1, 5.00),
(1002, 10, 480.00, 2, 0.00),
(1003, 8, 1450.00, 2, 15.00),
(1003, 9, 1180.00, 1, 0.00),
(1004, 3, 150.00, 20, 10.00),
(1004, 7, 210.00, 6, 0.00),
(1005, 2, 240.00, 5, 0.00),
(1005, 12, 620.00, 5, 5.00),
(1006, 5, 4250.00, 1, 0.00),
(1006, 11, 360.00, 2, 0.00);
GO

CREATE VIEW vw_GenisletilmisSatisTablosu
AS
SELECT
    s.SiparisNo AS [Sipariş No],
    m.AdSoyad AS [Müşteri Adı],
    c.AdSoyad AS [Sorumlu Çalışan],
    n.FirmaAdi AS [Nakliyeci],
    u.UrunAdi AS [Ürün Adı],
    k.KategoriAdi AS [Kategori],
    sat.FirmaAdi AS [Satıcı Firma],
    sd.BirimFiyat AS [Birim Fiyat],
    sd.Adet AS [Adet],
    CASE
        WHEN sd.Indirim > 0 THEN CONCAT(N'%', CAST(CAST(sd.Indirim AS INT) AS NVARCHAR(10)), N' İndirimli')
        ELSE N'İndirimsiz'
    END AS [İndirim Durumu],
    CAST(sd.BirimFiyat * sd.Adet * (1 - (sd.Indirim / 100.0)) AS DECIMAL(12, 2)) AS [Toplam Tutar]
FROM SiparisDetaylari sd
INNER JOIN Siparisler s ON sd.SiparisNo = s.SiparisNo
INNER JOIN Musteriler m ON s.MusteriID = m.MusteriID
INNER JOIN Calisanlar c ON s.CalisanID = c.CalisanID
INNER JOIN Nakliyeciler n ON s.NakliyeciID = n.NakliyeciID
INNER JOIN Urunler u ON sd.UrunID = u.UrunID
INNER JOIN Kategoriler k ON u.KategoriID = k.KategoriID
INNER JOIN Saticilar sat ON u.SaticiID = sat.SaticiID;
GO

SELECT * FROM vw_GenisletilmisSatisTablosu
ORDER BY [Sipariş No] DESC;
GO
