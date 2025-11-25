using _03_ApplyingApiCreated.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace _03_ApplyingApiCreated.Controllers
{
    public class StudentController1 : Controller
    {
        private string url = "";
        private HttpClient client=new HttpClient(); //class for send http req & resp from a resource identified by a url, ur ke through req and resp krte hain
        public IActionResult Index()
        {
            List<StudentEntity> student = new List<StudentEntity>();
            HttpResponseMessage response=client.GetAsync(url).Result;
            if (response.IsSuccessStatusCode)
            {
                string result=response.Content.ReadAsStringAsync().Result;
                var data=JsonConvert.DeserializeObject<List<StudentEntity>>(result);
                if (data != null)
                {
                    student=data;
                }
            }
            return View(student);
        }
    }
}
