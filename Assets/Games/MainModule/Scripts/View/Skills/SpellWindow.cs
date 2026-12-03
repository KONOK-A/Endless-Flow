using UnityEngine;

// Relative game time for an active field; the end is exclusive.
internal struct SpellWindow
{
    private double _started;
    private double _duration;
    private int _nextSecond;

    internal bool Running { get; private set; }
    internal double Elapsed => Time.timeAsDouble - _started;
    internal bool IsOver => Elapsed + 0.000001 >= _duration;

    internal void Start(float duration)
    {
        _started = Time.timeAsDouble;
        _duration = duration;
        _nextSecond = 0;
        Running = duration > 0f;
    }

    internal bool TakeTick()
    {
        if (_nextSecond >= _duration || Elapsed + 0.000001 < _nextSecond)
            return false;

        _nextSecond++;
        return true;
    }

    internal void Stop() => Running = false;
}
