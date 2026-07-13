using FluentValidation;
using InventoryApi.DTOs;

namespace InventoryApi.Validators
{
    // Heredamos de AbstractValidator y le decimos qué clase va a vigilar
    public class ProductoCreateDTOValidator : AbstractValidator<ProductoCreateDTO>
    {
        public ProductoCreateDTOValidator()
        {
            // Regla 1: El nombre no puede estar vacío
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre del producto es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.");

            // Regla 2: El precio debe ser mayor a cero (reemplaza tu if)
            RuleFor(x => x.Precio)
                .GreaterThan(0).WithMessage("El precio debe ser mayor a cero.");

            // Regla 3: El stock no puede ser negativo (reemplaza tu if)
            RuleFor(x => x.CantidadEnStock)
                .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser un número negativo.");
        }
    }
}