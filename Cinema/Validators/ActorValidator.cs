using CinemaAdmin.DTOs;
using FluentValidation;

public class ActorCreateDtoValidator : AbstractValidator<ActorCreateDto>
{
    public ActorCreateDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
    }
}
public class ActorUpdateDtoValidator : AbstractValidator<ActorUpdateDto>
{
    public ActorUpdateDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
    }
}
