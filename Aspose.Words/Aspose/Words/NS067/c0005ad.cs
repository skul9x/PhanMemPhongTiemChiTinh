using System;

namespace Aspose.Words.NS067
{
	// Token: 0x0200052D RID: 1325
	internal class c0005ad : c000588
	{
		// Token: 0x060032C1 RID: 12993 RVA: 0x0011A054 File Offset: 0x00118254
		internal c0005ad(c00057a storyMaster, StoryType storyType) : base(storyMaster)
		{
			this.f000fa2 = storyType;
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x060032C2 RID: 12994 RVA: 0x0011A064 File Offset: 0x00118264
		internal override StoryType p000403
		{
			get
			{
				return this.f000fa2;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x060032C3 RID: 12995 RVA: 0x0011A06C File Offset: 0x0011826C
		internal bool p000459
		{
			get
			{
				return StoryType.EvenPagesHeader == this.p000403 || StoryType.PrimaryHeader == this.p000403 || StoryType.FirstPageHeader == this.p000403;
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x060032C4 RID: 12996 RVA: 0x0011A08C File Offset: 0x0011828C
		// (set) Token: 0x060032C5 RID: 12997 RVA: 0x0011A09C File Offset: 0x0011829C
		internal override c00057e p0003fb
		{
			get
			{
				return this.f001a3d.p0003fb;
			}
			set
			{
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x060032C6 RID: 12998 RVA: 0x0011A0A0 File Offset: 0x001182A0
		// (set) Token: 0x060032C7 RID: 12999 RVA: 0x0011A0B0 File Offset: 0x001182B0
		internal override c00057e p0003fc
		{
			get
			{
				return this.f001a3e.p0003fc;
			}
			set
			{
			}
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x0011A0B4 File Offset: 0x001182B4
		internal override c000584 m000f32(c00057e p0)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0400268C RID: 9868
		private readonly StoryType f000fa2;
	}
}
