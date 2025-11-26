using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AppWpfLogin2P2C
{
    /// <summary>
    /// Lógica de interacción para WinBegin.xaml
    /// </summary>
    public partial class WinBegin : Window
    {
        public ObservableCollection<Estudiante> ListaEstudiantes { get; set; }
        public Estudiante estudianteSel { get; set; }

        public WinBegin()
        {
            InitializeComponent();

            estudianteSel = new Estudiante();

            ListaEstudiantes = new ObservableCollection<Estudiante>
        {
            new Estudiante("Juan Pérez", 1001),
            new Estudiante("María López", 1002),
            new Estudiante("Carlos Torres", 1003),
            new Estudiante("Ana Rocha", 1004)
        };

            DataContext = this;

            lstBEstudiantes.ItemsSource = ListaEstudiantes;
        }

        private void btnAgregar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNomEst.Text;
            int codigo = int.Parse(txtCodEst.Text);

            if (codigo > 0 && nombre != "")
            {
                ListaEstudiantes.Add(new Estudiante(nombre, codigo));
                txtNomEst.Clear();
                txtCodEst.Clear();
            }
            else
            {
                MessageBox.Show("Error en el ingreso de datos!!");
            }
        }

        private void lstBEstudiantes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (estudianteSel != null)
            {
                txtNomEst.Text = estudianteSel.Nombre;
                txtCodEst.Text = estudianteSel.Codigo.ToString();
            }
        }

        private void btnBorrar_Click(object sender, RoutedEventArgs e)
        {
            ListaEstudiantes.Remove(estudianteSel);
            txtNomEst.Clear();
            txtCodEst.Clear();
        }
    }
}
