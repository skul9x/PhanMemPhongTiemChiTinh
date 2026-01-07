using System;
using System.Text.RegularExpressions;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x02000461 RID: 1121
	internal class c0004da : Field
	{
		// Token: 0x0600284B RID: 10315 RVA: 0x000DEABC File Offset: 0x000DCCBC
		internal override void m0001af(FieldStart p0, FieldSeparator p1, FieldEnd p2)
		{
			base.m0001af(p0, p1, p2);
			this.m000171(base.GetFieldCode());
		}

		// Token: 0x0600284C RID: 10316 RVA: 0x000DEAD4 File Offset: 0x000DCCD4
		internal void m000171(string p0)
		{
			Match match = c0004da.f001744.Match(p0.Trim());
			this.f001751 = match.Groups[1].Value;
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x0600284D RID: 10317 RVA: 0x000DEB0C File Offset: 0x000DCD0C
		internal string p000385
		{
			get
			{
				return this.f001751;
			}
		}

		// Token: 0x040020E5 RID: 8421
		private string f001751;

		// Token: 0x040020E6 RID: 8422
		private static readonly Regex f001744 = new Regex("\\S+\\s+([\\S]*)");
	}
}
