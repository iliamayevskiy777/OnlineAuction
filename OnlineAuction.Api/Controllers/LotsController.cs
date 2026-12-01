using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineAuction.Api.Dtos;
using OnlineAuction.Api.Models;
using OnlineAuction.Api.Services;

namespace OnlineAuction.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LotsController(
    IAuctionLotService lotService,
    IAuctionService auctionService,
    IValidator<AuctionLotRequest> lotValidator,
    IValidator<PublishLotRequest> publishValidator,
    IMapper mapper) : ControllerBase
{
    // ───── CRUD ─────

    /// <summary>Список доступних категорій лотів.</summary>
    [HttpGet("categories")]
    public ActionResult<IEnumerable<string>> GetCategories()
    {
        return Ok(Enum.GetNames<LotCategory>());
    }

    /// <summary>Список лотів з фільтрацією за статусом, категорією або продавцем.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuctionLotResponseDto>>> GetAll(
        [FromQuery] LotStatus? status, [FromQuery] LotCategory? category, [FromQuery] int? sellerId)
    {
        var lots = await lotService.GetAllAsync(status, category, sellerId);
        return Ok(mapper.Map<IEnumerable<AuctionLotResponseDto>>(lots));
    }

    /// <summary>Лот за Id.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuctionLotResponseDto>> GetById(int id)
    {
        var lot = await lotService.GetAsync(id);
        return Ok(mapper.Map<AuctionLotResponseDto>(lot));
    }

    /// <summary>Лоти конкретного продавця (зв'язок 1 до багатьох).</summary>
    [HttpGet("~/api/sellers/{sellerId:int}/lots")]
    public async Task<ActionResult<IEnumerable<AuctionLotResponseDto>>> GetBySeller(int sellerId)
    {
        var lots = await lotService.GetBySellerAsync(sellerId);
        return Ok(mapper.Map<IEnumerable<AuctionLotResponseDto>>(lots));
    }

    /// <summary>Створює лот у статусі Draft (доступно для авторизованих користувачів).</summary>
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<AuctionLotResponseDto>> Create([FromBody] AuctionLotRequest request)
    {
        lotValidator.ValidateAndThrow(request);
        var created = await lotService.CreateAsync(request);
        var response = mapper.Map<AuctionLotResponseDto>(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    /// <summary>Оновлення лота (лише у статусі Draft).</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<AuctionLotResponseDto>> Update(int id, [FromBody] AuctionLotRequest request)
    {
        lotValidator.ValidateAndThrow(request);
        var updated = await lotService.UpdateAsync(id, request);
        return Ok(mapper.Map<AuctionLotResponseDto>(updated));
    }

    /// <summary>Видалення лота (доступно лише для адміністратора).</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await lotService.DeleteAsync(id);
        return NoContent();
    }

    // ───── Бізнес-задача 1 ─────

    /// <summary>Задача 1: Публікація лота та відкриття торгів на 1–14 діб.</summary>
    [HttpPost("{id:int}/publish")]
    public async Task<ActionResult<AuctionLotResponseDto>> Publish(int id, [FromBody] PublishLotRequest request)
    {
        publishValidator.ValidateAndThrow(request);
        var lot = await auctionService.PublishAsync(id, request);
        return Ok(mapper.Map<AuctionLotResponseDto>(lot));
    }

    // ───── Бізнес-задача 3 ─────

    /// <summary>Задача 3: Закриття торгів вручну (після завершення часу). Автоматично це робить фонова служба.</summary>
    [HttpPost("{id:int}/close")]
    public async Task<ActionResult<CloseLotResult>> Close(int id) =>
        Ok(await auctionService.CloseLotAsync(id));

    /// <summary>Задача 3: Інвойс переможця (з комісією платформи 7%).</summary>
    [HttpGet("{id:int}/invoice")]
    public async Task<ActionResult<InvoiceDto>> GetInvoice(int id) =>
        Ok(await auctionService.GetInvoiceAsync(id));

    // ───── Лише для тестування ─────

    /// <summary>Development: встановити час завершення на now + minutes (можна від'ємне значення).</summary>
    [HttpPost("{id:int}/dev/set-end-time")]
    public async Task<ActionResult<AuctionLotResponseDto>> DevSetEndTime(
        int id, [FromQuery] int minutes, [FromServices] IWebHostEnvironment env)
    {
        if (!env.IsDevelopment()) return NotFound();
        var lot = await auctionService.DevSetEndTimeAsync(id, minutes);
        return Ok(mapper.Map<AuctionLotResponseDto>(lot));
    }
}
