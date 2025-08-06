using TranslaGoMaui.ViewModels;

namespace TranslaGoMaui.Pages;

public partial class TranslationPage : ContentPage
{
    private TranslationViewModel ViewModel { get; }

    public TranslationPage(TranslationViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = ViewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ViewModel.InitializeSuggestedLanguagesAsync();
    }
}