// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

public static class AsyncTestUtilities
{
    internal static async Task<T> WithCancellation<T>(this Task<T> task, CancellationToken cancellationToken)
    {
        await ((Task)task).WithCancellation(cancellationToken);
        return await task.ConfigureAwait(false);
    }

    internal static async Task WithCancellation(this Task task, CancellationToken cancellationToken)
    {
        if (task.IsCompleted)
        {
            await task.ConfigureAwait(false);
            return;
        }

        TaskCompletionSource<object?> cancellationTask = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using CancellationTokenRegistration registration = cancellationToken.Register(static state => ((TaskCompletionSource<object?>)state!).TrySetCanceled(), cancellationTask);
        await await Task.WhenAny(task, cancellationTask.Task).ConfigureAwait(false);
    }

    internal static void Forget(this Task task)
    {
    }

    internal static void ApplyResultTo<T>(this Task<T> task, TaskCompletionSource<T> completionSource)
    {
        task.ContinueWith(
            static (completedTask, state) =>
            {
                TaskCompletionSource<T> tcs = (TaskCompletionSource<T>)state!;
                if (completedTask.IsFaulted)
                {
                    tcs.TrySetException(completedTask.Exception!.InnerExceptions);
                }
                else if (completedTask.IsCanceled)
                {
                    tcs.TrySetCanceled();
                }
                else
                {
                    tcs.TrySetResult(completedTask.Result);
                }
            },
            completionSource,
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
    }

    internal static void ApplyResultTo(this Task task, TaskCompletionSource<object> completionSource)
    {
        task.ContinueWith(
            static (completedTask, state) =>
            {
                TaskCompletionSource<object> tcs = (TaskCompletionSource<object>)state!;
                if (completedTask.IsFaulted)
                {
                    tcs.TrySetException(completedTask.Exception!.InnerExceptions);
                }
                else if (completedTask.IsCanceled)
                {
                    tcs.TrySetCanceled();
                }
                else
                {
                    tcs.TrySetResult(new object());
                }
            },
            completionSource,
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
    }
}
