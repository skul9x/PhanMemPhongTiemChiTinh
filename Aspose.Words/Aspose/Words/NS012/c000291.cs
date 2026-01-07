using System;

namespace Aspose.Words.NS012
{
	// Token: 0x0200016C RID: 364
	internal class c000291
	{
		// Token: 0x06000EA0 RID: 3744 RVA: 0x00039E2C File Offset: 0x0003802C
		internal c000291(StyleIdentifier styleIdentifier, bool locked, bool quickFormat, bool semiHidden, int uiPriority, bool unhideWhenUsed)
		{
			if (styleIdentifier == StyleIdentifier.User)
			{
				throw new ArgumentOutOfRangeException("styleIdentifier");
			}
			this.f000c83 = styleIdentifier;
			this.f000c87 = uiPriority;
			this.f000c84 = locked;
			this.f000c86 = semiHidden;
			this.f000c88 = unhideWhenUsed;
			this.f000c85 = quickFormat;
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x00039E80 File Offset: 0x00038080
		internal c000291 m0000f3()
		{
			return (c000291)base.MemberwiseClone();
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x00039E90 File Offset: 0x00038090
		internal bool Equals(c000291 lsd)
		{
			return lsd.f000c84 == this.f000c84 && lsd.f000c85 == this.f000c85 && lsd.f000c86 == this.f000c86 && lsd.f000c87 == this.f000c87 && lsd.f000c88 == this.f000c88;
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x00039EE8 File Offset: 0x000380E8
		internal StyleIdentifier p0001d0
		{
			get
			{
				return this.f000c83;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x00039EF0 File Offset: 0x000380F0
		// (set) Token: 0x06000EA5 RID: 3749 RVA: 0x00039EF8 File Offset: 0x000380F8
		internal bool p0001d1
		{
			get
			{
				return this.f000c84;
			}
			set
			{
				this.f000c84 = value;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x00039F04 File Offset: 0x00038104
		// (set) Token: 0x06000EA7 RID: 3751 RVA: 0x00039F0C File Offset: 0x0003810C
		internal bool p0001d2
		{
			get
			{
				return this.f000c85;
			}
			set
			{
				this.f000c85 = value;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x00039F18 File Offset: 0x00038118
		// (set) Token: 0x06000EA9 RID: 3753 RVA: 0x00039F20 File Offset: 0x00038120
		internal bool p0001d3
		{
			get
			{
				return this.f000c86;
			}
			set
			{
				this.f000c86 = value;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000EAA RID: 3754 RVA: 0x00039F2C File Offset: 0x0003812C
		// (set) Token: 0x06000EAB RID: 3755 RVA: 0x00039F34 File Offset: 0x00038134
		internal int p0001d4
		{
			get
			{
				return this.f000c87;
			}
			set
			{
				this.f000c87 = value;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000EAC RID: 3756 RVA: 0x00039F40 File Offset: 0x00038140
		// (set) Token: 0x06000EAD RID: 3757 RVA: 0x00039F48 File Offset: 0x00038148
		internal bool p0001d5
		{
			get
			{
				return this.f000c88;
			}
			set
			{
				this.f000c88 = value;
			}
		}

		// Token: 0x04000B38 RID: 2872
		private readonly StyleIdentifier f000c83;

		// Token: 0x04000B39 RID: 2873
		private bool f000c84;

		// Token: 0x04000B3A RID: 2874
		private bool f000c85;

		// Token: 0x04000B3B RID: 2875
		private bool f000c86;

		// Token: 0x04000B3C RID: 2876
		private int f000c87;

		// Token: 0x04000B3D RID: 2877
		private bool f000c88;
	}
}
