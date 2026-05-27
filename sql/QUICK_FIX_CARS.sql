-- ============================================
-- QUICK FIX: Update Semua Mobil Menjadi Tersedia
-- ============================================
-- Script ini akan:
-- 1. Update semua mobil menjadi Status = 1 (tersedia)
-- 2. Tambahkan gambar placeholder untuk mobil yang tidak punya gambar

-- UPDATE STATUS SEMUA MOBIL MENJADI TERSEDIA
UPDATE MsCar 
SET Status = 1
WHERE Status = 0;

PRINT 'Semua mobil telah diupdate menjadi tersedia (Status = 1)';

-- TAMBAHKAN GAMBAR PLACEHOLDER UNTUK MOBIL YANG TIDAK PUNYA GAMBAR
INSERT INTO MsCarImages (Image_car_id, image_link, FK_Car_id)
SELECT 
    NEWID() AS Image_car_id,
    'https://via.placeholder.com/800x400?text=' + REPLACE(c.Name, ' ', '+') + '+' + CAST(c.Year AS VARCHAR) AS image_link,
    c.Car_id AS FK_Car_id
FROM MsCar c
LEFT JOIN MsCarImages img ON c.Car_id = img.FK_Car_id
WHERE img.Image_car_id IS NULL;

PRINT 'Gambar placeholder ditambahkan untuk mobil yang tidak punya gambar';

-- CEK HASIL
SELECT 
    COUNT(*) AS TotalMobil,
    SUM(CASE WHEN Status = 1 THEN 1 ELSE 0 END) AS MobilTersedia,
    (SELECT COUNT(*) FROM MsCarImages) AS TotalGambar
FROM MsCar;

PRINT 'Selesai! Sekarang coba buka web app dan lakukan pencarian dengan tanggal.';

