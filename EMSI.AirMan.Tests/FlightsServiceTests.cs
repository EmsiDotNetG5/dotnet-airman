
using AutoFixture;
using AutoFixture.Xunit2;
using EMSI.AirMan.Flights;
using EMSI.AirMan.Infrastructure.Abstractions;
using EMSI.AirMan.Infrastructure.DAO;
using Moq;
using Xunit;

namespace EMSI.AirMan.Tests;

public class FlightsServiceTests : TestsBase
{
    //System Under Test
    private readonly FlightsService _sut;
    
    //dependencies
    private readonly Mock<IFlightsRepository> _flightsRepositoryMock = new();

    public FlightsServiceTests()
    {
        _sut = new FlightsService(_flightsRepositoryMock.Object, base.Mapper);
    }

    [Theory]
    [AutoData]
    public async Task SearchFlightsAsync_DepartureOnly_ReturnsFlights(string departureFrom, string arrivalTo, DateTime departureDateTime, bool directFlightOnly)
    {
        //arrange
        var departureDate = DateOnly.FromDateTime(departureDateTime);
        var flights = Fixture.Build<FlightDao>().CreateMany(3).ToList();
        _flightsRepositoryMock.Setup(m => m.GetAllQueryable()).Returns(flights.AsQueryable());
        flights[0].DepartureDate = departureDateTime;
        flights[0].DepartureFrom = departureFrom;
        flights[0].ArrivalTo = arrivalTo;
        if(directFlightOnly)
            flights[0].DirectFlight = true;
        
        //act
        var actual = await _sut.SearchFlightsAsync(departureFrom, arrivalTo, departureDate, null, directFlightOnly);
        
        //assert
        Assert.NotNull(actual);
        Assert.NotEmpty(actual);
        Assert.Single(actual);
    }
    
    [Theory]
    [AutoData]
    public async Task SearchFlightsAsync_RoundTrip_ReturnsFlights(string departureFrom, string arrivalTo, DateTime departureDateTime, DateTime returnDateTime, bool directFlightOnly)
    {
        //arrange
        var departureDate = DateOnly.FromDateTime(departureDateTime);
        var returnDate = DateOnly.FromDateTime(returnDateTime);
        var flights = Fixture.Build<FlightDao>().CreateMany(3).ToList();
        _flightsRepositoryMock.Setup(m => m.GetAllQueryable()).Returns(flights.AsQueryable());
        
        //Departure
        flights[0].DepartureDate = departureDateTime;
        flights[0].DepartureFrom = departureFrom;
        flights[0].ArrivalTo = arrivalTo;
        if(directFlightOnly)
            flights[0].DirectFlight = true;
        
        //Return
        flights[1].DepartureDate =  returnDateTime ;
        flights[1].DepartureFrom = arrivalTo;
        flights[1].ArrivalTo = departureFrom;
        if(directFlightOnly)
            flights[1].DirectFlight = true;
        
        //act
        var actual = await _sut.SearchFlightsAsync(departureFrom, arrivalTo, departureDate, returnDate, directFlightOnly);
        
        //assert
        Assert.NotNull(actual);
        Assert.NotEmpty(actual);
        Assert.Equal(2, actual.Count);
    }
    
}