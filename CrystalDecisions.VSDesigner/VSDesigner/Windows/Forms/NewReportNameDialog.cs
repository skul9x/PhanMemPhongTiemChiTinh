using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CrystalDecisions.VSDesigner.Util;

namespace CrystalDecisions.VSDesigner.Windows.Forms
{
	// Token: 0x0200002C RID: 44
	internal partial class NewReportNameDialog : DesignTimeForm
	{
		// Token: 0x060001B9 RID: 441 RVA: 0x0000D934 File Offset: 0x0000C934
		public NewReportNameDialog(string defaultReportName, IUIService uiService)
		{
			this.InitializeComponent();
			this.txtReportName.Text = defaultReportName;
			if (uiService != null)
			{
				Font font = uiService.Styles["DialogFont"] as Font;
				if (font != null)
				{
					this.Font = font;
				}
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000D9A9 File Offset: 0x0000C9A9
		public NewReportNameDialog()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000D9D4 File Offset: 0x0000C9D4
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000D9EC File Offset: 0x0000C9EC
		public string ReportName
		{
			get
			{
				return this.m_rptName;
			}
			set
			{
				this.m_rptName = value;
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000DD4A File Offset: 0x0000CD4A
		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.m_bCancelHideReportNameDialog = false;
			base.Close();
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000DD5C File Offset: 0x0000CD5C
		protected void Form1_Cancel(object sender, CancelEventArgs e)
		{
			if (this.m_bCancelHideReportNameDialog)
			{
				e.Cancel = true;
				this.m_bCancelHideReportNameDialog = false;
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000DD88 File Offset: 0x0000CD88
		private void btnOK_Click(object sender, EventArgs e)
		{
			if (this.txtReportName.Text.Length > 0)
			{
				this.m_bCancelHideReportNameDialog = false;
				this.ReportName = this.txtReportName.Text;
				if (!this.ReportName.EndsWith(".rpt"))
				{
					this.ReportName += ".rpt";
					this.txtReportName.Text = this.ReportName;
				}
				if (FileNameValidator.Validate(this.ReportName, false, true))
				{
					base.Close();
				}
				else
				{
					this.m_bCancelHideReportNameDialog = true;
				}
				this.txtReportName.Focus();
			}
			else
			{
				this.txtReportName.Focus();
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000DE54 File Offset: 0x0000CE54
		private void txtReportName_TextChanged(object sender, EventArgs e)
		{
			string text = this.txtReportName.Text;
			if (text.Length == 0 || text.StartsWith("."))
			{
				this.txtReportName.Focus();
				this.btnOK.Enabled = false;
				base.TabStop = false;
			}
			else
			{
				this.btnOK.Enabled = true;
				base.TabStop = true;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000DEC8 File Offset: 0x0000CEC8
		protected override string HelpKeyword
		{
			get
			{
				return "crystaldecisions.vsdesigner.10.2.addnewreportdialogbox";
			}
		}

		// Token: 0x04000186 RID: 390
		private string m_rptName = string.Empty;
	}
}
