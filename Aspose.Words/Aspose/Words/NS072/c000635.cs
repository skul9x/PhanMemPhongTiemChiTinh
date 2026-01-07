using System;
using System.IO;

namespace Aspose.Words.NS072
{
	// Token: 0x020005BA RID: 1466
	internal class c000635 : c000631
	{
		// Token: 0x060038E3 RID: 14563 RVA: 0x00131E9C File Offset: 0x0013009C
		internal override void m00116f(MemoryStream p0, Stream p1)
		{
			this.m001170();
			c000633 stream;
			if (this.f001be9 == enum000636.f001bf0)
			{
				stream = new c000637(p1);
			}
			else
			{
				stream = new c000637(p1, this.f001be9, this.f000b8f, this.f00014f, this.f001bec);
			}
			p0.WriteTo(stream);
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x00131EE8 File Offset: 0x001300E8
		internal override void m001162(c000621 p0)
		{
			this.m001170();
			p0.m00113a("/Filter", "/LZWDecode");
			if (this.f001be9 != enum000636.f001bf0)
			{
				p0.m000006("/DecodeParms");
				p0.m001138();
				p0.m00113a("/Predictor", this.f001be9.ToString("d"));
				if (this.f001bea)
				{
					p0.m00113a("/Colors", this.f000b8f.ToString("G"));
				}
				if (this.f001beb)
				{
					p0.m00113a("/Columns", this.f00014f.ToString("G"));
				}
				if (this.f001bed)
				{
					p0.m00113a("/BitsPerComponent", this.f001bec.ToString("G"));
				}
				p0.m001139();
			}
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x00131FB8 File Offset: 0x001301B8
		private void m001170()
		{
			if (this.f001bef || this.f001bea || this.f001bed || this.f001beb)
			{
				if (this.f001bee)
				{
					if (this.f000b8f >= 3)
					{
						this.f001be9 = enum000636.f001bf6;
						return;
					}
					this.f001be9 = enum000636.f001bf0;
					return;
				}
				else
				{
					if (this.f000b8f >= 3)
					{
						this.f001be9 = enum000636.f001bf7;
						return;
					}
					this.f001be9 = enum000636.f001bf0;
				}
			}
		}

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x060038E6 RID: 14566 RVA: 0x00132020 File Offset: 0x00130220
		// (set) Token: 0x060038E7 RID: 14567 RVA: 0x00132028 File Offset: 0x00130228
		internal int p000502
		{
			get
			{
				return this.f000b8f;
			}
			set
			{
				if (value != 1)
				{
					this.f000b8f = value;
					this.f001bea = true;
				}
			}
		}

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x060038E8 RID: 14568 RVA: 0x0013203C File Offset: 0x0013023C
		// (set) Token: 0x060038E9 RID: 14569 RVA: 0x00132044 File Offset: 0x00130244
		internal int p00034f
		{
			get
			{
				return this.f00014f;
			}
			set
			{
				if (value != 1)
				{
					this.f00014f = value;
					this.f001beb = true;
				}
			}
		}

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x060038EA RID: 14570 RVA: 0x00132058 File Offset: 0x00130258
		// (set) Token: 0x060038EB RID: 14571 RVA: 0x00132060 File Offset: 0x00130260
		internal int p00050a
		{
			get
			{
				return this.f001bec;
			}
			set
			{
				if (value != 8)
				{
					this.f001bec = value;
					this.f001bed = true;
				}
			}
		}

		// Token: 0x17000D04 RID: 3332
		// (set) Token: 0x060038EC RID: 14572 RVA: 0x00132074 File Offset: 0x00130274
		public bool p00050b
		{
			set
			{
				this.f001bee = value;
				this.f001bef = true;
			}
		}

		// Token: 0x040028B4 RID: 10420
		private const int f001be1 = 1;

		// Token: 0x040028B5 RID: 10421
		private const int f001be2 = 1;

		// Token: 0x040028B6 RID: 10422
		private const int f001be3 = 8;

		// Token: 0x040028B7 RID: 10423
		private const string f001be4 = "/DecodeParms";

		// Token: 0x040028B8 RID: 10424
		private const string f001be5 = "/Predictor";

		// Token: 0x040028B9 RID: 10425
		private const string f001be6 = "/Colors";

		// Token: 0x040028BA RID: 10426
		private const string f001be7 = "/BitsPerComponent";

		// Token: 0x040028BB RID: 10427
		private const string f001be8 = "/Columns";

		// Token: 0x040028BC RID: 10428
		private enum000636 f001be9 = enum000636.f001bf2;

		// Token: 0x040028BD RID: 10429
		private int f000b8f = 1;

		// Token: 0x040028BE RID: 10430
		private bool f001bea;

		// Token: 0x040028BF RID: 10431
		private int f00014f = 1;

		// Token: 0x040028C0 RID: 10432
		private bool f001beb;

		// Token: 0x040028C1 RID: 10433
		private int f001bec = 8;

		// Token: 0x040028C2 RID: 10434
		private bool f001bed;

		// Token: 0x040028C3 RID: 10435
		private bool f001bee;

		// Token: 0x040028C4 RID: 10436
		private bool f001bef;
	}
}
