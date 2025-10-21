namespace eShop.Basket.API.Model;

public class BasketItem : IValidatableObject
{
    public string Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal OldUnitPrice { get; set; }
    public int Quantity { get; set; }
    public string PictureUrl { get; set; }

    /// <summary>
    /// Validates the current basket item instance and returns any validation errors.
    /// </summary>
    /// <param name="validationContext">Provides contextual information about the validation operation.</param>
    /// <returns>
    /// An <see cref="IEnumerable{ValidationResult}"/> containing validation failures. If the item is valid, the collection will be empty.
    /// In this implementation, a <see cref="ValidationResult"/> is returned when <c>Quantity</c> is less than 1; the returned result includes the member name "Quantity".
    /// </returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var results = new List<ValidationResult>();

        if (Quantity < 1)
        {
            results.Add(new ValidationResult("Invalid number of units", new[] { "Quantity" }));
        }

        return results;
    }
}
