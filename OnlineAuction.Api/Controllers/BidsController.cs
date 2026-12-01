using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using OnlineAuction.Api.Dtos;
using OnlineAuction.Api.Models;
using OnlineAuction.Api.Services;

namespace OnlineAuction.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BidsController(
    IBidService bidService,
    IAuctionService auctionService,
    IValidator<BidRequest> bidValidator,
    IValidator<BidContactUpdateRequest> contactValidator,
    IMapper mapper) : ControllerBase
{
    /// <summary>Список усіх ставок (або за конкретним лотом через ?lotId=N).</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BidResponseDto>>> GetAll([FromQuery] int? lotId)
    {
        var bids = await bidService.GetAllAsync(lotId);
        return Ok(mapper.Map<IEnumerable<BidResponseDto>>(bids));
    }

    /// <summary>Ставка за Id.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BidResponseDto>> GetById(int id)
    {
        var bid = await bidService.GetAsync(id);
        return Ok(mapper.Map<BidResponseDto>(bid));
    }

    /// <summary>Ставки конкретного лота (зв'язок 1 до багатьох).</summary>
    [HttpGet("~/api/lots/{lotId:int}/bids")]
    public async Task<ActionResult<IEnumerable<BidResponseDto>>> GetByLot(int lotId)
    {
        var bids = await bidService.GetByLotAsync(lotId);
        return Ok(mapper.Map<IEnumerable<BidResponseDto>>(bids));
    }

    // ───── Бізнес-задача 2: створення ставки ─────

    /// <summary>Задача 2: Нова ставка на лот: перевірки, повернення депозиту попередньому лідеру, Soft Close.</summary>
    [HttpPost("~/api/lots/{lotId:int}/bids")]
    public async Task<ActionResult<PlaceBidResult>> PlaceBid(int lotId, [FromBody] BidRequest request)
    {
        bidValidator.ValidateAndThrow(request);
        var result = await auctionService.PlaceBidAsync(lotId, request);
        return Created($"/api/bids/{result.Bid.Id}", result);
    }

    /// <summary>Оновлення контактних даних учасника (сума ставки незмінна).</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<BidResponseDto>> UpdateContact(int id, [FromBody] BidContactUpdateRequest request)
    {
        contactValidator.ValidateAndThrow(request);
        var updated = await bidService.UpdateContactAsync(id, request);
        return Ok(mapper.Map<BidResponseDto>(updated));
    }

    /// <summary>Видалення ставки (лише для завершених/нескасованих лотів).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await bidService.DeleteAsync(id);
        return NoContent();
    }
}
