using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

namespace Microsoft.VisualBasic.MyServices.Internal
{
	// Token: 0x020000DE RID: 222
	internal partial class ProgressDialog : Form
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600087F RID: 2175 RVA: 0x0003E308 File Offset: 0x0003D308
		// (remove) Token: 0x06000880 RID: 2176 RVA: 0x0003E324 File Offset: 0x0003D324
		public event ProgressDialog.UserHitCancelEventHandler UserHitCancel;

		// Token: 0x06000881 RID: 2177 RVA: 0x0003E340 File Offset: 0x0003D340
		public ProgressDialog()
		{
			base.FormClosing += this.ProgressDialog_FormClosing;
			base.Resize += this.ProgressDialog_Resize;
			base.Shown += this.ProgressDialog_Activated;
			this.m_Canceled = false;
			this.m_FormClosableSemaphore = new ManualResetEvent(false);
			this.InitializeComponent();
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0003E3A8 File Offset: 0x0003D3A8
		public void Increment(int incrementAmount)
		{
			this.ProgressBarWork.Increment(incrementAmount);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0003E3B8 File Offset: 0x0003D3B8
		public void CloseDialog()
		{
			this.m_CloseDialogInvoked = true;
			this.Close();
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0003E3C8 File Offset: 0x0003D3C8
		public void ShowProgressDialog()
		{
			try
			{
				if (!this.m_Closing)
				{
					this.ShowDialog();
				}
			}
			finally
			{
				this.FormClosableSemaphore.Set();
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x0003E404 File Offset: 0x0003D404
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x0003E41C File Offset: 0x0003D41C
		public string LabelText
		{
			get
			{
				return this.LabelInfo.Text;
			}
			set
			{
				this.LabelInfo.Text = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x0003E42C File Offset: 0x0003D42C
		public ManualResetEvent FormClosableSemaphore
		{
			get
			{
				return this.m_FormClosableSemaphore;
			}
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0003E440 File Offset: 0x0003D440
		public void IndicateClosing()
		{
			this.m_Closing = true;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x0003E44C File Offset: 0x0003D44C
		public bool UserCanceledTheDialog
		{
			get
			{
				return this.m_Canceled;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0003E460 File Offset: 0x0003D460
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.Style |= 262144;
				return createParams;
			}
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0003E488 File Offset: 0x0003D488
		private void ButtonCloseDialog_Click(object sender, EventArgs e)
		{
			this.ButtonCloseDialog.Enabled = false;
			this.m_Canceled = true;
			ProgressDialog.UserHitCancelEventHandler userHitCancelEvent = this.UserHitCancelEvent;
			if (userHitCancelEvent != null)
			{
				userHitCancelEvent();
			}
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0003E4B8 File Offset: 0x0003D4B8
		private void ProgressDialog_FormClosing(object sender, FormClosingEventArgs e)
		{
			if ((e.CloseReason == CloseReason.UserClosing & !this.m_CloseDialogInvoked) && (this.ProgressBarWork.Value < 100 & !this.m_Canceled))
			{
				e.Cancel = true;
				this.m_Canceled = true;
				ProgressDialog.UserHitCancelEventHandler userHitCancelEvent = this.UserHitCancelEvent;
				if (userHitCancelEvent != null)
				{
					userHitCancelEvent();
				}
			}
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0003E514 File Offset: 0x0003D514
		private void ProgressDialog_Resize(object sender, EventArgs e)
		{
			Control labelInfo = this.LabelInfo;
			Size maximumSize = new Size(checked(this.ClientSize.Width - 20), 0);
			labelInfo.MaximumSize = maximumSize;
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0003E548 File Offset: 0x0003D548
		private void ProgressDialog_Activated(object sender, EventArgs e)
		{
			this.m_FormClosableSemaphore.Set();
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x0003E578 File Offset: 0x0003D578
		// (set) Token: 0x06000891 RID: 2193 RVA: 0x0003E58C File Offset: 0x0003D58C
		internal virtual Label LabelInfo
		{
			get
			{
				return this._LabelInfo;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._LabelInfo = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x0003E598 File Offset: 0x0003D598
		// (set) Token: 0x06000893 RID: 2195 RVA: 0x0003E5AC File Offset: 0x0003D5AC
		internal virtual ProgressBar ProgressBarWork
		{
			get
			{
				return this._ProgressBarWork;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ProgressBarWork = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x0003E5B8 File Offset: 0x0003D5B8
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x0003E5CC File Offset: 0x0003D5CC
		internal virtual Button ButtonCloseDialog
		{
			get
			{
				return this._ButtonCloseDialog;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (this._ButtonCloseDialog != null)
				{
					this._ButtonCloseDialog.Click -= this.ButtonCloseDialog_Click;
				}
				this._ButtonCloseDialog = value;
				if (this._ButtonCloseDialog != null)
				{
					this._ButtonCloseDialog.Click += this.ButtonCloseDialog_Click;
				}
			}
		}

		// Token: 0x04000681 RID: 1665
		private bool m_Closing;

		// Token: 0x04000682 RID: 1666
		private bool m_Canceled;

		// Token: 0x04000683 RID: 1667
		private ManualResetEvent m_FormClosableSemaphore;

		// Token: 0x04000684 RID: 1668
		private bool m_CloseDialogInvoked;

		// Token: 0x04000685 RID: 1669
		private const int WS_THICKFRAME = 262144;

		// Token: 0x04000686 RID: 1670
		private const int BORDER_SIZE = 20;

		// Token: 0x04000687 RID: 1671
		[AccessedThroughProperty("LabelInfo")]
		private Label _LabelInfo;

		// Token: 0x04000688 RID: 1672
		[AccessedThroughProperty("ProgressBarWork")]
		private ProgressBar _ProgressBarWork;

		// Token: 0x04000689 RID: 1673
		[AccessedThroughProperty("ButtonCloseDialog")]
		private Button _ButtonCloseDialog;

		// Token: 0x020000DF RID: 223
		// (Invoke) Token: 0x0600089A RID: 2202
		public delegate void UserHitCancelEventHandler();
	}
}
