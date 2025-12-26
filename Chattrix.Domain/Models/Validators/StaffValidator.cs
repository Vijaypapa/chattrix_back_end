using FluentValidation;
using TLAB.Domain.Models.DTO;

namespace TLAB.Domain.Models.Validators
{
    public class StaffValidator : AbstractValidator<UserDTOModel>
    {
        public StaffValidator()
        {
            RuleFor(x => x.FullName)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Staff Name is required")
                .NotEmpty().WithMessage("Staff Name is required");

            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Email is required")
                .NotEmpty().WithMessage("Email is required");

            RuleFor(x => x.Gender)
              .Cascade(CascadeMode.Stop)
              .NotNull().WithMessage("Gender is required")
              .NotEmpty().WithMessage("Gender Number is required");

            // ✅ Password is required only if creating new staff (Id == 0)
            When(x => x.Id == 0, () =>
            {
                RuleFor(x => x.PasswordHash)
                    .Cascade(CascadeMode.Stop)
                    .NotNull().WithMessage("Password is required")
                    .NotEmpty().WithMessage("Password is required");
            });

            RuleFor(x => x.RoleId)
               .Cascade(CascadeMode.Stop)
               .NotNull().WithMessage("Role is required")
               .NotEmpty().WithMessage("Role Number is required");

        }
    }
}
