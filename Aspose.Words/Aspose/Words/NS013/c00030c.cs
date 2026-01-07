using System;
using System.Collections;

namespace Aspose.Words.NS013
{
	// Token: 0x020001D0 RID: 464
	internal class c00030c
	{
		// Token: 0x060011A0 RID: 4512 RVA: 0x00041520 File Offset: 0x0003F720
		internal c00030c()
		{
			this.f001067 = new ArrayList();
			this.f001068 = new Hashtable();
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x00041540 File Offset: 0x0003F740
		internal c00030c(c00030c src)
		{
			this.f001067 = (src.f001067.Clone() as ArrayList);
			this.f001068 = (src.f001068.Clone() as Hashtable);
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x00041574 File Offset: 0x0003F774
		internal int m00006e(object p0)
		{
			object obj = this.f001068[p0];
			if (obj != null)
			{
				return (int)obj;
			}
			return -1;
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x0004159C File Offset: 0x0003F79C
		internal object m00075e(int p0)
		{
			return this.f001067[p0];
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x000415AC File Offset: 0x0003F7AC
		internal int m0009c4(object p0)
		{
			object obj = this.f001068[p0];
			if (obj != null)
			{
				return (int)obj;
			}
			int count = this.f001067.Count;
			this.f001068[p0] = count;
			this.f001067.Add(p0);
			return count;
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060011A5 RID: 4517 RVA: 0x000415FC File Offset: 0x0003F7FC
		internal int p000006
		{
			get
			{
				return this.f001067.Count;
			}
		}

		// Token: 0x04000F67 RID: 3943
		private ArrayList f001067;

		// Token: 0x04000F68 RID: 3944
		private Hashtable f001068;
	}
}
