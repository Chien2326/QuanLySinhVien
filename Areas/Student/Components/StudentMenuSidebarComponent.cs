using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Areas.Student.Components
{
    [ViewComponent(Name = "StudentMenuSidebar")]
    public class StudentMenuSidebarComponent : ViewComponent
    {
        private readonly DataContext _context;
        public StudentMenuSidebarComponent(DataContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var mnlist = (from mn in _context.MenuSidebars
                          where (mn.IsActive == true && mn.AreaName == "Student")
                          select mn).ToList();
            return await Task.FromResult((IViewComponentResult)View("Default", mnlist));
        }
    }
}