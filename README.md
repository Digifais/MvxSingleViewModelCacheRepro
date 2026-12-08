# MvxSingleViewModelCache process death repro

Minimal Android app on MvvmCross 10.1.2 that reproduces an `InvalidCastException` in `MvxActivity<TViewModel>.ViewModel` after process death: a restored activity gets the view model of another activity from `MvxSingleViewModelCache`.

- Issue: [MvvmCross/MvvmCross#5237](https://github.com/MvvmCross/MvvmCross/issues/5237)
- Pull request: [MvvmCross/MvvmCross#5238](https://github.com/MvvmCross/MvvmCross/pull/5238)
- Earlier report: [MvvmCross/MvvmCross#3576](https://github.com/MvvmCross/MvvmCross/issues/3576) (closed without a fix)

## Cause

`MvxSingleViewModelCache.Cache()` writes a counter (`__mvxVMCacheKey`) into the activity's saved state, and `GetAndClear()` returns the cached view model when the bundle's key equals the counter. The counter restarts at 0 in every process, so a bundle saved by an earlier process can match the counter of the new one and the restored activity gets whatever view model was cached last.

## App

- `SplashActivity`: `MvxStartActivity`, starts `FirstViewModel`.
- `FirstActivity` (`FirstViewModel`): a button that opens the second activity.
- `SecondActivity` (`SecondViewModel`).

Both activities log the cache key they save and restore, and the view model they get (`adb logcat -s Repro`).

## Steps

Build and install (emulator or device):

```bash
dotnet build Repro/Repro.csproj -t:Install
```

1. Launch the app and tap **Open second activity**, then press Home. First saves key 2 (the splash activity used key 1), Second saves key 3.
2. Kill the process in the background and reopen the app from the launcher. Second is restored in a new process; its counter starts at 0.
   ```bash
   adb shell am kill com.example.mvxcacherepro
   ```
3. Press Home and reopen the app twice. Second now saves keys 1 and 2, so the cache holds `SecondViewModel` under key 2.
4. Press Back. First is recreated with its saved key 2, gets `SecondViewModel` and crashes.

Log of a run (`adb logcat -s Repro`, plus the crash):

```
FirstActivity created, pid 17591, bundle key none
FirstActivity has FirstViewModel #602380123
SecondActivity created, pid 17591, bundle key none
SecondActivity has SecondViewModel #-1992668307
FirstActivity saved, bundle key 2
SecondActivity saved, bundle key 3
SecondActivity created, pid 17956, bundle key 3
SecondActivity has SecondViewModel #-1382491548
SecondActivity saved, bundle key 1
SecondActivity saved, bundle key 2
FirstActivity created, pid 17956, bundle key 2
android.runtime.JavaProxyThrowable: [System.InvalidCastException]: Specified cast is not valid.
	at MvvmCross.Platforms.Android.Views.MvxActivity`1[[Repro.FirstViewModel, ...]].get_ViewModel
	at Repro.FirstActivity.OnCreate
```

## Fix

The pull request also stores a key unique to the process in the bundle, and only returns the cached view model when both keys match. To try it here, uncomment `InitializeFirstChance` in `Repro/Setup.cs`: it registers `ProcessSafeViewModelCache`, the same logic as a custom `IMvxSingleViewModelCache`. With it, step 4 gives First a new `FirstViewModel`, and a rotation still reuses the same view model instance from the cache.
