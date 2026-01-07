using System;
using System.Collections;
using System.Diagnostics;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x02000630 RID: 1584
	public class PageSetup : i000274
	{
		// Token: 0x06003BE9 RID: 15337 RVA: 0x0014007C File Offset: 0x0013E27C
		internal PageSetup(i000187 parent, c0001d1 docPr)
		{
			this.f000a4c = parent;
			this.f0015f7 = docPr;
		}

		// Token: 0x06003BEA RID: 15338 RVA: 0x00140094 File Offset: 0x0013E294
		static PageSetup()
		{
			PageSetup.f0015fb.Add(BorderType.Top, 2130);
			PageSetup.f0015fb.Add(BorderType.Left, 2140);
			PageSetup.f0015fb.Add(BorderType.Bottom, 2150);
			PageSetup.f0015fb.Add(BorderType.Right, 2160);
		}

		// Token: 0x06003BEB RID: 15339 RVA: 0x00140114 File Offset: 0x0013E314
		public void ClearFormatting()
		{
			this.f000a4c.m00053a();
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06003BEC RID: 15340 RVA: 0x00140124 File Offset: 0x0013E324
		// (set) Token: 0x06003BED RID: 15341 RVA: 0x00140134 File Offset: 0x0013E334
		public bool OddAndEvenPagesHeaderFooter
		{
			get
			{
				return this.f0015f7.f0009ca;
			}
			set
			{
				this.f0015f7.f0009ca = value;
			}
		}

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06003BEE RID: 15342 RVA: 0x00140144 File Offset: 0x0013E344
		// (set) Token: 0x06003BEF RID: 15343 RVA: 0x00140158 File Offset: 0x0013E358
		public bool DifferentFirstPageHeaderFooter
		{
			get
			{
				return (bool)this.m0006a1(2040);
			}
			set
			{
				this.f000a4c.m000539(2040, value);
			}
		}

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06003BF0 RID: 15344 RVA: 0x00140170 File Offset: 0x0013E370
		// (set) Token: 0x06003BF1 RID: 15345 RVA: 0x00140180 File Offset: 0x0013E380
		public bool MirrorMargins
		{
			get
			{
				return this.f0015f7.f0009a6;
			}
			set
			{
				this.f0015f7.f0009a6 = value;
			}
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06003BF2 RID: 15346 RVA: 0x00140190 File Offset: 0x0013E390
		// (set) Token: 0x06003BF3 RID: 15347 RVA: 0x001401A4 File Offset: 0x0013E3A4
		public SectionStart SectionStart
		{
			get
			{
				return (SectionStart)this.m0006a1(2030);
			}
			set
			{
				this.f000a4c.m000539(2030, value);
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06003BF4 RID: 15348 RVA: 0x001401BC File Offset: 0x0013E3BC
		// (set) Token: 0x06003BF5 RID: 15349 RVA: 0x001401D0 File Offset: 0x0013E3D0
		public bool SuppressEndnotes
		{
			get
			{
				return (bool)this.m0006a1(2100);
			}
			set
			{
				this.f000a4c.m000539(2100, value);
			}
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06003BF6 RID: 15350 RVA: 0x001401E8 File Offset: 0x0013E3E8
		// (set) Token: 0x06003BF7 RID: 15351 RVA: 0x001401FC File Offset: 0x0013E3FC
		public PageVerticalAlignment VerticalAlignment
		{
			get
			{
				return (PageVerticalAlignment)this.m0006a1(2340);
			}
			set
			{
				this.f000a4c.m000539(2340, value);
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06003BF8 RID: 15352 RVA: 0x00140214 File Offset: 0x0013E414
		// (set) Token: 0x06003BF9 RID: 15353 RVA: 0x00140228 File Offset: 0x0013E428
		public bool Bidi
		{
			get
			{
				return (bool)this.m0006a1(2450);
			}
			set
			{
				this.f000a4c.m000539(2450, value);
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06003BFA RID: 15354 RVA: 0x00140240 File Offset: 0x0013E440
		// (set) Token: 0x06003BFB RID: 15355 RVA: 0x00140258 File Offset: 0x0013E458
		public double PageWidth
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(2260));
			}
			set
			{
				this.m000c46(2260, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06003BFC RID: 15356 RVA: 0x00140270 File Offset: 0x0013E470
		// (set) Token: 0x06003BFD RID: 15357 RVA: 0x00140288 File Offset: 0x0013E488
		public double PageHeight
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(2270));
			}
			set
			{
				this.f000a4c.m000539(2270, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06003BFE RID: 15358 RVA: 0x001402A8 File Offset: 0x0013E4A8
		internal SizeF p000300
		{
			get
			{
				return new SizeF((float)this.PageWidth, (float)this.PageHeight);
			}
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06003BFF RID: 15359 RVA: 0x001402C0 File Offset: 0x0013E4C0
		internal bool p000301
		{
			get
			{
				return this.f0015f7.p00013a && !this.f0015f7.f0009aa;
			}
		}

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06003C00 RID: 15360 RVA: 0x001402E0 File Offset: 0x0013E4E0
		internal bool p000302
		{
			get
			{
				return this.p000301 && !this.RtlGutter;
			}
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06003C01 RID: 15361 RVA: 0x001402F8 File Offset: 0x0013E4F8
		internal bool p000303
		{
			get
			{
				return this.p000301 && this.RtlGutter;
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06003C02 RID: 15362 RVA: 0x0014030C File Offset: 0x0013E50C
		internal float p000304
		{
			get
			{
				double num = this.p000302 ? this.Gutter : 0.0;
				return (float)(this.LeftMargin + num);
			}
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06003C03 RID: 15363 RVA: 0x0014033C File Offset: 0x0013E53C
		internal float p000305
		{
			get
			{
				double num = this.p000303 ? this.Gutter : 0.0;
				return (float)(this.PageWidth - this.RightMargin - num);
			}
		}

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06003C04 RID: 15364 RVA: 0x00140374 File Offset: 0x0013E574
		internal float p000306
		{
			get
			{
				double num = this.p000301 ? 0.0 : this.Gutter;
				return (float)(this.TopMargin + num);
			}
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06003C05 RID: 15365 RVA: 0x001403A4 File Offset: 0x0013E5A4
		internal float p000307
		{
			get
			{
				return (float)(this.PageHeight - this.BottomMargin);
			}
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06003C06 RID: 15366 RVA: 0x001403B4 File Offset: 0x0013E5B4
		internal float p000239
		{
			get
			{
				return this.p000305 - this.p000304;
			}
		}

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06003C07 RID: 15367 RVA: 0x001403C4 File Offset: 0x0013E5C4
		internal float p000308
		{
			get
			{
				return this.p000307 - this.p000306;
			}
		}

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06003C08 RID: 15368 RVA: 0x001403D4 File Offset: 0x0013E5D4
		// (set) Token: 0x06003C09 RID: 15369 RVA: 0x001403FC File Offset: 0x0013E5FC
		public PaperSize PaperSize
		{
			get
			{
				return c00007f.m000145((int)this.m0006a1(2260), (int)this.m0006a1(2270));
			}
			set
			{
				if (value == PaperSize.Custom)
				{
					return;
				}
				Size size = c00007f.m000144(value);
				if (this.Orientation == Orientation.Portrait)
				{
					this.f000a4c.m000539(2260, size.Width);
					this.f000a4c.m000539(2270, size.Height);
					return;
				}
				this.f000a4c.m000539(2260, size.Height);
				this.f000a4c.m000539(2270, size.Width);
			}
		}

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06003C0A RID: 15370 RVA: 0x00140490 File Offset: 0x0013E690
		// (set) Token: 0x06003C0B RID: 15371 RVA: 0x001404A4 File Offset: 0x0013E6A4
		public Orientation Orientation
		{
			get
			{
				return (Orientation)this.m0006a1(2210);
			}
			set
			{
				if (this.Orientation != value)
				{
					this.f000a4c.m000539(2210, value);
					double pageWidth = this.PageWidth;
					this.PageWidth = this.PageHeight;
					this.PageHeight = pageWidth;
				}
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06003C0C RID: 15372 RVA: 0x001404EC File Offset: 0x0013E6EC
		// (set) Token: 0x06003C0D RID: 15373 RVA: 0x00140504 File Offset: 0x0013E704
		public double LeftMargin
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(2280));
			}
			set
			{
				this.m000c46(2280, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06003C0E RID: 15374 RVA: 0x0014051C File Offset: 0x0013E71C
		// (set) Token: 0x06003C0F RID: 15375 RVA: 0x00140534 File Offset: 0x0013E734
		public double RightMargin
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(2290));
			}
			set
			{
				this.m000c46(2290, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06003C10 RID: 15376 RVA: 0x0014054C File Offset: 0x0013E74C
		// (set) Token: 0x06003C11 RID: 15377 RVA: 0x00140564 File Offset: 0x0013E764
		public double TopMargin
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(2300));
			}
			set
			{
				this.f000a4c.m000539(2300, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06003C12 RID: 15378 RVA: 0x00140584 File Offset: 0x0013E784
		// (set) Token: 0x06003C13 RID: 15379 RVA: 0x0014059C File Offset: 0x0013E79C
		public double BottomMargin
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(2310));
			}
			set
			{
				this.f000a4c.m000539(2310, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06003C14 RID: 15380 RVA: 0x001405BC File Offset: 0x0013E7BC
		// (set) Token: 0x06003C15 RID: 15381 RVA: 0x001405D4 File Offset: 0x0013E7D4
		public double HeaderDistance
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(2320));
			}
			set
			{
				this.f000a4c.m000539(2320, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06003C16 RID: 15382 RVA: 0x001405F4 File Offset: 0x0013E7F4
		// (set) Token: 0x06003C17 RID: 15383 RVA: 0x0014060C File Offset: 0x0013E80C
		public double FooterDistance
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(2330));
			}
			set
			{
				this.f000a4c.m000539(2330, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06003C18 RID: 15384 RVA: 0x0014062C File Offset: 0x0013E82C
		// (set) Token: 0x06003C19 RID: 15385 RVA: 0x00140644 File Offset: 0x0013E844
		public double Gutter
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(2312));
			}
			set
			{
				this.f000a4c.m000539(2312, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06003C1A RID: 15386 RVA: 0x00140664 File Offset: 0x0013E864
		// (set) Token: 0x06003C1B RID: 15387 RVA: 0x00140678 File Offset: 0x0013E878
		public PaperTray FirstPageTray
		{
			get
			{
				return (PaperTray)this.m0006a1(2070);
			}
			set
			{
				this.f000a4c.m000539(2070, value);
			}
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06003C1C RID: 15388 RVA: 0x00140690 File Offset: 0x0013E890
		// (set) Token: 0x06003C1D RID: 15389 RVA: 0x001406A4 File Offset: 0x0013E8A4
		public PaperTray OtherPagesTray
		{
			get
			{
				return (PaperTray)this.m0006a1(2080);
			}
			set
			{
				this.f000a4c.m000539(2080, value);
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06003C1E RID: 15390 RVA: 0x001406BC File Offset: 0x0013E8BC
		// (set) Token: 0x06003C1F RID: 15391 RVA: 0x001406D0 File Offset: 0x0013E8D0
		internal int p000309
		{
			get
			{
				return (int)this.m0006a1(2190);
			}
			set
			{
				this.f000a4c.m000539(2190, value);
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06003C20 RID: 15392 RVA: 0x001406E8 File Offset: 0x0013E8E8
		// (set) Token: 0x06003C21 RID: 15393 RVA: 0x001406FC File Offset: 0x0013E8FC
		internal enum0001d6 p00030a
		{
			get
			{
				return (enum0001d6)this.m0006a1(2020);
			}
			set
			{
				this.f000a4c.m000539(2020, value);
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06003C22 RID: 15394 RVA: 0x00140714 File Offset: 0x0013E914
		// (set) Token: 0x06003C23 RID: 15395 RVA: 0x00140728 File Offset: 0x0013E928
		public NumberStyle PageNumberStyle
		{
			get
			{
				return (NumberStyle)this.m0006a1(2010);
			}
			set
			{
				this.f000a4c.m000539(2010, value);
			}
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06003C24 RID: 15396 RVA: 0x00140740 File Offset: 0x0013E940
		// (set) Token: 0x06003C25 RID: 15397 RVA: 0x00140754 File Offset: 0x0013E954
		public bool RestartPageNumbering
		{
			get
			{
				return (bool)this.m0006a1(2050);
			}
			set
			{
				this.f000a4c.m000539(2050, value);
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06003C26 RID: 15398 RVA: 0x0014076C File Offset: 0x0013E96C
		// (set) Token: 0x06003C27 RID: 15399 RVA: 0x00140780 File Offset: 0x0013E980
		public int PageStartingNumber
		{
			get
			{
				return (int)this.m0006a1(2200);
			}
			set
			{
				this.f000a4c.m000539(2200, value);
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06003C28 RID: 15400 RVA: 0x00140798 File Offset: 0x0013E998
		// (set) Token: 0x06003C29 RID: 15401 RVA: 0x001407AC File Offset: 0x0013E9AC
		public LineNumberRestartMode LineNumberRestartMode
		{
			get
			{
				return (LineNumberRestartMode)this.m0006a1(2110);
			}
			set
			{
				this.f000a4c.m000539(2110, value);
			}
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06003C2A RID: 15402 RVA: 0x001407C4 File Offset: 0x0013E9C4
		// (set) Token: 0x06003C2B RID: 15403 RVA: 0x001407D8 File Offset: 0x0013E9D8
		public int LineNumberCountBy
		{
			get
			{
				return (int)this.m0006a1(2120);
			}
			set
			{
				this.f000a4c.m000539(2120, value);
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06003C2C RID: 15404 RVA: 0x001407F0 File Offset: 0x0013E9F0
		// (set) Token: 0x06003C2D RID: 15405 RVA: 0x00140808 File Offset: 0x0013EA08
		public double LineNumberDistanceFromText
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(2400));
			}
			set
			{
				this.f000a4c.m000539(2400, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06003C2E RID: 15406 RVA: 0x00140828 File Offset: 0x0013EA28
		// (set) Token: 0x06003C2F RID: 15407 RVA: 0x0014083C File Offset: 0x0013EA3C
		public int LineStartingNumber
		{
			get
			{
				return (int)this.m0006a1(2180);
			}
			set
			{
				this.f000a4c.m000539(2180, value);
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06003C30 RID: 15408 RVA: 0x00140854 File Offset: 0x0013EA54
		public TextColumnCollection TextColumns
		{
			get
			{
				if (this.f0015f8 == null)
				{
					this.f0015f8 = new TextColumnCollection(this);
				}
				return this.f0015f8;
			}
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06003C31 RID: 15409 RVA: 0x00140870 File Offset: 0x0013EA70
		// (set) Token: 0x06003C32 RID: 15410 RVA: 0x00140884 File Offset: 0x0013EA84
		public bool RtlGutter
		{
			get
			{
				return (bool)this.m0006a1(2410);
			}
			set
			{
				this.f000a4c.m000539(2410, value);
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06003C33 RID: 15411 RVA: 0x0014089C File Offset: 0x0013EA9C
		// (set) Token: 0x06003C34 RID: 15412 RVA: 0x001408B0 File Offset: 0x0013EAB0
		public bool BorderAlwaysInFront
		{
			get
			{
				return (bool)this.m0006a1(2230);
			}
			set
			{
				this.f000a4c.m000539(2230, value);
			}
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06003C35 RID: 15413 RVA: 0x001408C8 File Offset: 0x0013EAC8
		// (set) Token: 0x06003C36 RID: 15414 RVA: 0x001408DC File Offset: 0x0013EADC
		public PageBorderDistanceFrom BorderDistanceFrom
		{
			get
			{
				return (PageBorderDistanceFrom)this.m0006a1(2240);
			}
			set
			{
				this.f000a4c.m000539(2240, value);
			}
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06003C37 RID: 15415 RVA: 0x001408F4 File Offset: 0x0013EAF4
		// (set) Token: 0x06003C38 RID: 15416 RVA: 0x00140908 File Offset: 0x0013EB08
		public PageBorderAppliesTo BorderAppliesTo
		{
			get
			{
				return (PageBorderAppliesTo)this.m0006a1(2220);
			}
			set
			{
				this.f000a4c.m000539(2220, value);
			}
		}

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06003C39 RID: 15417 RVA: 0x00140920 File Offset: 0x0013EB20
		// (set) Token: 0x06003C3A RID: 15418 RVA: 0x00140930 File Offset: 0x0013EB30
		public bool BorderSurroundsHeader
		{
			get
			{
				return !this.f0015f7.f0009a8;
			}
			set
			{
				this.f0015f7.f0009a8 = !value;
			}
		}

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06003C3B RID: 15419 RVA: 0x00140944 File Offset: 0x0013EB44
		// (set) Token: 0x06003C3C RID: 15420 RVA: 0x00140954 File Offset: 0x0013EB54
		public bool BorderSurroundsFooter
		{
			get
			{
				return !this.f0015f7.f0009a9;
			}
			set
			{
				this.f0015f7.f0009a9 = !value;
			}
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06003C3D RID: 15421 RVA: 0x00140968 File Offset: 0x0013EB68
		public BorderCollection Borders
		{
			get
			{
				if (this.f0015af == null)
				{
					this.f0015af = new BorderCollection(this, PageSetup.f0015fb);
				}
				return this.f0015af;
			}
		}

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06003C3E RID: 15422 RVA: 0x0014098C File Offset: 0x0013EB8C
		public FootnoteOptions FootnoteOptions
		{
			get
			{
				if (this.f0015f9 == null)
				{
					this.f0015f9 = new FootnoteOptions(this.f000a4c, FootnoteType.Footnote);
				}
				return this.f0015f9;
			}
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06003C3F RID: 15423 RVA: 0x001409B0 File Offset: 0x0013EBB0
		public FootnoteOptions EndnoteOptions
		{
			get
			{
				if (this.f0015fa == null)
				{
					this.f0015fa = new FootnoteOptions(this.f000a4c, FootnoteType.Endnote);
				}
				return this.f0015fa;
			}
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06003C40 RID: 15424 RVA: 0x001409D4 File Offset: 0x0013EBD4
		// (set) Token: 0x06003C41 RID: 15425 RVA: 0x001409E8 File Offset: 0x0013EBE8
		internal int p00030b
		{
			get
			{
				return (int)this.m0006a1(2420);
			}
			set
			{
				this.f000a4c.m000539(2420, value);
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06003C42 RID: 15426 RVA: 0x00140A00 File Offset: 0x0013EC00
		// (set) Token: 0x06003C43 RID: 15427 RVA: 0x00140A18 File Offset: 0x0013EC18
		internal double p00030c
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(2170));
			}
			set
			{
				this.f000a4c.m000539(2170, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06003C44 RID: 15428 RVA: 0x00140A38 File Offset: 0x0013EC38
		// (set) Token: 0x06003C45 RID: 15429 RVA: 0x00140A4C File Offset: 0x0013EC4C
		internal enum0001ca p00030d
		{
			get
			{
				return (enum0001ca)this.m0006a1(2440);
			}
			set
			{
				this.f000a4c.m000539(2440, value);
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06003C46 RID: 15430 RVA: 0x00140A64 File Offset: 0x0013EC64
		// (set) Token: 0x06003C47 RID: 15431 RVA: 0x00140A78 File Offset: 0x0013EC78
		internal int p00030e
		{
			get
			{
				return (int)this.m0006a1(2430);
			}
			set
			{
				this.f000a4c.m000539(2430, value);
			}
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06003C48 RID: 15432 RVA: 0x00140A90 File Offset: 0x0013EC90
		// (set) Token: 0x06003C49 RID: 15433 RVA: 0x00140AA4 File Offset: 0x0013ECA4
		internal int p00030f
		{
			get
			{
				return (int)this.m0006a1(2090);
			}
			set
			{
				this.f000a4c.m000539(2090, value);
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06003C4A RID: 15434 RVA: 0x00140ABC File Offset: 0x0013ECBC
		// (set) Token: 0x06003C4B RID: 15435 RVA: 0x00140AD0 File Offset: 0x0013ECD0
		internal bool p000310
		{
			get
			{
				return (bool)this.m0006a1(2390);
			}
			set
			{
				this.f000a4c.m000539(2390, value);
			}
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06003C4C RID: 15436 RVA: 0x00140AE8 File Offset: 0x0013ECE8
		internal i000187 p000212
		{
			get
			{
				return this.f000a4c;
			}
		}

		// Token: 0x06003C4D RID: 15437 RVA: 0x00140AF0 File Offset: 0x0013ECF0
		private object m0006a1(int p0)
		{
			object obj = this.f000a4c.m000537(p0);
			if (obj == null)
			{
				return this.f000a4c.m000538(p0);
			}
			return obj;
		}

		// Token: 0x06003C4E RID: 15438 RVA: 0x00140B1C File Offset: 0x0013ED1C
		object i000274.m000818(int p0)
		{
			return this.f000a4c.m000537(p0);
		}

		// Token: 0x06003C4F RID: 15439 RVA: 0x00140B2C File Offset: 0x0013ED2C
		object i000274.m000819(int p0)
		{
			return this.f000a4c.m000538(p0);
		}

		// Token: 0x06003C50 RID: 15440 RVA: 0x00140B3C File Offset: 0x0013ED3C
		void i000274.m00081a(int p0, object p1)
		{
			this.f000a4c.m000539(p0, p1);
		}

		// Token: 0x06003C51 RID: 15441 RVA: 0x00140B4C File Offset: 0x0013ED4C
		[Conditional("ASPOSE_EDITOR")]
		private void m000c45()
		{
		}

		// Token: 0x06003C52 RID: 15442 RVA: 0x00140B50 File Offset: 0x0013ED50
		private void m000c46(int p0, object p1)
		{
			this.f000a4c.m000539(p0, p1);
		}

		// Token: 0x04002BE8 RID: 11240
		private readonly i000187 f000a4c;

		// Token: 0x04002BE9 RID: 11241
		private readonly c0001d1 f0015f7;

		// Token: 0x04002BEA RID: 11242
		private TextColumnCollection f0015f8;

		// Token: 0x04002BEB RID: 11243
		private BorderCollection f0015af;

		// Token: 0x04002BEC RID: 11244
		private FootnoteOptions f0015f9;

		// Token: 0x04002BED RID: 11245
		private FootnoteOptions f0015fa;

		// Token: 0x04002BEE RID: 11246
		private static readonly SortedList f0015fb = new SortedList();
	}
}
