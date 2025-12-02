using mHikeApplication.Models;

namespace mHikeApplication.Views;

[QueryProperty(nameof(HikeId), "id")]
public partial class HikeEntryPage : ContentPage
{
    private Hike _currentHike;
    private string _uploadedImagePath;

    public string HikeId
    {
        set
        {
            LoadHike(value);
        }
    }

    public HikeEntryPage()
    {
        InitializeComponent();

        DatepickerDate.Date = DateTime.Now;
    }

    private async void LoadHike(string id)
    {
        int intId = Convert.ToInt32(id);
        _currentHike = await App.hikeDatabase.GetHikeAsync(intId);

        if (_currentHike != null)
        {
            EnterName.Text = _currentHike.Name;
            EnterLocation.Text = _currentHike.Location;
            DatepickerDate.Date = _currentHike.Date;
            SwParking.IsToggled = _currentHike.ParkingAvailable;
            EnterLength.Text = _currentHike.Length.ToString();
            PickerDifficulty.SelectedItem = _currentHike.Difficulty;
            EditDescription.Text = _currentHike.Description;

            if (!string.IsNullOrEmpty(_currentHike.CoverPhotoPath))
            {
                DisplayImage(_currentHike.CoverPhotoPath);
                _uploadedImagePath = _currentHike.CoverPhotoPath;
            }

            BtnDelete.IsVisible = true;
            Title = "Edit Hike";
        }
    }

    //Handle get location
    private async void OnGetLocationClicked(object sender, EventArgs e)
    {
        try
        {
            //Check Permissions
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    await DisplayAlert("Permission Denied", "Unable to access location.", "OK");
                    return;
                }
            }

            //Get location
            var location = await Geolocation.GetLastKnownLocationAsync();
            if (location == null)
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                location = await Geolocation.GetLocationAsync(request);
            }

            if (location != null)
            {
                //Reverse Geocoding
                var placemarks = await Geocoding.GetPlacemarksAsync(location.Latitude, location.Longitude);
                var placemark = placemarks?.FirstOrDefault();

                if (placemark != null)
                {
                    EnterLocation.Text = $"{placemark.Locality} {placemark.AdminArea}, {placemark.CountryName}";
                }
                else
                {
                    EnterLocation.Text = $"{location.Latitude}, {location.Longitude}";
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Unable to get location: {ex.Message}", "OK");
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EnterName.Text) ||
            string.IsNullOrWhiteSpace(EnterLocation.Text) ||
            PickerDifficulty.SelectedItem == null)
        {
            await DisplayAlert("Error", "Please fill all required fields (*)", "OK");
            return;
        }

        if (_currentHike == null) _currentHike = new Hike();

        _currentHike.Name = EnterName.Text;
        _currentHike.Location = EnterLocation.Text;
        _currentHike.Date = DatepickerDate.Date;
        _currentHike.ParkingAvailable = SwParking.IsToggled;

        if (double.TryParse(EnterLength.Text, out double len))
            _currentHike.Length = len;

        _currentHike.Difficulty = PickerDifficulty.SelectedItem.ToString();
        _currentHike.Description = EditDescription.Text;
        _currentHike.CoverPhotoPath = _uploadedImagePath;

        await App.hikeDatabase.SaveHikeAsync(_currentHike);
        await Shell.Current.GoToAsync("..");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert("Confirm", "Are you sure you want to delete this hike?", "Yes", "No");
        if (answer && _currentHike != null)
        {
            await App.hikeDatabase.DeleteHikeAsync(_currentHike);
            await Shell.Current.GoToAsync("..");
        }
    }

    //Handle take a photo.
    private async void OnTakePhotoClicked(object sender, EventArgs e)
    {
        if (MediaPicker.Default.IsCaptureSupported)
        {
            FileResult photo = await MediaPicker.Default.CapturePhotoAsync();
            if (photo != null)
            {
                await SaveAndShowImage(photo);
            }
        }
        else
        {
            await DisplayAlert("Error", "Camera is not supported on this device.", "OK");
        }
    }

    //Handle pick a photo
    private async void OnPickPhotoClicked(object sender, EventArgs e)
    {
        if (MediaPicker.Default.IsCaptureSupported)
        {
            FileResult photo = await MediaPicker.Default.PickPhotoAsync();
            if (photo != null)
            {
                await SaveAndShowImage(photo);
            }
        }
    }

    //Capturing and saving the image
    private async Task SaveAndShowImage(FileResult photo)
    {
        var newFile = Path.Combine(FileSystem.AppDataDirectory, $"{DateTime.Now.Ticks}.jpg");

        using (var stream = await photo.OpenReadAsync())
        using (var newStream = File.OpenWrite(newFile))
        {
            await stream.CopyToAsync(newStream);
        }

        _uploadedImagePath = newFile;
        DisplayImage(newFile);
    }

    //Show image
    private void DisplayImage(string path)
    {
        ImageCover.Source = ImageSource.FromFile(path);
        ImageCover.IsVisible = true;
        LabelNoImage.IsVisible = false;
        ButtonRemovePhoto.IsVisible = true;
    }

    //Handle delete image
    private void OnRemovePhotoClicked(object sender, EventArgs e)
    {
        ImageCover.Source = null;
        ImageCover.IsVisible = false;
        LabelNoImage.IsVisible = true;
        ButtonRemovePhoto.IsVisible = false;

        _uploadedImagePath = null;
    }
}

