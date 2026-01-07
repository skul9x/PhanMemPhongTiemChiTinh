using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x0200003A RID: 58
	internal class JNSC : IComparer
	{
		// Token: 0x060005E2 RID: 1506 RVA: 0x00012D74 File Offset: 0x00011D74
		internal JNSC(DataSourceManager manager)
		{
			this.a = manager;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00012D83 File Offset: 0x00011D83
		int IComparer.Compare(object x, object y)
		{
			return JNSA.a(this.a.CurrentCulture, x, y, null, true, false);
		}

		// Token: 0x04000153 RID: 339
		private DataSourceManager a;
	}
}
