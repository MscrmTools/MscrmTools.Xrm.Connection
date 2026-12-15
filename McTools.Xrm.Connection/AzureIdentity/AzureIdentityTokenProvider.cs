using Azure.Core;
using Azure.Identity;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace McTools.Xrm.Connection.AzureIdentity
{
    public class AzureIdentitySignInException : Exception
    {
        public AzureIdentitySignInException(string message, IReadOnlyList<string> sourceErrors)
            : base(message)
        {
            SourceErrors = sourceErrors;
        }

        /// <summary>
        /// One line per sign-in source explaining why it could not provide a token
        /// </summary>
        public IReadOnlyList<string> SourceErrors { get; }
    }

    public class AzureIdentitySignInResult
    {
        public string Account { get; internal set; }
        public AzureIdentitySource Source { get; internal set; }
    }

    /// <summary>
    /// Gets Dataverse tokens from a sign-in that already exists on this computer (managed identity,
    /// Azure CLI, Visual Studio or Azure PowerShell) and caches them until shortly before they expire
    /// </summary>
    public sealed class AzureIdentityTokenProvider
    {
        private static readonly AzureIdentitySource[] AutomaticOrder =
        {
            AzureIdentitySource.ManagedIdentity,
            AzureIdentitySource.AzureCli,
            AzureIdentitySource.VisualStudio,
            AzureIdentitySource.AzurePowerShell
        };

        private static readonly TimeSpan RefreshMargin = TimeSpan.FromMinutes(5);

        private readonly AzureIdentitySource source;
        private readonly string tenantId;
        private readonly object sync = new object();
        private readonly Dictionary<string, AccessToken> tokens = new Dictionary<string, AccessToken>(StringComparer.OrdinalIgnoreCase);
        private TokenCredential credential;
        private AzureIdentitySource activeSource;

        public AzureIdentityTokenProvider(AzureIdentitySource source, string tenantId = null)
        {
            this.source = source;
            this.tenantId = string.IsNullOrWhiteSpace(tenantId) ? null : tenantId.Trim();
        }

        public string GetAccessToken(string resourceUrl)
        {
            var scope = GetScope(resourceUrl);

            lock (sync)
            {
                if (tokens.TryGetValue(scope, out var cached) && cached.ExpiresOn - RefreshMargin > DateTimeOffset.UtcNow)
                {
                    return cached.Token;
                }

                var token = Acquire(scope);
                tokens[scope] = token;
                return token.Token;
            }
        }

        /// <summary>
        /// Gets a token for the environment and reports who it was issued to and which source provided it
        /// </summary>
        public AzureIdentitySignInResult SignIn(string resourceUrl)
        {
            var token = GetAccessToken(resourceUrl);

            lock (sync)
            {
                return new AzureIdentitySignInResult
                {
                    Account = GetAccountName(token),
                    Source = activeSource
                };
            }
        }

        internal static string GetAccountName(string jwt)
        {
            try
            {
                var payload = jwt.Split('.')[1].Replace('-', '+').Replace('_', '/');
                payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
                var claims = JObject.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(payload)));

                foreach (var claim in new[] { "upn", "unique_name", "preferred_username", "email", "appid", "oid" })
                {
                    var value = claims[claim]?.ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        return value;
                    }
                }
            }
            catch (Exception)
            {
                // The token is opaque to us; the account name is only informative
            }

            return null;
        }

        internal static string GetScope(string resourceUrl)
        {
            var uri = new Uri(resourceUrl);
            return $"{uri.GetLeftPart(UriPartial.Authority)}/.default";
        }

        private static string Describe(AzureIdentitySource source, Exception error)
        {
            var message = error.Message ?? string.Empty;
            var unavailable = error is CredentialUnavailableException;

            switch (source)
            {
                case AzureIdentitySource.ManagedIdentity when unavailable:
                    return "Managed identity: not available on this computer.";

                case AzureIdentitySource.AzureCli when Contains(message, "az login"):
                    return "Azure CLI: not signed in. Run \"az login\" and try again.";

                case AzureIdentitySource.AzureCli when Contains(message, "not installed"):
                    return "Azure CLI: not installed.";

                case AzureIdentitySource.VisualStudio when Contains(message, "can't be accessed") || Contains(message, "Unable to read Visual Studio"):
                    return "Visual Studio: not installed or no account is signed in.";

                case AzureIdentitySource.AzurePowerShell when Contains(message, "Connect-AzAccount"):
                    return "Azure PowerShell: not signed in. Run \"Connect-AzAccount\" and try again.";

                case AzureIdentitySource.AzurePowerShell when Contains(message, "not installed"):
                    return "Azure PowerShell: not installed.";
            }

            var firstLine = message.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim();
            return $"{source.GetDisplayName()}: {firstLine}";
        }

        private static bool Contains(string text, string value)
        {
            return text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private AccessToken Acquire(string scope)
        {
            var context = new TokenRequestContext(new[] { scope });

            if (credential != null)
            {
                try
                {
                    return credential.GetToken(context, CancellationToken.None);
                }
                catch (Exception error) when (error is CredentialUnavailableException || error is AuthenticationFailedException)
                {
                    if (source != AzureIdentitySource.Automatic)
                    {
                        var errorLines = new[] { Describe(source, error) };
                        throw new AzureIdentitySignInException(BuildMessage(errorLines), errorLines);
                    }

                    // The source that worked before is gone (for example after "az logout"); look again
                    credential = null;
                }
            }

            var errors = new List<string>();
            foreach (var candidate in source == AzureIdentitySource.Automatic ? AutomaticOrder : new[] { source })
            {
                var candidateCredential = CreateCredential(candidate);
                try
                {
                    var token = candidateCredential.GetToken(context, CancellationToken.None);
                    credential = candidateCredential;
                    activeSource = candidate;
                    return token;
                }
                catch (Exception error) when (error is CredentialUnavailableException || error is AuthenticationFailedException)
                {
                    errors.Add(Describe(candidate, error));
                }
            }

            throw new AzureIdentitySignInException(BuildMessage(errors), errors);
        }

        private string BuildMessage(IEnumerable<string> errors)
        {
            var heading = source == AzureIdentitySource.Automatic
                ? "Could not get a token from any sign-in on this computer:"
                : $"Could not get a token from {source.GetDisplayName()}:";

            return heading + Environment.NewLine + string.Join(Environment.NewLine, errors.Select(e => " - " + e));
        }

        private TokenCredential CreateCredential(AzureIdentitySource candidate)
        {
            switch (candidate)
            {
                case AzureIdentitySource.ManagedIdentity:
                    return new ManagedIdentityCredential(default(string));

                case AzureIdentitySource.AzureCli:
                    return new AzureCliCredential(new AzureCliCredentialOptions { TenantId = tenantId, ProcessTimeout = TimeSpan.FromSeconds(30) });

                case AzureIdentitySource.VisualStudio:
                    return new VisualStudioCredential(new VisualStudioCredentialOptions { TenantId = tenantId });

                case AzureIdentitySource.AzurePowerShell:
                    return new AzurePowerShellCredential(new AzurePowerShellCredentialOptions { TenantId = tenantId, ProcessTimeout = TimeSpan.FromSeconds(30) });

                default:
                    throw new ArgumentOutOfRangeException(nameof(candidate));
            }
        }
    }
}
