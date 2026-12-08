using MvvmCross.Commands;
using MvvmCross.Navigation;
using MvvmCross.ViewModels;

namespace Repro;

public class FirstViewModel(IMvxNavigationService navigationService) : MvxViewModel
{
    public IMvxAsyncCommand OpenSecondCommand { get; } =
        new MvxAsyncCommand(() => navigationService.Navigate<SecondViewModel>());
}

public class SecondViewModel : MvxViewModel
{
}
