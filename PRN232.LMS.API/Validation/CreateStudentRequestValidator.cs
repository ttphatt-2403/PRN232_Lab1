using FluentValidation;
using PRN232.LMS.API.Requests;

namespace PRN232.LMS.API.Validation
{
    public class CreateStudentRequestValidator : AbstractValidator<CreateStudentRequest>
    {
        public CreateStudentRequestValidator()
        {
            RuleFor(x => x.Email)
                .Must(email => email.EndsWith("@fpt.edu.vn", StringComparison.OrdinalIgnoreCase))
                .WithMessage("Email must use the @fpt.edu.vn domain.");
        }
    }
}
