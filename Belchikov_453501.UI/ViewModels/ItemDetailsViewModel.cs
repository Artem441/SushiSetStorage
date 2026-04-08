using System.Collections.ObjectModel;
using Belchikov_453501.Domain.Abstractions;
using CommunityToolkit.Mvvm.ComponentModel;
using Belchikov_453501.FileAccess.Services;
using Belchikov_453501.Application.SushiUseCases;
using Belchikov_453501.Application.SushiUseCases.Commands.Requests;
using Belchikov_453501.Application.SushiUseCases.Queries.Requests;
using Belchikov_453501.UI.Pages;
using CommunityToolkit.Mvvm.Input;

namespace Belchikov_453501.UI.ViewModels;

[QueryProperty(nameof(Item),"Item")]
public partial  class ItemDetailsViewModel : ObservableObject
{
    private readonly IMediator _mediator;
    
    private readonly IImageService _imageService;
    public ItemDetailsViewModel(IMediator mediator,IImageService imageService)
    {
        _imageService = imageService;
        _mediator = mediator;
        _name = string.Empty;
    }

    partial void OnItemChanged(SushiSetItem? value)
    {
        if (value is not null)
        {
            Name = value.SushiType.Name;
            Calorie = value.SushiType.Calorie;
            Diet = value.SushiType.Diet;
            Amount = value.Amount;
        }
    }

    public async Task RefreshAsync()
    {
        if (Item is null) return;
        Item = await _mediator.Send(new GetItemInfoByIdRequest(Item.Id));
        if (Item is null) return;
        Name = Item.SushiType.Name;
        Calorie = Item.SushiType.Calorie;
        Diet = Item.SushiType.Diet;
        Amount = Item.Amount;
    }
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ImagePath))]
    private SushiSetItem? _item;

    [ObservableProperty] private string _name;
    [ObservableProperty] private double _calorie;
    [ObservableProperty] private bool _diet;
    [ObservableProperty] private int _amount;

    public ObservableCollection<SushiSet> AllSets { get; set; } = [];

    [ObservableProperty] private SushiSet? _selectedTargetSet;
    
    // добавил для наборов в перемещении из 1 в другой
    private int _lastSelectedSetId;

    partial void OnSelectedTargetSetChanged(SushiSet? value)
    {
        if (value is not null)
            _lastSelectedSetId = value.Id;
    }

    public string ImagePath => Item is not null && _imageService.ImageExists(Item.Id)
        ? _imageService.GetImagePath(Item.Id)
        : "placeholder.jpg";

    [RelayCommand]
    private async Task EditItem()
    {
        if (Item is null) return;
        IDictionary<string, object> dictionary = new Dictionary<string, object>
        {
            { "ItemId", Item.Id }
        };
        await Shell.Current.GoToAsync(nameof(AddEditItemPage), dictionary);
    }

    [RelayCommand]
    private async Task DeleteItem()
    {
        if (Item is null) return;
        bool confirm = await Shell.Current.DisplayAlertAsync("Удаление",
            $"Удалить {Item.SushiType.Name}?",
            "да",
            "нет");
        if (!confirm) return;
        await _mediator.Send(new DeleteItemRequest(Item.Id));
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task PickImage()
    {
        if (Item is null) return;

        
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Выберите изображения",
            FileTypes=FilePickerFileType.Images
        });
        if (result is null) return;
        
        await using var stream = await result.OpenReadAsync();
        await _imageService.SaveImageAsync(Item.Id, stream);
        
        OnPropertyChanged(nameof(ImagePath));
    }

    [RelayCommand]
    private async Task LoadSets()
    {
        var sets = await _mediator.Send(new GetAllSetsRequest());
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            AllSets.Clear();
            foreach(var s in sets) AllSets.Add(s);
            
            // Восстанавливаем выбранный набор если он был выбран ранее
            if (_lastSelectedSetId > 0)
            {
                SelectedTargetSet = AllSets.FirstOrDefault(s => s.Id == _lastSelectedSetId);
            }
        });
    }

    public async Task LoadSetsAsync()
    {
        await LoadSets();
    }

    [RelayCommand]
    private async Task MoveToSet()
    {
        if (Item is null || SelectedTargetSet is null) return;
        await _mediator.Send(new MoveItemToSetCommand(Item.Id, SelectedTargetSet.Id));
        await Shell.Current.DisplayAlertAsync("Готово", "Элемент перемещён", "Ok");
        await Shell.Current.GoToAsync("..");
    }


}