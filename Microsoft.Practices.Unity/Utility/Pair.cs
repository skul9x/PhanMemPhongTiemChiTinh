using System;

namespace Microsoft.Practices.Unity.Utility
{
	// Token: 0x0200003C RID: 60
	public class Pair<TFirst, TSecond>
	{
		// Token: 0x06000179 RID: 377 RVA: 0x000058F0 File Offset: 0x000048F0
		public Pair(TFirst first, TSecond second)
		{
			this.first = first;
			this.second = second;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00005906 File Offset: 0x00004906
		public TFirst First
		{
			get
			{
				return this.first;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600017B RID: 379 RVA: 0x0000590E File Offset: 0x0000490E
		public TSecond Second
		{
			get
			{
				return this.second;
			}
		}

		// Token: 0x04000050 RID: 80
		private TFirst first;

		// Token: 0x04000051 RID: 81
		private TSecond second;
	}
}
