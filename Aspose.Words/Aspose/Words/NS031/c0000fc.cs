using System;
using Aspose.Words.NS013;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000328 RID: 808
	internal class c0000fc
	{
		// Token: 0x06001C62 RID: 7266 RVA: 0x000923B0 File Offset: 0x000905B0
		internal c0000fc(c0004c6 xmlReader)
		{
			while (xmlReader.m000881())
			{
				string p0001e;
				switch (p0001e = xmlReader.p0001e3)
				{
				case "id":
					this.f0001ce = c000239.m00076c(xmlReader.p000158);
					break;
				case "date":
					this.f0005bd = c000239.m00076a(xmlReader.p000158);
					break;
				case "name":
					this.f00055e = xmlReader.p000158;
					break;
				case "author":
					this.f0005be = xmlReader.p000158;
					break;
				case "initials":
					this.f0005bf = xmlReader.p000158;
					break;
				case "original":
					this.f0005c0 = xmlReader.p000158;
					break;
				case "colFirst":
					this.f0005c1 = c000239.m00076c(xmlReader.p000158);
					break;
				case "colLast":
					this.f0005c2 = c000239.m00076c(xmlReader.p000158);
					break;
				}
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001C63 RID: 7267 RVA: 0x0009255C File Offset: 0x0009075C
		internal int p0000a6
		{
			get
			{
				return this.f0001ce;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001C64 RID: 7268 RVA: 0x00092564 File Offset: 0x00090764
		internal DateTime p0000a7
		{
			get
			{
				return this.f0005bd;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001C65 RID: 7269 RVA: 0x0009256C File Offset: 0x0009076C
		// (set) Token: 0x06001C66 RID: 7270 RVA: 0x00092574 File Offset: 0x00090774
		internal string p0000a1
		{
			get
			{
				return this.f00055e;
			}
			set
			{
				this.f00055e = value;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001C67 RID: 7271 RVA: 0x00092580 File Offset: 0x00090780
		internal string p0000a8
		{
			get
			{
				return this.f0005be;
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001C68 RID: 7272 RVA: 0x00092588 File Offset: 0x00090788
		internal string p0000a9
		{
			get
			{
				return this.f0005bf;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001C69 RID: 7273 RVA: 0x00092590 File Offset: 0x00090790
		internal string p0000aa
		{
			get
			{
				return this.f0005c0;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06001C6A RID: 7274 RVA: 0x00092598 File Offset: 0x00090798
		internal int p0000ab
		{
			get
			{
				return this.f0005c1;
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06001C6B RID: 7275 RVA: 0x000925A0 File Offset: 0x000907A0
		internal int p0000ac
		{
			get
			{
				return this.f0005c2;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06001C6C RID: 7276 RVA: 0x000925A8 File Offset: 0x000907A8
		internal bool p0000ad
		{
			get
			{
				return this.f0001ce >= 0;
			}
		}

		// Token: 0x0400190C RID: 6412
		private readonly int f0001ce = -1;

		// Token: 0x0400190D RID: 6413
		private readonly DateTime f0005bd;

		// Token: 0x0400190E RID: 6414
		private string f00055e = "";

		// Token: 0x0400190F RID: 6415
		private readonly string f0005be = "";

		// Token: 0x04001910 RID: 6416
		private readonly string f0005bf = "";

		// Token: 0x04001911 RID: 6417
		private readonly string f0005c0 = "";

		// Token: 0x04001912 RID: 6418
		private readonly int f0005c1 = -1;

		// Token: 0x04001913 RID: 6419
		private readonly int f0005c2 = -1;
	}
}
