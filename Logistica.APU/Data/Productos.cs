using System;
using System.Collections.Generic;

namespace Logistica.APU.Data;

public partial class Productos
{
    public int ProductoId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public int Stock { get; set; }
}
