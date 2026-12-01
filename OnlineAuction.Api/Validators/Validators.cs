using FluentValidation;
using OnlineAuction.Api.Dtos;
using OnlineAuction.Api.Services;

namespace OnlineAuction.Api.Validators;

public static class RuleExtensions
{
    public static IRuleBuilderOptions<T, string> PersonName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("Ім'я є обов'язковим.")
            .Matches(@"^\p{L}[\p{L}\s'\-\.]{1,59}$")
            .WithMessage("Ім'я: лише літери, пробіли, апостроф, дефіс, крапка (2–60 символів).");

    public static IRuleBuilderOptions<T, string> EmailAddr<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("Email є обов'язковим.")
            .MaximumLength(100)
            .Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")
            .WithMessage("Некоректний формат email.");
}

public class SellerRequestDtoValidator : AbstractValidator<SellerRequestDto>
{
    public SellerRequestDtoValidator()
    {
        RuleFor(x => x.Name).PersonName();
        RuleFor(x => x.Email).EmailAddr();
        RuleFor(x => x.Phone)
            .Matches(@"^\+?\d{10,15}$")
            .WithMessage("Телефон: 10–15 цифр, можливий префікс '+'.")
            .When(x => !string.IsNullOrEmpty(x.Phone));
    }
}

public class AuctionLotRequestValidator : AbstractValidator<AuctionLotRequest>
{
    public AuctionLotRequestValidator()
    {
        RuleFor(x => x.SellerId).GreaterThan(0).WithMessage("SellerId має бути більшим за 0.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Назва лота є обов'язковою.")
            .Matches(@"^[\p{L}\p{N}][\p{L}\p{N}\s\-\.,:'()&/]{2,119}$")
            .WithMessage("Назва: 3–120 символів, літери/цифри та розділові знаки - . , : ' ( ) & /");

        RuleFor(x => x.Description).MaximumLength(2000);

        RuleFor(x => x.Category).IsInEnum().WithMessage("Невідома категорія лота.");

        RuleFor(x => x.StartingPrice)
            .GreaterThan(0).WithMessage("Стартова ціна має бути більшою за нуль.")
            .LessThanOrEqualTo(100_000_000m);

        RuleFor(x => x.BidStep)
            .GreaterThan(0).WithMessage("Крок ставки має бути більшим за нуль.")
            .Must((r, step) => step >= r.StartingPrice * AuctionRules.MinBidStepRatio)
            .WithMessage("Крок ставки має бути не меншим за 5% від стартової ціни.")
            .When(x => x.StartingPrice > 0);

        RuleFor(x => x.ReservePrice)
            .Must((r, reserve) => reserve is null || reserve >= r.StartingPrice)
            .WithMessage("Резервна ціна не може бути меншою за стартову.");
    }
}

public class PublishLotRequestValidator : AbstractValidator<PublishLotRequest>
{
    public PublishLotRequestValidator()
    {
        RuleFor(x => x.DurationDays)
            .InclusiveBetween(AuctionRules.MinDurationDays, AuctionRules.MaxDurationDays)
            .WithMessage("Тривалість аукціону має бути від 1 до 14 діб.");
    }
}

public class BidRequestValidator : AbstractValidator<BidRequest>
{
    public BidRequestValidator()
    {
        RuleFor(x => x.BidderName).PersonName();
        RuleFor(x => x.BidderEmail).EmailAddr();
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Сума ставки має бути більшою за нуль.");
    }
}

public class BidContactUpdateRequestValidator : AbstractValidator<BidContactUpdateRequest>
{
    public BidContactUpdateRequestValidator()
    {
        RuleFor(x => x.BidderName).PersonName();
        RuleFor(x => x.BidderEmail).EmailAddr();
    }
}
