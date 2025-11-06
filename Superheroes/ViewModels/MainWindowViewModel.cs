using CommunityToolkit.Mvvm.ComponentModel;
using Superheroes.Models;
using Superheroes.Services;
using System.Collections.Generic;

namespace Superheroes.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        [ObservableProperty]
        private List<Superheroe> superheroes;

        [ObservableProperty]
        private int index;

        [ObservableProperty]
        private Superheroe selectedSuperheroe;

        
        public int DisplayIndex => Index + 1;

        public MainWindowViewModel()
        {
            Superheroes = DataService.GetSamples();
            Index = 0;
            SelectedSuperheroe = Superheroes[Index];
        }

       
        partial void OnIndexChanged(int value)
        {
            OnPropertyChanged(nameof(DisplayIndex));
        }

        public void NextHero()
        {
            Index = (Index + 1) % Superheroes.Count;
            SelectedSuperheroe = Superheroes[Index];
        }

        public void PrevHero()
        {
            Index = (Index - 1 + Superheroes.Count) % Superheroes.Count;
            SelectedSuperheroe = Superheroes[Index];
        }
    }
}
