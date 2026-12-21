using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

public static class WorkspaceSectionLoadCoordinator
{
    private sealed class LoadState
    {
        public readonly SemaphoreSlim Semaphore = new(1, 1);
        public readonly object SyncRoot = new();

        public CancellationTokenSource? CurrentCancellation;
        public bool IsLoaded;
    }

    private static readonly ConditionalWeakTable<ContentView, LoadState>
        States = new();

    public static Task LoadOnceAsync(
        ContentView view,
        Func<CancellationToken, Task> loadAsync,
        Func<bool> isSuccessful)
    {
        return ExecuteAsync(
            view, loadAsync, isSuccessful, forceRefresh: false);
    }

    public static Task RefreshAsync(
        ContentView view,
        Func<CancellationToken, Task> loadAsync,
        Func<bool> isSuccessful)
    {
        Cancel(view);

        return ExecuteAsync(
            view, loadAsync, isSuccessful, forceRefresh: true);
    }

    public static void Cancel(ContentView view)
    {
        if (!States.TryGetValue(view, out var state))
            return;

        lock (state.SyncRoot)
        {
            try
            {
                state.CurrentCancellation?.Cancel();
            }
            catch (ObjectDisposedException)
            {
                // درخواست قبلاً پایان یافته است.
            }
        }
    }

    private static async Task ExecuteAsync(
        ContentView view,
        Func<CancellationToken, Task> loadAsync,
        Func<bool> isSuccessful,
        bool forceRefresh)
    {
        var state = States.GetValue(view, _ => new LoadState());

        await state.Semaphore.WaitAsync();

        CancellationTokenSource? cancellation = null;

        try
        {
            lock (state.SyncRoot)
            {
                if (state.IsLoaded && !forceRefresh)
                    return;

                cancellation = new CancellationTokenSource();
                state.CurrentCancellation = cancellation;
            }

            try
            {
                await loadAsync(cancellation.Token);

                lock (state.SyncRoot)
                {
                    state.IsLoaded =
                        !cancellation.IsCancellationRequested
                        && isSuccessful();
                }
            }
            catch (OperationCanceledException)
            {
                lock (state.SyncRoot)
                    state.IsLoaded = false;
            }
            catch (Exception ex)
            {
                lock (state.SyncRoot)
                    state.IsLoaded = false;

                Debug.WriteLine(
                    $"Workspace section loading failed: {ex}");
            }
        }
        finally
        {
            lock (state.SyncRoot)
            {
                if (ReferenceEquals(
                    state.CurrentCancellation, cancellation))
                {
                    state.CurrentCancellation = null;
                }

                cancellation?.Dispose();
            }

            state.Semaphore.Release();
        }
    }
}