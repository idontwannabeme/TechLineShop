using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Reflection;
using TechLineShop.Models;

namespace TechLineShop.Controllers
{
    public class HomeController : Controller
    {
        [Route("")]
        [Route("Home")]
        [Route("Home/Index")]
        public IActionResult Index()
        {
            var products = Models.DataStore.Products;
            return View(products);
        }

        [Route("Home/Product/{id:int}")]
        public IActionResult Product(int id)
        {
            var product = Models.DataStore.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [Route("Home/Cart")]
        public IActionResult Cart()
        {
            return View(Models.DataStore.Cart);
        }

        [HttpPost]
        [Route("Home/AddToCart")]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            var product = Models.DataStore.Products.FirstOrDefault(p => p.Id == productId);
            if (product != null && product.StockQuantity >= quantity)
            {
                var cartItem = Models.DataStore.Cart.FirstOrDefault(item => item.ProductId == productId);
                if (cartItem != null)
                {
                    cartItem.Quantity += quantity;
                }
                else
                {
                    Models.DataStore.Cart.Add(new Models.OrderItem
                    {
                        ProductId = productId,
                        ProductName = product.Name,
                        Quantity = quantity,
                        Price = product.Price
                    });
                }

                product.StockQuantity -= quantity;
            }

            return RedirectToAction("Cart");
        }

        [HttpPost]
        [Route("Home/RemoveFromCart")]
        public IActionResult RemoveFromCart(int productId)
        {
            var cartItem = Models.DataStore.Cart.FirstOrDefault(item => item.ProductId == productId);
            if (cartItem != null)
            {
                var product = Models.DataStore.Products.FirstOrDefault(p => p.Id == productId);
                if (product != null)
                {
                    product.StockQuantity += cartItem.Quantity;
                }
                Models.DataStore.Cart.Remove(cartItem);
            }

            return RedirectToAction("Cart");
        }

        [Route("Home/Checkout")]
        public IActionResult Checkout()
        {
            if (!Models.DataStore.Cart.Any())
                return RedirectToAction("Cart");

            return View();
        }

        [HttpPost]
        [Route("Home/Checkout")]
        public IActionResult Checkout(Models.Order order)
        {
            if (!Models.DataStore.Cart.Any())
                return RedirectToAction("Cart");

            order.OrderDate = System.DateTime.Now;
            order.Items = Models.DataStore.Cart.ToList();
            order.TotalAmount = Models.DataStore.Cart.Sum(item => item.Quantity * item.Price);
            order.Id = Models.DataStore.Orders.Count + 1;

            Models.DataStore.Orders.Add(order);
            Models.DataStore.Cart.Clear();

            return RedirectToAction("OrderConfirmation", new { id = order.Id });
        }

        [Route("Home/OrderConfirmation/{id:int}")]
        public IActionResult OrderConfirmation(int id)
        {
            var order = Models.DataStore.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
                return NotFound();

            return View(order);
        }

        [Route("Home/TrackOrder")]
        public IActionResult TrackOrder()
        {
            return View();
        }

        [HttpPost]
        [Route("Home/TrackOrder")]
        public IActionResult TrackOrder(string email, int orderId)
        {
            var order = Models.DataStore.Orders.FirstOrDefault(o => o.Id == orderId && o.Email == email);
            return View("OrderStatus", order);
        }

        [Route("Home/Privacy")]
        public IActionResult Privacy()
        {
            return View();
        }
    }
}