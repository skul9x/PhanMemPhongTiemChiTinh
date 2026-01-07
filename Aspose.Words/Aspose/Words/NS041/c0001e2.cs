using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;

namespace Aspose.Words.NS041
{
	// Token: 0x020003A2 RID: 930
	[DefaultMember("Item")]
	internal class c0001e2 : ArrayList
	{
		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x0600210B RID: 8459 RVA: 0x000AEF4C File Offset: 0x000AD14C
		// (set) Token: 0x0600210C RID: 8460 RVA: 0x000AEF5C File Offset: 0x000AD15C
		internal c0001e6 p000013
		{
			get
			{
				return (c0001e6)base[(int)p0];
			}
			set
			{
				base[(int)p0] = value;
			}
		}

		// Token: 0x0600210D RID: 8461 RVA: 0x000AEF68 File Offset: 0x000AD168
		internal c0001e6 m0006ab(string p0, enum0001e5 p1)
		{
			foreach (object obj in this)
			{
				c0001e6 c0001e = (c0001e6)obj;
				if (c0001e.f000a77 == p1 && c0001e.f000353 == p0)
				{
					return c0001e;
				}
			}
			throw new InvalidOperationException(string.Format("Cannot find directory entry {0}.", p0));
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x000AEFE4 File Offset: 0x000AD1E4
		internal c0001e6 m0006ac(uint p0)
		{
			if (p0 != 4294967295U && p0 >= 0U && (ulong)p0 < (ulong)((long)this.Count))
			{
				return this.get_p000013(p0);
			}
			return null;
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x000AF004 File Offset: 0x000AD204
		internal MemoryStream m0006ad()
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter p = new BinaryWriter(memoryStream, Encoding.Unicode);
			uint num = 0U;
			while ((ulong)num < (ulong)((long)this.Count))
			{
				this.get_p000013(num).m000006(p);
				num += 1U;
			}
			c0001e6 c0001e = new c0001e6();
			while (memoryStream.Length % 512L != 0L)
			{
				c0001e.m000006(p);
			}
			return memoryStream;
		}
	}
}
