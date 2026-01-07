using System;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS026;
using Aspose.Words.NS048;

namespace Aspose.Words.NS046
{
	// Token: 0x020003CD RID: 973
	internal class c000374 : c00036c
	{
		// Token: 0x060022BB RID: 8891 RVA: 0x000BB550 File Offset: 0x000B9750
		internal c000374(c000395 context) : base(context)
		{
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x000BB55C File Offset: 0x000B975C
		internal override void m000a49(c000389 p0)
		{
			if (base.p000276.p00000a != enum00039f.f00143b)
			{
				return;
			}
			this.f000af5 = base.p00001f.Lists.m000c16(enum0001cf.f00098e);
			this.f000551 = this.f000af5.ListLevels[0];
			this.p00017d.SetAttr(1120, this.f000af5.ListId);
			this.p00017d.SetAttr(1110, 0);
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x000BB5E0 File Offset: 0x000B97E0
		internal override void m000a4d(c000389 p0)
		{
			if (base.p000276.p00000a != enum00039f.f00143b)
			{
				return;
			}
			string key;
			switch (key = p0.m000a76())
			{
			case "\\pnlvl":
			{
				int num2 = p0.m000a81() - 1;
				this.p00017d.SetAttr(1110, num2);
				this.f000551 = this.f000af5.ListLevels[num2];
				this.f000551.f0015da = true;
				return;
			}
			case "\\pnlvlblt":
				this.f000551.NumberStyle = NumberStyle.Bullet;
				return;
			case "\\pnstart":
				this.f000551.StartAt = p0.m000a81();
				return;
			case "\\pnf":
				this.f000551.p00017e.p0005a6 = base.p000275.m001340(p0.m000a81());
				this.f000551.p00017e.p0005a8 = base.p000275.m001340(p0.m000a81());
				return;
			case "\\pncf":
				this.f000551.p00017e.SetAttr(160, base.p000275.p00038c.get_p000013(p0.m000a81()));
				return;
			case "\\pnindent":
				this.f000551.f0015de = p0.m000a81();
				return;
			case "\\pnsp":
				this.f000551.f0015dd = p0.m000a81();
				return;
			case "\\pnprev":
				this.f000551.f0015db = p0.m000a78();
				return;
			case "\\pnql":
				this.f000551.Alignment = ListLevelAlignment.Left;
				return;
			case "\\pnqc":
				this.f000551.Alignment = ListLevelAlignment.Center;
				return;
			case "\\pnqr":
				this.f000551.Alignment = ListLevelAlignment.Right;
				return;
			}
			this.m000a60(p0);
		}

		// Token: 0x060022BE RID: 8894 RVA: 0x000BB830 File Offset: 0x000B9A30
		private void m000a60(c000389 p0)
		{
			object obj = c0003c5.m000b75(p0.m000a76());
			if (obj != null)
			{
				this.f000551.NumberStyle = (NumberStyle)obj;
			}
		}

		// Token: 0x060022BF RID: 8895 RVA: 0x000BB860 File Offset: 0x000B9A60
		internal override void m000a4e(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f00143c:
				this.f000551.NumberFormat = p0.m000a80() + this.f000551.NumberFormat;
				return;
			case enum00039f.f00143d:
				this.f000551.NumberFormat = this.f000551.NumberFormat + p0.m000a80();
				return;
			default:
				return;
			}
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x000BB8D0 File Offset: 0x000B9AD0
		internal override c00036c m000a4f(c00039e p0)
		{
			switch (p0.p00000a)
			{
			case enum00039f.f00143c:
			case enum00039f.f00143d:
				return this;
			default:
				return null;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x060022C1 RID: 8897 RVA: 0x000BB8FC File Offset: 0x000B9AFC
		private c00028a p00017d
		{
			get
			{
				if (base.p000275.p000287.p00027c == null)
				{
					return base.p000261.p00017d;
				}
				return base.p000275.p000287.p00027c.p00017d;
			}
		}

		// Token: 0x04001DB2 RID: 7602
		private List f000af5;

		// Token: 0x04001DB3 RID: 7603
		private ListLevel f000551;
	}
}
