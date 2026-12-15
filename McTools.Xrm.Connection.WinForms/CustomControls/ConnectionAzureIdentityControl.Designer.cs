namespace McTools.Xrm.Connection.WinForms.CustomControls
{
    partial class ConnectionAzureIdentityControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblDescription = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblSource = new System.Windows.Forms.Label();
            this.cbbSource = new System.Windows.Forms.ComboBox();
            this.lblTenantId = new System.Windows.Forms.Label();
            this.txtTenantId = new System.Windows.Forms.TextBox();
            this.btnTest = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDescription
            // 
            this.lblDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDescription.Location = new System.Drawing.Point(0, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.lblDescription.Size = new System.Drawing.Size(982, 75);
            this.lblDescription.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 327F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.lblSource, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.cbbSource, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblTenantId, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtTenantId, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnTest, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblResult, 1, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 75);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 47F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 47F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(982, 210);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // lblSource
            // 
            this.lblSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSource.Location = new System.Drawing.Point(4, 0);
            this.lblSource.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(319, 47);
            this.lblSource.TabIndex = 0;
            this.lblSource.Text = "Sign-in source";
            this.lblSource.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbbSource
            // 
            this.cbbSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbbSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSource.Location = new System.Drawing.Point(331, 8);
            this.cbbSource.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.cbbSource.Name = "cbbSource";
            this.cbbSource.Size = new System.Drawing.Size(647, 33);
            this.cbbSource.TabIndex = 1;
            // 
            // lblTenantId
            // 
            this.lblTenantId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTenantId.Location = new System.Drawing.Point(4, 47);
            this.lblTenantId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTenantId.Name = "lblTenantId";
            this.lblTenantId.Size = new System.Drawing.Size(319, 47);
            this.lblTenantId.TabIndex = 2;
            this.lblTenantId.Text = "Tenant ID (optional)";
            this.lblTenantId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTenantId
            // 
            this.txtTenantId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTenantId.Location = new System.Drawing.Point(331, 55);
            this.txtTenantId.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.txtTenantId.Name = "txtTenantId";
            this.txtTenantId.Size = new System.Drawing.Size(647, 31);
            this.txtTenantId.TabIndex = 3;
            // 
            // btnTest
            // 
            this.btnTest.AutoSize = true;
            this.btnTest.Location = new System.Drawing.Point(4, 102);
            this.btnTest.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(160, 40);
            this.btnTest.TabIndex = 4;
            this.btnTest.Text = "Test sign-in";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // lblResult
            // 
            this.lblResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblResult.Location = new System.Drawing.Point(331, 102);
            this.lblResult.Margin = new System.Windows.Forms.Padding(4, 8, 4, 0);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(647, 138);
            this.lblResult.TabIndex = 5;
            // 
            // ConnectionAzureIdentityControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.lblDescription);
            this.Name = "ConnectionAzureIdentityControl";
            this.Size = new System.Drawing.Size(982, 285);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.ComboBox cbbSource;
        private System.Windows.Forms.Label lblTenantId;
        private System.Windows.Forms.TextBox txtTenantId;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Label lblResult;
    }
}
