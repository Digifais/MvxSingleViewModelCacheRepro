using Microsoft.Extensions.Logging;
using MvvmCross.Platforms.Android.Core;

namespace Repro;

public class Setup : MvxAndroidSetup<App>
{
    protected override ILoggerProvider? CreateLogProvider() => null;

    protected override ILoggerFactory? CreateLogFactory() => null;

    // Uncomment to verify the fix proposed in the MvvmCross PR:
    // protected override void InitializeFirstChance(MvvmCross.IoC.IMvxIoCProvider iocProvider)
    // {
    //     base.InitializeFirstChance(iocProvider);
    //     iocProvider.RegisterSingleton<MvvmCross.Platforms.Android.Views.IMvxSingleViewModelCache>(new ProcessSafeViewModelCache());
    // }
}
