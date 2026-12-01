using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace OnlineAuction.Api.Models;

/// <summary>Продавець лота. Валідація — через DataAnnotations.</summary>
public class Seller : IEntity
{
    [BsonId]
    public int Id { get; set; }

    [Required(ErrorMessage = "Ім'я продавця є обов'язковим.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ім'я має містити від 2 до 100 символів.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email є обов'язковим.")]
    [EmailAddress(ErrorMessage = "Некоректний email.")]
    public string Email { get; set; } = string.Empty;

    [RegularExpression(@"^\+?\d{10,15}$", ErrorMessage = "Телефон: 10–15 цифр, можливий префікс '+'.")]
    public string? Phone { get; set; }

    /// <summary>Підтверджений статус верифікації профілю.</summary>
    public bool IsVerified { get; set; }

    public DateTime RegisteredAt { get; set; }
}