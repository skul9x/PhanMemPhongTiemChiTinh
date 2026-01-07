using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS055
{
	// Token: 0x02000466 RID: 1126
	internal class c0004df
	{
		// Token: 0x06002866 RID: 10342 RVA: 0x000DEDFC File Offset: 0x000DCFFC
		internal c0004df()
		{
		}

		// Token: 0x06002867 RID: 10343 RVA: 0x000DEE10 File Offset: 0x000DD010
		internal c0004df(string progId)
		{
			this.p00035d = progId;
		}

		// Token: 0x06002868 RID: 10344 RVA: 0x000DEE2C File Offset: 0x000DD02C
		internal static string m000c9b(string p0)
		{
			c0004df c0004df = new c0004df(p0);
			return c0004df.ToString();
		}

		// Token: 0x06002869 RID: 10345 RVA: 0x000DEE48 File Offset: 0x000DD048
		internal static c0004df m000171(string p0)
		{
			c0004df c0004df = new c0004df();
			c0004d6 c0004d = new c0004d6(p0);
			c0004df.p00035d = c0004d.m000ca5();
			return c0004df;
		}

		// Token: 0x0600286A RID: 10346 RVA: 0x000DEE70 File Offset: 0x000DD070
		public override string ToString()
		{
			return string.Format(" EMBED {0} ", this.p00035d);
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x0600286B RID: 10347 RVA: 0x000DEE84 File Offset: 0x000DD084
		// (set) Token: 0x0600286C RID: 10348 RVA: 0x000DEE8C File Offset: 0x000DD08C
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

		// Token: 0x040020EC RID: 8428
		private string f00172c = string.Empty;
	}
}
