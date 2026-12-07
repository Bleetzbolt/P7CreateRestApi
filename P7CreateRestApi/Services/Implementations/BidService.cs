using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Repositories.Implementation;
using P7CreateRestApi.Repositories.Interface;
using P7CreateRestApi.Services.Interfaces;
using P7CreateRestApi.Structure;

namespace P7CreateRestApi.Services.Implementations
{
    public class BidService : IBidService
    {

        public readonly IBidRepository _bidRepository;

        public BidService(IBidRepository bidRepository)
        {
            _bidRepository = bidRepository;
        }


        public IEnumerable<Bid> GetAll()
        {
            return _bidRepository.GetAll();
        }

        public UpdateResult Save(Bid bid)
        {
            switch (_bidRepository.Save(bid))
            {

                case > 0:
                    return UpdateResult.Success;

                default:
                    return UpdateResult.Error;
            }
        }

        public St_DTOResult<Bid> Get(int id)
        {
            St_DTOResult<Bid> bidResult = new()
            {
                DTO = _bidRepository.Get(id)
            };

            switch (bidResult.DTO)
            {
                case null:
                    bidResult.UpdateResult = UpdateResult.NotFound;
                    break;
                default:
                    bidResult.UpdateResult = UpdateResult.Success;
                    break;
            }

            return bidResult;
        }

        public UpdateResult Update(int id, Bid bid)
        {
            var ExistingBid = _bidRepository.Get(id);
            if (ExistingBid != null)
            {
                bid.Id = id;
                if (_bidRepository.Update(bid) > 0)
                {
                    return UpdateResult.Success;
                }

                return UpdateResult.Error;
            }
            return UpdateResult.NotFound;
        }

        public UpdateResult Delete(int id)
        {
            var bid = _bidRepository.Get(id);
            if (bid != null)
            {
                if (_bidRepository.Delete(bid) > 0)
                    return UpdateResult.Success;
                return UpdateResult.Error;
            }
            return UpdateResult.NotFound;
        }
    }
}
