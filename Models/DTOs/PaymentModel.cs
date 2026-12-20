using System.ComponentModel.DataAnnotations;

namespace BookShoppingCartMvcUI.Models.DTOs;

// card data is only checked, never saved
public class PaymentModel
{
    public int OrderId { get; set; }
    public double Amount { get; set; }

    [Required]
    [MaxLength(30)]
    [Display(Name = "Card holder")]
    public string? CardHolder { get; set; }

    [Required]
    [Display(Name = "Card number")]
    public string? CardNumber { get; set; }

    [Required]
    [RegularExpression(@"^(0[1-9]|1[0-2])/\d{2}$", ErrorMessage = "Use the MM/YY format.")]
    [Display(Name = "Expiry date")]
    public string? Expiry { get; set; }

    [Required]
    [RegularExpression(@"^\d{3}$", ErrorMessage = "The CVV has 3 digits.")]
    [Display(Name = "CVV")]
    public string? Cvv { get; set; }
}
