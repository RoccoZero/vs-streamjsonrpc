internal class RpcOrderPreservingSynchronizationContext : SynchronizationContext, IDisposable
{
    private readonly AsyncQueue<(SendOrPostCallback, object?)> queue = new AsyncQueue<(SendOrPostCallback, object?)>();
    private AsyncManualResetEvent postQueueFilled = new AsyncManualResetEvent(false);

    public RpcOrderPreservingSynchronizationContext()
    {
        this.ProcessQueueAsync().Forget();
    }

    public event EventHandler<Exception>? UnhandledException;

    public int ExpectedTasksQueued
    {
        get;
        set;
    }

    public override void Post(SendOrPostCallback d, object? state)
    {
        this.queue.Enqueue((d, state));
        if (this.queue.Count == this.ExpectedTasksQueued)
        {
            this.postQueueFilled.Set();
        }
    }

    public override void Send(SendOrPostCallback d, object? state) => throw new NotSupportedException();

    public override SynchronizationContext CreateCopy() => throw new NotSupportedException();

    public void Dispose() => this.queue.Complete();

    private async Task ProcessQueueAsync()
    {
        try
        {
            await this.postQueueFilled.WaitAsync();

            while (!this.queue.IsCompleted)
            {
                var work = await this.queue.DequeueAsync().ConfigureAwait(false);
                try
                {
                    work.Item1(work.Item2);
                }
                catch (Exception ex)
                {
                    this.UnhandledException?.Invoke(this, ex);
                }
            }
        }
        catch (OperationCanceledException) when (this.queue.IsCompleted)
        {
        }
        catch (Exception ex)
        {
            Environment.FailFast("Failure in scheduler.", ex);
        }
    }
}
