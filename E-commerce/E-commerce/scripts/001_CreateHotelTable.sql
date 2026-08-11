IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'HotelDetails')
BEGIN
    CREATE TABLE HotelDetails (
        HotelId NVARCHAR(20) NOT NULL PRIMARY KEY,
        HotelName NVARCHAR(200) NOT NULL,
        HotelAddress NVARCHAR(200) NOT NULL,
        HotelDiscription NVARCHAR(500),
        HotelLocation NVARCHAR(100) NOT NULL,
        HotelImage NVARCHAR(500),
        HotelPhoneNumber NVARCHAR(12) NOT NULL
    );
END