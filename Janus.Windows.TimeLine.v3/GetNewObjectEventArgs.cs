using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200009F RID: 159
	public class GetNewObjectEventArgs : EventArgs
	{
		// Token: 0x06000B61 RID: 2913 RVA: 0x0004629E File Offset: 0x0004449E
		internal GetNewObjectEventArgs()
		{
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x000462A6 File Offset: 0x000444A6
		// (set) Token: 0x06000B63 RID: 2915 RVA: 0x000462AE File Offset: 0x000444AE
		public object NewObject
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

		// Token: 0x04000559 RID: 1369
		private object a;
	}
}
