using McTools.Xrm.Connection.AzureIdentity;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace McTools.Xrm.Connection.WinForms.CustomControls
{
    public partial class ConnectionAzureIdentityControl : UserControl, IConnectionWizardControl
    {
        private readonly string resourceUrl;

        public ConnectionAzureIdentityControl(string resourceUrl)
        {
            InitializeComponent();

            this.resourceUrl = resourceUrl;
            lblDescription.Text = $@"XrmToolBox gets tokens for {resourceUrl} from a sign-in you already have on this computer. No password or secret is stored with the connection.";

            cbbSource.Items.AddRange(Enum.GetValues(typeof(AzureIdentitySource))
                .Cast<AzureIdentitySource>()
                .Select(s => (object)new SourceItem(s))
                .ToArray());
            cbbSource.SelectedIndex = 0;

            var tt = new ToolTip();
            tt.SetToolTip(cbbSource, @"Automatic tries managed identity, Azure CLI, Visual Studio and Azure PowerShell in that order");
            tt.SetToolTip(txtTenantId, @"Leave empty to use the tenant of the account you're signed in with");
        }

        public AzureIdentitySource Source
        {
            get => ((SourceItem)cbbSource.SelectedItem).Source;
            set => cbbSource.SelectedItem = cbbSource.Items.Cast<SourceItem>().First(i => i.Source == value);
        }

        public string TenantId
        {
            get => string.IsNullOrWhiteSpace(txtTenantId.Text) ? null : txtTenantId.Text.Trim();
            set => txtTenantId.Text = value;
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            btnTest.Enabled = false;
            lblResult.Text = @"Signing in...";

            var bw = new BackgroundWorker();
            bw.DoWork += (s, evt) =>
            {
                var args = (Tuple<AzureIdentitySource, string>)evt.Argument;
                evt.Result = new AzureIdentityTokenProvider(args.Item1, args.Item2).SignIn(resourceUrl);
            };
            bw.RunWorkerCompleted += (s, evt) =>
            {
                btnTest.Enabled = true;

                if (evt.Error is AzureIdentitySignInException signInError)
                {
                    lblResult.Text = string.Join(Environment.NewLine, signInError.SourceErrors);
                }
                else if (evt.Error != null)
                {
                    lblResult.Text = evt.Error.Message;
                }
                else
                {
                    var result = (AzureIdentitySignInResult)evt.Result;
                    lblResult.Text = $@"✔ Signed in as {result.Account ?? "an unnamed account"} (via {result.Source.GetDisplayName()})";
                }
            };
            bw.RunWorkerAsync(Tuple.Create(Source, TenantId));
        }

        private class SourceItem
        {
            public SourceItem(AzureIdentitySource source)
            {
                Source = source;
            }

            public AzureIdentitySource Source { get; }

            public override string ToString() => Source.GetDisplayName();
        }
    }
}
