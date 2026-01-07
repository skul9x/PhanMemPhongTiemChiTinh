using System;
using System.Collections;

namespace Aspose.Words.NS013
{
	// Token: 0x020001B1 RID: 433
	internal class c0001b7
	{
		// Token: 0x06000FAC RID: 4012 RVA: 0x0003C0C8 File Offset: 0x0003A2C8
		private c0001b7()
		{
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0003C0D0 File Offset: 0x0003A2D0
		public static void m0005ff(object[] p0, Hashtable p1, Hashtable p2)
		{
			int num = p0.Length / 2;
			for (int i = 0; i < num; i++)
			{
				p1.Add(p0[i * 2], p0[i * 2 + 1]);
				if (p2 != null)
				{
					p2.Add(p0[i * 2 + 1], p0[i * 2]);
				}
			}
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0003C118 File Offset: 0x0003A318
		public static object m000600(Hashtable p0, object p1, object p2)
		{
			if (p1 != null)
			{
				object obj = p0[p1];
				if (obj != null)
				{
					return obj;
				}
			}
			if (p2 != null)
			{
				return p2;
			}
			throw new InvalidOperationException(string.Format(string.Intern("Cannot convert '{0}'."), p1));
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0003C154 File Offset: 0x0003A354
		public static object m000600(Hashtable p0, object p1)
		{
			return c0001b7.m000600(p0, p1, null);
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0003C160 File Offset: 0x0003A360
		public static object m000601(Hashtable p0, object p1)
		{
			if (p1 == null)
			{
				return null;
			}
			return p0[p1];
		}
	}
}
