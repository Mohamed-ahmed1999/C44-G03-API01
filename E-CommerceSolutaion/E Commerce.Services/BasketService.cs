using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.BasketModule;
using E_Commerce.Services.Abstraction;
using E_Commerce.Services.Exceptions;
using E_Commerce.Shared.DTOs.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basketRepository , IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basket)
        {
            var basketEntity = _mapper.Map<BasketDTO , CustomerBasket>(basket);
            var CreateOrUpdatedBasket = await _basketRepository.CreateOrUpdateBasketAsync(basketEntity);
            return _mapper.Map<CustomerBasket , BasketDTO>(CreateOrUpdatedBasket);
        }

        public async Task<bool> DeleteBasketAsync(string Id) => await _basketRepository.DeleteCustmerAsync(Id);

        public async Task<BasketDTO> GetBasketAsync(string Id)
        {
            var Basket =  await _basketRepository.GetBasketAsync(Id);
            if (Basket is null)
                throw new BasketNotFoundException(Id);
            return _mapper.Map<CustomerBasket, BasketDTO>(Basket);


        }
    }
}
