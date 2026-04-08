using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Belchikov_453501.UI.ViewModels;

namespace Belchikov_453501.UI.Pages;

public partial class ItemDetailsContentPage : ContentPage
{
    private readonly ItemDetailsViewModel _vm;
    public ItemDetailsContentPage(ItemDetailsViewModel viewModel)
    {
        BindingContext = viewModel;
        _vm = viewModel;
        InitializeComponent();
        
    }

    protected override async  void OnAppearing()
    {
        base.OnAppearing();
        await _vm.RefreshAsync();
        await _vm.LoadSetsAsync();
    }
}