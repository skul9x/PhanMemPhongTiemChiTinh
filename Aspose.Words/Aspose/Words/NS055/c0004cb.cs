using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS055
{
	// Token: 0x02000454 RID: 1108
	internal class c0004cb
	{
		// Token: 0x060027B6 RID: 10166 RVA: 0x000DD7D4 File Offset: 0x000DB9D4
		internal c0004cb()
		{
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x000DD7E8 File Offset: 0x000DB9E8
		internal c0004cb(string progId)
		{
			this.p00035d = progId;
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x000DD804 File Offset: 0x000DBA04
		internal static string m000c9b(string p0)
		{
			c0004cb c0004cb = new c0004cb(p0);
			return c0004cb.ToString();
		}

		// Token: 0x060027B9 RID: 10169 RVA: 0x000DD820 File Offset: 0x000DBA20
		internal static c0004df m000171(string p0)
		{
			c0004df c0004df = new c0004df();
			c0004d6 c0004d = new c0004d6(p0);
			c0004df.p00035d = c0004d.m000ca5();
			return c0004df;
		}

		// Token: 0x060027BA RID: 10170 RVA: 0x000DD848 File Offset: 0x000DBA48
		public override string ToString()
		{
			return string.Format(" CONTROL {0} \\s ", this.p00035d);
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x060027BB RID: 10171 RVA: 0x000DD85C File Offset: 0x000DBA5C
		// (set) Token: 0x060027BC RID: 10172 RVA: 0x000DD864 File Offset: 0x000DBA64
		internal string p00035d
		{
			get
			{
				return this.f00172c;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f00172c = value;
			}
		}

		// Token: 0x040020B4 RID: 8372
		private string f00172c = string.Empty;
	}
}
