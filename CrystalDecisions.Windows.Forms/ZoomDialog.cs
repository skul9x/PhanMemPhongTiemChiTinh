using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200003B RID: 59
	public partial class ZoomDialog : CommonForm
	{
		// Token: 0x0600033F RID: 831 RVA: 0x000174D0 File Offset: 0x000164D0
		public ZoomDialog()
		{
			this.InitForm();
		}

		// Token: 0x06000341 RID: 833 RVA: 0x000174ED File Offset: 0x000164ED
		public void addEventOKHandler(ZoomDialog.Event_OK okHandler)
		{
			this.okEventHandler = okHandler;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x000174F7 File Offset: 0x000164F7
		public void addEventCancelHandler(ZoomDialog.Event_Cancel cancelHandler)
		{
			this.cancelEventHandler = cancelHandler;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00017504 File Offset: 0x00016504
		private void InitForm()
		{
			this.label1 = new Label();
			this.Cancel_Button = new Button();
			this.Ok_Button = new Button();
			this.ZoomBox = new ViewerNumberEdit();
			base.AcceptButton = this.Ok_Button;
			base.CancelButton = this.Cancel_Button;
			this.Text = CRViewerSys.GetString("ID_ZOOMING");
			base.Size = new Size(357, 140);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.StartPosition = FormStartPosition.CenterParent;
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.ShowInTaskbar = false;
			this.label1.Text = CRViewerSys.GetString("IDC_ZOOMING_LABEL");
			this.label1.Size = new Size(330, 22);
			this.label1.Location = new Point(15, 16);
			this.ZoomBox.Size = new Size(200, 22);
			this.ZoomBox.TabIndex = 0;
			this.ZoomBox.Location = new Point(15, 40);
			this.Ok_Button.Text = CRViewerSys.GetString("IDOK");
			this.Ok_Button.Size = new Size(105, 25);
			this.Ok_Button.TabIndex = 0;
			this.Ok_Button.Location = new Point(230, 40);
			this.Ok_Button.Click += this.Ok_Button_Click;
			this.Cancel_Button.Text = CRViewerSys.GetString("IDCANCEL");
			this.Cancel_Button.Size = new Size(105, 25);
			this.Cancel_Button.TabIndex = 1;
			this.Cancel_Button.Location = new Point(230, 68);
			this.Cancel_Button.Click += this.Cancel_Button_Click;
			base.Controls.Add(this.ZoomBox);
			base.Controls.Add(this.Ok_Button);
			base.Controls.Add(this.Cancel_Button);
			base.Controls.Add(this.label1);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0001773C File Offset: 0x0001673C
		private void Cancel_Button_Click(object sender, EventArgs e)
		{
			this.cancelEventHandler();
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0001774C File Offset: 0x0001674C
		private void Ok_Button_Click(object sender, EventArgs e)
		{
			if (this.ZoomBox.Text == null || this.ZoomBox.Text == string.Empty)
			{
				MessageBox.Show(CRViewerSys.GetString("IDS_ENTERZOOMFACTOR"), CRViewerSys.GetString("IDS_MSG_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				this.Cursor = Cursors.WaitCursor;
				this.okEventHandler(this.ZoomBox.Text, this);
				this.Cursor = Cursors.Arrow;
				this.ZoomBox.SendToBack();
				this.ZoomBox.TabIndex = 2;
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x000177EF File Offset: 0x000167EF
		public void DoModal()
		{
			base.ShowDialog(base.Owner);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00017800 File Offset: 0x00016800
		public static void Main(string[] args)
		{
			if (args == null)
			{
			}
			ZoomDialog zoomDialog = new ZoomDialog();
			zoomDialog.ShowDialog();
		}

		// Token: 0x04000223 RID: 547
		private Label label1;

		// Token: 0x04000224 RID: 548
		private Button Cancel_Button;

		// Token: 0x04000225 RID: 549
		private Button Ok_Button;

		// Token: 0x04000226 RID: 550
		private ViewerNumberEdit ZoomBox;

		// Token: 0x04000227 RID: 551
		private ZoomDialog.Event_OK okEventHandler;

		// Token: 0x04000228 RID: 552
		private ZoomDialog.Event_Cancel cancelEventHandler;

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x06000349 RID: 841
		public delegate void Event_OK(string zoomFactorText, ZoomDialog dialog);

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x0600034D RID: 845
		public delegate void Event_Cancel();
	}
}
