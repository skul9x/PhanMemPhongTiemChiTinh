using System;
using System.Collections;

namespace Castle.MicroKernel.Util
{
	// Token: 0x0200008A RID: 138
	[Serializable]
	public class ReferenceComparer : IComparer
	{
		// Token: 0x060002CF RID: 719 RVA: 0x0000A63C File Offset: 0x0000963C
		public int Compare(object x, object y)
		{
			if (!object.ReferenceEquals(x, y))
			{
				return 1;
			}
			return 0;
		}
	}
}
