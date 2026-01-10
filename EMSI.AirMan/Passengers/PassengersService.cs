using EMSI.AirMan.Domain.Abstractions;
using EMSI.AirMan.Domain.Models;
using EMSI.AirMan.Exceptions;
using EMSI.AirMan.Infrastructure.Abstractions;
using EMSI.AirMan.Infrastructure.DAO;
using MapsterMapper;

namespace EMSI.AirMan.Passengers;

internal class PassengersService : IPassengersService
{
    private readonly IPassengersRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PassengersService(IPassengersRepository repository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task AddPassengerAsync(Passenger passenger)
    {
        passenger.Id =  Guid.NewGuid();
        passenger.CreationDate = DateTime.UtcNow;
        var dao = _mapper.Map<PassengerDao>(passenger);
        await _repository.AddAsync(dao);
        await  _unitOfWork.CommitAsync();
    }

    public async Task<Passenger> GetByIdAsync(Guid passengerId)
    {
        var dao = await _repository.GetByIdAsync(passengerId);
        if(dao == null)
            throw new FunctionalException($"Passenger#{passengerId} not found.", ExceptionTypeEnum.NotFound);
       
        return _mapper.Map<Passenger>(dao);
    }
}