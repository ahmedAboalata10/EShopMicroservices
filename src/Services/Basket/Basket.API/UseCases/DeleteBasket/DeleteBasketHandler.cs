using Basket.API.Data;
using FluentValidation;
using BuildingBlocks.CQRS;

namespace Basket.API.UseCases.DeleteBasket
{
    public record DeleteBasketCommand(string UserName) : ICommand<DeleteBasketResult>;
    public class DeleteBasketCommandValidator : AbstractValidator<DeleteBasketCommand>
    {
        public DeleteBasketCommandValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required.");
        }
    }
    public record DeleteBasketResult(bool IsSuccess);
    public class DeleteBasketHandler(IBasketRepository repository) : ICommandHandler<DeleteBasketCommand, DeleteBasketResult>
    {
        public async Task<DeleteBasketResult> Handle(DeleteBasketCommand command, CancellationToken cancellationToken)
        {
            var isDeleted = await repository.DeleteBasket(command.UserName, cancellationToken);
            return new DeleteBasketResult(isDeleted);
        }
    }
}
