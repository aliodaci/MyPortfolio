using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;
using MyPortfolio.DAL.Entities;

namespace MyPortfolio.Controllers
{
    public class ExperienceController : Controller
    {
        PortfolioContext context=new PortfolioContext();
        public IActionResult ExperienceList()
        {
            var values=context.Experiences.ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateExperience()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateExperience(Experience experience)
        {
            context.Experiences.Add(experience);
            context.SaveChanges();
            return RedirectToAction("ExperienceList");
        }

        public IActionResult DeleteExperience(int id)
        {
            var deleteFind = context.Experiences.Find(id);
            if (deleteFind != null)
            {
                context.Experiences.Remove(deleteFind);
                context.SaveChanges();
                return RedirectToAction("ExperienceList");
            }
            else
            {
                return View();
            }
        }
        [HttpGet]
        public IActionResult UpdateExperience(int id)
        {
            var updater = context.Experiences.Find(id);
            return View(updater);
        }
        [HttpPost]
        public IActionResult UpdateExperience(Experience experience)
        {
            //güncelleme işlemleri
            context.Experiences.Update(experience);
            context.SaveChanges();
            return RedirectToAction($"{nameof(ExperienceList)}");
        }
    }
}
