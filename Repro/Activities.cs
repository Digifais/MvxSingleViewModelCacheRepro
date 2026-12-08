using MvvmCross.Platforms.Android.Views;

namespace Repro;

[Activity(MainLauncher = true, NoHistory = true, Theme = "@style/AppTheme")]
public class SplashActivity : MvxStartActivity
{
}

[Activity(Label = "First", Theme = "@style/AppTheme")]
public class FirstActivity : MvxActivity<FirstViewModel>
{
    protected override void OnCreate(Bundle? bundle)
    {
        CacheKeyLog.Created(this, bundle);
        base.OnCreate(bundle);

        // Throws InvalidCastException when the cache hands this activity SecondViewModel
        CacheKeyLog.ViewModel(this, ViewModel);

        SetContentView(Resource.Layout.first);
    }

    protected override void OnSaveInstanceState(Bundle outState)
    {
        base.OnSaveInstanceState(outState);
        CacheKeyLog.Saved(this, outState);
    }
}

[Activity(Label = "Second", Theme = "@style/AppTheme")]
public class SecondActivity : MvxActivity<SecondViewModel>
{
    protected override void OnCreate(Bundle? bundle)
    {
        CacheKeyLog.Created(this, bundle);
        base.OnCreate(bundle);

        CacheKeyLog.ViewModel(this, ViewModel);

        SetContentView(Resource.Layout.second);
    }

    protected override void OnSaveInstanceState(Bundle outState)
    {
        base.OnSaveInstanceState(outState);
        CacheKeyLog.Saved(this, outState);
    }
}

// Logs the key MvxSingleViewModelCache writes to each bundle: adb logcat -s Repro
internal static class CacheKeyLog
{
    private const string BundleCacheKey = "__mvxVMCacheKey";

    public static void Created(Activity activity, Bundle? bundle) =>
        Android.Util.Log.Info("Repro", $"{activity.GetType().Name} created, pid {Android.OS.Process.MyPid()}, bundle key {(bundle == null ? "none" : bundle.GetInt(BundleCacheKey).ToString())}");

    public static void ViewModel(Activity activity, object? viewModel) =>
        Android.Util.Log.Info("Repro", $"{activity.GetType().Name} has {viewModel?.GetType().Name ?? "no view model"} #{(viewModel == null ? 0 : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(viewModel))}");

    public static void Saved(Activity activity, Bundle bundle) =>
        Android.Util.Log.Info("Repro", $"{activity.GetType().Name} saved, bundle key {bundle.GetInt(BundleCacheKey)}");
}
