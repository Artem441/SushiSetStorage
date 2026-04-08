using System.Runtime.InteropServices.JavaScript;
using Belchikov_453501.Application.SushiUseCases.Commands.Requests;
using Belchikov_453501.Application.SushiUseCases.Queries.Requests;

namespace Belchikov_453501.UI.ViewModels;
using Belchikov_453501.Application.SushiUseCases.Commands;
using Belchikov_453501.Application.SushiUseCases.Queries;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;

[QueryProperty(nameof(SetId),"SetId")]
public partial class AddEditSetViewModel : ObservableObject
{
    private readonly IMediator _mediator;

    public AddEditSetViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [ObservableProperty] private int _setId;
    partial void OnSetIdChanged(int value)
    {
        if (value > 0) return;
            
    }

    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private int _price;
    [ObservableProperty] private DateTime _creationDate = DateTime.Today;

    public bool IsEditMode => SetId > 0;
    public string Title => IsEditMode ? "Редактировать набор" : "Добавить набор";

    private async Task LoadSetAsync(int id)
    {
        var set = await _mediator.Send(new GetSetInfoByIdRequest(id));
        if (set is null) return;
        Name = set.Name;
        Price = set.Price;
        CreationDate = set.CreationDate;
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(Name)) return;
        if (IsEditMode)
            await _mediator.Send(new UpdateSetRequest(Name, Price, CreationDate, SetId));
        else
            await _mediator.Send(new CreateSetRequest(Name, Price, CreationDate));

        await Shell.Current.GoToAsync("..");
    }
    
}