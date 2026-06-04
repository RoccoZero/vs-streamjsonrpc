// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

public sealed class AsyncManualResetEvent
{
    private volatile TaskCompletionSource<object?> tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

    internal AsyncManualResetEvent(bool initialState = false)
    {
        if (initialState)
        {
            this.Set();
        }
    }

    public bool IsSet => this.tcs.Task.IsCompletedSuccessfully;

    public TaskAwaiter GetAwaiter() => this.WaitAsync().GetAwaiter();

    internal Task WaitAsync(CancellationToken cancellationToken = default) => this.tcs.Task.WithCancellation(cancellationToken);

    internal void Set() => this.tcs.TrySetResult(null);

    internal void Reset()
    {
        while (true)
        {
            TaskCompletionSource<object?> observed = this.tcs;
            if (!observed.Task.IsCompleted)
            {
                return;
            }

            TaskCompletionSource<object?> replacement = new(TaskCreationOptions.RunContinuationsAsynchronously);
            if (ReferenceEquals(Interlocked.CompareExchange(ref this.tcs, replacement, observed), observed))
            {
                return;
            }
        }
    }
}
