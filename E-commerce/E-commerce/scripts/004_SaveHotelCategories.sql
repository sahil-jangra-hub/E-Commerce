Create or alter procedure sp_SaveHotelCategories 
    @CategoryID nvarchar(20),
    @RoomCategory NVARCHAR(100),
    @BedType NVARCHAR(100),
    @Price int,
    @Amenities NVARCHAR(MAX),
    @HotelId NVARCHAR(20)
As
Begin 
    Set nocount on;
    if not exists (
        select 1 from HotelCategories 
        where RoomCategory = @RoomCategory and HotelId = @HotelId
    )
    begin 
        insert into HotelCategories (CategoryId, RoomCategory, BedType, Price, Amenities, HotelId)
        values (@CategoryID, @RoomCategory, @BedType, @Price, @Amenities, @HotelId);
        select @CategoryID as NewCategoryId;
    end
    else
    begin 
        select '-1' as NewCategoryId;
    end
end