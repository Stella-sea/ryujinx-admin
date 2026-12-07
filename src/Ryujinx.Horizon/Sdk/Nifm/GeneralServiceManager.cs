using Ryujinx.Horizon.Sdk.Nifm.Types;
using System.Collections.Generic;
using System.Linq;

namespace Ryujinx.Horizon.Sdk.Nifm
{
    static class GeneralServiceManager
    {
        private static readonly List<GeneralServiceDetail> _generalServices = [];

        public static int Count
        {
            get => _generalServices.Count;
        }

        public static void Add(GeneralServiceDetail generalServiceDetail)
        {
            _generalServices.Add(generalServiceDetail);
        }

        public static void Remove(int index)
        {
            _generalServices.RemoveAt(index);
        }

        public static GeneralServiceDetail Get(int clientId)
        {
            return _generalServices.First(item => item.ClientId == clientId);
        }
    }
}
