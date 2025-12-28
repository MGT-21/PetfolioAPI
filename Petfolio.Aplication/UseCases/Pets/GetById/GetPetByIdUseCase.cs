using Petfolio.Communication.Responses;

namespace Petfolio.Aplication.UseCases.Pets.GetById;

public class GetPetByIdUseCase
{
    public ResponsePetJson Execute(int id)
    {
        return new ResponsePetJson
        {
            Id = id,
            Name = "Pipoca",
            Type = Communication.Enums.PetType.Dog,
            Birthday = new DateTime(year: 2020, month: 05, day: 20)
        };
    }
}
