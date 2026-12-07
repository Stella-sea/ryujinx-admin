using Ryujinx.Horizon.Exceptions;
using System;

namespace Ryujinx.Horizon.Results
{
    public enum Result
    {
        Success = 0
    }
    
    public static class ResultExtensions
    {
        private const int ModuleBits = 9;
        private const int DescriptionBits = 13;
        private const int ModuleMax = 1 << ModuleBits;
        private const int DescriptionMax = 1 << DescriptionBits;

        public static Result New(int module, int description)
        {
            if ((uint)module >= ModuleMax)
            {
                throw new ArgumentOutOfRangeException(nameof(module));
            }

            if ((uint)description >= DescriptionMax)
            {
                throw new ArgumentOutOfRangeException(nameof(description));
            }

            return (Result)(module | (description << ModuleBits));
        }
        
        public static bool IsSuccess(this Result result) => result == Result.Success;
        public static bool IsFailure(this Result result) => result != Result.Success;

        public static int Module(this Result result) => (int)result & (ModuleMax - 1);
        public static int Description(this Result result) => ((int)result >> ModuleBits) & (DescriptionMax - 1);

        public static string FormatResult(this Result result) => $"{2000 + Module(result):D4}-{Description(result):D4}";

        public static bool InRange(this Result result, int minInclusive, int maxInclusive)
        {
            return (uint)(Description(result) - minInclusive) <= (uint)(maxInclusive - minInclusive);
        }

        public static void AbortOnSuccess(this Result result)
        {
            if (IsSuccess(result))
            {
                ThrowInvalidResult(result);
            }
        }

        public static void AbortOnFailure(this Result result)
        {
            if (result == KernelResult.ThreadTerminating)
            {
                throw new ThreadTerminatedException();
            }

            AbortUnless(result, Result.Success);
        }

        public static void AbortUnless(this Result result, Result other)
        {
            if (result != other)
            {
                ThrowInvalidResult(result);
            }
        }

        public static void AbortUnless(this Result result, Result other1, Result other2)
        {
            if (result != other1 && result != other2)
            {
                ThrowInvalidResult(result);
            }
        }

        private static void ThrowInvalidResult(this Result result)
        {
            throw new InvalidResultException(result.ToPrintableResult());
        }

        public static string ToPrintableResult(this Result result)
        {
            if (ResultNames.TryGet((int)result, out string name))
            {
                return name;
            }

            return FormatResult(result);
        }
    }
}
