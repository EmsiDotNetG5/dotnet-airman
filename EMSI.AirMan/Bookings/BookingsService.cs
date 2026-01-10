using EMSI.AirMan.Domain.Abstractions;
using EMSI.AirMan.Domain.Models;
using EMSI.AirMan.Exceptions;
using EMSI.AirMan.Infrastructure.Abstractions;
using EMSI.AirMan.Infrastructure.DAO;
using MapsterMapper;

namespace EMSI.AirMan.Bookings;

internal class BookingsService : IBookingsService
{
    private readonly IBookingsRepository _bookingsRepository;
    private readonly IPassengersRepository _passengersRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    

    public BookingsService(IBookingsRepository bookingsRepository, IPassengersRepository passengersRepository, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _bookingsRepository = bookingsRepository;
        _passengersRepository = passengersRepository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task BookFlightAsync(Booking booking)
    {
        booking.Id =  Guid.NewGuid();
        booking.CreationDate = DateTime.UtcNow;
        
        var dao = _mapper.Map<BookingDao>(booking);
        await _bookingsRepository.AddAsync(dao);
        await _unitOfWork.CommitAsync();
    }

    public async Task CancelBookingAsync(Guid bookingId, Guid passengerId)
    {
        var dao = await GetBookingDaoOrThrowErrorAsync(bookingId, passengerId);

        dao.CancellationDate = DateTime.UtcNow;
        _bookingsRepository.Update(dao);
        await _unitOfWork.CommitAsync();
    }

    public async Task ConfirmBookingAsync(Guid bookingId, Guid passengerId, string passportNumber)
    {
        var dao = await GetBookingDaoOrThrowErrorAsync(bookingId, passengerId);
        dao.CheckingDate = DateTime.UtcNow;
        _bookingsRepository.Update(dao);
        var passengerDao = await _passengersRepository.GetByIdAsync(passengerId);
        if(passengerDao is null)
            throw new FunctionalException($"Passenger#{passengerId} not found.", ExceptionTypeEnum.NotFound);
        
        passengerDao.PassportNumber =  passportNumber;
        _passengersRepository.Update(passengerDao);
        
        await _unitOfWork.CommitAsync();
    }
    
    private async Task<BookingDao?> GetBookingDaoOrThrowErrorAsync(Guid bookingId, Guid passengerId)
    {
        var dao = await _bookingsRepository.GetByIdAsync(bookingId);
        if(dao is null)
            throw new FunctionalException($"Booking#{bookingId} not found.", ExceptionTypeEnum.NotFound);
        if(passengerId != dao.PassengerId)
            throw new FunctionalException($"Booking#{bookingId} do not belong to Passenger#{passengerId}.", ExceptionTypeEnum.InvalidInput);
        return dao;
    }
}