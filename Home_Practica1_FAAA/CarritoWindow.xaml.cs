using Catalogo.Componentes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Home_Practica1_FAAA
{
    public partial class CarritoWindow : Window
    {
        private List<CarritoEventArgs> _itemsCarrito;

        public CarritoWindow(List<CarritoEventArgs> items)
        {
            InitializeComponent();
            _itemsCarrito = items;
            ActualizarVista();
        }

        private void ActualizarVista()
        {
            lstCarrito.ItemsSource = null;
            lstCarrito.ItemsSource = _itemsCarrito;
            decimal total = _itemsCarrito.Sum(j => j.Precio);
            txtTotal.Text = $"{total:F2} €";
        }

        private void btnQuitar_Click(object sender, RoutedEventArgs e)
        {
            if (lstCarrito.SelectedItem is CarritoEventArgs seleccionado)
            {
                _itemsCarrito.Remove(seleccionado);
                ActualizarVista();
            }
            else
            {
                MessageBox.Show("Selecciona un juego de la lista para quitarlo.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnVaciar_Click(object sender, RoutedEventArgs e)
        {
            _itemsCarrito.Clear();
            ActualizarVista();
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}