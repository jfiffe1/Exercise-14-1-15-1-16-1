using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ClassSchedule.Models;
using ClassSchedule.Controllers;

namespace ClassScheduleTests
{
    public class HomeControllerTests
    {
        [Fact]
        public void IndexActionMethod_ReturnsAViewResult()
        {

            var unitMock = new Mock<IClassScheduleUnitOfWork>();
            var httpMock = new Mock<IHttpContextAccessor>();

      
            var dayRepMock = new Mock<IRepository<Day>>();
            var classRepMock = new Mock<IRepository<Class>>();
            unitMock.Setup(m => m.Days).Returns(dayRepMock.Object);
            unitMock.Setup(m => m.Classes).Returns(classRepMock.Object);

            var controller = new HomeController(unitMock.Object, httpMock.Object);

   
            var result = controller.Index(0);

       
            Assert.IsType<ViewResult>(result);
        }
    }
}