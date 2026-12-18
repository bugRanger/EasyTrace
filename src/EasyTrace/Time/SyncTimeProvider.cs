using System;
using System.Diagnostics;
using System.Threading;

namespace EasyTrace.Time;

public sealed class SyncTimeProvider : ITraceTimeProvider, IDisposable
{
    private int _seq;
    private int _syncLock;
    private int _disposed;
    private DateTimeAnchor _anchor;
    private readonly TimeSpan _clockSyncInterval;
    private readonly IClockProvider _clockProvider;
    private readonly ManualResetEventSlim _clockSyncFinishEvent = new(false);
    private readonly Thread _clockSyncThread;

    public SyncTimeProvider(IClockProvider clockProvider, TimeSpan? syncInterval = null)
    {
        _clockProvider = clockProvider;
        _clockSyncInterval = syncInterval ?? TimeSpan.FromMinutes(1);
        ArgumentOutOfRangeException.ThrowIfLessThan(_clockSyncInterval, TimeSpan.Zero);

        _anchor = CreateAnchor();
        _clockSyncThread = new Thread(SyncLoop)
        {
            Name = $"{nameof(SyncTimeProvider)}:{nameof(SyncLoop)}",
            IsBackground = true,
            Priority = ThreadPriority.BelowNormal,
        };
        _clockSyncThread.Start();
    }

    public DateTimeAnchor GetDateTime()
    {
        var anchor = ReadAnchor();
        var timestamp = _clockProvider.GetTickNow();
        var datetime = anchor.DateTime.Add(Stopwatch.GetElapsedTime(anchor.Timestamp.Ticks, timestamp.Ticks));
        return new DateTimeAnchor(timestamp, datetime);
    }

    private void Sync()
    {
        if (Interlocked.CompareExchange(ref _syncLock, 1, 0) != 0)
        {
            return;
        }

        try
        {
            var nextAnchor = CreateAnchor();

            var seq = _seq;
            Volatile.Write(ref _seq, seq + 1);

            Thread.MemoryBarrier();

            _anchor = nextAnchor;

            Volatile.Write(ref _seq, seq + 2);
        }
        finally
        {
            Volatile.Write(ref _syncLock, 0);
        }
    }

    private DateTimeAnchor CreateAnchor()
    {
        return new DateTimeAnchor(_clockProvider.GetTickNow(), _clockProvider.GetUtcNow());
    }

    private DateTimeAnchor ReadAnchor()
    {
        SpinWait spin = default;

        while (true)
        {
            var seq1 = Volatile.Read(ref _seq);
            if ((seq1 & 1) != 0)
            {
                spin.SpinOnce();
                continue;
            }

            Thread.MemoryBarrier();

            var result = _anchor;

            var seq2 = Volatile.Read(ref _seq);
            if (seq1 != seq2)
            {
                continue;
            }

            return result;
        }
    }

    private void SyncLoop()
    {
        while (true)
        {
            if (_clockSyncFinishEvent.Wait(_clockSyncInterval))
            {
                return;
            }

            Sync();
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        _clockSyncFinishEvent.Set();
        _clockSyncThread.Join();
        _clockSyncFinishEvent.Dispose();
    }
}