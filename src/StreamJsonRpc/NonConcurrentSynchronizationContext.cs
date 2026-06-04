// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Collections.Concurrent;

namespace StreamJsonRpc;

internal sealed class NonConcurrentSynchronizationContext : SynchronizationContext
{
    private readonly ConcurrentQueue<(SendOrPostCallback Callback, object? State)> queue = new();
    private int processing;

    public override void Post(SendOrPostCallback d, object? state)
    {
        this.queue.Enqueue((Requires.NotNull(d, nameof(d)), state));
        this.ScheduleProcessor();
    }

    private void ScheduleProcessor()
    {
        if (Interlocked.CompareExchange(ref this.processing, 1, 0) == 0)
        {
            ThreadPool.QueueUserWorkItem(static state => ((NonConcurrentSynchronizationContext)state!).ProcessQueue(), this);
        }
    }

    private void ProcessQueue()
    {
        while (true)
        {
            while (this.queue.TryDequeue(out (SendOrPostCallback Callback, object? State) work))
            {
                work.Callback(work.State);
            }

            Volatile.Write(ref this.processing, 0);
            if (this.queue.IsEmpty || Interlocked.CompareExchange(ref this.processing, 1, 0) != 0)
            {
                return;
            }
        }
    }
}
