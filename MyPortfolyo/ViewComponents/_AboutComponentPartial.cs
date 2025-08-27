using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;

namespace MyPortfolio.ViewComponents
{
    public class _AboutComponentPartial:ViewComponent
    {
        PortfolioContext _context=new PortfolioContext();
        public IViewComponentResult Invoke()
        {
            ViewBag.aboutTitle=_context.Abouts.Select(x=>x.Title).FirstOrDefault();
            ViewBag.aboutSubDescription=_context.Abouts.Select(x=>x.SubDescription).FirstOrDefault();
            ViewBag.aboutDetails=_context.Abouts.Select(x=>x.Details).FirstOrDefault();
            return View();
        }
    }
}
