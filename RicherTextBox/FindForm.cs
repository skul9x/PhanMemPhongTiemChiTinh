using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RicherTextBox
{
	// Token: 0x02000002 RID: 2
	public partial class FindForm : Form
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		// (set) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public RichTextBox RtbInstance
		{
			get
			{
				return this.rtbInstance;
			}
			set
			{
				this.rtbInstance = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002084 File Offset: 0x00000284
		// (set) Token: 0x06000003 RID: 3 RVA: 0x00002074 File Offset: 0x00000274
		public string InitialText
		{
			get
			{
				return this.txtSearchText.Text;
			}
			set
			{
				this.txtSearchText.Text = value;
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020A1 File Offset: 0x000002A1
		public FindForm()
		{
			this.InitializeComponent();
			base.TopMost = true;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020D0 File Offset: 0x000002D0
		private void rtbInstance_SelectionChanged(object sender, EventArgs e)
		{
			this.lastFound = this.rtbInstance.SelectionStart;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000020E4 File Offset: 0x000002E4
		private void btnDone_Click(object sender, EventArgs e)
		{
			this.rtbInstance.SelectionChanged -= this.rtbInstance_SelectionChanged;
			base.Close();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002108 File Offset: 0x00000308
		private void btnFindNext_Click(object sender, EventArgs e)
		{
			RichTextBoxFinds options = RichTextBoxFinds.None;
			if (this.chkMatchCase.Checked)
			{
				options |= RichTextBoxFinds.MatchCase;
			}
			if (this.chkWholeWord.Checked)
			{
				options |= RichTextBoxFinds.WholeWord;
			}
			int index = this.rtbInstance.Find(this.txtSearchText.Text, this.lastFound, options);
			this.lastFound += this.txtSearchText.Text.Length;
			if (index >= 0)
			{
				this.rtbInstance.Parent.Focus();
			}
			else
			{
				MessageBox.Show("Search string not found", "Find", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.lastFound = 0;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021B8 File Offset: 0x000003B8
		private void FindForm_Load(object sender, EventArgs e)
		{
			if (this.rtbInstance != null)
			{
				this.rtbInstance.SelectionChanged += this.rtbInstance_SelectionChanged;
			}
		}

		// Token: 0x04000001 RID: 1
		private int lastFound = 0;

		// Token: 0x04000002 RID: 2
		private RichTextBox rtbInstance = null;
	}
}
