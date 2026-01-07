using System;
using System.Net;

namespace Microsoft.VisualBasic.Devices
{
	// Token: 0x0200002D RID: 45
	internal class WebClientExtended : WebClient
	{
		// Token: 0x06000183 RID: 387 RVA: 0x00007E28 File Offset: 0x00006E28
		public WebClientExtended()
		{
			this.m_Timeout = 100000;
		}

		// Token: 0x17000069 RID: 105
		// (set) Token: 0x06000184 RID: 388 RVA: 0x00007E3C File Offset: 0x00006E3C
		public int Timeout
		{
			set
			{
				this.m_Timeout = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00007E48 File Offset: 0x00006E48
		public bool UseNonPassiveFtp
		{
			set
			{
				this.m_UseNonPassiveFtp = value;
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00007E54 File Offset: 0x00006E54
		protected override WebRequest GetWebRequest(Uri address)
		{
			WebRequest webRequest = base.GetWebRequest(address);
			if (webRequest != null)
			{
				webRequest.Timeout = this.m_Timeout;
				if (this.m_UseNonPassiveFtp)
				{
					FtpWebRequest ftpWebRequest = webRequest as FtpWebRequest;
					if (ftpWebRequest != null)
					{
						ftpWebRequest.UsePassive = false;
					}
				}
				HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
				if (httpWebRequest != null)
				{
					httpWebRequest.AllowAutoRedirect = false;
				}
			}
			return webRequest;
		}

		// Token: 0x0400010E RID: 270
		private int m_Timeout;

		// Token: 0x0400010F RID: 271
		private bool m_UseNonPassiveFtp;
	}
}
