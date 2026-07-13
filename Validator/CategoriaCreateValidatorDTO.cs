using FluentValidation;
using InventoryApi.DTOs;

namespace InventoryApi.Validators
{
    // Heredamos de AbstractValidator y le decimos qué clase va a vigilar
    public class CategoriaCreateDTOValidator : AbstractValidator<CategoriaCreateDTO>
    {
        public CategoriaCreateDTOValidator()
        {
            // Regla 1: El nombre no puede estar vacío
            RuleFor(x => x.NombreCategoria)
                .NotEmpty().WithMessage("El nombre de la categoría es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.");
        }
    }
}