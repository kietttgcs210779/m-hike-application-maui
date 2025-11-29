using Android.Renderscripts;
using mHikeApplication.Models;

namespace mHikeApplication.Views;

[QueryProperty(nameof(HikeId), "id")]
public partial class HikeDetailPage : ContentPage
{
    private Hike _currentHike;
    private int _id;

    public string HikeId
    {
        set
        {
            _id = Convert.ToInt32(value);
            LoadHikeData(_id);
        }
    }

    public HikeDetailPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_id > 0) LoadHikeData(_id);
    }

    private async void LoadHikeData(int id)
    {
        _currentHike = await App.hikeDatabase.GetHikeAsync(id);
        if (_currentHike == null) return;

        if (!string.IsNullOrEmpty(_currentHike.CoverPhotoPath))
        {
            ImageCover.Source = ImageSource.FromFile(_currentHike.CoverPhotoPath);
            BorderCoverPhoto.IsVisible = true;
        } else
        {
            ImageCover.Source = null;
            BorderCoverPhoto.IsVisible = false;
        }

        LabelName.Text = _currentHike.Name;
        LabelDate.Text = _currentHike.Date.ToString("dd MMM yyyy - HH:mm");
        LabelLocation.Text = _currentHike.Location;

        LabelLength.Text = $"{_currentHike.Length} km";
        LabelDifficulty.Text = _currentHike.Difficulty;
        LabelParking.Text = _currentHike.ParkingAvailable ? "Yes" : "No";

        LabelDescription.Text = string.IsNullOrEmpty(_currentHike.Description)
            ? "No description provided."
            : _currentHike.Description;
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(HikeEntryPage)}?id={_currentHike.Id}");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Delete Hike", "Are you sure you want to delete this trip permanently?", "Yes", "Cancel");
        if (confirm)
        {
            await App.hikeDatabase.DeleteHikeAsync(_currentHike);
            await Shell.Current.GoToAsync("..");
        }
    }
}

