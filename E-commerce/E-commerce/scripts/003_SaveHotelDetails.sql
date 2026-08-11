CREATE OR ALTER PROCEDURE sp_SaveHotelDetails
    @HotelId NVARCHAR(20),
    @HotelName NVARCHAR(200),
    @HotelAddress NVARCHAR(200),
    @HotelDiscription NVARCHAR(500),
    @HotelLocation NVARCHAR(100),
    @HotelImage NVARCHAR(500),
    @HotelPhoneNumber NVARCHAR(12)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM HotelDetails 
        WHERE HotelName = @HotelName
    )
    BEGIN
        INSERT INTO HotelDetails 
            (HotelId, HotelName, HotelAddress, HotelDiscription, HotelLocation, HotelImage, HotelPhoneNumber)
        VALUES 
            (@HotelId, @HotelName, @HotelAddress, @HotelDiscription, @HotelLocation, @HotelImage, @HotelPhoneNumber);
        SELECT @HotelId AS NewHotelId;
    END
    ELSE
    BEGIN
        SELECT '-1' AS NewHotelId;
    END
END