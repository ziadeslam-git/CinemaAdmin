using CinemaAdmin.DTOs;
using FluentValidation;

public class CinemaCreateDtoValidator : AbstractValidator<CinemaCreateDto>
{
    public CinemaCreateDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
    }
}
public class CinemaUpdateDtoValidator : AbstractValidator<CinemaUpdateDto>
{
    public CinemaUpdateDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
    }
}
