using MvvmCross.ViewModels;

namespace Repro;

public class App : MvxApplication
{
    public override void Initialize() => RegisterAppStart<FirstViewModel>();
}
