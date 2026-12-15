namespace McTools.Xrm.Connection.AzureIdentity
{
    /// <summary>
    /// Where an Azure Identity connection gets its tokens from
    /// </summary>
    public enum AzureIdentitySource
    {
        /// <summary>
        /// Try managed identity, Azure CLI, Visual Studio and Azure PowerShell in that order
        /// </summary>
        Automatic,

        ManagedIdentity,
        AzureCli,
        VisualStudio,
        AzurePowerShell
    }

    public static class AzureIdentitySourceExtensions
    {
        public static string GetDisplayName(this AzureIdentitySource source)
        {
            switch (source)
            {
                case AzureIdentitySource.ManagedIdentity:
                    return "Managed identity";

                case AzureIdentitySource.AzureCli:
                    return "Azure CLI";

                case AzureIdentitySource.VisualStudio:
                    return "Visual Studio";

                case AzureIdentitySource.AzurePowerShell:
                    return "Azure PowerShell";

                default:
                    return "Automatic";
            }
        }
    }
}
