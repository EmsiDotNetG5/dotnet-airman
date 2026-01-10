using AutoFixture.Xunit2;
using EMSI.AirMan.Bookings;
using EMSI.AirMan.Domain.Models;
using EMSI.AirMan.Exceptions;
using EMSI.AirMan.Infrastructure.Abstractions;
using EMSI.AirMan.Infrastructure.DAO;
using Moq;
using Xunit;

namespace EMSI.AirMan.Tests;

public class BookingsServiceTests : TestsBase
{
    //System Under Test
    private readonly BookingsService _sut;
    
    //Dependencies
    private readonly Mock<IBookingsRepository> _bookingsRepositoryMock = new();
    private readonly Mock<IPassengersRepository> _passengersRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    
    public BookingsServiceTests()
    {
        _sut = new BookingsService(_bookingsRepositoryMock.Object, _passengersRepositoryMock.Object, Mapper, _unitOfWorkMock.Object);
    }
    
    //[Fact]
    [Theory]
    [InlineData(5)]
    [AutoData]
    public void Test1(int a)
    {
        //act
        var actual = a + 1;
        
        //assert
        Assert.Equal(6, actual);
    }

    [Theory]
    [AutoData]
    public async Task BookFlightAsync_ShouldWork(Booking booking)
    {
        //act
        await _sut.BookFlightAsync(booking);
        
        //assert
        _bookingsRepositoryMock.Verify(m => m.AddAsync(It.IsAny<BookingDao>()), Times.Once);
        _bookingsRepositoryMock.Verify(m => m.Update(It.IsAny<BookingDao>()), Times.Never);
        _unitOfWorkMock.Verify(m => m.CommitAsync(), Times.Once);
    }

    [Theory]
    [AutoData]
    public async Task CancelBookingAsync_ShouldWork(Guid bookingId, Guid passengerId, BookingDao bookingDao)
    {
        //arrange
        bookingDao.PassengerId = passengerId;
        bookingDao.Id = bookingId;
        
        _bookingsRepositoryMock.Setup(m => m.GetByIdAsync(bookingId)).ReturnsAsync(bookingDao);
        
        //act
        await _sut.CancelBookingAsync(bookingId, passengerId);
        
        //assert
        _bookingsRepositoryMock.Verify(m => m.AddAsync(It.IsAny<BookingDao>()), Times.Never);
        _bookingsRepositoryMock.Verify(m => m.Update(It.IsAny<BookingDao>()), Times.Once);
        _unitOfWorkMock.Verify(m => m.CommitAsync(), Times.Once);
    }
    
    [Theory]
    [AutoData]
    public async Task CancelBookingAsync_PassengerMismatch_ShouldThrowException(string s, Guid bookingId, Guid passengerId, BookingDao bookingDao)
    {
        //arrange
        bookingDao.Id = bookingId;
        
        _bookingsRepositoryMock.Setup(m => m.GetByIdAsync(bookingId)).ReturnsAsync(bookingDao);
        
        //assert
        await Assert.ThrowsAsync<FunctionalException>(async () => await _sut.CancelBookingAsync(bookingId, passengerId));
        
        _bookingsRepositoryMock.Verify(m => m.Update(It.IsAny<BookingDao>()), Times.Never);
        _unitOfWorkMock.Verify(m => m.CommitAsync(), Times.Never);
    }
}