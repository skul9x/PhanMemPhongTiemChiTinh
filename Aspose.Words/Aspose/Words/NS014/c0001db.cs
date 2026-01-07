using System;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS014
{
	// Token: 0x020001DA RID: 474
	internal class c0001db
	{
		// Token: 0x060011CD RID: 4557 RVA: 0x00043E54 File Offset: 0x00042054
		internal c0001db(i00019a parent)
		{
			this.f000a4c = parent;
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060011CF RID: 4559 RVA: 0x00043E80 File Offset: 0x00042080
		// (set) Token: 0x060011D0 RID: 4560 RVA: 0x00043E94 File Offset: 0x00042094
		internal bool p000149
		{
			get
			{
				return (bool)this.m0006a1(948);
			}
			set
			{
				this.m0006a2(948, value);
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060011D1 RID: 4561 RVA: 0x00043EA8 File Offset: 0x000420A8
		// (set) Token: 0x060011D2 RID: 4562 RVA: 0x00043EBC File Offset: 0x000420BC
		internal bool p00014a
		{
			get
			{
				return (bool)this.m0006a1(947);
			}
			set
			{
				this.m0006a2(947, value);
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x00043ED0 File Offset: 0x000420D0
		// (set) Token: 0x060011D4 RID: 4564 RVA: 0x00043EE4 File Offset: 0x000420E4
		internal bool p00014b
		{
			get
			{
				return (bool)this.m0006a1(946);
			}
			set
			{
				this.m0006a2(946, value);
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x00043EF8 File Offset: 0x000420F8
		// (set) Token: 0x060011D6 RID: 4566 RVA: 0x00043F0C File Offset: 0x0004210C
		internal enum000233 p00014c
		{
			get
			{
				return (enum000233)this.m0006a1(916);
			}
			set
			{
				this.m0006a2(916, value);
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x00043F20 File Offset: 0x00042120
		// (set) Token: 0x060011D8 RID: 4568 RVA: 0x00043F38 File Offset: 0x00042138
		internal double p00014d
		{
			get
			{
				return c0001db.m00069f((int)this.m0006a1(915));
			}
			set
			{
				this.m00069e(value, true);
			}
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x00043F44 File Offset: 0x00042144
		internal void m00069d(double p0)
		{
			this.m00069e(p0, false);
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x00043F50 File Offset: 0x00042150
		private void m00069e(double p0, bool p1)
		{
			p0 = c0001c3.m000653(p0, 0.0, 0.0, 100.0, 100.0, p1);
			this.m0006a2(915, c0001db.m0006a0(p0));
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x00043FA0 File Offset: 0x000421A0
		private static double m00069f(int p0)
		{
			return (double)p0 / 10.0;
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x00043FB0 File Offset: 0x000421B0
		private static int m0006a0(double p0)
		{
			return (int)(p0 * 10.0);
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x00043FC0 File Offset: 0x000421C0
		private object m0006a1(int p0)
		{
			return this.f000a4c.m000557(p0);
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x00043FD0 File Offset: 0x000421D0
		private void m0006a2(int p0, object p1)
		{
			this.f000a4c.m000558(p0, p1);
		}

		// Token: 0x04000F9B RID: 3995
		private readonly i00019a f000a4c;

		// Token: 0x04000F9C RID: 3996
		internal static readonly Color f000a4d = Color.FromArgb(128, 128, 128);
	}
}
