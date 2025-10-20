using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.EntityFrameworkCore;
using SenacLojas.Data;
using SenacLojas.Migrations;
using SenacLojas.Models;
using SenacLojas.Models.ViewModel;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace SenacLojas.Controllers
{
    public class SellersController : Controller
    {
        public readonly SenacLojasContext _context;

        public SellersController(SenacLojasContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Seller> sellers = _context.Seller.ToList();
            // filtrar os vendedores que ganham menos de 10k

            /*var workers = sellers.Where(s => s.Salary < 10000);
            return View(workers);*/

            /*var sellersAscNameSalary = sellers.OrderBy(s => s.Name).ThenBy( s =>s.Salary);
            return View(sellersAscNameSalary);*/

            var sellersByDepartment = sellers.Where(s => s.Department.Name == "Eletrônico").ToList();
        }

        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Seller seller = _context.Seller
                                .Include("Department")
                                .FirstOrDefault(sr => sr.Id == id);

            if (seller == null)
            {
                return NotFound();
            }

            return View(seller);
        }

        public IActionResult Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            Seller seller = _context.Seller
                            .Include("Department")
                            .FirstOrDefault(sr => sr.Id == id);
            if (seller == null)
            {
                return NotFound();
            }
            return View(seller);
        }
        [HttpPost]
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            Seller seller = _context.Seller
                            .FirstOrDefault(sr => sr.Id == id);
            if (seller == null)
            {
                return NotFound();
            }
            _context.Remove(seller);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            var ViewModel = new SellerFormViewModel();
          //  ViewModel.Departments = _context.Departments.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Seller seller)

        { if (seller == null)
            {
                return NotFound();
            }
/*            seller.Department = _context.Department.First();
*/            /*seller.Department = seller.Departments.Id;*/
            _context.Add(seller);
            _context.SaveChanges();
            //  _context.Seller.Add(seller);
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var seller = _context.Seller.First(sr => sr.Id == id);
             if (seller == null)
            {
                return NotFound();
            }
            SellerFormViewModel viewModel = new SellerFormViewModel();
            viewModel.Seller = seller;
        //    viewModel.Departments = _context.Departments.ToList();
            return View(viewModel);
        }

        public IActionResult Report()
        {
            List<Seller> sellers = _context.Seller.ToList();

            ViewData["FolhaPagamento"] = sellers.Sum(s => s.Salary);


            ViewData["MaiorSalario"] = sellers.Max(s => s.Salary);

            return View();

        }





    }
}