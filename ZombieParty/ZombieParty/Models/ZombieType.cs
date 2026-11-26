using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ZombieParty.Models
{
    public class ZombieType
    {
        public int Id { get; set; }
        [DisplayName("TypeName")]
        [StringLength(25, MinimumLength = 5)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Fill")]
        public string TypeName { get; set; }
        [Display(Name ="Point")]
        [Range(2, 5, ErrorMessage = "RangeValidation")]
        public int Point { get; set; }
        [Display(Name ="Zombie")]
        [ValidateNever]
        public virtual List<Zombie>? Zombies { get; set; }
    }
}
