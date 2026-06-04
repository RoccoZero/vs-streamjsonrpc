// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace StreamJsonRpc;

internal sealed class AsyncManualResetEvent
{
    private volatile TaskCompletionSource<bool> completionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);

    internal AsyncManualResetEvent(bool initialState = false)
    {
        if (initialState)
        {
            this.Set();
        }
    }

    internal Task WaitAsync() => this.completionSource.Task;

    internal void Set()
    {
        this.completionSource.TrySetResult(true);
    }

    internal void Reset()
    {
        while (true)
        {
            TaskCompletionSource<bool> tcs = this.completionSource;
            if (!tcs.Task.IsCompleted)
            {
                return;
            }

            TaskCompletionSource<bool> replacement = new(TaskCreationOptions.RunContinuationsAsynchronously);
            if (Interlocked.CompareExchange(ref this.completionSource, replacement, tcs) == tcs)
            {
                return;
            }
        }
    }
}
