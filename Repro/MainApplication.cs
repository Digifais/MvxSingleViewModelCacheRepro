using Android.Runtime;
using MvvmCross.Platforms.Android.Views;

namespace Repro;

[Application]
public class MainApplication(IntPtr javaReference, JniHandleOwnership transfer)
    : MvxAndroidApplication<Setup, App>(javaReference, transfer)
{
}
