using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;
using View = Android.Views.View;

namespace IDidTheThing.App;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        var window = Window!;
        WindowCompat.SetDecorFitsSystemWindows(window, false);
        window.DecorView.SetBackgroundColor(Android.Graphics.Color.ParseColor("#1A1512"));

        if (OperatingSystem.IsAndroidVersionAtLeast(29))
        {
            window.NavigationBarContrastEnforced = false;
            window.StatusBarContrastEnforced = false;
        }

        var controller = WindowCompat.GetInsetsController(window, window.DecorView)!;
        controller.AppearanceLightStatusBars = false;
        controller.AppearanceLightNavigationBars = false;

        var content = FindViewById(Android.Resource.Id.Content)!;
        ViewCompat.SetOnApplyWindowInsetsListener(content, new SystemBarInsetsListener());
    }

    private sealed class SystemBarInsetsListener : Java.Lang.Object, IOnApplyWindowInsetsListener
    {
        public WindowInsetsCompat? OnApplyWindowInsets(View? v, WindowInsetsCompat? insets)
        {
            if (v is null || insets is null)
            {
                return insets;
            }

            var bars = insets.GetInsets(WindowInsetsCompat.Type.SystemBars() | WindowInsetsCompat.Type.DisplayCutout())!;
            var ime = insets.GetInsets(WindowInsetsCompat.Type.Ime())!;
            v.SetPadding(bars.Left, bars.Top, bars.Right, Math.Max(bars.Bottom, ime.Bottom));
            return WindowInsetsCompat.Consumed;
        }
    }
}
