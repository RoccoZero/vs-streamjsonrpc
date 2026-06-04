// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace StreamJsonRpc;

internal static class TaskExtensions
{
    internal static void Forget(this Task task)
    {
    }

    internal static void Forget(this ValueTask task)
    {
        task.Preserve();
    }

    internal static void Forget<T>(this ValueTask<T> task)
    {
        task.Preserve();
    }

    internal static async Task NoThrowAwaitable(this Task task, bool captureContext)
    {
        try
        {
            await task.ConfigureAwait(captureContext);
        }
        catch
        {
        }
    }
}
