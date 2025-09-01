using System;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Models.ViewModel;

public class RecoveryPasswordViewModel
{
     
     [Required]
     public string Email { get; set; }
}
