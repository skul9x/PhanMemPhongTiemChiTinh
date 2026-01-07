using System;
using System.ComponentModel;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Microsoft.VisualBasic.MyServices.Internal
{
	// Token: 0x020000E0 RID: 224
	internal class WebClientCopy
	{
		// Token: 0x0600089B RID: 2203 RVA: 0x0003E768 File Offset: 0x0003D768
		public WebClientCopy(WebClient client, ProgressDialog dialog)
		{
			this.m_Percentage = 0;
			this.m_WebClient = client;
			this.m_ProgressDialog = dialog;
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0003E788 File Offset: 0x0003D788
		public void DownloadFile(Uri address, string destinationFileName)
		{
			if (this.m_ProgressDialog != null)
			{
				this.m_WebClient.DownloadFileAsync(address, destinationFileName);
				this.m_ProgressDialog.ShowProgressDialog();
			}
			else
			{
				this.m_WebClient.DownloadFile(address, destinationFileName);
			}
			if (this.m_ExceptionEncounteredDuringFileTransfer != null && (this.m_ProgressDialog == null || !this.m_ProgressDialog.UserCanceledTheDialog))
			{
				throw this.m_ExceptionEncounteredDuringFileTransfer;
			}
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0003E7E8 File Offset: 0x0003D7E8
		public void UploadFile(string sourceFileName, Uri address)
		{
			if (this.m_ProgressDialog != null)
			{
				this.m_WebClient.UploadFileAsync(address, sourceFileName);
				this.m_ProgressDialog.ShowProgressDialog();
			}
			else
			{
				this.m_WebClient.UploadFile(address, sourceFileName);
			}
			if (this.m_ExceptionEncounteredDuringFileTransfer != null && (this.m_ProgressDialog == null || !this.m_ProgressDialog.UserCanceledTheDialog))
			{
				throw this.m_ExceptionEncounteredDuringFileTransfer;
			}
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0003E84C File Offset: 0x0003D84C
		private void InvokeIncrement(int progressPercentage)
		{
			if (this.m_ProgressDialog != null && this.m_ProgressDialog.IsHandleCreated)
			{
				int num = checked(progressPercentage - this.m_Percentage);
				this.m_Percentage = progressPercentage;
				if (num > 0)
				{
					this.m_ProgressDialog.BeginInvoke(new WebClientCopy.DoIncrement(this.m_ProgressDialog.Increment), new object[]
					{
						num
					});
				}
			}
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0003E8B4 File Offset: 0x0003D8B4
		private void CloseProgressDialog()
		{
			if (this.m_ProgressDialog != null)
			{
				this.m_ProgressDialog.IndicateClosing();
				if (this.m_ProgressDialog.IsHandleCreated)
				{
					this.m_ProgressDialog.BeginInvoke(new MethodInvoker(this.m_ProgressDialog.CloseDialog));
				}
				else
				{
					this.m_ProgressDialog.Close();
				}
			}
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0003E90C File Offset: 0x0003D90C
		private void m_WebClient_DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
		{
			try
			{
				if (e.Error != null)
				{
					this.m_ExceptionEncounteredDuringFileTransfer = e.Error;
				}
				if (!e.Cancelled && e.Error == null)
				{
					this.InvokeIncrement(100);
				}
			}
			finally
			{
				this.CloseProgressDialog();
			}
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0003E960 File Offset: 0x0003D960
		private void m_WebClient_DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
		{
			this.InvokeIncrement(e.ProgressPercentage);
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0003E970 File Offset: 0x0003D970
		private void m_WebClient_UploadFileCompleted(object sender, UploadFileCompletedEventArgs e)
		{
			try
			{
				if (e.Error != null)
				{
					this.m_ExceptionEncounteredDuringFileTransfer = e.Error;
				}
				if (!e.Cancelled && e.Error == null)
				{
					this.InvokeIncrement(100);
				}
			}
			finally
			{
				this.CloseProgressDialog();
			}
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0003E9C4 File Offset: 0x0003D9C4
		private void m_WebClient_UploadProgressChanged(object sender, UploadProgressChangedEventArgs e)
		{
			checked
			{
				long num = e.BytesSent * 100L / e.TotalBytesToSend;
				this.InvokeIncrement((int)num);
			}
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0003E9EC File Offset: 0x0003D9EC
		private void m_ProgressDialog_UserCancelledEvent()
		{
			this.m_WebClient.CancelAsync();
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x0003E9FC File Offset: 0x0003D9FC
		// (set) Token: 0x060008A6 RID: 2214 RVA: 0x0003EA10 File Offset: 0x0003DA10
		private virtual WebClient m_WebClient
		{
			get
			{
				return this._m_WebClient;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (this._m_WebClient != null)
				{
					this._m_WebClient.UploadProgressChanged -= this.m_WebClient_UploadProgressChanged;
					this._m_WebClient.UploadFileCompleted -= this.m_WebClient_UploadFileCompleted;
					this._m_WebClient.DownloadProgressChanged -= this.m_WebClient_DownloadProgressChanged;
					this._m_WebClient.DownloadFileCompleted -= this.m_WebClient_DownloadFileCompleted;
				}
				this._m_WebClient = value;
				if (this._m_WebClient != null)
				{
					this._m_WebClient.UploadProgressChanged += this.m_WebClient_UploadProgressChanged;
					this._m_WebClient.UploadFileCompleted += this.m_WebClient_UploadFileCompleted;
					this._m_WebClient.DownloadProgressChanged += this.m_WebClient_DownloadProgressChanged;
					this._m_WebClient.DownloadFileCompleted += this.m_WebClient_DownloadFileCompleted;
				}
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x0003EAF4 File Offset: 0x0003DAF4
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x0003EB08 File Offset: 0x0003DB08
		private virtual ProgressDialog m_ProgressDialog
		{
			get
			{
				return this._m_ProgressDialog;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (this._m_ProgressDialog != null)
				{
					this._m_ProgressDialog.UserHitCancel -= this.m_ProgressDialog_UserCancelledEvent;
				}
				this._m_ProgressDialog = value;
				if (this._m_ProgressDialog != null)
				{
					this._m_ProgressDialog.UserHitCancel += this.m_ProgressDialog_UserCancelledEvent;
				}
			}
		}

		// Token: 0x0400068B RID: 1675
		[AccessedThroughProperty("m_WebClient")]
		private WebClient _m_WebClient;

		// Token: 0x0400068C RID: 1676
		[AccessedThroughProperty("m_ProgressDialog")]
		private ProgressDialog _m_ProgressDialog;

		// Token: 0x0400068D RID: 1677
		private Exception m_ExceptionEncounteredDuringFileTransfer;

		// Token: 0x0400068E RID: 1678
		private int m_Percentage;

		// Token: 0x020000E1 RID: 225
		// (Invoke) Token: 0x060008AC RID: 2220
		private delegate void DoIncrement(int Increment);
	}
}
