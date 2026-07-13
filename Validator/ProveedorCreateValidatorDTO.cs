using FluentValidation;
using InventoryApi.DTOs;

namespace InventoryApi.Validators
{
    // Heredamos de AbstractValidator y le decimos qué clase va a vigilar
    public class ProveedorCreateDTOValidator : AbstractValidator<ProveedorCreateDTO>
    {
        public ProveedorCreateDTOValidator()
        {
            // Regla 1: El nombre no puede estar vacío
            RuleFor(x => x.NombreProveedor)
                .NotEmpty().WithMessage("El nombre de el proveedor es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.");
        }
    }
}