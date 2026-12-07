using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Repositories.Interface;
using P7CreateRestApi.Services.Interfaces;
using P7CreateRestApi.Structure;
using System.Security.Cryptography;

namespace P7CreateRestApi.Services.Implementations
{
    public class TradeService : ITradeService
    {
        public readonly ITradeRepository _tradeRepository;

        public TradeService(ITradeRepository tradeRepository)
        {
            _tradeRepository = tradeRepository;
        }

        public IEnumerable<Trade> GetAll()
        {
            return _tradeRepository.GetAll();
        }

        public UpdateResult Save(Trade trade)
        {
            switch (_tradeRepository.Save(trade))
            {
                case > 0:
                    return UpdateResult.Success;
                case 0:
                default:
                    return UpdateResult.Error;
            }
        }

        public St_DTOResult<Trade> Get(int id)
        {
            St_DTOResult<Trade> tradeResult = new()
            {
                DTO = _tradeRepository.Get(id)
            };
            switch (tradeResult.DTO)
            {
                case null:
                    tradeResult.UpdateResult = UpdateResult.Success;
                    break;
                default:
                    tradeResult.UpdateResult = UpdateResult.NotFound;
                    break;
            }
            return tradeResult;
        }

        public UpdateResult Update(int id, Trade trade)
        {
            var ExistingTrade = _tradeRepository.Get(id);
            if (ExistingTrade != null)
            {
                trade.Id = id;
                if (_tradeRepository.Update(trade) > 0)
                {
                    return UpdateResult.Success;
                }

                return UpdateResult.Error;
            }
            return UpdateResult.NotFound;
        }

        public UpdateResult Delete(int id)
        {
            var trade = _tradeRepository.Get(id);
            if (trade != null)
            {
                if (_tradeRepository.Delete(trade) > 0)
                    return UpdateResult.Success;
                return UpdateResult.Error;
            }
            return UpdateResult.NotFound;

        }

    }
}
