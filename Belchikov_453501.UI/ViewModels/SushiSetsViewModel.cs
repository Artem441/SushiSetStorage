using Belchikov_453501.Application.SushiUseCases.Queries.Requests;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using Belchikov_453501.UI.Pages;

namespace Belchikov_453501.UI.ViewModels;

public partial class SushiSetsViewModel : ObservableObject
{
    private readonly IMediator _mediator;

    public SushiSetsViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public ObservableCollection<SushiSetItem> Items { get; set; } = new();
    public ObservableCollection<SushiSet> Sets { get; set; } = new();
    [ObservableProperty] private SushiSet _selectedSet;

    [RelayCommand]
    private async Task UpdateSetList() => await GetSets();


    [RelayCommand]
    private async Task UpdateMembersList() => await GetItems();

    [RelayCommand]
    private async Task ShowDetails() => await GotoDetailsPage();

    private async Task GotoDetailsPage()
    {
        await Shell.Current.GoToAsync(nameof(ItemDetails));
    }


    private async Task GetSets()
    {
        var sets = await _mediator.Send(new GetAllSetsRequest());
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
        var items = await _mediator.Send(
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