using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RicherTextBox
{
	// Token: 0x02000004 RID: 4
	public partial class ReplaceForm : FindForm
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000028D0 File Offset: 0x00000AD0
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000028C5 File Offset: 0x00000AC5
		public new RichTextBox RtbInstance
		{
			get
			{
				return base.RtbInstance;
			}
			set
			{
				base.RtbInstance = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (set) Token: 0x0600001D RID: 29 RVA: 0x000028E8 File Offset: 0x00000AE8
		public new string InitialText
		{
			set
			{
				base.InitialText = value;
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000028F3 File Offset: 0x00000AF3
		public ReplaceForm()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000290C File Offset: 0x00000B0C
		private void btnReplace_Click(object sender, EventArgs e)
		{
			if (this.RtbInstance.SelectionLength > 0)
			{
				int start = this.RtbInstance.SelectionStart;
				int len = this.RtbInstance.SelectionLength;
				this.RtbInstance.Text = this.RtbInstance.Text.Remove(start, len);
				this.RtbInstance.Text = this.RtbInstance.Text.Insert(start, this.txtReplace.Text);
				this.RtbInstance.Focus();
			}
		}
	}
}
