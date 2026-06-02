using ModalLugat.Pages;

namespace ModalLugat;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("detail", typeof(DetailPage));
	}
}
