using System;

namespace Microsoft.Practices.Unity.Utility
{
	// Token: 0x0200003D RID: 61
	public static class Pair
	{
		// Token: 0x0600017C RID: 380 RVA: 0x00005916 File Offset: 0x00004916
		public static Pair<TFirstParam, TSecondParam> Make<TFirstParam, TSecondParam>(TFirstParam first, TSecondParam second)
		{
			return new Pair<TFirstParam, TSecondParam>(first, second);
		}
	}
}
