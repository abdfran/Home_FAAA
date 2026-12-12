using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo.Componentes
{
    public class CarritoEventArgs : EventArgs
    {
        public int JuegoId { get; set; }
        public string Titulo { get; set; }
        public string Plataforma { get; set; }
        public decimal Precio { get; set; }

        public CarritoEventArgs(int id, string titulo, string plataforma, decimal precio)
        {
            JuegoId = id;
            Titulo = titulo;
            Plataforma = plataforma;
            Precio = precio;
        }
    }
}
