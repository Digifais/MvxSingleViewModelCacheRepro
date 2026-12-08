using Android.OS;
using MvvmCross.Platforms.Android.Views;
using MvvmCross.ViewModels;

namespace Repro
{
    /// <summary>
    /// MvvmCross's MvxSingleViewModelCache, but a key saved by an earlier process never matches. Its counter restarts in
    /// every process, so after process death a restored activity could get the view model of another activity
    /// (InvalidCastException in BaseActivity.ViewModel, MvvmCross issue #3576).
    /// </summary>
    public class ProcessSafeViewModelCache : IMvxSingleViewModelCache
    {
        private const string BUNDLE_CACHE_KEY = "__mvxVMCacheKey";
        private const string BUNDLE_PROCESS_KEY = "__mvxVMCacheProcess";

        private readonly string _processId = Guid.NewGuid().ToString("N");

        private int _counter;
        private WeakReference<IMvxViewModel>? _currentViewModel;

        public void Cache(IMvxViewModel toCache, Bundle bundle)
        {
            _currentViewModel = new WeakReference<IMvxViewModel>(toCache);
            _counter++;

            bundle.PutInt(BUNDLE_CACHE_KEY, _counter);
            bundle.PutString(BUNDLE_PROCESS_KEY, _processId);
        }

        public IMvxViewModel? GetAndClear(Bundle? bundle)
        {
            try
            {
                if (bundle == null || _currentViewModel?.TryGetTarget(out var viewModel) != true)
                {
                    return null;
                }

                return bundle.GetInt(BUNDLE_CACHE_KEY) == _counter && bundle.GetString(BUNDLE_PROCESS_KEY) == _processId
                    ? viewModel
                    : null;
            }
            finally
            {
                _currentViewModel = null;
            }
        }
    }
}
