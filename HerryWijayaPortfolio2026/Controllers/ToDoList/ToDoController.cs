using HerryWijayaPortfolio2026.Data;
using HerryWijayaPortfolio2026.Models.ToDoList;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HerryWijayaPortfolio2026.Controllers.ToDoList
{
    public class ToDoController : Controller
    {
         
        
        public IActionResult Index()
        {
            return View();
        }

         
      
    }


}
