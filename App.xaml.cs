namespace ModalLugat;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		// Ma'lumotlar bazasini tayyorlash va sevimlilarni yuklash (offline)
		Data.WordData.Init();
		Services.FavoritesService.Load();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}