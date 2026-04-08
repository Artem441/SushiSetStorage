using System.Collections.Immutable;
using Belchikov_453501.Application.SushiUseCases.Queries.Requests;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using Belchikov_453501.UI.Pages;

namespace Belchikov_453501.UI.ViewModels;

public partial class SushiSetsViewModel(IMediator mediator) : ObservableObject
{
    public ObservableCollection<SushiSetItem> Items { get; set; } = [];
    public ObservableCollection<SushiSet> Sets { get; set; } = [];
    
    private int _lastSelectedSetId;
    
    [ObservableProperty] private SushiSet? _selectedSet;

    [RelayCommand]
    private async Task UpdateSetList() => await GetSets();

    [RelayCommand]
    private async Task ShowDetails(SushiSetItem item) => await GoToDetailsPage(item);

    [RelayCommand]
    private async Task AddSet() =>
        await Shell.Current.GoToAsync(nameof(AddEditSetPage));

    [RelayCommand]
    private async Task AddItem()
    {
        if (SelectedSet is null) return;
        IDictionary<string, object> dictionary = new Dictionary<string, object>()
        {
            { "SetId", SelectedSet.Id }
        };
        await Shell.Current.GoToAsync(nameof(AddEditItemPage), dictionary);
    }

    partial void OnSelectedSetChanged(SushiSet? value)
    {
        if (value is not null)
            _lastSelectedSetId = value.Id;
    }
    

    public async Task RefreshAsync()
    {
        await GetSets();

        if (_lastSelectedSetId > 0)
        {
            SelectedSet = Sets.FirstOrDefault(s => s.Id == _lastSelectedSetId);
            if (SelectedSet is not null) await GetItems();
        }
    }

    private async Task GoToDetailsPage(SushiSetItem item)
    {
        try
        {
            IDictionary<string, object> dictionary = new Dictionary<string, object>
            {
                { "Item", item }
            };
            await Shell.Current.GoToAsync(nameof(ItemDetailsContentPage), dictionary);
        }
        catch (Exception e)
        {
            await Shell.Current.DisplayAlertAsync("Ошибка", e.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task UpdateMembersList() => await GetItems();
    


    private async Task GetSets()
    {
        var sets = await mediator.Send(new GetAllSetsRequest());
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            Sets.Clear();
            foreach (var set in sets)
            {
                Sets.Add(set);
            }
        });
    }

    private async Task GetItems()
    {
        if (SelectedSet is null) return;
        var items = await mediator.Send(
            new GetItemsBySetIdRequest(SelectedSet.Id));
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            Items.Clear();
            foreach (var item in items)
            {
                Items.Add(item);
            }
        });
    }
}