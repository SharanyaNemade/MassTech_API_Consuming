using FebBatch2026WebApiConsuming.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;

namespace FebBatch2026WebApiConsuming.Controllers
{
    public class EmployeeController : Controller
    {
        HttpClient client;
        public EmployeeController()
        {
            HttpClientHandler clientHandler = new HttpClientHandler();
            clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

            client = new HttpClient(clientHandler);
        }
        public IActionResult Index()
        {
            var empobj = new List<EmpDTOFetch>();
            string url = "http://localhost:5136/api/Employee/FetchE";
            HttpResponseMessage res = client.GetAsync(url).Result;
            if(res.IsSuccessStatusCode)
            {
                var json = res.Content.ReadAsStringAsync().Result;
                var obj = JsonConvert.DeserializeObject<List<EmpDTOFetch>>(json);
                if(obj!=null)
                {
                    empobj = obj;
                }
            }
            return View(empobj);
        }

        public IActionResult AddEmp()
        {
            string murl = "http://localhost:5136/api/Manager/FetchM";
            var mngobj = new List<ManagerDTO>();
            
            HttpResponseMessage res = client.GetAsync(murl).Result;
            if (res.IsSuccessStatusCode)
            {
                var json = res.Content.ReadAsStringAsync().Result;
                var obj = JsonConvert.DeserializeObject<List<ManagerDTO>>(json);
                if (obj != null)
                {
                    mngobj = obj;
                }
            }

            ViewBag.managerdata = new SelectList(mngobj,"mid","mname");
            return View();
        }

        [HttpPost]
        public IActionResult AddEmp(EmpDTO dto)
        {
            string eurl = "http://localhost:5136/api/Employee/AddE";
            var json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage res = client.PostAsync(eurl, content).Result;
            if(res.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return View();
            }
        }

        public IActionResult EditEmp(int id)
        {
            //Fetching Employees
            string eurl = $"http://localhost:5136/api/Employee/GetEmpById/{id}";
            var empobj = new EmpDTO();

            HttpResponseMessage res = client.GetAsync(eurl).Result;
            if (res.IsSuccessStatusCode)
            {
                var json = res.Content.ReadAsStringAsync().Result;
                var obj = JsonConvert.DeserializeObject<EmpDTO>(json);
                if (obj != null)
                {
                    empobj = obj;
                }
            }

            //Fetching Managers
            string murl = "http://localhost:5136/api/Manager/FetchM";
            var mngobj = new List<ManagerDTO>();

            HttpResponseMessage res2 = client.GetAsync(murl).Result;
            if (res2.IsSuccessStatusCode)
            {
                var json = res2.Content.ReadAsStringAsync().Result;
                var obj = JsonConvert.DeserializeObject<List<ManagerDTO>>(json);
                if (obj != null)
                {
                    mngobj = obj;
                }
            }

            ViewBag.managerdata = new SelectList(mngobj, "mid", "mname");
            return View(empobj);
        }

        [HttpPost]
        public IActionResult EditEmp(EmpDTO dto)
        {
            string eurl = "http://localhost:5136/api/Employee/UpdEmp";
            var json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage res = client.PutAsync(eurl, content).Result;
            if (res.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return View();
            }
        }
    }
}
