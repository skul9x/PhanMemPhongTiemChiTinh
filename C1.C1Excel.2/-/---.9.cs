using System;
using System.Globalization;
using System.IO;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000075 RID: 117
	internal class \u000E\u0001\u0005 : \u0003\u0001\u0005
	{
		// Token: 0x0600051F RID: 1311 RVA: 0x0002D500 File Offset: 0x00029D00
		public \u000E\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0002D50C File Offset: 0x00029D0C
		public \u000E\u0001\u0005(C1XLBook book, double value) : base(book)
		{
			this.\u0001 = value;
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0002D51C File Offset: 0x00029D1C
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0002D524 File Offset: 0x00029D24
		public double Value
		{
			get
			{
				return this.\u0001;
			}
			set
			{
				this.\u0001 = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0002D530 File Offset: 0x00029D30
		public override int Length
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0002D534 File Offset: 0x00029D34
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0084;
			}
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0002D538 File Offset: 0x00029D38
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.\u0001 = br.ReadDouble();
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0002D550 File Offset: 0x00029D50
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write(this.\u0001);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0002D568 File Offset: 0x00029D68
		public override string ToString()
		{
			return this.\u0001.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x04000409 RID: 1033
		private double \u0001;
	}
}
