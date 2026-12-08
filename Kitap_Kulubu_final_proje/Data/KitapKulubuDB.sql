IF DB_ID('KitapKulubuDB') IS NULL
BEGIN
    CREATE DATABASE KitapKulubuDB;
END
GO

USE KitapKulubuDB;
GO

IF OBJECT_ID('OkumaKayitlari', 'U') IS NOT NULL DROP TABLE OkumaKayitlari;
IF OBJECT_ID('Toplantilar', 'U') IS NOT NULL DROP TABLE Toplantilar;
IF OBJECT_ID('Eserler', 'U') IS NOT NULL DROP TABLE Eserler;
IF OBJECT_ID('Yazarlar', 'U') IS NOT NULL DROP TABLE Yazarlar;
IF OBJECT_ID('Uyeler', 'U') IS NOT NULL DROP TABLE Uyeler;
GO

CREATE TABLE Uyeler (
    UyeId INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(100) NOT NULL,
    Eposta NVARCHAR(120) NULL,
    KatilimTarihi DATE NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Yazarlar (
    YazarId INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad NVARCHAR(120) NOT NULL
);

CREATE TABLE Eserler (
    EserId INT IDENTITY(1,1) PRIMARY KEY,
    Baslik NVARCHAR(150) NOT NULL,
    Tur NVARCHAR(30) NOT NULL,
    SayfaSayisi INT NOT NULL,
    EkBilgi INT NOT NULL DEFAULT 1,
    YazarId INT NULL FOREIGN KEY REFERENCES Yazarlar(YazarId)
);

CREATE TABLE OkumaKayitlari (
    KayitId INT IDENTITY(1,1) PRIMARY KEY,
    UyeId INT NOT NULL FOREIGN KEY REFERENCES Uyeler(UyeId),
    EserId INT NOT NULL FOREIGN KEY REFERENCES Eserler(EserId),
    OkunanSayfa INT NOT NULL DEFAULT 0,
    Tamamlandi BIT NOT NULL DEFAULT 0,
    KayitTarihi DATE NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Toplantilar (
    ToplantiId INT IDENTITY(1,1) PRIMARY KEY,
    EserId INT NOT NULL FOREIGN KEY REFERENCES Eserler(EserId),
    ToplantiTarihi DATE NOT NULL,
    Notlar NVARCHAR(250) NULL
);
GO

-- 6 Üye Ekleme
INSERT INTO Uyeler (Ad, Eposta, KatilimTarihi) VALUES
(N'Simagül Biçer', 'simagul@kulup.com', '2026-09-15'),
(N'Ayşe Yılmaz', 'ayse@kulup.com', '2026-09-18'),
(N'Mehmet Kaya', 'mehmet@kulup.com', '2026-09-20'),
(N'Zeynep Demir', 'zeynep@kulup.com', '2026-10-01'),
(N'Can Öztürk', 'can@kulup.com', '2026-10-05'),
(N'Elif Şahin', 'elif@kulup.com', '2026-10-12');

-- Yazarlar Ekleme
INSERT INTO Yazarlar (AdSoyad) VALUES
(N'Fyodor Dostoyevski'),
(N'Sabahattin Ali'),
(N'Sait Faik Abasıyanık'),
(N'Necip Fazıl Kısakürek'),
(N'Orhan Veli Kanık'),
(N'Ahmet Hamdi Tanpınar'),
(N'Yakup Kadri Karaosmanoğlu'),
(N'Ömer Seyfettin'),
(N'Cemal Süreya'),
(N'Nazım Hikmet');

-- 15 Kitap (Eser) Ekleme (EkBilgi: Romanda bölüm, Hikayede öykü, Şiirde şiir sayısı)
INSERT INTO Eserler (Baslik, Tur, SayfaSayisi, EkBilgi, YazarId) VALUES
(N'Suç ve Ceza', N'Roman', 687, 39, 1),
(N'Kürk Mantolu Madonna', N'Roman', 160, 12, 2),
(N'İçimizdeki Şeytan', N'Roman', 268, 18, 2),
(N'Kuyucaklı Yusuf', N'Roman', 221, 15, 2),
(N'Saatleri Ayarlama Enstitüsü', N'Roman', 382, 4, 6),
(N'Huzur', N'Roman', 406, 4, 6),
(N'Yaban', N'Roman', 214, 14, 7),
(N'Yeraltından Notlar', N'Roman', 140, 11, 1),
(N'Semaver', N'Hikaye', 120, 18, 3),
(N'Son Kuşlar', N'Hikaye', 136, 19, 3),
(N'Lüzumsuz Adam', N'Hikaye', 128, 14, 3),
(N'Kaşağı', N'Hikaye', 112, 9, 8),
(N'Çile', N'Siir', 488, 120, 4),
(N'Bütün Şiirleri', N'Siir', 240, 95, 5),
(N'Sevda Sözleri', N'Siir', 310, 110, 9);

-- Örnek Okuma Kayıtları
INSERT INTO OkumaKayitlari (UyeId, EserId, OkunanSayfa, Tamamlandi, KayitTarihi) VALUES
(1, 2, 160, 1, '2026-11-10'),
(1, 1, 240, 0, '2026-12-05'),
(2, 2, 160, 1, '2026-11-12'),
(3, 9, 120, 1, '2026-11-20'),
(4, 14, 180, 0, '2026-12-01'),
(5, 3, 210, 0, '2026-12-04');

-- Örnek Toplantı Kayıtları
INSERT INTO Toplantilar (EserId, ToplantiTarihi, Notlar) VALUES
(2, '2026-12-15', N'Kürk Mantolu Madonna karakter analizi'),
(9, '2026-12-22', N'Semaver öyküleri üzerine sohbet');
GO

SELECT 'Uyeler' AS Tablo, COUNT(*) AS KayitSayisi FROM Uyeler
UNION ALL
SELECT 'Eserler', COUNT(*) FROM Eserler
UNION ALL
SELECT 'OkumaKayitlari', COUNT(*) FROM OkumaKayitlari;