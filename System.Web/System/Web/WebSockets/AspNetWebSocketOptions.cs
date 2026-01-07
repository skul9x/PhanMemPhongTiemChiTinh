using System;

namespace System.Web.WebSockets
{
	// Token: 0x020001B8 RID: 440
	public sealed class AspNetWebSocketOptions
	{
		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060016A7 RID: 5799 RVA: 0x00047EFD File Offset: 0x000460FD
		// (set) Token: 0x060016A8 RID: 5800 RVA: 0x00047F05 File Offset: 0x00046105
		public bool RequireSameOrigin { get; set; }

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x060016A9 RID: 5801 RVA: 0x00047F0E File Offset: 0x0004610E
		// (set) Token: 0x060016AA RID: 5802 RVA: 0x00047F16 File Offset: 0x00046116
		public string SubProtocol
		{
			get
			{
				return this._subProtocol;
			}
			set
			{
				if (value != null && !SubProtocolUtil.IsValidSubProtocolName(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._subProtocol = value;
			}
		}

		// Token: 0x040016BB RID: 5819
		private string _subProtocol;
	}
}
