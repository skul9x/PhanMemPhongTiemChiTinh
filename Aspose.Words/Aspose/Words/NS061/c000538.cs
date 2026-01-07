using System;
using System.Collections;
using System.Reflection;
using System.Text;

namespace Aspose.Words.NS061
{
	// Token: 0x020004C1 RID: 1217
	[DefaultMember("Item")]
	internal class c000538
	{
		// Token: 0x06002C03 RID: 11267 RVA: 0x000FCE2C File Offset: 0x000FB02C
		internal c000538()
		{
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06002C04 RID: 11268 RVA: 0x000FCE40 File Offset: 0x000FB040
		internal StringBuilder p0003bc
		{
			get
			{
				int num = this.f001946 - this.f001941.Count + 1;
				for (int i = 0; i < num; i++)
				{
					this.f001941.Add(new StringBuilder());
				}
				return this.get_p000013(this.f001946);
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06002C05 RID: 11269 RVA: 0x000FCE8C File Offset: 0x000FB08C
		// (set) Token: 0x06002C06 RID: 11270 RVA: 0x000FCE94 File Offset: 0x000FB094
		internal int p0003bd
		{
			get
			{
				return this.f001946;
			}
			set
			{
				this.f001946 = value;
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06002C07 RID: 11271 RVA: 0x000FCEA0 File Offset: 0x000FB0A0
		internal int p000006
		{
			get
			{
				return this.f001941.Count;
			}
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06002C08 RID: 11272 RVA: 0x000FCEB0 File Offset: 0x000FB0B0
		internal StringBuilder p000013
		{
			get
			{
				return (StringBuilder)this.f001941[p0];
			}
		}

		// Token: 0x040023CC RID: 9164
		private int f001946;

		// Token: 0x040023CD RID: 9165
		private ArrayList f001941 = new ArrayList();
	}
}
