using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Windows;
using System.Windows.Media;
using Catalogo.Componentes;
using MySql.Data.MySqlClient;

namespace Home_Practica1_FAAA
{
    public partial class MainWindow : Window
    {
        private List<CarritoEventArgs> carrito = new List<CarritoEventArgs>();
        private List<TarjetaJuego> tarjetasCargadas = new List<TarjetaJuego>();

        // Componentes de Interfaz Natural por Voz
        private SpeechRecognitionEngine reconocedor;
        private SpeechSynthesizer sintetizador;
        private bool vozActiva = false;

        public MainWindow()
        {
            InitializeComponent();
            CargarCatalogoDesdeMySQL();
            InicializarVoz();
        }

        public MainWindow(string usuario) : this()
        {
            txtBienvenida.Text = $"Bienvenido, {usuario}";
        }

        // Carga los juegos de MySQL y crea un componente TarjetaJuego por cada uno
        private void CargarCatalogoDesdeMySQL()
        {
            panelCatalogo.Children.Clear();
            tarjetasCargadas.Clear();
            MySqlConnection conexion = null;

            try
            {
                conexion = DatabaseHelper.ObtenerConexion();
                string query = "SELECT id, titulo, plataforma, precio, imagen FROM Juegos";
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    TarjetaJuego tarjeta = new TarjetaJuego
                    {
                        JuegoId = reader.GetInt32("id"),
                        Titulo = reader.GetString("titulo"),
                        Plataforma = reader.GetString("plataforma"),
                        Precio = reader.GetDecimal("precio"),
                        RutaImagen = reader.GetString("imagen")
                    };

                    // Suscripción al evento propio del componente
                    tarjeta.AgregadoAlCarrito += Tarjeta_AgregadoAlCarrito;

                    panelCatalogo.Children.Add(tarjeta);
                    tarjetasCargadas.Add(tarjeta);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el catálogo: {ex.Message}", "Error BD", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                DatabaseHelper.CerrarConexion(conexion);
            }
        }

        // Manejador del evento AgregadoAlCarrito
        private void Tarjeta_AgregadoAlCarrito(object sender, CarritoEventArgs e)
        {
            carrito.Add(e);
            ActualizarResumenCarrito();
        }

        private void ActualizarResumenCarrito()
        {
            int cantidad = carrito.Count;
            decimal total = carrito.Sum(x => x.Precio);
            btnVerCarrito.Content = $"🛒 Carrito ({cantidad}) - {total:F2} €";
        }

        private void btnVerCarrito_Click(object sender, RoutedEventArgs e)
        {
            CarritoWindow ventanaCarrito = new CarritoWindow(carrito);
            ventanaCarrito.Owner = this;
            ventanaCarrito.ShowDialog();
            ActualizarResumenCarrito();
        }

        // --- INTERFAZ NATURAL POR VOZ (System.Speech) ---
        private void InicializarVoz()
        {
            try
            {
                sintetizador = new SpeechSynthesizer();
                sintetizador.SetOutputToDefaultAudioDevice();

                // Usa el reconocedor instalado en Windows (español o cultura por defecto)
                reconocedor = new SpeechRecognitionEngine(CultureInfo.CurrentCulture);

                Choices comandos = new Choices();
                comandos.Add(new string[] { "añadir primero", "añadir segundo", "ver carrito", "vaciar carrito" });

                GrammarBuilder gb = new GrammarBuilder();
                gb.Culture = CultureInfo.CurrentCulture;
                gb.Append(comandos);

                Grammar gramatica = new Grammar(gb);
                reconocedor.LoadGrammar(gramatica);
                reconocedor.SpeechRecognized += Reconocedor_SpeechRecognized;
                reconocedor.SpeechRecognitionRejected += Reconocedor_SpeechRecognitionRejected;
                reconocedor.SetInputToDefaultAudioDevice();
            }
            catch
            {
                btnVoz.IsEnabled = false;
                btnVoz.Content = "🎤 Sin micrófono";
            }
        }

        private void btnVoz_Click(object sender, RoutedEventArgs e)
        {
            if (reconocedor == null) return;

            if (!vozActiva)
            {
                reconocedor.RecognizeAsync(RecognizeMode.Multiple);
                vozActiva = true;
                btnVoz.Content = "🎤 Voz: ON (Escuchando)";
                btnVoz.Background = new SolidColorBrush(Colors.ForestGreen);
                sintetizador.SpeakAsync("Control por voz activado");
            }
            else
            {
                reconocedor.RecognizeAsyncStop();
                vozActiva = false;
                btnVoz.Content = "🎤 Voz: OFF";
                btnVoz.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2F3A"));
            }
        }

        private void Reconocedor_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result.Confidence < 0.6f) return;

            string orden = e.Result.Text.ToLower();

            switch (orden)
            {
                case "añadir primero":
                    if (tarjetasCargadas.Count > 0)
                    {
                        var j1 = tarjetasCargadas[0];
                        carrito.Add(new CarritoEventArgs(j1.JuegoId, j1.Titulo, j1.Plataforma, j1.Precio));
                        ActualizarResumenCarrito();
                        sintetizador.SpeakAsync($"{j1.Titulo} añadido al carrito");
                    }
                    break;

                case "añadir segundo":
                    if (tarjetasCargadas.Count > 1)
                    {
                        var j2 = tarjetasCargadas[1];
                        carrito.Add(new CarritoEventArgs(j2.JuegoId, j2.Titulo, j2.Plataforma, j2.Precio));
                        ActualizarResumenCarrito();
                        sintetizador.SpeakAsync($"{j2.Titulo} añadido al carrito");
                    }
                    break;

                case "ver carrito":
                    sintetizador.SpeakAsync("Abriendo carrito");
                    btnVerCarrito_Click(null, null);
                    break;

                case "vaciar carrito":
                    carrito.Clear();
                    ActualizarResumenCarrito();
                    sintetizador.SpeakAsync("Carrito vaciado");
                    break;
            }
        }

        private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            DetenerVoz();
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            DetenerVoz();
        }

        private void DetenerVoz()
        {
            if (reconocedor != null && vozActiva)
            {
                reconocedor.RecognizeAsyncStop();
                vozActiva = false;
            }
        }
        private void Reconocedor_SpeechRecognitionRejected(object sender, SpeechRecognitionRejectedEventArgs e)
        {
            sintetizador.SpeakAsync("Interacción no reconocida");
            MessageBox.Show("Interacción no reconocida", "Control por Voz", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}