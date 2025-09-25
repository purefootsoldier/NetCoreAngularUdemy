using System.ComponentModel.DataAnnotations;

namespace NetCoreAngularUdemy.Server.Modelos.ViewModels
{
    public class AuthAPI
    {
        [Required]
        public string email { get; set; }

        [Required]
        public string password { get; set; }

    }
}
