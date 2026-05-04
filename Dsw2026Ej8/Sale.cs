using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Sale
    {
        protected decimal Amount;
        public virtual decimal CalculateTotal() {
            return Amount;
        }
    }
}
