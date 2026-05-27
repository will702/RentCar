
-- 1. CEK SEMUA MOBIL YANG ADA

SELECT 
    Car_id,
    Name,
    Model,
    Year,
    price_per_day,
    Status,
    CASE 
        WHEN Status = 1 THEN 'Tersedia'
        ELSE 'Tidak Tersedia'
    END AS StatusText
FROM MsCar;

-- 2. CEK MOBIL YANG STATUSNYA TIDAK TERSEDIA (Status = 0)
PRINT '';
PRINT '=== MOBIL YANG TIDAK TERSEDIA (Status = 0) ===';
SELECT 
    Car_id,
    Name,
    Status
FROM MsCar
WHERE Status = 0;

-- 3. UPDATE SEMUA MOBIL MENJADI TERSEDIA (Status = 1)
-- UNCOMMENT baris di bawah jika ingin mengupdate semua mobil menjadi tersedia
/*
PRINT '';
PRINT '=== UPDATE SEMUA MOBIL MENJADI TERSEDIA ===';
UPDATE MsCar 
SET Status = 1;
PRINT 'Update selesai!';
*/

-- 4. CEK GAMBAR MOBIL
PRINT '';
PRINT '=== DAFTAR GAMBAR MOBIL ===';
SELECT 
    img.Image_car_id,
    img.image_link,
    c.Name AS CarName
FROM MsCarImages img
INNER JOIN MsCar c ON img.FK_Car_id = c.Car_id;

-- 5. CEK MOBIL YANG TIDAK PUNYA GAMBAR
PRINT '';
PRINT '=== MOBIL YANG TIDAK PUNYA GAMBAR ===';
SELECT 
    c.Car_id,
    c.Name,
    c.Model
FROM MsCar c
LEFT JOIN MsCarImages img ON c.Car_id = img.FK_Car_id
WHERE img.Image_car_id IS NULL;

-- 6. TAMBAHKAN GAMBAR PLACEHOLDER UNTUK MOBIL YANG TIDAK PUNYA GAMBAR
-- UNCOMMENT dan sesuaikan jika perlu
/*
DECLARE @CarId NVARCHAR(36);
DECLARE @CarName NVARCHAR(200);

DECLARE car_cursor CURSOR FOR
SELECT Car_id, Name FROM MsCar c
LEFT JOIN MsCarImages img ON c.Car_id = img.FK_Car_id
WHERE img.Image_car_id IS NULL;

OPEN car_cursor;
FETCH NEXT FROM car_cursor INTO @CarId, @CarName;

WHILE @@FETCH_STATUS = 0
BEGIN
    INSERT INTO MsCarImages (Image_car_id, image_link, FK_Car_id)
    VALUES (NEWID(), 'https://via.placeholder.com/800x400?text=' + REPLACE(@CarName, ' ', '+'), @CarId);
    
    FETCH NEXT FROM car_cursor INTO @CarId, @CarName;
END;

CLOSE car_cursor;
DEALLOCATE car_cursor;
PRINT 'Gambar placeholder ditambahkan!';
*/

-- 7. CEK RENTAL AKTIF (mobil yang sedang disewa)
PRINT '';
PRINT '=== MOBIL YANG SEDANG DISEWA ===';
SELECT 
    r.Rental_id,
    c.Name AS CarName,
    r.rental_date,
    r.return_date,
    CASE 
        WHEN r.return_date >= GETDATE() THEN 'Masih Disewa'
        ELSE 'Selesai'
    END AS RentalStatus
FROM TrRental r
INNER JOIN MsCar c ON r.FK_car_id = c.Car_id
WHERE r.return_date >= GETDATE();

-- 8. SUMMARY - MOBIL YANG AKAN MUNCUL DI WEB APP
PRINT '';
PRINT '=== SUMMARY: MOBIL YANG AKAN MUNCUL DI WEB APP ===';
PRINT '(Status = 1 dan tidak sedang disewa)';
SELECT 
    c.Car_id,
    c.Name,
    c.Model,
    c.Year,
    c.price_per_day,
    CASE 
        WHEN EXISTS (
            SELECT 1 FROM TrRental r 
            WHERE r.FK_car_id = c.Car_id 
            AND r.return_date >= GETDATE()
        ) THEN 'Sedang Disewa'
        ELSE 'Tersedia'
    END AS Availability
FROM MsCar c
WHERE c.Status = 1
ORDER BY c.Name;

