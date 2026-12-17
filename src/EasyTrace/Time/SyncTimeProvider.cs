using System;
using System.Diagnostics;
using System.Threading;

namespace EasyTrace.Time;

public sealed class SyncTimeProvider : ITraceTimeProvider
{
    private int _seq;
    private int _syncLock;
    private DateTimeAnchor _anchor;
    private readonly IClockProvider _clockProvider;

    public SyncTimeProvider(IClockProvider clockProvider)
    {
        _clockProvider = clockProvider;
        _anchor = CreateAnchor();
    }

    public DateTimeAnchor GetDateTime()
    {
        var anchor = ReadAnchor();
        var timestamp = _clockProvider.GetTimestamp();
        var datetime = anchor.DateTime.Add(Stopwatch.GetElapsedTime(anchor.Timestamp.Ticks, timestamp.Ticks));
        return new DateTimeAnchor(timestamp, datetime);
    }

    public void Sync()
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
        return new DateTimeAnchor(_clockProvider.GetTimestamp(), _clockProvider.GetUtcNow());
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

            var result = _anchor;

            Thread.MemoryBarrier();

            var seq2 = Volatile.Read(ref _seq);
            if (seq1 != seq2)
            {
                continue;
            }

            return result;
        }
    }
}