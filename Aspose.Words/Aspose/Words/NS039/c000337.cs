using System;
using System.Collections;
using System.Drawing;

namespace Aspose.Words.NS039
{
	// Token: 0x02000378 RID: 888
	internal class c000337
	{
		// Token: 0x060020BD RID: 8381 RVA: 0x000ADA38 File Offset: 0x000ABC38
		internal c000337()
		{
			this.f000755 = new ArrayList();
			this.f00123c = new ArrayList();
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x060020BE RID: 8382 RVA: 0x000ADA58 File Offset: 0x000ABC58
		// (set) Token: 0x060020BF RID: 8383 RVA: 0x000ADA60 File Offset: 0x000ABC60
		internal bool p000265
		{
			get
			{
				return this.f00123d;
			}
			set
			{
				this.f00123d = value;
			}
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x000ADA6C File Offset: 0x000ABC6C
		internal enum0002fc[] m0009d9()
		{
			return (enum0002fc[])this.f00123c.ToArray(typeof(enum0002fc));
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x000ADA88 File Offset: 0x000ABC88
		internal PointF[] m0009da()
		{
			return (PointF[])this.f000755.ToArray(typeof(PointF));
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x000ADAA4 File Offset: 0x000ABCA4
		internal void m000063(PointF p0, enum0002fc p1)
		{
			this.f000755.Add(p0);
			this.f00123c.Add(p1);
		}

		// Token: 0x04001A72 RID: 6770
		private readonly ArrayList f000755;

		// Token: 0x04001A73 RID: 6771
		private readonly ArrayList f00123c;

		// Token: 0x04001A74 RID: 6772
		private bool f00123d;
	}
}
