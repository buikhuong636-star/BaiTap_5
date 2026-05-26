using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookManager.Data;
using System.Threading.Tasks;

namespace BookManager.ViewComponents
{
    public class TopicMenuViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public TopicMenuViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var topics = await _context.Topics
                .Include(t => t.Books)
                .ToListAsync();
            return View(topics);
        }
    }
}
