using Android.App;
using Android.Runtime;

namespace ModalLugat;

[Application]
public class MainApplication : MauiApplication
{
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
		AndroidEnvironment.UnhandledExceptionRaiser += (s, e) =>
		{
			Android.Util.Log.Error("ML_CRASH", e.Exception.ToString());
		};
		AppDomain.CurrentDomain.UnhandledException += (s, e) =>
		{
			Android.Util.Log.Error("ML_CRASH", (e.ExceptionObject as Exception)?.ToString() ?? "unknown");
		};
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

	public override void OnCreate()
	{
		try
		{
			base.OnCreate();
		}
		catch (Exception ex)
		{
			var e = ex;
			int depth = 0;
			while (e != null)
			{
				Android.Util.Log.Error("ML_CRASH", $"[{depth}] {e.GetType().FullName}: {e.Message}");
				e = e.InnerException;
				depth++;
			}
			throw;
		}
	}
}
