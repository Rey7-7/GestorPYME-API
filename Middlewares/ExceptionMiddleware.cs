namespace InventoryApi.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        //1. El constructor inyecta el siguiente paso en el pipeline (_next) y un sistema para imprimir en terminal (_logger)
        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // 2. Este método envuelve toda la API en un solo try-catch maestro
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // La peticion pasa a controladores
                await _next(context);
            }
            catch (Exception ex)
            {
                // Si algo sale mal en un controlador, cae en este catch
                _logger.LogError($"Algo salió muy mal: {ex.Message}");
                await HandleExceptionAsync(context);
            }
        }

        // 3. Empaqueta el error en este metodo para la entrega posterior al usuario
        private async Task HandleExceptionAsync(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = 500; // Error Interno del Servidor

            var respuesta = new ErrorDetails
            {
                StatusCode = context.Response.StatusCode,
                Message = "Ocurrió un error inesperado en el servidor. Estamos trabajando en ello."
            };

            await context.Response.WriteAsJsonAsync(respuesta);
        }


    }
}