using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using obsl_form_zad.Models;

namespace obsl_form_zad.Controllers
{
    public class HomeController1 : Controller
    {
        private static IList<User> users = new List<User>
        {
             new User(){Id = 1, Imie="admin", Nazwisko="admin", Email="admin@admin.pl",Miasto=0,Haslo="Admin-1234",PotwHaslo="Admin-1234",Telefon="",Wiek=30}
        };

        // GET: HomeController1
        public ActionResult Index()
        {
            return View(users);
        }

        // GET: HomeController1/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: HomeController1/Create
        public ActionResult Create()
        {
            return View();
        }

        public ActionResult Sukces()
        {
            return View();
        }

        // POST: HomeController1/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User newUser)
        {
            try
            {
                if (!ModelState.IsValid || newUser.Haslo!=newUser.PotwHaslo)
                {
                    return View();
                }
                else
                {
                    newUser.Id = users.Count + 1;
                    users.Add(newUser);
                    return RedirectToAction(nameof(Sukces));
                }
            }
            catch
            {
                return View();
            }
        }

        // GET: HomeController1/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: HomeController1/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: HomeController1/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: HomeController1/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
