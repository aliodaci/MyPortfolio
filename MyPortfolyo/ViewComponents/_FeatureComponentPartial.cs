using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;

namespace MyPortfolio.ViewComponents
{
    public class _FeatureComponentPartial:ViewComponent
    {
        PortfolioContext _context=new PortfolioContext();

        public IViewComponentResult Invoke()
        {
            var values=_context.Features.ToList();
            return View(values);
        }
    }
}
