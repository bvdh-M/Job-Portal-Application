using ElevateWorkForceSolutions.Models;

namespace ElevateWorkForceSolutions.ViewModels
{
    public class UserManagementViewModel
    {
        public ApplicationUser User { get; set; } = new();
        public List<string> Roles { get; set; } = new();
    }
}