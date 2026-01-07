using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000038 RID: 56
	public partial class GoToPageDialog : CommonForm
	{
		// Token: 0x0600032E RID: 814 RVA: 0x00017184 File Offset: 0x00016184
		public GoToPageDialog()
		{
			this.InitForm();
		}

		// Token: 0x06000330 RID: 816 RVA: 0x000171A1 File Offset: 0x000161A1
		public void addEventOKHandler(GoToPageDialog.Event_OK okHandler)
		{
			this.okEventHandler = okHandler;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x000171AB File Offset: 0x000161AB
		public void addEventCancelHandler(GoToPageDialog.Event_Cancel cancelHandler)
		{
			this.cancelEventHandler = cancelHandler;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x000171B8 File Offset: 0x000161B8
		private void InitForm()
		{
			this.label1 = new Label();
			this.Cancel_Button = new Button();
			this.Ok_Button = new Button();
			this.GoToBox = new ViewerNumberEdit();
			base.AcceptButton = this.Ok_Button;
			base.CancelButton = this.Cancel_Button;
			this.Text = CRViewerSys.GetString("ID_GOTOPAGE");
			base.Size = new Size(357, 140);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.StartPosition = FormStartPosition.CenterParent;
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.ShowInTaskbar = false;
			this.label1.Text = CRViewerSys.GetString("IDC_PAGENUMBER_LABEL");
			this.label1.Size = new Size(290, 22);
			this.label1.Location = new Point(15, 16);
			this.GoToBox.Size = new Size(200, 22);
			this.GoToBox.TabIndex = 0;
			this.GoToBox.Location = new Point(15, 40);
			this.Ok_Button.Text = CRViewerSys.GetString("IDOK");
			this.Ok_Button.Size = new Size(95, 25);
			this.Ok_Button.TabIndex = 0;
			this.Ok_Button.Location = new Point(230, 40);
			this.Ok_Button.Click += this.Ok_Button_Click;
			this.Cancel_Button.Text = CRViewerSys.GetString("IDCANCEL");
			this.Cancel_Button.Size = new Size(95, 25);
			this.Cancel_Button.TabIndex = 1;
			this.Cancel_Button.Location = new Point(230, 68);
			this.Cancel_Button.Click += this.Cancel_Button_Click;
			base.Controls.Add(this.GoToBox);
			base.Controls.Add(this.Ok_Button);
			base.Controls.Add(this.Cancel_Button);
			base.Controls.Add(this.label1);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x000173F0 File Offset: 0x000163F0
		private void Cancel_Button_Click(object sender, EventArgs e)
		{
			this.cancelEventHandler();
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00017400 File Offset: 0x00016400
		private void Ok_Button_Click(object sender, EventArgs e)
		{
			if (this.GoToBox.Text == null || this.GoToBox.Text == string.Empty)
			{
				MessageBox.Show(CRViewerSys.GetString("IDS_ENTERPAGENUMBER"));
			}
			else
			{
				this.Cursor = Cursors.WaitCursor;
				this.okEventHandler(this.GoToBox.Text, this);
				this.Cursor = Cursors.Arrow;
				this.GoToBox.SendToBack();
				this.GoToBox.TabIndex = 2;
			}
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00017496 File Offset: 0x00016496
		public void DoModal()
		{
			base.ShowDialog(base.Owner);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x000174A8 File Offset: 0x000164A8
		public static void Main(string[] args)
		{
			if (args == null)
			{
			}
			GoToPageDialog goToPageDialog = new GoToPageDialog();
			goToPageDialog.ShowDialog();
		}

		// Token: 0x0400021D RID: 541
		private Label label1;

		// Token: 0x0400021E RID: 542
		private Button Cancel_Button;

		// Token: 0x0400021F RID: 543
		private Button Ok_Button;

		// Token: 0x04000220 RID: 544
		private ViewerNumberEdit GoToBox;

		// Token: 0x04000221 RID: 545
		private GoToPageDialog.Event_OK okEventHandler;

		// Token: 0x04000222 RID: 546
		private GoToPageDialog.Event_Cancel cancelEventHandler;

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x06000338 RID: 824
		public delegate void Event_OK(string pageNumberText, GoToPageDialog dialog);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x0600033C RID: 828
		public delegate void Event_Cancel();
	}
}
