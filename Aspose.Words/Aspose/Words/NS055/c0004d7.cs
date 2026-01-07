using System;
using System.Text.RegularExpressions;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x0200045E RID: 1118
	internal class c0004d7 : c0004cf
	{
		// Token: 0x06002834 RID: 10292 RVA: 0x000DE814 File Offset: 0x000DCA14
		internal override void m0001af(FieldStart p0, FieldSeparator p1, FieldEnd p2)
		{
			base.m0001af(p0, p1, p2);
			this.m000171(base.GetFieldCode());
		}

		// Token: 0x06002835 RID: 10293 RVA: 0x000DE82C File Offset: 0x000DCA2C
		internal void m000171(string p0)
		{
			if (p0.IndexOf("IF 0 = 0") != -1)
			{
				Match match = c0004d7.f00174e.Match(p0.Trim());
				c0004cf.m000c9c(match.Groups[1].Value, out this.f001743, out this.f001625);
				return;
			}
			this.f001743 = "";
			this.f001625 = "";
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06002836 RID: 10294 RVA: 0x000DE894 File Offset: 0x000DCA94
		internal override string p00035e
		{
			get
			{
				return this.f001625;
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06002837 RID: 10295 RVA: 0x000DE89C File Offset: 0x000DCA9C
		internal override string p0001e2
		{
			get
			{
				return this.f001743;
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06002838 RID: 10296 RVA: 0x000DE8A4 File Offset: 0x000DCAA4
		internal override string p00035f
		{
			get
			{
				return "";
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06002839 RID: 10297 RVA: 0x000DE8AC File Offset: 0x000DCAAC
		internal override string p000360
		{
			get
			{
				return "";
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x0600283A RID: 10298 RVA: 0x000DE8B4 File Offset: 0x000DCAB4
		internal override enum0004cd p000361
		{
			get
			{
				return enum0004cd.f00059c;
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x0600283B RID: 10299 RVA: 0x000DE8B8 File Offset: 0x000DCAB8
		internal override string p000362
		{
			get
			{
				return "";
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x0600283C RID: 10300 RVA: 0x000DE8C0 File Offset: 0x000DCAC0
		internal override string p000363
		{
			get
			{
				return "";
			}
		}

		// Token: 0x040020DE RID: 8414
		private string f001743;

		// Token: 0x040020DF RID: 8415
		private string f001625;

		// Token: 0x040020E0 RID: 8416
		private static readonly Regex f00174e = new Regex("IF 0 = 0\\s+\"?{([^\"]*)}\"?");
	}
}
