using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Implementation;
using P7CreateRestApi.Services;
using P7CreateRestApi.Services.Implementations;
using P7CreateRestApi.Repositories.Interface;
using P7CreateRestApi.Enums;
using Xunit;

namespace P7CreateRestApi.tests
{
    public class GenericTests
    {

        [Fact]
        public void Test_CreateBidOk()
        {
            // Arrange
            var bid = new Bid
            {
                Account = "Account1",
                BidQuantity = 100,
                BidType = "ask"
            };

            var mockRepository = new Mock<IGenericRepository>();
            mockRepository
                .Setup(r => r.Save(bid))
                .Returns(1);
            var service = new GenericServices(mockRepository.Object);

            // Act
            var result = service.Save<Bid>(bid);

            // Assert
            Assert.Equal(UpdateResult.Success, result);



            mockRepository.Verify(
                r => r.Save(bid),
                Times.Once
            );

        }

        [Fact]
        public void Test_CreateRatingFailed()
        {
            // Arrange
            var rating = new Rating
            {
                MoodysRating = "AAA",
                OrderNumber = 123
            };

            var mockRepository = new Mock<IGenericRepository>();

            mockRepository
                .Setup(r => r.Save<Rating>(rating))
                .Returns(0);


            var service = new GenericServices(mockRepository.Object);

            // Act
            var result = service.Save(rating);


            // Assert
            Assert.Equal(UpdateResult.Error, result);
            //Assert.Equal("Account1", result);

            mockRepository.Verify(
                r => r.Save(rating),
                Times.Once
            );

        }

        [Fact]
        public void Test_GetTradeok()
        {
            // Arrange
            int id = 0;
            var trade = new Trade
            {
                Account = "Account1",
                Benchmark = "BTC"

            };

            var mockRepository = new Mock<IGenericRepository>();



            mockRepository
                .Setup(r => r.Get<Trade>(id))
                .Returns(trade);

            var service = new GenericServices(mockRepository.Object);

            // Act

            var result = service.Get<Trade>(id);


            // Assert
            Assert.Equal(UpdateResult.Success, result.UpdateResult);
            Assert.Equal("Account1", result.DTO.Account);

            mockRepository.Verify(
                r => r.Get<Trade>(id),
                Times.Once
            );
        }

        [Fact]
        public void Test_GetCurveFailed()
        {
            // Arrange
            int id = 0;

            var mockRepository = new Mock<IGenericRepository>();


            mockRepository
                .Setup(r => r.Get<CurvePoint>(id))
                .Returns((CurvePoint?)null);

            var service = new GenericServices(mockRepository.Object);


            // Act
            var result = service.Get<CurvePoint>(id);

            // Assert
            Assert.Equal(UpdateResult.NotFound, result.UpdateResult);
            Assert.Null(result.DTO);

            mockRepository.Verify(
                r => r.Get<CurvePoint>(id),
                Times.Once
            );

        }

        [Fact]
        public void Test_UpdateBidOk()
        {
            // Arrange
            int id = 0;
            var bid = new Bid
            {
                Account = "Account1",
                BidQuantity = 100,
                BidType = "ask"
            };

            var bidOld = new Bid
            {
                Account = "Account1",
                BidQuantity = 105,
                BidType = "ask"
            };

            var mockRepository = new Mock<IGenericRepository>();

            mockRepository
                .Setup(r => r.Get<Bid>(id))
                .Returns(bidOld);

            mockRepository
                .Setup(r => r.Update<Bid>(bid))
                .Returns(1);

            var service = new GenericServices(mockRepository.Object);

            // Act
            var result = service.Update<Bid>(id, bid);

            // Assert
            Assert.Equal(UpdateResult.Success, result);


            mockRepository.Verify(
                r => r.Update<Bid>(bid),
                Times.Once
            );

        }

        [Fact]
        public void Test_UpdateBidNotFound()
        {
            // Arrange
            int id = 0;


            var bid = new Bid
            {
                Account = "Account1",
                BidQuantity = 100,
                BidType = "ask"
            };
            var mockRepository = new Mock<IGenericRepository>();

            mockRepository
                .Setup(r => r.Get<Bid>(id))
                .Returns((Bid?)null);



            var service = new GenericServices(mockRepository.Object);
            var GetBid = service.Get<Bid>(id);

            // Act
            var result = service.Update(id, bid);

            // Assert
            Assert.Equal(UpdateResult.NotFound, result);


            mockRepository.Verify(
                r => r.Update(bid),
                Times.Never
            );

        }

        [Fact]
        public void Test_DeleteRatingOk()
        {
            // Arrange

            Rating rating = new Rating
            {
                Id = 0,
                MoodysRating = "AAA",
                OrderNumber = 55
            };

            var mockRepository = new Mock<IGenericRepository>();


            mockRepository
                .Setup(r => r.Get<Rating>(rating.Id))
                .Returns(rating);



            mockRepository
                .Setup(r => r.Delete<Rating>(rating))
                .Returns(1);

            var service = new GenericServices(mockRepository.Object);


            // Act
            var result = service.Delete<Rating>(rating.Id);

            // Assert
            Assert.Equal(UpdateResult.Success, result);


            mockRepository.Verify(
                r => r.Delete<Rating>(rating),
                Times.Once
            );

        }

        [Fact]
        public void Test_DeleteTradeFailed()
        {
            // Arrange
            int id = 0;
            Trade? trade = null;

            var mockRepository = new Mock<IGenericRepository>();


            mockRepository
                .Setup(r => r.Get<Trade>(id))
                .Returns((Trade?)null);

            var service = new GenericServices(mockRepository.Object);


            // Act
            var result = service.Delete<Trade>(id);

            // Assert
            Assert.Equal(UpdateResult.NotFound, result);


            mockRepository.Verify(
                r => r.Delete<Trade>(trade),
                Times.Never
            );

        }
    }
}

