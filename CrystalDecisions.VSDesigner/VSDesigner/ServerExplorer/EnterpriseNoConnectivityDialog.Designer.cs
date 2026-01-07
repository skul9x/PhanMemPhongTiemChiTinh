namespace CrystalDecisions.VSDesigner.ServerExplorer
{
	// Token: 0x02000017 RID: 23
	public partial class EnterpriseNoConnectivityDialog : global::System.Windows.Forms.Form
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x00005E2C File Offset: 0x00004E2C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.components != null)
				{
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005E68 File Offset: 0x00004E68
		private void InitializeComponent()
		{
			this.LearnMoreLinkLabel = new global::System.Windows.Forms.LinkLabel();
			this.label1 = new global::System.Windows.Forms.Label();
			this.OKButton = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.LearnMoreLinkLabel.Anchor = (global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.LearnMoreLinkLabel.Location = new global::System.Drawing.Point(12, 127);
			this.LearnMoreLinkLabel.Name = "LearnMoreLinkLabel";
			this.LearnMoreLinkLabel.Size = new global::System.Drawing.Size(419, 54);
			this.LearnMoreLinkLabel.TabIndex = 2;
			this.LearnMoreLinkLabel.TabStop = true;
			this.LearnMoreLinkLabel.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("ID_SERVEREXPLORER_CE_NOCONNECTIVITYDIALOG_FINDOUTMORE");
			this.LearnMoreLinkLabel.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LearnMoreLinkLabel_LinkClicked);
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label1.Location = new global::System.Drawing.Point(12, 9);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(419, 118);
			this.label1.TabIndex = 0;
			this.label1.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("ID_SERVEREXPLORER_CE_NOCONNECTIVITYDIALOG_ENTERPRISECONNECTIVITYNOTDETECTED");
			this.OKButton.AutoSize = true;
			this.OKButton.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.OKButton.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.OKButton.Location = new global::System.Drawing.Point(184, 184);
			this.OKButton.Name = "OKButton";
			this.OKButton.Size = new global::System.Drawing.Size(75, 23);
			this.OKButton.TabIndex = 1;
			this.OKButton.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_SERVEREXPLORER_CE_LOGINDLG_OK");
			this.OKButton.UseVisualStyleBackColor = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.ShowInTaskbar = false;
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.AutoSize = true;
			base.CancelButton = this.OKButton;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(8f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(443, 219);
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			base.Controls.Add(this.OKButton);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.LearnMoreLinkLabel);
			base.Name = "Form1";
			this.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("ID_SERVEREXPLORER_CE_NOCONNECTIVITYDIALOG_TITLE");
			base.ResumeLayout(false);
		}

		// Token: 0x0400012C RID: 300
		private global::System.Windows.Forms.LinkLabel LearnMoreLinkLabel;

		// Token: 0x0400012D RID: 301
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400012E RID: 302
		private global::System.Windows.Forms.Button OKButton;

		// Token: 0x0400012F RID: 303
		private global::System.ComponentModel.Container components = null;
	}
}
