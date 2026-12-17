using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Atm.Domain.ValueObjects;

namespace Atm.Infrastructure.Persistence.Converters;

/// <summary>
/// Stores <see cref="Money"/> as its decimal amount and validates it again when it is read.
/// </summary>
internal class MoneyConverter() : ValueConverter<Money, decimal>(
    money => money.Amount,
    amount => Money.Create(amount));
