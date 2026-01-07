using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using CommonLibrary;
using DbLinq;
using DbLinq.Factory;
using DbMetal.Generator;

namespace DbMetal
{
	// Token: 0x02000009 RID: 9
	public partial class CodeGenerator : Form
	{
		// Token: 0x0600005C RID: 92 RVA: 0x0000748A File Offset: 0x0000568A
		public CodeGenerator()
		{
			this.InitializeComponent();
			base.KeyDown += this.CodeGenerator_KeyDown;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000074B8 File Offset: 0x000056B8
		private void CodeGenerator_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdCancel.PerformClick();
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000074E4 File Offset: 0x000056E4
		private void StartGeneratingCode()
		{
			globalModule.FinishProcess = false;
			string[] args = new string[]
			{
				"-Provider=SQLServer"
			};
			Reference.DbLinqLocalizations();
			IProcessor processor = ObjectFactory.Get<IProcessor>();
			processor.Process(args);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00007520 File Offset: 0x00005720
		private void ProcessStatus()
		{
			base.EndInvoke(this._ar);
			Application.DoEvents();
			try
			{
				while (!globalModule.FinishProcess)
				{
					Application.DoEvents();
					this.Status = globalModule.CurrCoderGenStatus;
					Application.DoEvents();
				}
				this.Status = "Code Generating has just finished. Please check again. Thanks for using it...";
				this.pictureBox1.Visible = false;
				this.cmdStart.Text = "Start again";
				this.lblDir.Visible = true;
				this.txtDir.Visible = true;
				this.cmdDir.Visible = true;
				this.Cursor = Cursors.Default;
			}
			catch (Exception ex)
			{
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00007608 File Offset: 0x00005808
		// (set) Token: 0x06000060 RID: 96 RVA: 0x000075EC File Offset: 0x000057EC
		public string Status
		{
			get
			{
				return this.lblStatus.Text;
			}
			set
			{
				this.lblStatus.Text = value;
				this.lblStatus.Refresh();
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00007628 File Offset: 0x00005828
		private void cmdStart_Click(object sender, EventArgs e)
		{
			this.Cursor = Cursors.WaitCursor;
			this.pictureBox1.Visible = true;
			this.lblDir.Visible = false;
			this.txtDir.Visible = false;
			this.cmdDir.Visible = false;
			Thread thread = new Thread(new ThreadStart(this.StartGeneratingCode));
			thread.Start();
			Application.DoEvents();
			this._ar = base.BeginInvoke(new CodeGenerator.StartupCallBack(new ThreadStart(this, ldftn(ProcessStatus)).Invoke));
			Application.DoEvents();
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000076C0 File Offset: 0x000058C0
		private void frmCreateVirtualDatabase_Load(object sender, EventArgs e)
		{
			this.Status = "Plz choose Dir and press start to begin Generating Objects...";
			this.pictureBox1.Visible = false;
			this.lblDir.Visible = true;
			this.txtDir.Visible = true;
			this.cmdDir.Visible = true;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000770E File Offset: 0x0000590E
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00007718 File Offset: 0x00005918
		private void lnkAbout_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Utility.ShowMsg("This AutoCodeGen is written by CuongDV \nThis tool will generate Object pair including ObjectController and ObjectInfor based on Database.Tables\nThanks for using it!\nContact: 0904648006(CuongDV) or 0904110280(HungND)");
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00007728 File Offset: 0x00005928
		private void cmdDir_Click(object sender, EventArgs e)
		{
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				this.txtDir.Text = folderBrowserDialog.SelectedPath;
				CodeGenerator.Dir = folderBrowserDialog.SelectedPath;
			}
		}

		// Token: 0x04000009 RID: 9
		public static string ConnStr = "workstation id=(local);initial catalog=his;uid=1;pwd=1";

		// Token: 0x0400000A RID: 10
		public static string Dir = "C:\\";

		// Token: 0x0400000B RID: 11
		private IAsyncResult _ar;

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x0600006B RID: 107
		private delegate void StartupCallBack();
	}
}
