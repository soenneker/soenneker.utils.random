using System.Collections.Generic;

namespace Soenneker.Utils.Random.Tests;

internal sealed class ReversedWeights : List<double>, IList<double>
{
    double IList<double>.this[int index]
    {
        get => base[Count - 1 - index];
        set => base[Count - 1 - index] = value;
    }
}
