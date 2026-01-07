using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using Aspose.Words.NS012;

namespace Aspose.Words.NS048
{
	// Token: 0x0200040D RID: 1037
	[DefaultMember("Item")]
	internal class c0003bc
	{
		// Token: 0x06002527 RID: 9511 RVA: 0x000CB1CC File Offset: 0x000C93CC
		internal c0003bc(bool addFirstEntry)
		{
			if (addFirstEntry)
			{
				this.m000063(c00019b.f00009e);
			}
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x000CB1FC File Offset: 0x000C93FC
		internal int m000b2b(Color p0)
		{
			object obj = this.f00147b[p0.ToArgb()];
			if (obj != null)
			{
				return (int)obj;
			}
			return this.m000063(p0);
		}

		// Token: 0x06002529 RID: 9513 RVA: 0x000CB234 File Offset: 0x000C9434
		internal int m000063(Color p0)
		{
			int num = this.f000b8f.Add(p0);
			this.f00147b[p0.ToArgb()] = num;
			return num;
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x0600252A RID: 9514 RVA: 0x000CB274 File Offset: 0x000C9474
		internal int p000006
		{
			get
			{
				return this.f000b8f.Count;
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x0600252B RID: 9515 RVA: 0x000CB284 File Offset: 0x000C9484
		internal Color p000013
		{
			get
			{
				if (p0 < 0 || p0 >= this.f000b8f.Count)
				{
					return c00019b.f00009e;
				}
				return (Color)this.f000b8f[p0];
			}
		}

		// Token: 0x04001F1E RID: 7966
		private readonly ArrayList f000b8f = new ArrayList();

		// Token: 0x04001F1F RID: 7967
		private readonly Hashtable f00147b = new Hashtable();
	}
}
