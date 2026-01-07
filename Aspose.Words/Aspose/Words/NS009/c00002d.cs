using System;
using Aspose.Words.NS003;
using Aspose.Words.NS007;
using Aspose.Words.NS013;

namespace Aspose.Words.NS009
{
	// Token: 0x020000F0 RID: 240
	internal class c00002d : i0001b1
	{
		// Token: 0x060009EB RID: 2539 RVA: 0x0002767C File Offset: 0x0002587C
		internal c00002d()
		{
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00027684 File Offset: 0x00025884
		internal c00002d(string name)
		{
			c0001c3.m000650(name, "name");
			this.f00055e = name;
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x000276A0 File Offset: 0x000258A0
		void i0001b1.m0005dd(c0000b6 p0, int p1)
		{
			if (this.f00055e != null)
			{
				p0.p000076.m0005cf(this.f00055e);
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x000276BC File Offset: 0x000258BC
		// (set) Token: 0x060009EF RID: 2543 RVA: 0x000276C4 File Offset: 0x000258C4
		internal string p0000a1
		{
			get
			{
				return this.f00055e;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f00055e = value;
			}
		}

		// Token: 0x0400088C RID: 2188
		private string f00055e;
	}
}
