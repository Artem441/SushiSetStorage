using CommunityToolkit.Mvvm.ComponentModel;

namespace Belchikov_453501.UI.ViewModels;

using Belchikov_453501.Application.SushiUseCases.Queries.Requests;
using Belchikov_453501.Application.SushiUseCases.Commands.Requests;
using CommunityToolkit.Mvvm.Input;

[QueryProperty(nameof(SetId), "SetId")]
[QueryProperty(nameof(ItemId), "ItemId")]
public partial class AddEditItemViewModel : ObservableObject
{
    private readonly IMediator _mediator;

    public AddEditItemViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [ObservableProperty] private int _setId;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(Title))]
    private int _itemId;

    partial void OnItemIdChanged(int value)
    {
        if (value > 0)
            MainThread.BeginInvokeOnMainThread(async void () => await LoadItemAsync(value));
    }

    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private int _calorie;
    [ObservableProperty] private bool _diet;
    [ObservableProperty] private int _amount;

    private bool IsEditMode => ItemId > 0;
    public string Title => IsEditMode ? "Редактировать суши" : "Добавить суши";

    private async Task LoadItemAsync(int id)
    {
        var item = await _mediator.Send(new GetItemInfoByIdRequest(id));
        if (item is null) return;
        Name = item.SushiType.Name;
        Calorie = (int)item.SushiType.Calorie;
        Diet = item.SushiType.Diet;
        Amount = item.Amount;
        SetId = item.SushiSetId ?? 0;
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(Name)) return;
        if (IsEditMode)
        {
            await _mediator.Send(new UpdateItemRequest
                (Name, Calorie, Diet, Amount, ItemId));
        }
        else
        {
            await _mediator.Send(new AddSushiSetItemToSetCommand
                (Name, Calorie, Diet, Amount, SetId));
        }

        await Shell.Current.GoToAsync("..");
    }
}