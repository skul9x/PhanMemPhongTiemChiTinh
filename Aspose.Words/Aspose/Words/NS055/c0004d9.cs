using System;
using System.Text.RegularExpressions;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x02000460 RID: 1120
	internal class c0004d9 : Field
	{
		// Token: 0x06002845 RID: 10309 RVA: 0x000DE9F8 File Offset: 0x000DCBF8
		internal override void m0001af(FieldStart p0, FieldSeparator p1, FieldEnd p2)
		{
			base.m0001af(p0, p1, p2);
			this.m000171(base.GetFieldCode());
		}

		// Token: 0x06002846 RID: 10310 RVA: 0x000DEA10 File Offset: 0x000DCC10
		internal override void m000024()
		{
			DocumentBase document = base.Start.Document;
			string text = document.p00061b[this.p000384];
			base.Result = ((text != null) ? text : "");
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06002847 RID: 10311 RVA: 0x000DEA4C File Offset: 0x000DCC4C
		internal string p000384
		{
			get
			{
				return this.f001750;
			}
		}

		// Token: 0x06002848 RID: 10312 RVA: 0x000DEA54 File Offset: 0x000DCC54
		private void m000171(string p0)
		{
			string[] array = p0.Split(new char[]
			{
				'\\'
			});
			Match match = c0004d9.f00174f.Match(array[0].Trim());
			this.f001750 = match.Groups[1].Value;
		}

		// Token: 0x040020E3 RID: 8419
		private string f001750;

		// Token: 0x040020E4 RID: 8420
		private static readonly Regex f00174f = new Regex("\\S+\\s+\"?([^\"]*)\"?");
	}
}
