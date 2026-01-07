using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS053
{
	// Token: 0x02000441 RID: 1089
	[DefaultMember("Item")]
	internal class c0004b8 : ArrayList
	{
		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06002738 RID: 10040 RVA: 0x000DAC54 File Offset: 0x000D8E54
		// (set) Token: 0x06002739 RID: 10041 RVA: 0x000DAC64 File Offset: 0x000D8E64
		public c0004b6 p000013
		{
			get
			{
				return base[p0] as c0004b6;
			}
			set
			{
				base[p0] = value;
			}
		}

		// Token: 0x0600273A RID: 10042 RVA: 0x000DAC70 File Offset: 0x000D8E70
		public c0004b6 m000691(int p0)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this.get_p000013(i).f000012 == p0)
				{
					return this.get_p000013(i);
				}
			}
			return null;
		}

		// Token: 0x0600273B RID: 10043 RVA: 0x000DACA8 File Offset: 0x000D8EA8
		public c0004b6 m000c6c(string p0)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this.get_p000013(i).f000353 == p0)
				{
					return this.get_p000013(i);
				}
			}
			return null;
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x0600273C RID: 10044 RVA: 0x000DACE4 File Offset: 0x000D8EE4
		public bool p000351
		{
			get
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (this.get_p000013(i).p000350)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x0600273D RID: 10045 RVA: 0x000DAD14 File Offset: 0x000D8F14
		public int p000352
		{
			get
			{
				int num = 0;
				for (int i = 0; i < this.Count; i++)
				{
					if (this.get_p000013(i).p000350)
					{
						num++;
					}
				}
				return num;
			}
		}
	}
}
