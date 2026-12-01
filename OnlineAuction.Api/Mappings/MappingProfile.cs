using AutoMapper;
using OnlineAuction.Api.Dtos;
using OnlineAuction.Api.Models;

namespace OnlineAuction.Api.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Продавці (Sellers)
        CreateMap<SellerRequestDto, Seller>();
        CreateMap<Seller, SellerResponseDto>();

        // Лоти (AuctionLots)
        CreateMap<AuctionLotRequest, AuctionLot>();
        CreateMap<AuctionLot, AuctionLotResponseDto>();

        // Ставки (Bids)
        CreateMap<BidRequest, Bid>();
        CreateMap<Bid, BidResponseDto>();
    }
}
