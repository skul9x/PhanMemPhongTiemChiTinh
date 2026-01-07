using System;

namespace Aspose.Words.NS011
{
	// Token: 0x02000123 RID: 291
	internal class c000268 : c000265
	{
		// Token: 0x06000BA5 RID: 2981 RVA: 0x00030490 File Offset: 0x0002E690
		internal c000268(int id, int value) : base(id)
		{
			this.f000a82 = value;
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x000304A0 File Offset: 0x0002E6A0
		internal override bool p0001c8
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x000304A4 File Offset: 0x0002E6A4
		internal override int p0001c9
		{
			get
			{
				return this.f000a82;
			}
		}

		// Token: 0x04000918 RID: 2328
		private int f000a82;
	}
}
