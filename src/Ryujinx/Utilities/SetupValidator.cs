using Ryujinx.Common.Logging;
using Ryujinx.Common.UI;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Ncm.Impl;
using Ryujinx.Horizon.Sdk.Ncm.Types;
using Ryujinx.Horizon.Services.Ncm;
using System;
using System.IO;

namespace Ryujinx.Ava.Utilities
{
    /// <summary>
    /// Ensure installation validity
    /// </summary>
    public static class SetupValidator
    {
        public static bool IsFirmwareValid(out UserError error)
        {
            error = NcmService.ContentManager.GetCurrentFirmwareVersion() != null
                ? UserError.Success
                : UserError.NoFirmware;

            return error is UserError.Success;
        }

        public static bool CanFixStartApplication(string baseApplicationPath, UserError error, out SystemVersion firmwareVersion)
        {
            try
            {
                firmwareVersion = NcmService.ContentManager.VerifyFirmwarePackage(baseApplicationPath);
            }
            catch (Exception)
            {
                firmwareVersion = null;
            }

            return error == UserError.NoFirmware && Path.GetExtension(baseApplicationPath).Equals(".xci", StringComparison.OrdinalIgnoreCase) && firmwareVersion != null;
        }

        public static bool TryFixStartApplication(string baseApplicationPath, UserError error, out UserError outError)
        {
            if (error == UserError.NoFirmware)
            {
                string baseApplicationExtension = Path.GetExtension(baseApplicationPath).ToLowerInvariant();

                // If the target app to start is a XCI, try to install firmware from it
                if (baseApplicationExtension == ".xci")
                {
                    SystemVersion firmwareVersion;

                    try
                    {
                        firmwareVersion = NcmService.ContentManager.VerifyFirmwarePackage(baseApplicationPath);
                    }
                    catch (Exception)
                    {
                        firmwareVersion = null;
                    }

                    // The XCI is a valid firmware package, try to install the firmware from it!
                    if (firmwareVersion != null)
                    {
                        try
                        {
                            Logger.Info?.Print(LogClass.Application, $"Installing firmware {firmwareVersion.VersionString}");

                            NcmService.ContentManager.InstallFirmware(baseApplicationPath);

                            Logger.Info?.Print(LogClass.Application, $"System version {firmwareVersion.VersionString} successfully installed.");

                            outError = UserError.Success;

                            return true;
                        }
                        catch
                        {
                            // ignored
                        }
                    }
                }
            }

            outError = error;

            return false;
        }

        public static bool CanStartApplication(string baseApplicationPath, out UserError error)
        {
            if (Directory.Exists(baseApplicationPath) || File.Exists(baseApplicationPath))
            {
                string baseApplicationExtension = Path.GetExtension(baseApplicationPath).ToLowerInvariant();

                // NOTE: We don't force homebrew developers to install a system firmware.
                if (baseApplicationExtension is ".nro" or ".nso")
                {
                    error = UserError.Success;
                    return true;
                }

                return IsFirmwareValid(out error);
            }

            error = UserError.ApplicationNotFound;

            return false;
        }
    }
}
