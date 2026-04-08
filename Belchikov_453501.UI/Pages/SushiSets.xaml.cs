using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Belchikov_453501.UI.ViewModels;

namespace Belchikov_453501.UI.Pages;

public partial class SushiSets : ContentPage
{
    private readonly SushiSetsViewModel _vm;
    public SushiSets(SushiSetsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _vm = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.RefreshAsync();
    }

    
}