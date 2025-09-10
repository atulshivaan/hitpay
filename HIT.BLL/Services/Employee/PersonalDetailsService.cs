using HIT.BLL.Interfaces.Employee;
using HIT.Common.DTOs.Employee;
using HIT.DAL.Interfaces.EmployeeAdditional;
using HIT.DAL.Models.EmployeeEntity;

public class PersonalDetailsService : IPersonalDetailsService
{
    private readonly IPersonalDetailsRepository _repository;

    public PersonalDetailsService(IPersonalDetailsRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> SavePersonalDetailsAsync(EmployeePersonalDetailsRequest request)
    {

        var model = new EmployeePersonalDetails
        {
            EmployeeId = request.EmployeeId,
            DateOfBirth = request.DateOfBirth,
           
            FatherName = request.FatherName,
            PAN = request.PAN,
            DifferentlyAbledType = request.DifferentlyAbledType,
            PersonalEmailAddress = request.PersonalEmailAddress,
            AddressLine1 = request.AddressLine1,
            AddressLine2 = request.AddressLine2,
            City = request.City,
            State = request.State,
            PINCode = request.PINCode
        };

        var existing = await _repository.GetByEmployeeIdAsync(request.EmployeeId);
        return existing == null
            ? await _repository.AddAsync(model)
            : await _repository.UpdateAsync(model);
    }

    public async Task<EmployeePersonalDetailsRequest?> GetPersonalDetailsAsync(int employeeId)
    {
        var model = await _repository.GetByEmployeeIdAsync(employeeId);
        if (model == null) return null;

        return new EmployeePersonalDetailsRequest
        {
            EmployeeId = model.EmployeeId,
            DateOfBirth = model.DateOfBirth,
         
            FatherName = model.FatherName,
            PAN = model.PAN,
            DifferentlyAbledType = model.DifferentlyAbledType,
            PersonalEmailAddress = model.PersonalEmailAddress,
            AddressLine1 = model.AddressLine1,
            AddressLine2 = model.AddressLine2,
            City = model.City,
            State = model.State,
            PINCode = model.PINCode
        };
    }
}
