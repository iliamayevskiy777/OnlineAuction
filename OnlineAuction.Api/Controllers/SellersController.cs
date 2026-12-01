using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using OnlineAuction.Api.Dtos;
using OnlineAuction.Api.Models;
using OnlineAuction.Api.Services;

namespace OnlineAuction.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SellersController(
    ISellerService service,
    IMapper mapper,
    IValidator<SellerRequestDto> validator) : ControllerBase
{
    /// <summary>Список усіх продавців.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SellerResponseDto>>> GetAll()
    {
        var sellers = await service.GetAllAsync();
        return Ok(mapper.Map<IEnumerable<SellerResponseDto>>(sellers));
    }

    /// <summary>Продавець за Id.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SellerResponseDto>> GetById(int id)
    {
        var seller = await service.GetAsync(id);
        return Ok(mapper.Map<SellerResponseDto>(seller));
    }

    /// <summary>Створення нового продавця через DTO та AutoMapper.</summary>
    [HttpPost]
    public async Task<ActionResult<SellerResponseDto>> Create([FromBody] SellerRequestDto request)
    {
        validator.ValidateAndThrow(request);
        var seller = mapper.Map<Seller>(request);
        var created = await service.CreateAsync(seller);
        var response = mapper.Map<SellerResponseDto>(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    /// <summary>Оновлення даних продавця через DTO та AutoMapper.</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<SellerResponseDto>> Update(int id, [FromBody] SellerRequestDto request)
    {
        validator.ValidateAndThrow(request);
        var seller = mapper.Map<Seller>(request);
        var updated = await service.UpdateAsync(id, seller);
        return Ok(mapper.Map<SellerResponseDto>(updated));
    }

    /// <summary>Видалення продавця (лише якщо немає лотів).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}
