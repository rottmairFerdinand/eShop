## BasketItem

This document describes the `BasketItem` class used in the Basket API. It lists the properties and shows a Mermaid class diagram visualizing the class structure and validation behavior.

### Description

`BasketItem` represents a single item in a user's shopping basket. Key responsibilities:

- Hold product metadata (id, name, picture url)
- Hold pricing information (unit price, old unit price)
- Track quantity of the item in the basket
- Provide validation logic (ensures quantity is at least 1)

### Properties

- `Id: string` — unique basket item id
- `ProductId: int` — id of the product
- `ProductName: string` — display name of the product
- `UnitPrice: decimal` — current unit price
- `OldUnitPrice: decimal` — previous unit price (for discounts)
- `Quantity: int` — number of units
- `PictureUrl: string` — image url for the product

### Validation

The `Validate` method (implements `IValidatableObject`) returns a `ValidationResult` if `Quantity < 1`. The returned member name is `Quantity` and the error message is `"Invalid number of units"`.

### Mermaid class diagram

```mermaid
classDiagram
    class BasketItem {
        +string Id
        +int ProductId
        +string ProductName
        +decimal UnitPrice
        +decimal OldUnitPrice
        +int Quantity
        +string PictureUrl
        +IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    }

    %% validation note
    class ValidationNote {
        +string Condition
        +string Message
        +string MemberNames
    }

    BasketItem ..> ValidationNote : "uses for validation\n(Quantity < 1)"

    ValidationNote : Condition = "Quantity < 1"
    ValidationNote : Message = "Invalid number of units"
    ValidationNote : MemberNames = "Quantity"
```

### Usage example (conceptual)

When creating or updating a basket item, call validation (for example via model binding or explicit Validate call). If validation returns errors, surface them to the caller and prevent persisting invalid item quantities.

---

Generated documentation for developer reference.
