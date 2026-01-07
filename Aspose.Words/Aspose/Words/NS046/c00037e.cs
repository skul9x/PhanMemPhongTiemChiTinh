using System;
using Aspose.Words.Fields;
using Aspose.Words.NS055;

namespace Aspose.Words.NS046
{
	// Token: 0x020003D7 RID: 983
	internal class c00037e : c00036c
	{
		// Token: 0x06002303 RID: 8963 RVA: 0x000BE0B0 File Offset: 0x000BC2B0
		internal c00037e(c000395 context) : base(context)
		{
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x000BE0BC File Offset: 0x000BC2BC
		internal override void m000a49(c000389 p0)
		{
			if (base.p000276.p00000a != enum00039f.f00140d)
			{
				return;
			}
			this.f0013b2 = new c0004d2();
			base.p000277.m0005c7(this.f0013b2);
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x000BE0EC File Offset: 0x000BC2EC
		internal override void m000a4a()
		{
			if (base.p000276.p00000a != enum00039f.f00140d)
			{
				return;
			}
			switch (this.f0013b3)
			{
			case enum0004ce.f001732:
				this.f0013b2.p000373 = (this.f0013b5 != 0);
				if (this.f0013b4 != 25)
				{
					this.f0013b2.p000374 = (this.f0013b4 != 0);
					return;
				}
				break;
			case enum0004ce.f001733:
				this.f0013b2.p000376 = this.f0013b5;
				if (this.f0013b4 != 25)
				{
					this.f0013b2.p000377 = this.f0013b4;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x000BE188 File Offset: 0x000BC388
		internal override void m000a4d(c000389 p0)
		{
			string key;
			switch (key = p0.m000a76())
			{
			case "\\fftype":
				this.f0013b3 = (enum0004ce)p0.m000a81();
				return;
			case "\\fftypetxt":
				this.f0013b2.p00036e = (TextFormFieldType)p0.m000a81();
				return;
			case "\\ffmaxlen":
				this.f0013b2.p00036d = p0.m000a81();
				return;
			case "\\ffownhelp":
				this.f0013b2.p000369 = true;
				return;
			case "\\ffownstat":
				this.f0013b2.p00036b = true;
				return;
			case "\\ffprot":
				this.f0013b2.p000365 = false;
				return;
			case "\\ffrecalc":
				this.f0013b2.p000366 = true;
				return;
			case "\\ffres":
				this.f0013b4 = p0.m000a81();
				return;
			case "\\ffsize":
				this.f0013b2.p000371 = (p0.m000a81() != 0);
				return;
			case "\\ffhps":
				this.f0013b2.p000372 = p0.m000a81();
				return;
			case "\\ffdefres":
				this.f0013b5 = p0.m000a81();
				break;

				return;
			}
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x000BE334 File Offset: 0x000BC534
		internal override void m000a4e(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f00140e:
				this.f0013b2.p0000a1 = p0.m000a80();
				return;
			case enum00039f.f00140f:
				this.f0013b2.p00036a = p0.m000a80();
				return;
			case enum00039f.f001410:
				this.f0013b2.p00036c = p0.m000a80();
				return;
			case enum00039f.f001411:
				this.f0013b2.p000367 = p0.m000a80();
				return;
			case enum00039f.f001412:
				this.f0013b2.p000368 = p0.m000a80();
				return;
			case enum00039f.f001413:
				this.f0013b2.p00036f = p0.m000a80();
				return;
			case enum00039f.f001414:
				this.f0013b2.p000370 = p0.m000a80();
				return;
			case enum00039f.f001415:
				this.f0013b2.p000379.Add(p0.m000a80());
				return;
			default:
				return;
			}
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x000BE40C File Offset: 0x000BC60C
		internal override c00036c m000a4f(c00039e p0)
		{
			switch (p0.p00000a)
			{
			case enum00039f.f00140e:
			case enum00039f.f00140f:
			case enum00039f.f001410:
			case enum00039f.f001411:
			case enum00039f.f001412:
			case enum00039f.f001413:
			case enum00039f.f001414:
			case enum00039f.f001415:
				return this;
			default:
				return null;
			}
		}

		// Token: 0x04001DCE RID: 7630
		private c0004d2 f0013b2;

		// Token: 0x04001DCF RID: 7631
		private enum0004ce f0013b3;

		// Token: 0x04001DD0 RID: 7632
		private int f0013b4;

		// Token: 0x04001DD1 RID: 7633
		private int f0013b5;
	}
}
