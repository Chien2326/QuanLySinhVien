using QuanLySinhVien.Areas.Admin.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.Models
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }
        public DbSet<tblMenu> Menus { get; set; }
        public DbSet<tblMenuSidebar> MenuSidebars { get; set; }
        public DbSet<tblFaculty> Faculties { get; set; }
        public DbSet<tblClass> Classes { get; set; }
        public DbSet<tblLecturer> Lecturers { get; set; }
        public DbSet<tblMajor> Majors { get; set; }
        public DbSet<tblStudent> Students { get; set; }
        public DbSet<tblDepartment> Departments { get; set; }
        public DbSet<tblCourse> Courses { get; set; }
        public DbSet<tblCourseClass> CourseClasses { get; set; }
        public DbSet<tblCourseRegistration> CourseRegistrations { get; set; }
        public DbSet<tblEnrollment> Enrollments { get; set; }
        public DbSet<tblSession> Sessions { get; set; }
        public DbSet<tblAttendance> Attendances { get; set; }
        public DbSet<tblScore> Scores {get; set;}

        public DbSet<viewAttendanceDetail> viewAttendanceDetails { get; set; }
        public DbSet<vwTop5MajorByStudentCount> vwTop5MajorByStudentCounts { get; set; }
        public DbSet<vwRecent7YearAdmissions> vwRecent7YearAdmissionses { get; set; }
        public DbSet<tblAccount> Accounts { get; set; }


    }
}