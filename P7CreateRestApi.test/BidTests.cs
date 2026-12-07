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
    public class BidTests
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

            var mockRepository = new Mock<IBidRepository>();
            mockRepository
                .Setup(r => r.Save(bid))
                .Returns(1);
            var service = new BidService(mockRepository.Object);

            // Act
            var result = service.Save(bid);

            // Assert
            Assert.Equal(UpdateResult.Success, result);

            

            mockRepository.Verify(
                r => r.Save(bid),
                Times.Once
            );

        }

        [Fact]
        public void Test_CreateBidFailed()
        {
            // Arrange
            var bid = new Bid
            {
                Account = "Account1",
                BidQuantity = 100

            };

            var mockRepository = new Mock<IBidRepository>();

            mockRepository
                .Setup(r => r.Save(bid))
                .Returns(0);


            var service = new BidService(mockRepository.Object);

            // Act
            var result = service.Save(bid);


            // Assert
            Assert.Equal(UpdateResult.Error, result);
            //Assert.Equal("Account1", result);

            mockRepository.Verify(
                r => r.Save(bid),
                Times.Once
            );

        }

        [Fact]
        public void Test_GetBidok()
        {
            // Arrange
            int id = 0;
            var bid = new Bid
            {
                Account = "Account1",
                BidQuantity = 100,
                BidType = "ask"
            };

            var mockRepository = new Mock<IBidRepository>();

            mockRepository
                .Setup(r => r.Save(bid))
                .Returns(1);

            mockRepository
                .Setup(r => r.Get(id))
                .Returns(bid);

            var service = new BidService(mockRepository.Object);
            var SaveBid = service.Save(bid);

            // Act

            var result = service.Get(id);


            // Assert
            Assert.Equal(UpdateResult.Success, result.UpdateResult);
            Assert.Equal("Account1", result.DTO.Account);

            mockRepository.Verify(
                r => r.Save(bid),
                Times.Once
            );
        }

        [Fact]
        public void Test_GetBidFailed()
        {
            // Arrange
            int id = 0;
            Bid? bid = null;

            var mockRepository = new Mock<IBidRepository>();

            mockRepository
                .Setup(r => r.Save(bid))
                .Returns(1);

            mockRepository
                .Setup(r => r.Get(id))
                .Returns((Bid?)null);

            var service = new BidService(mockRepository.Object);
            var SaveBid = service.Save(bid);

            // Act
            var result = service.Get(id);

            // Assert
            Assert.Equal(UpdateResult.NotFound, result.UpdateResult);
            Assert.Null(result.DTO);

            mockRepository.Verify(
                r => r.Save(bid),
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

            var mockRepository = new Mock<IBidRepository>();
            mockRepository
                .Setup(r => r.Get(id))
                .Returns(bidOld);

            mockRepository
                .Setup(r => r.Update(bid))
                .Returns(1);

            

            var service = new BidService(mockRepository.Object);
            

            // Act
            var result = service.Update(id,bid);

            // Assert
            Assert.Equal(UpdateResult.Success, result);
            

            mockRepository.Verify(
                r => r.Update(bid),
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
            var mockRepository = new Mock<IBidRepository>();

            mockRepository
                .Setup(r => r.Get(id))
                .Returns((Bid?)null);

            

            var service = new BidService(mockRepository.Object);
            var GetBid = service.Get(id);

            // Act
            var result = service.Update(id,bid);

            // Assert
            Assert.Equal(UpdateResult.NotFound, result);
            

            mockRepository.Verify(
                r => r.Update(bid),
                Times.Never
            );

        }

        [Fact]
        public void Test_DeleteBidOk()
        {
            // Arrange
            int id = 0;
            Bid? bid = null;

            var mockRepository = new Mock<IBidRepository>();

            mockRepository
                .Setup(r => r.Save(bid))
                .Returns(1);

            mockRepository
                .Setup(r => r.Get(id))
                .Returns((Bid?)null);

            var service = new BidService(mockRepository.Object);
            var SaveBid = service.Save(bid);

            // Act
            var result = service.Get(id);

            // Assert
            Assert.Equal(UpdateResult.NotFound, result.UpdateResult);
            Assert.Null(result.DTO);

            mockRepository.Verify(
                r => r.Save(bid),
                Times.Once
            );

        }

        [Fact]
        public void Test_DeleteBidFailed()
        {
            // Arrange
            int id = 0;
            Bid? bid = null;

            var mockRepository = new Mock<IBidRepository>();

            mockRepository
                .Setup(r => r.Save(bid))
                .Returns(1);

            mockRepository
                .Setup(r => r.Get(id))
                .Returns((Bid?)null);

            var service = new BidService(mockRepository.Object);
            var SaveBid = service.Save(bid);

            // Act
            var result = service.Get(id);

            // Assert
            Assert.Equal(UpdateResult.NotFound, result.UpdateResult);
            Assert.Null(result.DTO);

            mockRepository.Verify(
                r => r.Save(bid),
                Times.Once
            );

        }
    }
}
