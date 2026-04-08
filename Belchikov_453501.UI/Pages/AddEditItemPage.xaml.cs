using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Belchikov_453501.UI.ViewModels;

namespace Belchikov_453501.UI.Pages;

public partial class AddEditItemPage : ContentPage
{
    public AddEditItemPage(AddEditItemViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}