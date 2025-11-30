using Microsoft.AspNetCore.Mvc;

namespace CinemaAdmin.Areas.Admin
{
    public class AdminAreaAttribute : AreaAttribute
    {
        public AdminAreaAttribute() : base("Admin") { }
    }
}
