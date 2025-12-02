using mHikeApplication.Services;
using mHikeApplication.Models;
using mHikeApplication.Views;

namespace mHikeApplication;

public partial class MainPage : ContentPage
{
    private List<Hike> _allHikesList = new List<Hike>();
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
        _allHikesList = await App.hikeDatabase.GetHikesAsync();
        ApplyFilter("");
    }

    //Event click add new Hike
    private async void OnAddHikeClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(HikeEntryPage));
    }

    //Event tap the Hike
    private async void OnHikeTapped(object sender, EventArgs e)
    {
        var frame = sender as Frame;
        var hike = frame.BindingContext as Hike;

        if (hike != null)
        {
            await Shell.Current.GoToAsync($"{nameof(HikeDetailPage)}?id={hike.Id}");
        }
    }

    //Filter and Show function
    private void ApplyFilter(string keyword)
    {
        var filteredList = _allHikesList;

        //Search Logic filter by Name or Location
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.ToLower();
            filteredList = _allHikesList
                .Where(h => h.Name.ToLower().Contains(keyword) ||
                            h.Location.ToLower().Contains(keyword))
                .ToList();
        }

        //Separate Upcoming vs Past
        var upcomingHikes = filteredList
            .Where(h => h.Date.Date >= DateTime.Now.Date)
            .OrderBy(h => h.Date)
            .ToList();

        var sortedAllHikes = filteredList
            .OrderBy(h => h.Date)
            .ToList();

        ColUpcoming.ItemsSource = upcomingHikes;
        ColAllHikes.ItemsSource = sortedAllHikes;
    }

    //Event click open search icon
    private void OnSearchIconClicked(object sender, EventArgs e)
    {
        LabelTitle.IsVisible = false;
        ButtonSearchIcon.IsVisible = false;
        GridSearchContainer.IsVisible = true;
        SearchBarHikeSearch.Focus();
    }

    //Event click close search icon
    private void OnCloseSearchClicked(object sender, EventArgs e)
    {
        SearchBarHikeSearch.Text = string.Empty;
        GridSearchContainer.IsVisible = false;
        LabelTitle.IsVisible = true;
        ButtonSearchIcon.IsVisible = true;
    }

    //Event searching
    private void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilter(e.NewTextValue);
    }
}
