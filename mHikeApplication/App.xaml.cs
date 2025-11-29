using mHikeApplication.Services;

namespace mHikeApplication;

public partial class App : Application
{
	public static HikeDatabase hikeDatabase { get; private set; }

	public App()
	{
		InitializeComponent();

        hikeDatabase = new HikeDatabase();
        MainPage = new AppShell();
	}
}
