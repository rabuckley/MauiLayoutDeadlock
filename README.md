# MauiLayoutDeadlock

## Summary

A .NET MAUI app freezes on iOS at launch due to an infinite Core Animation layout loop. The main thread enters `layoutSublayersOfLayer:` and never returns.

The bug requires a specific combination of layout containers, label properties, and hosting environment. It is masked by the default `dotnet new maui` template because the template's `Styles.xaml` sets an implicit Label style with a custom `FontFamily`, which prevents the measurement invalidation cycle.

## Steps to reproduce

```bash
dotnet build -f net10.0-ios
dotnet build -f net10.0-ios -t:Run -p:_DeviceName=:v2:udid=<SIMULATOR_UDID>
```

The app will freeze on the splash screen. Attaching lldb and interrupting shows the main thread stuck in an infinite layout loop (see stack trace below).

## Required factors

All seven factors are required. Removing any single one prevents the freeze.

| #   | Factor                                 | Verified by removing                             |
| --- | -------------------------------------- | ------------------------------------------------ |
| 1   | Grid with an Auto-height row           | Star row: no freeze                              |
| 2   | StackLayout (any variant) with Padding | ContentView with Padding: no freeze              |
| 3   | Label with explicit FontSize           | Default FontSize: no freeze                      |
| 4   | Label with Margin                      | No Margin: no freeze                             |
| 5   | Data binding on the Label              | Static Text: no freeze                           |
| 6   | iOS system font (no custom FontFamily) | Custom font (e.g. OpenSansRegular): no freeze    |
| 7   | Page hosted inside Shell               | `new Window(new MainPage())` directly: no freeze |

## Stack trace

Main thread when frozen (lldb `bt`):

```txt
(lldb) thread select 1
* thread #1, name = 'tid_103', queue = 'com.apple.main-thread', stop reason = signal SIGSTOP
    frame #0: 0x00000001051f9918 libmonosgen-2.0.dylib`do_icall_wrapper + 116
libmonosgen-2.0.dylib`do_icall_wrapper:
->  0x1051f9918 <+116>: stp    x10, x11, [x16], #0x10
    0x1051f991c <+120>: stp    x12, x13, [x16], #0x10
    0x1051f9920 <+124>: stp    x14, x15, [x16], #0x10
    0x1051f9924 <+128>: stp    xzr, x17, [x16], #0x10
(lldb) bt
* thread #1, name = 'tid_103', queue = 'com.apple.main-thread', stop reason = signal SIGSTOP
  * frame #0: 0x00000001051f9918 libmonosgen-2.0.dylib`do_icall_wrapper + 116
    frame #1: 0x00000001051f3610 libmonosgen-2.0.dylib`mono_interp_exec_method + 6648
    frame #2: 0x00000001051f03c4 libmonosgen-2.0.dylib`interp_runtime_invoke + 244
    frame #3: 0x0000000105114124 libmonosgen-2.0.dylib`mono_jit_runtime_invoke + 1256
    frame #4: 0x00000001052b5d9c libmonosgen-2.0.dylib`mono_runtime_invoke_checked + 148
    frame #5: 0x00000001052b9418 libmonosgen-2.0.dylib`mono_runtime_invoke + 568
    frame #6: 0x0000000104e81504 libxamarin-dotnet-debug.dylib`xamarin_invoke_trampoline + 5524
    frame #7: 0x0000000104e89604 libxamarin-dotnet-debug.dylib`xamarin_arch_trampoline + 160
    frame #8: 0x0000000104e8a828 libxamarin-dotnet-debug.dylib`xamarin_arm64_common_trampoline + 64
    frame #9: 0x000000018558294c UIKitCore`___lldb_unnamed_symbol331691 + 432
    frame #10: 0x0000000185582ce0 UIKitCore`___lldb_unnamed_symbol331692 + 32
    frame #11: 0x00000001869151c8 UIKitCore`-[UIView(CALayerDelegate) layoutSublayersOfLayer:] + 2656
    frame #12: 0x000000018c7e7ff8 QuartzCore`CA::Layer::perform_update_(CA::Layer*, CALayer*, unsigned int, CA::LayerUpdateReason, CA::Transaction*) + 452
    frame #13: 0x000000018c7e7848 QuartzCore`CA::Layer::update_if_needed_(CA::Transaction*, CA::LayerUpdateReason) + 600
    frame #14: 0x000000018c7f34d8 QuartzCore`CA::Layer::layout_and_display_if_needed(CA::Transaction*) + 152
    frame #15: 0x000000018c7089fc QuartzCore`CA::Context::commit_transaction(CA::Transaction*, double, double*) + 544
    frame #16: 0x000000018c738b54 QuartzCore`CA::Transaction::commit() + 636
    frame #17: 0x0000000186361178 UIKitCore`__34-[UIApplication _firstCommitBlock]_block_invoke_2 + 32
    frame #18: 0x0000000180456170 CoreFoundation`__CFRUNLOOP_IS_CALLING_OUT_TO_A_BLOCK__ + 20
    frame #19: 0x00000001804558f8 CoreFoundation`__CFRunLoopDoBlocks + 340
    frame #20: 0x0000000180454c68 CoreFoundation`__CFRunLoopRun + 788
    frame #21: 0x000000018044fcec CoreFoundation`_CFRunLoopRunSpecificWithOptions + 496
    frame #22: 0x0000000192a669bc GraphicsServices`GSEventRunModal + 116
    frame #23: 0x0000000186348574 UIKitCore`-[UIApplication _run] + 772
    frame #24: 0x000000018634c79c UIKitCore`UIApplicationMain + 124
    frame #25: 0x0000000104e35ac8 libxamarin-dotnet-debug.dylib`xamarin_UIApplicationMain + 60
    frame #26: 0x00000001051fb3b8 libmonosgen-2.0.dylib`do_icall + 116
    frame #27: 0x00000001051f9a08 libmonosgen-2.0.dylib`do_icall_wrapper + 356
    frame #28: 0x00000001051f3610 libmonosgen-2.0.dylib`mono_interp_exec_method + 6648
    frame #29: 0x00000001051f03c4 libmonosgen-2.0.dylib`interp_runtime_invoke + 244
    frame #30: 0x0000000105114124 libmonosgen-2.0.dylib`mono_jit_runtime_invoke + 1256
    frame #31: 0x00000001052b5d9c libmonosgen-2.0.dylib`mono_runtime_invoke_checked + 148
    frame #32: 0x00000001052bc42c libmonosgen-2.0.dylib`mono_runtime_exec_main_checked + 116
    frame #33: 0x0000000105163fd0 libmonosgen-2.0.dylib`mono_jit_exec + 360
    frame #34: 0x0000000104e89494 libxamarin-dotnet-debug.dylib`xamarin_main + 2064
    frame #35: 0x000000010452d15c MauiLayoutDeadlock`main(argc=1, argv=0x000000016b9c6418) at main.arm64.mm:78:11
    frame #36: 0x0000000104a593d0 dyld_sim`start_sim + 20
    frame #37: 0x000000010492cd54 dyld`start + 7184
```
