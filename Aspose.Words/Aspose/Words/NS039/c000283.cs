using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS039
{
	// Token: 0x02000373 RID: 883
	[DefaultMember("Item")]
	internal class c000283 : Hashtable
	{
		// Token: 0x06002042 RID: 8258 RVA: 0x000AB8B8 File Offset: 0x000A9AB8
		internal c000283(bool isEmf)
		{
			this.f000c2c = isEmf;
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06002043 RID: 8259 RVA: 0x000AB8C8 File Offset: 0x000A9AC8
		internal i0001d7 p000013
		{
			get
			{
				if (base.ContainsKey(p0))
				{
					return base[p0] as i0001d7;
				}
				return null;
			}
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x000AB8EC File Offset: 0x000A9AEC
		internal void m000063(i0001d7 p0)
		{
			uint num;
			if (this.f000c2c)
			{
				if (base.Count <= 19)
				{
					num = this.f000c2d++;
					num |= 2147483648U;
					p0.p000144 = num;
				}
				else
				{
					num = p0.p000144;
				}
			}
			else if (p0 == null)
			{
				num = this.f000c2d++;
			}
			else
			{
				num = this.m000860();
			}
			base[num] = p0;
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x000AB964 File Offset: 0x000A9B64
		internal void m00085f(uint p0)
		{
			if (!this.f000c2c)
			{
				base[p0] = null;
				return;
			}
			if ((p0 & 2147483648U) == 2147483648U)
			{
				return;
			}
			base.Remove(p0);
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x000AB998 File Offset: 0x000A9B98
		private uint m000860()
		{
			uint num = 0U;
			while ((ulong)num < (ulong)((long)base.Count))
			{
				if (!base.ContainsKey(num))
				{
					throw new InvalidOperationException(string.Intern("WMF Objects find slot error"));
				}
				if (base[num] == null)
				{
					return num;
				}
				num += 1U;
			}
			throw new InvalidOperationException(string.Intern("Object count is out of range."));
		}

		// Token: 0x04001A60 RID: 6752
		private const uint f000c2a = 2147483648U;

		// Token: 0x04001A61 RID: 6753
		private const int f000c2b = 19;

		// Token: 0x04001A62 RID: 6754
		private readonly bool f000c2c;

		// Token: 0x04001A63 RID: 6755
		private uint f000c2d;
	}
}
