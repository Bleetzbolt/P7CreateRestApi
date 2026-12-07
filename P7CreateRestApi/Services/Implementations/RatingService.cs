using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Repositories.Interface;
using P7CreateRestApi.Services.Interfaces;
using P7CreateRestApi.Structure;
using System.Security.Cryptography;

namespace P7CreateRestApi.Services.Implementations
{
    public class RatingService : IRatingService
    {
        public readonly IRatingRepository _ratingRepository;

        public RatingService(IRatingRepository ratingRepository)
        {
            _ratingRepository = ratingRepository;
        }

        public IEnumerable<Rating> GetAll()
        {
            return _ratingRepository.GetAll();
        }

        public UpdateResult Save(Rating rating)
        {
            switch (_ratingRepository.Save(rating))
            {

                case > 0:
                    return UpdateResult.Success;

                default:
                    return UpdateResult.Error;
            }
        }

        public St_DTOResult<Rating> Get(int id)
        {
            St_DTOResult<Rating> tradeResult = new()
            {
                DTO = _ratingRepository.Get(id)
            };

            switch (tradeResult.DTO)
            {
                case null:
                    tradeResult.UpdateResult = UpdateResult.NotFound;
                    break;
                default:
                    tradeResult.UpdateResult = UpdateResult.Success;
                    break;
            }
            return tradeResult;
        }
        
        public UpdateResult Update(int id, Rating rating)
        {
            var ExistingBid = _ratingRepository.Get(id);
            if (ExistingBid != null)
            {
                rating.Id = id;
                if (_ratingRepository.Update(rating) > 0)
                {
                    return UpdateResult.Success;
                }

                return UpdateResult.Error;
            }
            return UpdateResult.NotFound;

        }
        public UpdateResult Delete(int id)
        {
            var rating = _ratingRepository.Get(id);
            if (rating != null)
            {
                if (_ratingRepository.Delete(rating) > 0)
                    return UpdateResult.Success;
                return UpdateResult.Error;
            }
            return UpdateResult.NotFound;
        }
    }
}
