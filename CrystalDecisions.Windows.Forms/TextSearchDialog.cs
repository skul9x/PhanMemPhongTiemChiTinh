using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200002B RID: 43
	public partial class TextSearchDialog : CommonForm
	{
		// Token: 0x060002A4 RID: 676 RVA: 0x00010EDE File Offset: 0x0000FEDE
		public TextSearchDialog()
		{
			this.InitForm();
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00010EFB File Offset: 0x0000FEFB
		public void addEventOKHandler(TextSearchDialog.Event_OK okHandler)
		{
			this.findNextEventHandler = okHandler;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00010F05 File Offset: 0x0000FF05
		public void addEventCancelHandler(TextSearchDialog.Event_Cancel cancelHandler)
		{
			this.cancelEventHandler = cancelHandler;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00010F10 File Offset: 0x0000FF10
		private void InitForm()
		{
			this.label1 = new Label();
			this.Cancel_Button = new Button();
			this.FindNext_Button = new Button();
			this.SearchTextBox = new TextBox();
			base.AcceptButton = this.FindNext_Button;
			base.CancelButton = this.Cancel_Button;
			this.Text = CRViewerSys.GetString("ID_SEARCH");
			base.Size = new Size(357, 140);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.StartPosition = FormStartPosition.CenterParent;
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.ShowInTaskbar = false;
			this.label1.Text = CRViewerSys.GetString("IDC_FINDWHAT_LABEL");
			this.label1.Size = new Size(200, 22);
			this.label1.Location = new Point(15, 16);
			this.SearchTextBox.Size = new Size(200, 22);
			this.SearchTextBox.TabIndex = 0;
			this.SearchTextBox.Location = new Point(15, 40);
			this.FindNext_Button.Text = CRViewerSys.GetString("IDC_FINDNEXT");
			this.FindNext_Button.Size = new Size(105, 25);
			this.FindNext_Button.TabIndex = 0;
			this.FindNext_Button.Location = new Point(230, 40);
			this.FindNext_Button.Click += this.FindNext_Button_Click;
			this.Cancel_Button.Text = CRViewerSys.GetString("IDCANCEL");
			this.Cancel_Button.Size = new Size(105, 25);
			this.Cancel_Button.TabIndex = 1;
			this.Cancel_Button.Location = new Point(230, 68);
			this.Cancel_Button.Click += this.Cancel_Button_Click;
			base.Controls.Add(this.SearchTextBox);
			base.Controls.Add(this.FindNext_Button);
			base.Controls.Add(this.Cancel_Button);
			base.Controls.Add(this.label1);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00011148 File Offset: 0x00010148
		private void Cancel_Button_Click(object sender, EventArgs e)
		{
			this.cancelEventHandler();
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00011158 File Offset: 0x00010158
		private void FindNext_Button_Click(object sender, EventArgs e)
		{
			if (this.SearchTextBox.Text == null || this.SearchTextBox.Text == string.Empty)
			{
				MessageBox.Show(CRViewerSys.GetString("IDS_ENTERSEARCHSTRING"), CRViewerSys.GetString("IDS_MSG_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				this.Cursor = Cursors.WaitCursor;
				this.findNextEventHandler(this.SearchTextBox.Text);
				this.Cursor = Cursors.Arrow;
				this.SearchTextBox.SendToBack();
				this.SearchTextBox.TabIndex = 2;
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x000111FA File Offset: 0x000101FA
		private void TextSearchDialog_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060002AC RID: 684 RVA: 0x000111FD File Offset: 0x000101FD
		public void DoModal()
		{
			base.ShowDialog(base.Owner);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00011210 File Offset: 0x00010210
		public static void Main(string[] args)
		{
			if (args == null)
			{
			}
			TextSearchDialog textSearchDialog = new TextSearchDialog();
			textSearchDialog.ShowDialog();
		}

		// Token: 0x040000E0 RID: 224
		private Label label1;

		// Token: 0x040000E1 RID: 225
		private Button Cancel_Button;

		// Token: 0x040000E2 RID: 226
		private Button FindNext_Button;

		// Token: 0x040000E3 RID: 227
		private TextBox SearchTextBox;

		// Token: 0x040000E4 RID: 228
		private TextSearchDialog.Event_OK findNextEventHandler;

		// Token: 0x040000E5 RID: 229
		private TextSearchDialog.Event_Cancel cancelEventHandler;

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x060002AF RID: 687
		public delegate void Event_OK(string text);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x060002B3 RID: 691
		public delegate void Event_Cancel();
	}
}
