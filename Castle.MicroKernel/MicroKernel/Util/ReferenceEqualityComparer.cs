using System;
using System.Collections;

namespace Castle.MicroKernel.Util
{
	// Token: 0x0200008B RID: 139
	[Serializable]
	public class ReferenceEqualityComparer : IEqualityComparer
	{
		// Token: 0x060002D0 RID: 720 RVA: 0x0000A64A File Offset: 0x0000964A
		public bool Equals(object x, object y)
		{
			return object.ReferenceEquals(x, y);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000A653 File Offset: 0x00009653
		public int GetHashCode(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			return obj.GetHashCode();
		}
	}
}
