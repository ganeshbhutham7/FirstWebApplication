using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FirstWebApplication.DAL;
using FirstWebApplication.Models;

namespace FirstWebApplication.Controllers
{
    public class ProductController : Controller
    {
        ProductContext context = null;
        public ProductController() 
        {
            context= new ProductContext();
        }
        public ActionResult EnterNewProduct()
        { 
            Product p=new Product();
            return View(p);
        }
        public ActionResult SaveProduct(Product x) 
        {
            if (ModelState.IsValid)
            {
                context.Products.Add(x);
                context.SaveChanges();
                List<Product>plist= context.Products.ToList();
                return View("Productslist",plist);
            }
            else
            {
                return View("EnterNewProduct",x);
            }
               
        }
    }
}