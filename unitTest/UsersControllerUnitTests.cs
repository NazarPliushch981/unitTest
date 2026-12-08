using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace unitTest
{
    public class UsersControllerUnitTests
    {
        [Fact]
        public void GetAll_ReturnsOk()
        {
            var controller = new UsersController();

            var result = controller.GetAll();

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);
        }

        [Fact]
        public void GetById_ExistingId_ReturnsOk()
        {
            var controller = new UsersController();

            var result = controller.GetById(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            var user = Assert.IsType<UserDto>(ok.Value);
            Assert.Equal(1, user.Id);
        }

        [Fact]
        public void GetById_WrongId_ReturnsNotFound()
        {
            var controller = new UsersController();

            var result = controller.GetById(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Create_ValidUser_ReturnsCreated()
        {
            var controller = new UsersController();
            var newUser = new UserDto { Name = "Андрій" };

            var result = controller.Create(newUser);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var user = Assert.IsType<UserDto>(created.Value);
            Assert.Equal("Андрій", user.Name);
        }

        [Fact]
        public void Create_EmptyName_ReturnsBadRequest()
        {
            var controller = new UsersController();
            var badUser = new UserDto { Name = "" };

            var result = controller.Create(badUser);

            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}