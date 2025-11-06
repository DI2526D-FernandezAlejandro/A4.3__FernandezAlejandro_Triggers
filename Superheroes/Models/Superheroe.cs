using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Superheroes.Models
{
    public partial class Superheroe : ObservableObject
    {
        [ObservableProperty]
        private string nombre;

        [ObservableProperty]
        private string imagenSource;

        [ObservableProperty]
        private bool heroe;

        [ObservableProperty]
        private bool vengador;

        [ObservableProperty]
        private bool xmen;

        public Superheroe(string nombre, string imagenSource, bool heroe, bool xmen, bool vengador)
        {
            Nombre = nombre;
            ImagenSource = imagenSource;
            Heroe = heroe;
            Xmen = xmen;
            Vengador = vengador;
        }
    }
}
