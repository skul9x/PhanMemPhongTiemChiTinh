using System;
using System.Diagnostics;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x02000672 RID: 1650
	public class TextColumn
	{
		// Token: 0x06004000 RID: 16384 RVA: 0x001480D4 File Offset: 0x001462D4
		internal TextColumn()
		{
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06004001 RID: 16385 RVA: 0x001480DC File Offset: 0x001462DC
		// (set) Token: 0x06004002 RID: 16386 RVA: 0x001480EC File Offset: 0x001462EC
		public double Width
		{
			get
			{
				return c00026e.m000806(this.f00072f);
			}
			set
			{
				if (0.0 > value)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				int num = c00026e.m00040b(value);
				this.f00072f = num;
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06004003 RID: 16387 RVA: 0x00148120 File Offset: 0x00146320
		// (set) Token: 0x06004004 RID: 16388 RVA: 0x00148130 File Offset: 0x00146330
		public double SpaceAfter
		{
			get
			{
				return c00026e.m000806(this.f0016c5);
			}
			set
			{
				if (0.0 > value)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				int num = c00026e.m00040b(value);
				this.f0016c5 = num;
			}
		}

		// Token: 0x06004005 RID: 16389 RVA: 0x00148164 File Offset: 0x00146364
		internal TextColumn m0000f3()
		{
			return (TextColumn)base.MemberwiseClone();
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06004006 RID: 16390 RVA: 0x00148180 File Offset: 0x00146380
		// (set) Token: 0x06004007 RID: 16391 RVA: 0x00148188 File Offset: 0x00146388
		internal int p00034c
		{
			get
			{
				return this.f00072f;
			}
			set
			{
				this.f00072f = value;
			}
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06004008 RID: 16392 RVA: 0x00148194 File Offset: 0x00146394
		// (set) Token: 0x06004009 RID: 16393 RVA: 0x0014819C File Offset: 0x0014639C
		internal int p00034d
		{
			get
			{
				return this.f0016c5;
			}
			set
			{
				this.f0016c5 = value;
			}
		}

		// Token: 0x0600400A RID: 16394 RVA: 0x001481A8 File Offset: 0x001463A8
		[Conditional("ASPOSE_EDITOR")]
		private void m0006f5(bool p0, params object[] p1)
		{
		}

		// Token: 0x0600400B RID: 16395 RVA: 0x001481AC File Offset: 0x001463AC
		[Conditional("ASPOSE_EDITOR")]
		private static void m000c65(TextColumn p0, c0001df p1)
		{
		}

		// Token: 0x0600400C RID: 16396 RVA: 0x001481B0 File Offset: 0x001463B0
		[Conditional("ASPOSE_EDITOR")]
		private void m000c46(enum0001da p0, int p1)
		{
		}

		// Token: 0x0600400D RID: 16397 RVA: 0x001481B4 File Offset: 0x001463B4
		[Conditional("ASPOSE_EDITOR")]
		private void m000c77(string p0)
		{
		}

		// Token: 0x04002E56 RID: 11862
		private int f00072f;

		// Token: 0x04002E57 RID: 11863
		private int f0016c5;
	}
}
