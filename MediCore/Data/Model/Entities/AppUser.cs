using Microsoft.AspNetCore.Identity;
namespace MediCore.Data.Model.Entities
{
    public class AppUser : IdentityUser
    {
        public Manager Manager { get; set; }
        public Doctor Doctor { get; set; }
        public It ITStaff { get; set; }
        public Patient Patient { get; set; }
        public Receptionist Receptionist { get; set; }
    }
}
