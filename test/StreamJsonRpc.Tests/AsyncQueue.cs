// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

public sealed class AsyncQueue<T>
{
    private readonly Queue<T> queue = new();
    private readonly Queue<TaskCompletionSource<T>> waiters = new();
    private bool completed;

    public int Count
    {
        get
        {
            lock (this.queue)
            {
                return this.queue.Count;
            }
        }
    }

    public bool IsCompleted
    {
        get
        {
            lock (this.queue)
            {
                return this.completed && this.queue.Count == 0;
            }
        }
    }

    public void Enqueue(T item)
    {
        TaskCompletionSource<T>? waiter = null;
        lock (this.queue)
        {
            if (this.completed)
            {
                throw new InvalidOperationException("Queue is completed.");
            }

            while (this.waiters.Count > 0)
            {
                waiter = this.waiters.Dequeue();
                if (!waiter.Task.IsCompleted)
                {
                    break;
                }

                waiter = null;
            }

            if (waiter is null)
            {
                this.queue.Enqueue(item);
                return;
            }
        }

        waiter.TrySetResult(item);
    }

    public Task<T> DequeueAsync()
    {
        lock (this.queue)
        {
            if (this.queue.Count > 0)
            {
                return Task.FromResult(this.queue.Dequeue());
            }

            if (this.completed)
            {
                return Task.FromCanceled<T>(new CancellationToken(canceled: true));
            }

            TaskCompletionSource<T> waiter = new(TaskCreationOptions.RunContinuationsAsynchronously);
            this.waiters.Enqueue(waiter);
            return waiter.Task;
        }
    }

    public void Complete()
    {
        TaskCompletionSource<T>[] waitersToCancel;
        lock (this.queue)
        {
            this.completed = true;
            waitersToCancel = this.waiters.ToArray();
            this.waiters.Clear();
        }

        foreach (TaskCompletionSource<T> waiter in waitersToCancel)
        {
            waiter.TrySetCanceled();
        }
    }
}
