using System;
using System.IO;
using System.Text;
using Aspose.Words.NS001;
using Aspose.Words.NS002;
using Aspose.Words.NS003;
using Aspose.Words.NS004;
using Aspose.Words.NS006;
using Aspose.Words.NS008;
using Aspose.Words.NS009;
using Aspose.Words.NS041;

namespace Aspose.Words.NS007
{
	// Token: 0x020000DA RID: 218
	internal class c0000b2
	{
		// Token: 0x06000927 RID: 2343 RVA: 0x000240A4 File Offset: 0x000222A4
		internal c0000b2(c0001f5 fs, string password)
		{
			this.m0001af(fs, password);
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x000240B4 File Offset: 0x000222B4
		internal c0000b2(string fileName)
		{
			using (Stream stream = File.OpenRead(fileName))
			{
				this.m0001af(new c0001f5(stream), null);
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x000240F8 File Offset: 0x000222F8
		internal c0001f5 p000063
		{
			get
			{
				return this.f00009b;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x00024100 File Offset: 0x00022300
		internal BinaryReader p000064
		{
			get
			{
				return this.f0004b7;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x00024108 File Offset: 0x00022308
		internal BinaryReader p000065
		{
			get
			{
				return this.f0004b8;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x00024110 File Offset: 0x00022310
		internal BinaryReader p000066
		{
			get
			{
				return this.f0004b9;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x00024118 File Offset: 0x00022318
		internal BinaryReader p000067
		{
			get
			{
				return this.f0004ba;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x00024120 File Offset: 0x00022320
		internal c0000b1 p000068
		{
			get
			{
				return this.f0004bb;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x00024128 File Offset: 0x00022328
		internal c0000b4 p000069
		{
			get
			{
				return this.f0004bc;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x00024130 File Offset: 0x00022330
		internal c00009e p00006a
		{
			get
			{
				return this.f0004c0;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x00024138 File Offset: 0x00022338
		internal c000020 p00006b
		{
			get
			{
				return this.f0004c1;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x00024140 File Offset: 0x00022340
		internal c00001d p00006c
		{
			get
			{
				return this.f0004c4;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x00024148 File Offset: 0x00022348
		internal c000027 p00006d
		{
			get
			{
				return this.f0004c5;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x00024150 File Offset: 0x00022350
		internal c000027 p00006e
		{
			get
			{
				return this.f0004c6;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00024158 File Offset: 0x00022358
		internal c00000a p00006f
		{
			get
			{
				return this.f0004c7;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x00024160 File Offset: 0x00022360
		internal c0000a1 p000070
		{
			get
			{
				return this.f0004bd;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00024168 File Offset: 0x00022368
		internal c0000a4 p000071
		{
			get
			{
				return this.f0004be;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x00024170 File Offset: 0x00022370
		internal c00009a p000072
		{
			get
			{
				return this.f0004bf;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x00024178 File Offset: 0x00022378
		internal c000004 p000073
		{
			get
			{
				return this.f0004c8;
			}
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00024180 File Offset: 0x00022380
		internal c00001f m0001ae(enum0000b5 p0)
		{
			switch (p0)
			{
			case enum0000b5.f000044:
				return this.f0004c2;
			case enum0000b5.f000045:
				return this.f0004c3;
			}
			throw new InvalidOperationException(string.Intern("Unexpected subdocument type."));
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x000241C4 File Offset: 0x000223C4
		private void m0001af(c0001f5 p0, string p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("fs");
			}
			this.f00009b = p0;
			BinaryReader reader = new BinaryReader(this.f00009b.p00016e.m000603("WordDocument"), c00002c.m00004e(true));
			this.f0004bb = new c0000b1(reader);
			if (this.f0004bb.p000062)
			{
				throw new UnsupportedFileFormatException("This document is in the pre-Word97 format and it is not currently supported.");
			}
			if (this.f0004bb.f000377)
			{
				if (this.f0004bb.f00037c)
				{
					throw new UnsupportedFileFormatException("The document is protected using the XOR obfuscation and this is not currently supported.");
				}
				c000017 c = new c000017();
				c.m000023(this.f00009b, this.f0004bb.p000061, p1);
			}
			Stream input = this.f00009b.p00016e.m000603("WordDocument");
			this.f0004b7 = new BinaryReader(input, c00002c.m00004e(true));
			this.f0004b8 = new BinaryReader(input, c00002c.m00004e(false));
			this.f0004bb.m0001ab(this.f0004b7);
			bool flag = c0000b2.f00000d;
			Stream input2 = this.f00009b.p00016e.m000603(this.f0004bb.p000061);
			this.f0004b9 = new BinaryReader(input2, Encoding.Unicode);
			Stream stream = this.f00009b.p00016e.m000602("Data");
			this.f0004ba = ((stream != null) ? new BinaryReader(stream, Encoding.Unicode) : null);
			this.f0004bc = new c0000b4(this.p000068, this.p000066);
			this.f0004bd = new c0000a1(this.p000068, this.p000064, this.p000066);
			this.m0001b0();
			this.m0001b1();
			this.f0004c0 = new c00009e(this.p000068, this.p000066);
			this.f0004c1 = new c000020(this.p000068, this.p000066, this.f0004bd.p00005a);
			this.f0004c2 = new c00001f(enum0000b5.f000044, this.p000068, this.p000066);
			this.f0004c3 = new c00001f(enum0000b5.f000045, this.p000068, this.p000066);
			this.f0004c4 = new c00001d(this.p000068, this.p000066);
			this.f0004c5 = new c000027(FootnoteType.Footnote, this.p000068, this.p000066);
			this.f0004c6 = new c000027(FootnoteType.Endnote, this.p000068, this.p000066);
			this.f0004c7 = new c00000a(this.p000068, this.p000066);
			this.f0004c8 = new c000004(this.p000068, this.p000066);
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0002443C File Offset: 0x0002263C
		private void m0001b0()
		{
			this.f0004be = new c0000a4();
			c000012 c = new c000012();
			c.m00001a(this.p000066, this.f0004bb.f0003c1, this.f0004bb.f0003c2);
			for (int i = 0; i < c.p00005a; i++)
			{
				this.p000064.BaseStream.Seek((long)c.m0013ee(i), SeekOrigin.Begin);
				c000011 c2 = new c000011(this.p000064);
				c2.m00001a(this.f0004be);
			}
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x000244C0 File Offset: 0x000226C0
		private void m0001b1()
		{
			this.f0004bf = new c00009a();
			c000012 c = new c000012();
			c.m00001a(this.p000066, this.f0004bb.f0003bf, this.f0004bb.f0003c0);
			for (int i = 0; i < c.p00005a; i++)
			{
				this.p000064.BaseStream.Seek((long)c.m0013ee(i), SeekOrigin.Begin);
				c00004e c00004e = new c00004e(this.p000064);
				c00004e.m00001a(this.f0004bf);
			}
		}

		// Token: 0x04000802 RID: 2050
		private c0001f5 f00009b;

		// Token: 0x04000803 RID: 2051
		private BinaryReader f0004b7;

		// Token: 0x04000804 RID: 2052
		private BinaryReader f0004b8;

		// Token: 0x04000805 RID: 2053
		private BinaryReader f0004b9;

		// Token: 0x04000806 RID: 2054
		private BinaryReader f0004ba;

		// Token: 0x04000807 RID: 2055
		private c0000b1 f0004bb;

		// Token: 0x04000808 RID: 2056
		private c0000b4 f0004bc;

		// Token: 0x04000809 RID: 2057
		private c0000a1 f0004bd;

		// Token: 0x0400080A RID: 2058
		private c0000a4 f0004be;

		// Token: 0x0400080B RID: 2059
		private c00009a f0004bf;

		// Token: 0x0400080C RID: 2060
		private c00009e f0004c0;

		// Token: 0x0400080D RID: 2061
		private c000020 f0004c1;

		// Token: 0x0400080E RID: 2062
		private c00001f f0004c2;

		// Token: 0x0400080F RID: 2063
		private c00001f f0004c3;

		// Token: 0x04000810 RID: 2064
		private c00001d f0004c4;

		// Token: 0x04000811 RID: 2065
		private c000027 f0004c5;

		// Token: 0x04000812 RID: 2066
		private c000027 f0004c6;

		// Token: 0x04000813 RID: 2067
		private c00000a f0004c7;

		// Token: 0x04000814 RID: 2068
		private c000004 f0004c8;

		// Token: 0x04000815 RID: 2069
		internal static bool f00000d;
	}
}
