using Belchikov_453501.Application.SushiUseCases.Queries.Requests;
using CommunityToolkit.Mvvm.Input;

namespace Belchikov_453501.UI.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

public partial class SushiSetsViewModel : ObservableObject
{
    private readonly IMediator _mediator;

    public SushiSetsViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public ObservableCollection<SushiSetItem> Items { get; set; } = new();
    public ObservableCollection<SushiSet> Sets { get; set; } = new();
    [ObservableProperty] private SushiSet selectedSet;

    [RelayCommand]
    async Task UpdateSetList() => await GetSets();

    [RelayCommand]
    async Task UpdateItemList() => await GetItems();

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