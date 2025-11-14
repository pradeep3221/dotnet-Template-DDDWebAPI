using FluentValidation;

namespace Host.Monolith.API.Startup.Validation {
    public class OrderValidator : AbstractValidator<CreateOrderRequest> {
        public OrderValidator() {
            RuleFor(x => x.Items).NotEmpty();
            // Add more rules as needed
        }
    }
}
