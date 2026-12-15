using System;
using Microsoft.Xrm.Tooling.Connector;

namespace McTools.Xrm.Connection.AzureIdentity
{
    internal class AzureIdentityAuthOverride : IOverrideAuthHookWrapper
    {
        private readonly AzureIdentityTokenProvider _provider;

        public AzureIdentityAuthOverride(AzureIdentityTokenProvider provider)
        {
            _provider = provider;
        }

        public string GetAuthToken(Uri connectedUri)
        {
            return _provider.GetAccessToken(new Uri(connectedUri, "/").ToString());
        }
    }
}
