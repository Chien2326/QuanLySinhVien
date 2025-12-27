using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Areas.Admin.Components
{
    [ViewComponent(Name = "AdminMenuSidebar")]
    public class AdminMenuSidebarComponent : ViewComponent
    {
        private readonly DataContext _context;
        public AdminMenuSidebarComponent(DataContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var mnList = (from mn in _context.MenuSidebars
                          where (mn.IsActive == true && mn.AreaName=="Admin")
                          select mn).ToList();
            return await Task.FromResult((IViewComponentResult)View("Default", mnList));
        }
    }
}