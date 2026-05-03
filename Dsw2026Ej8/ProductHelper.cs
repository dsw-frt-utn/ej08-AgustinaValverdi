using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public partial class ProductHelper
    {
        public string ObtenerEtiquetaProducto(long _code, string _description, decimal _price) { 
        return $"Codigo: {_code} {_description} {PrecioPesos(_price)}";}
    }
}
