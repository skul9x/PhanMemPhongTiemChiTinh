using System;
using Aspose.Words.NS003;

namespace Aspose.Words.NS001
{
	// Token: 0x0200007D RID: 125
	internal class c000002 : c000093
	{
		// Token: 0x060006B6 RID: 1718 RVA: 0x0000FFFC File Offset: 0x0000E1FC
		internal c000002(int start, int end, string initial, string author, DateTime dateTime) : base(start, end)
		{
			this.f001deb = initial;
			this.f0005be = author;
			this.f001dec = dateTime;
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00010020 File Offset: 0x0000E220
		internal string p000559
		{
			get
			{
				return this.f001deb;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00010028 File Offset: 0x0000E228
		internal string p0000a8
		{
			get
			{
				return this.f0005be;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x00010030 File Offset: 0x0000E230
		internal DateTime p0003a1
		{
			get
			{
				return this.f001dec;
			}
		}

		// Token: 0x04000405 RID: 1029
		private readonly string f001deb;

		// Token: 0x04000406 RID: 1030
		private readonly string f0005be;

		// Token: 0x04000407 RID: 1031
		private readonly DateTime f001dec;
	}
}
