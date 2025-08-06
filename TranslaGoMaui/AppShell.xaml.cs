using TranslaGoMaui.Pages;

namespace TranslaGoMaui;

public partial class AppShell : Shell
{
	public AppShell(){
		InitializeComponent();
		Routing.RegisterRoute(nameof(TranslationPage), typeof(TranslationPage));

	}
}
