using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Belchikov_453501.UI.ViewModels;

namespace Belchikov_453501.UI.Pages;

public partial class AddEditSetPage : ContentPage
{
    public AddEditSetPage(AddEditSetViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}