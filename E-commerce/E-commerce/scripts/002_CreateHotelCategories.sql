IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'HotelCategories')
BEGIN
    CREATE TABLE HotelCategories(
        CategoryId NVARCHAR(20) PRIMARY KEY,
        RoomCategory NVARCHAR(100) NOT NULL,
        BedType NVARCHAR(100) NOT NULL,
        Price INT NOT NULL,
        Amenities NVARCHAR(MAX) NOT NULL,
        HotelId NVARCHAR(20) NOT NULL,
        CONSTRAINT FK_HotelCategories_HotelDetails FOREIGN KEY (HotelId) REFERENCES HotelDetails(HotelId)
    );
END