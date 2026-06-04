// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

public sealed class AsyncAutoResetEvent
{
    private readonly Queue<TaskCompletionSource<object?>> waiters = new();
    private bool signaled;

    internal Task WaitAsync(CancellationToken cancellationToken = default)
    {
        lock (this.waiters)
        {
            if (this.signaled)
            {
                this.signaled = false;
                return Task.CompletedTask;
            }

            TaskCompletionSource<object?> waiter = new(TaskCreationOptions.RunContinuationsAsynchronously);
            if (cancellationToken.CanBeCanceled)
            {
                cancellationToken.Register(static state => ((TaskCompletionSource<object?>)state!).TrySetCanceled(), waiter);
            }

            this.waiters.Enqueue(waiter);
            return waiter.Task;
        }
    }

    internal void Set()
    {
        TaskCompletionSource<object?>? toRelease = null;
        lock (this.waiters)
        {
            while (this.waiters.Count > 0)
            {
                toRelease = this.waiters.Dequeue();
                if (!toRelease.Task.IsCompleted)
                {
                    break;
                }

                toRelease = null;
            }

            if (toRelease is null)
            {
                this.signaled = true;
                return;
            }
        }

        toRelease.TrySetResult(null);
    }
}
