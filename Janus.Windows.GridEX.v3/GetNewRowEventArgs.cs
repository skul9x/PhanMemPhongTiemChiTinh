using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000153 RID: 339
	public class GetNewRowEventArgs : EventArgs
	{
		// Token: 0x06001989 RID: 6537 RVA: 0x0009A9C4 File Offset: 0x00098BC4
		internal GetNewRowEventArgs()
		{
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x0600198A RID: 6538 RVA: 0x0009A9CC File Offset: 0x00098BCC
		// (set) Token: 0x0600198B RID: 6539 RVA: 0x0009A9D4 File Offset: 0x00098BD4
		public object NewRow
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x04000AB2 RID: 2738
		private object a;
	}
}
