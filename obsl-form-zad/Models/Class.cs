using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Tasks.Deployment.Bootstrapper;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.ComponentModel.DataAnnotations;

namespace obsl_form_zad.Models
{
    public class User
    {
        public int Id { get; set; }
        [MinLength(2)]
        public string Imie { get; set; }
        [MinLength(2)]
        public string Nazwisko { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [MinLength(8)]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$", ErrorMessage = "Hasło musi zawierać co najmniej jedną cyfrę, jedną dużą literę i jedną małą literę.")]
        public string Haslo { get; set; }
        [MinLength(8)]
        [DataType(DataType.Password)]
        [Compare(nameof(Haslo))]
        [Display(Name = "Potwierdź hasło")]
        public string PotwHaslo { get; set; }
        [Phone]
        public string Telefon { get; set; }
        [Range(11, 80)]
        public int Wiek { get; set; }
        public enum Miasta { Krakow = 0, Warszawa = 1, Gdansk = 2, Wroclaw = 3, Lublin = 4 }
        public Miasta Miasto { get; set; }

    }
}
