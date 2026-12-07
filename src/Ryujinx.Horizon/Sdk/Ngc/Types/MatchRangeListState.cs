using System;

namespace Ryujinx.Horizon.Sdk.Ngc.Types
{
    struct MatchRangeListState
    {
        public MatchRangeList MatchRanges;

        public MatchRangeListState()
        {
            MatchRanges = new MatchRangeList();
        }

        public static bool AddMatch(ReadOnlySpan<byte> text, int startOffset, int endOffset, int nodeId, ref MatchRangeListState state)
        {
            state.MatchRanges.Add(startOffset, endOffset);

            return true;
        }
    }
}
