using mHikeApplication.Views;

namespace mHikeApplication;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

        Routing.RegisterRoute(nameof(HikeEntryPage), typeof(HikeEntryPage));
		Routing.RegisterRoute(nameof(HikeDetailPage), typeof(HikeDetailPage));
    }
}

