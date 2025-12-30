using Customer_enrollment_system.DAL;
using Customer_enrollment_system.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace Customer_enrollment_system.Controllers
{
    public class CustomerController : Controller
    {
        public CustomerDal _CustomerDal = new CustomerDal();

        [HttpGet]
        public async Task<IActionResult> GetCustomer()
        {
            var data = await _CustomerDal.GetCustomerListData();
            return Ok(data);
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        
        [HttpGet]
        public async Task<IActionResult> InsertOrUpdate(int id, string secretKey)
        {
            var customer = await _CustomerDal.GetDataByCustomerId(id, secretKey);
            if (customer.Name == null && id>0)
            {
                TempData["Message"] = "Wrong Key or Data Not Found";
                return RedirectToAction("Index");
            }            
            return View(customer);
        }

        [HttpPost]
        public async Task<IActionResult> InsertOrUpdate([FromBody] CustomerModels model)
        {
            if (model.CustomerId > 0)
            {
                await _CustomerDal.UpdateCustomer(model);
            }
            else
            {
                await _CustomerDal.InsertCustomer(model);
            }
            return RedirectToAction("Index");
        } 
        [HttpGet]
        public async Task<PartialViewResult> GetPopUp(int Id)
        {
            ViewBag.Id = Id;
            return PartialView("_PopUp");
        } 
        [HttpDelete]
        public async Task<IActionResult> DeleteCustomer(int customerId)
        {
            await _CustomerDal.DeleteCustomerById(customerId);
            return Ok();
        } 
    }
}