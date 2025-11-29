using mHikeApplication.Services;
using mHikeApplication.Models;
using mHikeApplication.Views;

namespace mHikeApplication;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadData();
    }

    private async Task LoadData()
    {
        var allHikes = await App.hikeDatabase.GetHikesAsync();
        var upcomingHikes = allHikes
            .Where(h => h.Date.Date >= DateTime.Now.Date)
            .OrderBy(h => h.Date)
            .ToList();

        var sortedAllHikes = allHikes
            .OrderBy(h => h.Date)
            .ToList();

        ColUpcoming.ItemsSource = upcomingHikes;
        ColAllHikes.ItemsSource = sortedAllHikes;
    }

    private async void OnAddHikeClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(HikeEntryPage));
    }

    private async void OnHikeTapped(object sender, EventArgs e)
    {
        var frame = sender as Frame;
        var hike = frame.BindingContext as Hike;

        if (hike != null)
        {
            await Shell.Current.GoToAsync($"{nameof(HikeDetailPage)}?id={hike.Id}");
        }
    }
}
