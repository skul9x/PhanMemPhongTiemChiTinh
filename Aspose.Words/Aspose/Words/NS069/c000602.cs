using System;
using System.Diagnostics;
using System.Text;
using Aspose.Words.NS019;

namespace Aspose.Words.NS069
{
	// Token: 0x0200058B RID: 1419
	internal struct c000602
	{
		// Token: 0x06003642 RID: 13890 RVA: 0x001261E0 File Offset: 0x001243E0
		internal static c000602 m001084(float p0)
		{
			return c000602.m001087((int)(p0 * 50f), enum0001bb.f000922);
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x001261F0 File Offset: 0x001243F0
		internal static c000602 m001085(float p0)
		{
			return c000602.m001087(c000603.m00040b(p0), enum0001bb.f000923);
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x00126200 File Offset: 0x00124400
		internal static c000602 m001086(int p0)
		{
			return c000602.m001087(p0, enum0001bb.f000923);
		}

		// Token: 0x06003645 RID: 13893 RVA: 0x0012620C File Offset: 0x0012440C
		internal static c000602 m001087(int p0, enum0001bb p1)
		{
			if (p1 == (enum0001bb)0)
			{
				p1 = enum0001bb.f0000e3;
			}
			c000602 result;
			result.f000a82 = p0;
			result.f000041 = p1;
			return result;
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06003646 RID: 13894 RVA: 0x00126230 File Offset: 0x00124430
		internal static c000602 p00049e
		{
			get
			{
				c000602 result;
				result.f000a82 = 0;
				result.f000041 = enum0001bb.f0000e3;
				return result;
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06003647 RID: 13895 RVA: 0x00126250 File Offset: 0x00124450
		internal static c000602 p00049f
		{
			get
			{
				return c000602.p00049e;
			}
		}

		// Token: 0x06003648 RID: 13896 RVA: 0x00126258 File Offset: 0x00124458
		internal c000602 m0000f3()
		{
			return (c000602)base.MemberwiseClone();
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x00126270 File Offset: 0x00124470
		internal static bool m0008fd(c000602 p0, c000602 p1)
		{
			return p0.f000041 == p1.f000041 && p0.f000a82 == p1.f000a82;
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x0600364A RID: 13898 RVA: 0x00126294 File Offset: 0x00124494
		internal bool p000442
		{
			get
			{
				return this.f000041 == enum0001bb.f0000e3;
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x0600364B RID: 13899 RVA: 0x001262A0 File Offset: 0x001244A0
		internal bool p0004a0
		{
			get
			{
				return this.p000442;
			}
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x0600364C RID: 13900 RVA: 0x001262A8 File Offset: 0x001244A8
		internal bool p000105
		{
			get
			{
				return this.f000041 == enum0001bb.f000923;
			}
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x0600364D RID: 13901 RVA: 0x001262B4 File Offset: 0x001244B4
		internal bool p000106
		{
			get
			{
				return this.f000041 == enum0001bb.f000922;
			}
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x0600364E RID: 13902 RVA: 0x001262C0 File Offset: 0x001244C0
		internal bool p0004a1
		{
			get
			{
				return this.f000a82 > 0;
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x0600364F RID: 13903 RVA: 0x001262CC File Offset: 0x001244CC
		internal float p0004a2
		{
			get
			{
				return c000603.m000806(this.f000a82);
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06003650 RID: 13904 RVA: 0x001262DC File Offset: 0x001244DC
		internal int p0004a3
		{
			get
			{
				if (this.f000041 == enum0001bb.f000922)
				{
					Trace.WriteLine(string.Intern("Length of percent type treated as twips."));
				}
				return this.f000a82;
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06003651 RID: 13905 RVA: 0x00126300 File Offset: 0x00124500
		internal float p0004a4
		{
			get
			{
				return (float)this.f000a82 / 50f;
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06003652 RID: 13906 RVA: 0x00126310 File Offset: 0x00124510
		internal int p0004a5
		{
			get
			{
				return this.f000a82;
			}
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06003653 RID: 13907 RVA: 0x00126318 File Offset: 0x00124518
		internal enum0001bb p00000a
		{
			get
			{
				return this.f000041;
			}
		}

		// Token: 0x06003654 RID: 13908 RVA: 0x00126320 File Offset: 0x00124520
		public override string ToString()
		{
			if (this.p0004a0)
			{
				return "Auto";
			}
			if (this.p000105)
			{
				return this.p0004a3.ToString();
			}
			if (this.p000106)
			{
				return this.p0004a4.ToString("f2") + '%';
			}
			return string.Concat(new object[]
			{
				this.p0004a5.ToString(),
				'[',
				(int)this.f000041,
				']'
			});
		}

		// Token: 0x06003655 RID: 13909 RVA: 0x001263BC File Offset: 0x001245BC
		internal static c000602 m000171(string p0)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder(p0);
				int i = 0;
				while (i < stringBuilder.Length)
				{
					if (char.IsWhiteSpace(stringBuilder[i]))
					{
						stringBuilder.Remove(i, 1);
					}
					else
					{
						i++;
					}
				}
				p0 = stringBuilder.ToString();
				if (p0.EndsWith("%"))
				{
					float p = float.Parse(stringBuilder.ToString(0, stringBuilder.Length - 1));
					return c000602.m001084(p);
				}
				if (p0.EndsWith("pt"))
				{
					float p2 = float.Parse(stringBuilder.ToString(0, stringBuilder.Length - 2));
					return c000602.m001085(p2);
				}
				if (p0.ToLower() != "auto")
				{
					if (p0.EndsWith("tw"))
					{
						p0 = stringBuilder.ToString(0, stringBuilder.Length - 2);
					}
					int p3 = int.Parse(p0);
					return c000602.m001086(p3);
				}
			}
			catch (Exception ex)
			{
			}
			return c000602.p00049f;
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x001264BC File Offset: 0x001246BC
		internal int m001088(int p0)
		{
			if (this.p000106)
			{
				return (int)((float)p0 * this.p0004a4);
			}
			return this.p0004a5;
		}

		// Token: 0x0400279D RID: 10141
		internal const float f001b0f = 50f;

		// Token: 0x0400279E RID: 10142
		private enum0001bb f000041;

		// Token: 0x0400279F RID: 10143
		private int f000a82;
	}
}
