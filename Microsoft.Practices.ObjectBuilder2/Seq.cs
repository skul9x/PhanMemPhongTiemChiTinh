using System;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000053 RID: 83
	public static class Seq
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x00005F9D File Offset: 0x00004F9D
		public static Seq<T> Make<T>(IEnumerable<T> items)
		{
			return new Seq<T>(items);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00005FA5 File Offset: 0x00004FA5
		public static Seq<T> Collect<T>(params T[] items)
		{
			return new Seq<T>(items);
		}
	}
}
