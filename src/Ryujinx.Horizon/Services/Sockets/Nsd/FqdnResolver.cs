using Ryujinx.Horizon.Sdk.Nsd;
using Ryujinx.Horizon.Sdk.Nsd.Types;
using Ryujinx.Horizon.Services.Sockets.Nsd.Ipc;
using System.Text;

namespace Ryujinx.Horizon.Services.Sockets.Nsd
{
    class FqdnResolver
    {
        private const string DummyAddress = "unknown.dummy.nintendo.net";

        public NsdResult GetEnvironmentIdentifier(out string identifier)
        {
            if (Manager.NsdSettings.TestMode)
            {
                identifier = "err";

                return NsdResult.InvalidSettingsValue;
            }
            else
            {
                identifier = Manager.NsdSettings.Environment;
            }

            return NsdResult.Success;
        }

        public static NsdResult Resolve(string address, out string resolvedAddress)
        {
            if (address is "api.sect.srv.nintendo.net" or
                "ctest.cdn.nintendo.net" or
                "ctest.cdn.n.nintendoswitch.cn" or
                "unknown.dummy.nintendo.net")
            {
                resolvedAddress = address;
            }
            else
            {
                // TODO: Load Environment from the savedata.
                address = address.Replace("%", Manager.NsdSettings.Environment);

                resolvedAddress = string.Empty;

                if (Manager.NsdSettings == null)
                {
                    return NsdResult.SettingsNotInitialized;
                }

                if (!Manager.NsdSettings.Initialized)
                {
                    return NsdResult.SettingsNotLoaded;
                }

                resolvedAddress = address switch
                {
#pragma warning disable IDE0055 // Disable formatting
                    "e97b8a9d672e4ce4845ec6947cd66ef6-sb-api.accounts.nintendo.com" => "e97b8a9d672e4ce4845ec6947cd66ef6-sb.baas.nintendo.com", // dp1 environment
                    "api.accounts.nintendo.com"                                     => "e0d67c509fb203858ebcb2fe3f88c2aa.baas.nintendo.com",    // dp1 environment
                    "e97b8a9d672e4ce4845ec6947cd66ef6-sb.accounts.nintendo.com"     => "e97b8a9d672e4ce4845ec6947cd66ef6-sb.baas.nintendo.com", // lp1 environment
                    "accounts.nintendo.com"                                         => "e0d67c509fb203858ebcb2fe3f88c2aa.baas.nintendo.com",    // lp1 environment
                    /*
                        // TODO: Determine fields of the struct.
                        this + 0xEB8  => this + 0xEB8 + 0x300
                        this + 0x2BE8 => this + 0x2BE8 + 0x300
                    */
                    _ => address,
#pragma warning restore IDE0055
                };
            }

            return NsdResult.Success;
        }

        public NsdResult ResolveEx(in Fqdn fqdn, out NsdResult nsdResult, out string resolvedAddress)
        {
            string address = Encoding.UTF8.GetString(fqdn.Data).Split('\0')[0];

            nsdResult = Resolve(address, out resolvedAddress);

            if (nsdResult != NsdResult.Success)
            {
                resolvedAddress = DummyAddress;
            }

            if (Manager.NsdSettings.TestMode)
            {
                return NsdResult.Success;
            }
            else
            {
                return nsdResult;
            }
        }
    }
}
