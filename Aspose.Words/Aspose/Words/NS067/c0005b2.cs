using System;
using System.Drawing;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000532 RID: 1330
	internal class c0005b2 : c000588
	{
		// Token: 0x060032DB RID: 13019 RVA: 0x0011A194 File Offset: 0x00118394
		internal c0005b2(c00057a storyMaster) : base(storyMaster)
		{
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x060032DC RID: 13020 RVA: 0x0011A1A0 File Offset: 0x001183A0
		// (set) Token: 0x060032DD RID: 13021 RVA: 0x0011A1B0 File Offset: 0x001183B0
		internal override c00057e p0003fb
		{
			get
			{
				return this.p000438.p0003fb;
			}
			set
			{
				this.p000438.p0003fb = value;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x060032DE RID: 13022 RVA: 0x0011A1C0 File Offset: 0x001183C0
		// (set) Token: 0x060032DF RID: 13023 RVA: 0x0011A1D0 File Offset: 0x001183D0
		internal override c00057e p0003fc
		{
			get
			{
				return this.p000438.p0003fc;
			}
			set
			{
				this.p000438.p0003fc = value;
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x060032E0 RID: 13024 RVA: 0x0011A1E0 File Offset: 0x001183E0
		internal c0005b3 p000438
		{
			get
			{
				return (c0005b3)this.f001a3d;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x060032E1 RID: 13025 RVA: 0x0011A1F0 File Offset: 0x001183F0
		internal c0005b3 p000439
		{
			get
			{
				return this.p000438;
			}
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x0011A1F8 File Offset: 0x001183F8
		internal override c000584 m000f32(c00057e p0)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x060032E3 RID: 13027 RVA: 0x0011A200 File Offset: 0x00118400
		internal int p0000e9
		{
			get
			{
				return this.f00072f;
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x060032E4 RID: 13028 RVA: 0x0011A208 File Offset: 0x00118408
		internal int p0000b3
		{
			get
			{
				return this.f0006b6;
			}
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x0011A210 File Offset: 0x00118410
		internal c0005b4 m000fb9(SizeF p0)
		{
			this.f0006b6 = c000603.m00109a(p0.Height);
			this.f00072f = c000603.m00109a(p0.Width);
			if (this.p0003fb.p0000e9 != this.f00072f || this.p0003fb.p0000b3 != this.f0006b6)
			{
				this.p0003fb = null;
				this.p000438.m000f48();
			}
			while (base.m000f46())
			{
			}
			return (c0005b4)this.p000438.p0003fb;
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x060032E6 RID: 13030 RVA: 0x0011A294 File Offset: 0x00118494
		// (set) Token: 0x060032E7 RID: 13031 RVA: 0x0011A2B8 File Offset: 0x001184B8
		internal override c0005a6 p000231
		{
			get
			{
				if (base.p000231 == null)
				{
					base.p000231 = base.p000405.m000f30();
				}
				return base.p000231;
			}
			set
			{
				base.p000231 = value;
			}
		}

		// Token: 0x0400268F RID: 9871
		private int f00072f;

		// Token: 0x04002690 RID: 9872
		private int f0006b6;
	}
}
