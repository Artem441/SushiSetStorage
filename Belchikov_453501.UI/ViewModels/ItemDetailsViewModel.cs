using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Belchikov_453501.UI.ViewModels;

public class ItemDetailsViewModel : ObservableObject
{
    private readonly IMediator _mediator;

    public ItemDetailsViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    
}