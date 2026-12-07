using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Sdk.Fatalsrv;
using Ryujinx.Horizon.Sdk.Fatalsrv.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Ryujinx.Horizon.Services.Fatal.Ipc
{
    partial class Service : Sdk.Fatalsrv.IService
    {
        [CmifCommand(0)]
        // ThrowFatal(u64 result_code, u64 pid)
        public FatalResult ThrowFatal(FatalResult resultCode, [ClientProcessId] ulong pid)
        {
            return ThrowFatalWithCpuContextImpl(resultCode, pid, FatalPolicy.ErrorReportAndErrorScreen, null);
        }

        [CmifCommand(1)]
        // ThrowFatalWithPolicy(u64 result_code, u32 fatal_policy, u64 pid)
        public FatalResult ThrowFatalWithPolicy(FatalResult resultCode, FatalPolicy fatalPolicy, [ClientProcessId] ulong pid)
        {
            return ThrowFatalWithCpuContextImpl(resultCode, pid, fatalPolicy, null);
        }

        [CmifCommand(2)]
        // ThrowFatalWithCpuContext(u64 result_code, u32 fatal_policy, u64 pid, buffer<bytes, 0x15> cpu_context)
        public FatalResult ThrowFatalWithCpuContext(
            FatalResult resultCode, 
            FatalPolicy fatalPolicy, 
            [ClientProcessId] ulong pid, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias, 0x250)] Span<byte> cpuContext)
        {
            return ThrowFatalWithCpuContextImpl(resultCode, pid, fatalPolicy, cpuContext);
        }

        private FatalResult ThrowFatalWithCpuContextImpl(FatalResult resultCode, ulong pid, FatalPolicy fatalPolicy, ReadOnlySpan<byte> cpuContext)
        {
            KProcess process = Device.Current.System.GetProcessByPid(pid);
            StringBuilder errorReport = new();

            errorReport.AppendLine();
            errorReport.AppendLine("ErrorReport log:");

            errorReport.AppendLine($"\tTitleId: {process.TitleId}");
            errorReport.AppendLine($"\tPid: {pid}");
            errorReport.AppendLine($"\tResultCode: {((int)resultCode & 0x1FF) + 2000}-{((int)resultCode >> 9) & 0x3FFF:d4}");
            errorReport.AppendLine($"\tFatalPolicy: {fatalPolicy}");

            if (!cpuContext.IsEmpty)
            {
                errorReport.AppendLine("CPU Context:");

                if ((process.Flags & ProcessCreationFlags.Is64Bit) != 0)
                {
                    CpuContext64 cpuContext64 = MemoryMarshal.Cast<byte, CpuContext64>(cpuContext)[0];

                    errorReport.AppendLine($"\tStartAddress: 0x{cpuContext64.StartAddress:x16}");
                    errorReport.AppendLine($"\tRegisterSetFlags: {cpuContext64.RegisterSetFlags}");

                    if (cpuContext64.StackTraceSize > 0)
                    {
                        errorReport.AppendLine("\tStackTrace:");

                        Span<ulong> stackTraceSpan = cpuContext64.StackTrace.AsSpan();

                        for (int i = 0; i < cpuContext64.StackTraceSize; i++)
                        {
                            errorReport.AppendLine($"\t\t0x{stackTraceSpan[i]:x16}");
                        }
                    }

                    errorReport.AppendLine("\tRegisters:");
                    
                    Span<ulong> xSpan = cpuContext64.X.AsSpan();

                    for (int i = 0; i < xSpan.Length; i++)
                    {
                        errorReport.AppendLine($"\t\tX[{i:d2}]:\t0x{xSpan[i]:x16}");
                    }

                    errorReport.AppendLine();
                    errorReport.AppendLine($"\t\tFP:\t0x{cpuContext64.FP:x16}");
                    errorReport.AppendLine($"\t\tLR:\t0x{cpuContext64.LR:x16}");
                    errorReport.AppendLine($"\t\tSP:\t0x{cpuContext64.SP:x16}");
                    errorReport.AppendLine($"\t\tPC:\t0x{cpuContext64.PC:x16}");
                    errorReport.AppendLine($"\t\tPState:\t0x{cpuContext64.PState:x16}");
                    errorReport.AppendLine($"\t\tAfsr0:\t0x{cpuContext64.Afsr0:x16}");
                    errorReport.AppendLine($"\t\tAfsr1:\t0x{cpuContext64.Afsr1:x16}");
                    errorReport.AppendLine($"\t\tEsr:\t0x{cpuContext64.Esr:x16}");
                    errorReport.AppendLine($"\t\tFar:\t0x{cpuContext64.Far:x16}");
                }
                else
                {
                    CpuContext32 cpuContext32 = MemoryMarshal.Cast<byte, CpuContext32>(cpuContext)[0];

                    errorReport.AppendLine($"\tStartAddress: 0x{cpuContext32.StartAddress:16}");
                    errorReport.AppendLine($"\tRegisterSetFlags: {cpuContext32.RegisterSetFlags}");

                    if (cpuContext32.StackTraceSize > 0)
                    {
                        errorReport.AppendLine("\tStackTrace:");
                        
                        Span<uint> stackTraceSpan = cpuContext32.StackTrace.AsSpan();

                        for (int i = 0; i < cpuContext32.StackTraceSize; i++)
                        {
                            errorReport.AppendLine($"\t\t0x{stackTraceSpan[i]:x16}");
                        }
                    }

                    errorReport.AppendLine("\tRegisters:");
                    
                    Span<uint> xSpan = cpuContext32.X.AsSpan();

                    for (int i = 0; i < xSpan.Length; i++)
                    {
                        errorReport.AppendLine($"\t\tX[{i:d2}]:\t0x{xSpan[i]:x16}");
                    }

                    errorReport.AppendLine();
                    errorReport.AppendLine($"\t\tFP:\t0x{cpuContext32.FP:x16}");
                    errorReport.AppendLine($"\t\tFP:\t0x{cpuContext32.IP:x16}");
                    errorReport.AppendLine($"\t\tSP:\t0x{cpuContext32.SP:x16}");
                    errorReport.AppendLine($"\t\tLR:\t0x{cpuContext32.LR:x16}");
                    errorReport.AppendLine($"\t\tPC:\t0x{cpuContext32.PC:x16}");
                    errorReport.AppendLine($"\t\tPState:\t0x{cpuContext32.PState:x16}");
                    errorReport.AppendLine($"\t\tAfsr0:\t0x{cpuContext32.Afsr0:x16}");
                    errorReport.AppendLine($"\t\tAfsr1:\t0x{cpuContext32.Afsr1:x16}");
                    errorReport.AppendLine($"\t\tEsr:\t0x{cpuContext32.Esr:x16}");
                    errorReport.AppendLine($"\t\tFar:\t0x{cpuContext32.Far:x16}");
                }
            }

            Logger.Info?.Print(LogClass.ServiceFatal, errorReport.ToString());

            Syscall.Break((ulong)resultCode);

            return FatalResult.Success;
        }
    }
}
