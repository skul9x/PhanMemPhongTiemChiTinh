using System;

namespace Aspose.Words.Fonts
{
	// Token: 0x02000052 RID: 82
	public class FontInfo
	{
		// Token: 0x06000555 RID: 1365 RVA: 0x0000D124 File Offset: 0x0000B324
		internal FontInfo()
		{
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0000D14C File Offset: 0x0000B34C
		internal FontInfo(string name)
		{
			this.m000c0d(name);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0000D178 File Offset: 0x0000B378
		internal void m000c0d(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			this.f00055e = p0;
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0000D190 File Offset: 0x0000B390
		internal FontInfo m0000f3()
		{
			return (FontInfo)base.MemberwiseClone();
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0000D1AC File Offset: 0x0000B3AC
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x0000D1B4 File Offset: 0x0000B3B4
		public FontPitch Pitch
		{
			get
			{
				return this.f0015c9;
			}
			set
			{
				this.f0015c9 = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x0000D1C0 File Offset: 0x0000B3C0
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x0000D1C8 File Offset: 0x0000B3C8
		public bool IsTrueType
		{
			get
			{
				return this.f0015ca;
			}
			set
			{
				this.f0015ca = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x0000D1D4 File Offset: 0x0000B3D4
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x0000D1DC File Offset: 0x0000B3DC
		public FontFamily Family
		{
			get
			{
				return this.f00070f;
			}
			set
			{
				this.f00070f = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0000D1E8 File Offset: 0x0000B3E8
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x0000D1F0 File Offset: 0x0000B3F0
		internal int p0002f0
		{
			get
			{
				return this.f000a1a;
			}
			set
			{
				this.f000a1a = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0000D1FC File Offset: 0x0000B3FC
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x0000D204 File Offset: 0x0000B404
		public int Charset
		{
			get
			{
				return this.f0015cb;
			}
			set
			{
				this.f0015cb = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0000D210 File Offset: 0x0000B410
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x0000D218 File Offset: 0x0000B418
		public byte[] Panose
		{
			get
			{
				return this.f0015cc;
			}
			set
			{
				if (value != null && value.Length != 10)
				{
					throw new ArgumentException("Incorrect array length.");
				}
				this.f0015cc = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0000D238 File Offset: 0x0000B438
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x0000D240 File Offset: 0x0000B440
		internal byte[] p0002f1
		{
			get
			{
				return this.f0015cd;
			}
			set
			{
				if (value != null && value.Length != 24)
				{
					throw new ArgumentException("Incorrect array length.");
				}
				this.f0015cd = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0000D260 File Offset: 0x0000B460
		public string Name
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0000D268 File Offset: 0x0000B468
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x0000D270 File Offset: 0x0000B470
		public string AltName
		{
			get
			{
				return this.f0015ce;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.f0015ce = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0000D288 File Offset: 0x0000B488
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x0000D290 File Offset: 0x0000B490
		public byte[] EmbeddedData
		{
			get
			{
				return this.f0015cf;
			}
			set
			{
				this.f0015cf = value;
			}
		}

		// Token: 0x04000321 RID: 801
		internal const int f0015c7 = 10;

		// Token: 0x04000322 RID: 802
		internal const int f0015c8 = 24;

		// Token: 0x04000323 RID: 803
		private FontPitch f0015c9;

		// Token: 0x04000324 RID: 804
		private bool f0015ca = true;

		// Token: 0x04000325 RID: 805
		private FontFamily f00070f;

		// Token: 0x04000326 RID: 806
		private int f000a1a;

		// Token: 0x04000327 RID: 807
		private int f0015cb;

		// Token: 0x04000328 RID: 808
		private byte[] f0015cc;

		// Token: 0x04000329 RID: 809
		private byte[] f0015cd;

		// Token: 0x0400032A RID: 810
		private string f00055e = "";

		// Token: 0x0400032B RID: 811
		private string f0015ce = "";

		// Token: 0x0400032C RID: 812
		private byte[] f0015cf;
	}
}
