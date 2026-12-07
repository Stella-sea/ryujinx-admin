using System;

namespace Ryujinx.Horizon.Sdk.Ngc.Types
{
    [Flags]
    enum ProfanityFilterFlags
    {
        None = 0,
        MatchNormalizedFormKC = 1 << 0,
        MatchSimilarForm = 1 << 1,
    }
}
