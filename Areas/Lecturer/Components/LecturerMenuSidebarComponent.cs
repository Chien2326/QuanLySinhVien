using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Areas.Lecturer.Components
{
    [ViewComponent(Name = "LecturerMenuSidebar")]
    public class LecturerMenuSidebarComponent : ViewComponent
    {
        private readonly DataContext _context;
        public LecturerMenuSidebarComponent(DataContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var mnlist = (from mn in _context.MenuSidebars
                          where (mn.IsActive == true && mn.AreaName == "Lecturer")
                          select mn).ToList();
            return await Task.FromResult((IViewComponentResult)View("Default", mnlist));
        }
    }
}