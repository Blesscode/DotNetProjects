using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _1_UnderstandingWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentDataController : ControllerBase
    {
        //data to be send
        public List<string> Students = new List<string>() {"Isha","Raj","Tanu", "Radha","Rani"};

        [HttpGet] //gives list of students
        public IList<string> GetAllStudentData()
        {

            return Students;
        }

        //gives specific index data
        [HttpGet("{index}")]
        public string GetSpecificStudentData(int index) {
            return Students[index];
        }



    }
}
