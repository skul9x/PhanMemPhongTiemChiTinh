using System;
using Aspose.Words.NS068;

namespace Aspose.Words.NS067
{
	// Token: 0x02000534 RID: 1332
	internal class c0005b4 : c000584
	{
		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060032EE RID: 13038 RVA: 0x0011A354 File Offset: 0x00118554
		internal override enum000580 p0003e7
		{
			get
			{
				return enum000580.f001a3a;
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060032EF RID: 13039 RVA: 0x0011A358 File Offset: 0x00118558
		internal override int p0003ed
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060032F0 RID: 13040 RVA: 0x0011A35C File Offset: 0x0011855C
		internal override int p0003ee
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060032F1 RID: 13041 RVA: 0x0011A360 File Offset: 0x00118560
		// (set) Token: 0x060032F2 RID: 13042 RVA: 0x0011A370 File Offset: 0x00118570
		internal c000584 p0003fb
		{
			get
			{
				return (c000584)this.f001a3f;
			}
			set
			{
				this.f001a3f = value;
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x060032F3 RID: 13043 RVA: 0x0011A37C File Offset: 0x0011857C
		// (set) Token: 0x060032F4 RID: 13044 RVA: 0x0011A38C File Offset: 0x0011858C
		internal c000584 p0003fc
		{
			get
			{
				return (c000584)this.f001a40;
			}
			set
			{
				this.f001a40 = value;
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060032F5 RID: 13045 RVA: 0x0011A398 File Offset: 0x00118598
		// (set) Token: 0x060032F6 RID: 13046 RVA: 0x0011A3A8 File Offset: 0x001185A8
		internal c0005b3 p000212
		{
			get
			{
				return (c0005b3)this.f000a35;
			}
			set
			{
				this.f000a35 = value;
			}
		}

		// Token: 0x060032F7 RID: 13047 RVA: 0x0011A3B4 File Offset: 0x001185B4
		internal override void m000f52(int p0)
		{
			if (!this.p0003f7)
			{
				return;
			}
			for (c000584 c = this.p0003fb; c != null; c = (c000584)c.m000f29())
			{
				c.m000f52(p0);
				if (c.p000174 > this.p0000b3)
				{
					break;
				}
			}
			this.p0003f7 = false;
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060032F8 RID: 13048 RVA: 0x0011A400 File Offset: 0x00118600
		internal override int p0000e9
		{
			get
			{
				return ((c0005b2)this.p0003f8).p0000e9;
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060032F9 RID: 13049 RVA: 0x0011A414 File Offset: 0x00118614
		internal override int p0000b3
		{
			get
			{
				return ((c0005b2)this.p0003f8).p0000b3;
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060032FA RID: 13050 RVA: 0x0011A428 File Offset: 0x00118628
		internal override c0005eb p0003f6
		{
			get
			{
				if (base.p0003f6 == null)
				{
					base.p0003f6 = c0005a8.m000fb2(this, true);
				}
				return base.p0003f6;
			}
		}
	}
}
