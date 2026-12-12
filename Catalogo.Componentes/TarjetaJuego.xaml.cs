using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Catalogo.Componentes
{
    public partial class TarjetaJuego : UserControl
    {
        // Evento propio requerido
        public event EventHandler<CarritoEventArgs> AgregadoAlCarrito;

        private int _juegoId = 0;
        private string _titulo = "Juego Demo";
        private string _plataforma = "PC";
        private decimal _precio = 19.99m;
        private string _rutaImagen = "";

        [Category("Datos del Juego")]
        [Description("Identificador único del juego en la base de datos.")]
        public int JuegoId
        {
            get => _juegoId;
            set => _juegoId = value;
        }

        [Category("Datos del Juego")]
        [Description("Título del videojuego mostrado en la tarjeta.")]
        public string Titulo
        {
            get => _titulo;
            set
            {
                _titulo = value;
                txtTitulo.Text = _titulo;
            }
        }

        [Category("Datos del Juego")]
        [Description("Plataforma o plataformas compatibles.")]
        public string Plataforma
        {
            get => _plataforma;
            set
            {
                _plataforma = value;
                txtPlataforma.Text = _plataforma;
            }
        }

        [Category("Datos del Juego")]
        [Description("Precio de venta en euros.")]
        public decimal Precio
        {
            get => _precio;
            set
            {
                _precio = value;
                txtPrecio.Text = $"{_precio:F2} €";
            }
        }

        [Category("Datos del Juego")]
        [Description("Ruta relativa de la carátula del juego.")]
        public string RutaImagen
        {
            get => _rutaImagen;
            set
            {
                _rutaImagen = value;
                CargarImagen(_rutaImagen);
            }
        }

        public TarjetaJuego()
        {
            InitializeComponent();
            // Aplicar valores por defecto visuales
            txtTitulo.Text = _titulo;
            txtPlataforma.Text = _plataforma;
            txtPrecio.Text = $"{_precio:F2} €";
        }

        private void CargarImagen(string ruta)
        {
            if (string.IsNullOrEmpty(ruta)) return;
            try
            {
                Uri uri = new Uri($"pack://application:,,,/Home_Practica1_FAAA;component/{ruta}", UriKind.Absolute);
                imgCaratula.Source = new BitmapImage(uri);
            }
            catch
            {
                // Si la imagen no existe, deja el fondo oscuro sin romper el diseñador
            }
        }

        private void btnAnadir_Click(object sender, RoutedEventArgs e)
        {
            // Disparar evento pasando los datos del juego
            AgregadoAlCarrito?.Invoke(this, new CarritoEventArgs(JuegoId, Titulo, Plataforma, Precio));
        }
    }
}
