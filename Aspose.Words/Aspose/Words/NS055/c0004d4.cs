using System;
using System.Text.RegularExpressions;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x0200045B RID: 1115
	internal class c0004d4 : c0004cf
	{
		// Token: 0x06002812 RID: 10258 RVA: 0x000DE324 File Offset: 0x000DC524
		internal override void m0001af(FieldStart p0, FieldSeparator p1, FieldEnd p2)
		{
			base.m0001af(p0, p1, p2);
			this.m000171(base.GetFieldCode());
		}

		// Token: 0x06002813 RID: 10259 RVA: 0x000DE33C File Offset: 0x000DC53C
		internal void m000171(string p0)
		{
			Match match = c0004d4.f001744.Match(p0.Trim());
			this.f001741 = match.Groups[1].Value;
			this.f001742 = match.Groups[2].Value;
			c0004cf.m000c9c(this.f001742, out this.f001743, out this.f001625);
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06002814 RID: 10260 RVA: 0x000DE3A0 File Offset: 0x000DC5A0
		internal string p00037c
		{
			get
			{
				return this.f001741;
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06002815 RID: 10261 RVA: 0x000DE3A8 File Offset: 0x000DC5A8
		internal string p00037d
		{
			get
			{
				return this.f001742;
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06002816 RID: 10262 RVA: 0x000DE3B0 File Offset: 0x000DC5B0
		internal override string p00035e
		{
			get
			{
				return this.f001625;
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06002817 RID: 10263 RVA: 0x000DE3B8 File Offset: 0x000DC5B8
		internal override string p0001e2
		{
			get
			{
				return this.f001743;
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06002818 RID: 10264 RVA: 0x000DE3C0 File Offset: 0x000DC5C0
		internal override string p00035f
		{
			get
			{
				return "";
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06002819 RID: 10265 RVA: 0x000DE3C8 File Offset: 0x000DC5C8
		internal override string p000360
		{
			get
			{
				return "";
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x0600281A RID: 10266 RVA: 0x000DE3D0 File Offset: 0x000DC5D0
		internal override enum0004cd p000361
		{
			get
			{
				return enum0004cd.f00059c;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x0600281B RID: 10267 RVA: 0x000DE3D4 File Offset: 0x000DC5D4
		internal override string p000362
		{
			get
			{
				return "";
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x0600281C RID: 10268 RVA: 0x000DE3DC File Offset: 0x000DC5DC
		internal override string p000363
		{
			get
			{
				return "";
			}
		}

		// Token: 0x040020CF RID: 8399
		private string f001741;

		// Token: 0x040020D0 RID: 8400
		private string f001742;

		// Token: 0x040020D1 RID: 8401
		private string f001743;

		// Token: 0x040020D2 RID: 8402
		private string f001625;

		// Token: 0x040020D3 RID: 8403
		private static readonly Regex f001744 = new Regex("\\S+\\s+(\\S+)\\s+\"?([^\"]*)\"?");
	}
}
