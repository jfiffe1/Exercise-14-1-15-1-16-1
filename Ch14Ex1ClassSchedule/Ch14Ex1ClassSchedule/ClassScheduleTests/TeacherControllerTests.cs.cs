using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using ClassSchedule.Models;
using ClassSchedule.Controllers;

namespace ClassScheduleTests
{
    public class TeacherControllerTests
    {
        [Fact]
        public void IndexActionMethod_ReturnsAViewResult()
        {

            var repMock = new Mock<IRepository<Teacher>>();
            var controller = new TeacherController(repMock.Object);


            var result = controller.Index();

   
            Assert.IsType<ViewResult>(result);
        }
    }
}