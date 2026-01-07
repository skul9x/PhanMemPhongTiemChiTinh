using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x02000637 RID: 1591
	public class ParagraphFormat : i0001d9, i000274
	{
		// Token: 0x06003CB7 RID: 15543 RVA: 0x001418EC File Offset: 0x0013FAEC
		internal ParagraphFormat(i0001dc parent, StyleCollection styles)
		{
			this.f000a4c = parent;
			this.f000545 = styles;
		}

		// Token: 0x06003CB8 RID: 15544 RVA: 0x00141904 File Offset: 0x0013FB04
		static ParagraphFormat()
		{
			ParagraphFormat.f0015fd.Add(BorderType.Top, 1350);
			ParagraphFormat.f0015fd.Add(BorderType.Left, 1360);
			ParagraphFormat.f0015fd.Add(BorderType.Bottom, 1370);
			ParagraphFormat.f0015fd.Add(BorderType.Right, 1380);
			ParagraphFormat.f0015fd.Add(BorderType.Horizontal, 1390);
			ParagraphFormat.f0015fd.Add(BorderType.Vertical, 1400);
		}

		// Token: 0x06003CB9 RID: 15545 RVA: 0x001419B8 File Offset: 0x0013FBB8
		public void ClearFormatting()
		{
			this.f000a4c.m0006a9();
		}

		// Token: 0x06003CBA RID: 15546 RVA: 0x001419C8 File Offset: 0x0013FBC8
		internal bool m000c47(int p0)
		{
			return this.f000a4c.m0006a3(p0) != null;
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06003CBB RID: 15547 RVA: 0x001419DC File Offset: 0x0013FBDC
		// (set) Token: 0x06003CBC RID: 15548 RVA: 0x001419F4 File Offset: 0x0013FBF4
		public ParagraphAlignment Alignment
		{
			get
			{
				return (ParagraphAlignment)this.f000a4c.m0006a6(1020);
			}
			set
			{
				this.f000a4c.m0006a7(1020, value);
			}
		}

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06003CBD RID: 15549 RVA: 0x00141A0C File Offset: 0x0013FC0C
		internal bool p000311
		{
			get
			{
				return this.Alignment == ParagraphAlignment.Justify || this.Alignment == ParagraphAlignment.Distributed;
			}
		}

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06003CBE RID: 15550 RVA: 0x00141A24 File Offset: 0x0013FC24
		// (set) Token: 0x06003CBF RID: 15551 RVA: 0x00141A3C File Offset: 0x0013FC3C
		public bool NoSpaceBetweenParagraphsOfSameStyle
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1022);
			}
			set
			{
				this.f000a4c.m0006a7(1022, value);
			}
		}

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06003CC0 RID: 15552 RVA: 0x00141A54 File Offset: 0x0013FC54
		// (set) Token: 0x06003CC1 RID: 15553 RVA: 0x00141A6C File Offset: 0x0013FC6C
		internal bool p000312
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1030);
			}
			set
			{
				this.f000a4c.m0006a7(1030, value);
			}
		}

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x06003CC2 RID: 15554 RVA: 0x00141A84 File Offset: 0x0013FC84
		// (set) Token: 0x06003CC3 RID: 15555 RVA: 0x00141A9C File Offset: 0x0013FC9C
		public bool KeepTogether
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1040);
			}
			set
			{
				this.f000a4c.m0006a7(1040, value);
			}
		}

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06003CC4 RID: 15556 RVA: 0x00141AB4 File Offset: 0x0013FCB4
		// (set) Token: 0x06003CC5 RID: 15557 RVA: 0x00141ACC File Offset: 0x0013FCCC
		public bool KeepWithNext
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1050);
			}
			set
			{
				this.f000a4c.m0006a7(1050, value);
			}
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06003CC6 RID: 15558 RVA: 0x00141AE4 File Offset: 0x0013FCE4
		// (set) Token: 0x06003CC7 RID: 15559 RVA: 0x00141AFC File Offset: 0x0013FCFC
		public bool PageBreakBefore
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1060);
			}
			set
			{
				this.f000a4c.m0006a7(1060, value);
			}
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06003CC8 RID: 15560 RVA: 0x00141B14 File Offset: 0x0013FD14
		// (set) Token: 0x06003CC9 RID: 15561 RVA: 0x00141B2C File Offset: 0x0013FD2C
		internal bool p000313
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1130);
			}
			set
			{
				this.f000a4c.m0006a7(1130, value);
			}
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06003CCA RID: 15562 RVA: 0x00141B44 File Offset: 0x0013FD44
		// (set) Token: 0x06003CCB RID: 15563 RVA: 0x00141B5C File Offset: 0x0013FD5C
		public bool SuppressAutoHyphens
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1410);
			}
			set
			{
				this.f000a4c.m0006a7(1410, value);
			}
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06003CCC RID: 15564 RVA: 0x00141B74 File Offset: 0x0013FD74
		// (set) Token: 0x06003CCD RID: 15565 RVA: 0x00141B8C File Offset: 0x0013FD8C
		public bool WidowControl
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1470);
			}
			set
			{
				this.f000a4c.m0006a7(1470, value);
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06003CCE RID: 15566 RVA: 0x00141BA4 File Offset: 0x0013FDA4
		// (set) Token: 0x06003CCF RID: 15567 RVA: 0x00141BBC File Offset: 0x0013FDBC
		internal bool p000314
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1070);
			}
			set
			{
				this.f000a4c.m0006a7(1070, value);
			}
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x06003CD0 RID: 15568 RVA: 0x00141BD4 File Offset: 0x0013FDD4
		// (set) Token: 0x06003CD1 RID: 15569 RVA: 0x00141BEC File Offset: 0x0013FDEC
		internal bool p000315
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1080);
			}
			set
			{
				this.f000a4c.m0006a7(1080, value);
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06003CD2 RID: 15570 RVA: 0x00141C04 File Offset: 0x0013FE04
		// (set) Token: 0x06003CD3 RID: 15571 RVA: 0x00141C1C File Offset: 0x0013FE1C
		internal bool p000316
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1090);
			}
			set
			{
				this.f000a4c.m0006a7(1090, value);
			}
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06003CD4 RID: 15572 RVA: 0x00141C34 File Offset: 0x0013FE34
		// (set) Token: 0x06003CD5 RID: 15573 RVA: 0x00141C4C File Offset: 0x0013FE4C
		internal bool p000317
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1100);
			}
			set
			{
				this.f000a4c.m0006a7(1100, value);
			}
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06003CD6 RID: 15574 RVA: 0x00141C64 File Offset: 0x0013FE64
		// (set) Token: 0x06003CD7 RID: 15575 RVA: 0x00141C7C File Offset: 0x0013FE7C
		internal bool p000318
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1240);
			}
			set
			{
				this.f000a4c.m0006a7(1240, value);
			}
		}

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06003CD8 RID: 15576 RVA: 0x00141C94 File Offset: 0x0013FE94
		// (set) Token: 0x06003CD9 RID: 15577 RVA: 0x00141CAC File Offset: 0x0013FEAC
		internal bool p000319
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1250);
			}
			set
			{
				this.f000a4c.m0006a7(1250, value);
			}
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06003CDA RID: 15578 RVA: 0x00141CC4 File Offset: 0x0013FEC4
		// (set) Token: 0x06003CDB RID: 15579 RVA: 0x00141CDC File Offset: 0x0013FEDC
		internal bool p00031a
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1270);
			}
			set
			{
				this.f000a4c.m0006a7(1270, value);
			}
		}

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06003CDC RID: 15580 RVA: 0x00141CF4 File Offset: 0x0013FEF4
		// (set) Token: 0x06003CDD RID: 15581 RVA: 0x00141D0C File Offset: 0x0013FF0C
		internal enum00028c p00031b
		{
			get
			{
				return (enum00028c)this.f000a4c.m0006a6(1510);
			}
			set
			{
				this.f000a4c.m0006a7(1510, value);
			}
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06003CDE RID: 15582 RVA: 0x00141D24 File Offset: 0x0013FF24
		// (set) Token: 0x06003CDF RID: 15583 RVA: 0x00141D3C File Offset: 0x0013FF3C
		public bool Bidi
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1560);
			}
			set
			{
				this.f000a4c.m0006a7(1560, value);
			}
		}

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06003CE0 RID: 15584 RVA: 0x00141D54 File Offset: 0x0013FF54
		// (set) Token: 0x06003CE1 RID: 15585 RVA: 0x00141D70 File Offset: 0x0013FF70
		public double LeftIndent
		{
			get
			{
				return c00026e.m000806((int)this.f000a4c.m0006a6(1160));
			}
			set
			{
				this.f000a4c.m0006a7(1160, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06003CE2 RID: 15586 RVA: 0x00141D90 File Offset: 0x0013FF90
		// (set) Token: 0x06003CE3 RID: 15587 RVA: 0x00141DAC File Offset: 0x0013FFAC
		public double RightIndent
		{
			get
			{
				return c00026e.m000806((int)this.f000a4c.m0006a6(1150));
			}
			set
			{
				this.f000a4c.m0006a7(1150, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06003CE4 RID: 15588 RVA: 0x00141DCC File Offset: 0x0013FFCC
		// (set) Token: 0x06003CE5 RID: 15589 RVA: 0x00141DE8 File Offset: 0x0013FFE8
		public double FirstLineIndent
		{
			get
			{
				return c00026e.m000806((int)this.f000a4c.m0006a6(1170));
			}
			set
			{
				this.f000a4c.m0006a7(1170, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06003CE6 RID: 15590 RVA: 0x00141E08 File Offset: 0x00140008
		// (set) Token: 0x06003CE7 RID: 15591 RVA: 0x00141E20 File Offset: 0x00140020
		public bool SpaceBeforeAuto
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1210);
			}
			set
			{
				this.f000a4c.m0006a7(1210, value);
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06003CE8 RID: 15592 RVA: 0x00141E38 File Offset: 0x00140038
		// (set) Token: 0x06003CE9 RID: 15593 RVA: 0x00141E50 File Offset: 0x00140050
		public bool SpaceAfterAuto
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1230);
			}
			set
			{
				this.f000a4c.m0006a7(1230, value);
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06003CEA RID: 15594 RVA: 0x00141E68 File Offset: 0x00140068
		// (set) Token: 0x06003CEB RID: 15595 RVA: 0x00141E84 File Offset: 0x00140084
		public double SpaceBefore
		{
			get
			{
				return c00026e.m000806((int)this.f000a4c.m0006a6(1200));
			}
			set
			{
				this.f000a4c.m0006a7(1200, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06003CEC RID: 15596 RVA: 0x00141EA4 File Offset: 0x001400A4
		// (set) Token: 0x06003CED RID: 15597 RVA: 0x00141EC0 File Offset: 0x001400C0
		public double SpaceAfter
		{
			get
			{
				return c00026e.m000806((int)this.f000a4c.m0006a6(1220));
			}
			set
			{
				this.f000a4c.m0006a7(1220, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06003CEE RID: 15598 RVA: 0x00141EE0 File Offset: 0x001400E0
		// (set) Token: 0x06003CEF RID: 15599 RVA: 0x00141EF8 File Offset: 0x001400F8
		public LineSpacingRule LineSpacingRule
		{
			get
			{
				return (LineSpacingRule)this.f000a4c.m0006a6(1190);
			}
			set
			{
				this.f000a4c.m0006a7(1190, value);
			}
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x06003CF0 RID: 15600 RVA: 0x00141F10 File Offset: 0x00140110
		// (set) Token: 0x06003CF1 RID: 15601 RVA: 0x00141F2C File Offset: 0x0014012C
		public double LineSpacing
		{
			get
			{
				return c00026e.m000806((int)this.f000a4c.m0006a6(1180));
			}
			set
			{
				this.f000a4c.m0006a7(1180, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x06003CF2 RID: 15602 RVA: 0x00141F4C File Offset: 0x0014014C
		internal double p00031c
		{
			get
			{
				return c00026e.m000801(this.LineSpacing);
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x06003CF3 RID: 15603 RVA: 0x00141F5C File Offset: 0x0014015C
		public bool IsHeading
		{
			get
			{
				return this.Style.IsHeading;
			}
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06003CF4 RID: 15604 RVA: 0x00141F6C File Offset: 0x0014016C
		public bool IsListItem
		{
			get
			{
				return this.p0002f2 != 0;
			}
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06003CF5 RID: 15605 RVA: 0x00141F7C File Offset: 0x0014017C
		// (set) Token: 0x06003CF6 RID: 15606 RVA: 0x00141F94 File Offset: 0x00140194
		internal int p000093
		{
			get
			{
				return (int)this.f000a4c.m0006a6(1110);
			}
			set
			{
				this.f000a4c.m0006a7(1110, value);
			}
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06003CF7 RID: 15607 RVA: 0x00141FAC File Offset: 0x001401AC
		// (set) Token: 0x06003CF8 RID: 15608 RVA: 0x00141FC4 File Offset: 0x001401C4
		internal int p0002f2
		{
			get
			{
				return (int)this.f000a4c.m0006a6(1120);
			}
			set
			{
				this.f000a4c.m0006a7(1120, value);
			}
		}

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06003CF9 RID: 15609 RVA: 0x00141FDC File Offset: 0x001401DC
		// (set) Token: 0x06003CFA RID: 15610 RVA: 0x00141FF4 File Offset: 0x001401F4
		public OutlineLevel OutlineLevel
		{
			get
			{
				return (OutlineLevel)this.f000a4c.m0006a6(1280);
			}
			set
			{
				if (value < OutlineLevel.Level1 || value > OutlineLevel.BodyText)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.f000a4c.m0006a7(1280, value);
			}
		}

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06003CFB RID: 15611 RVA: 0x00142020 File Offset: 0x00140220
		// (set) Token: 0x06003CFC RID: 15612 RVA: 0x0014203C File Offset: 0x0014023C
		internal double p00031d
		{
			get
			{
				return c00026e.m000806((int)this.f000a4c.m0006a6(1310));
			}
			set
			{
				this.f000a4c.m0006a7(1310, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06003CFD RID: 15613 RVA: 0x0014205C File Offset: 0x0014025C
		// (set) Token: 0x06003CFE RID: 15614 RVA: 0x00142078 File Offset: 0x00140278
		internal double p00031e
		{
			get
			{
				return c00026e.m000806((int)this.f000a4c.m0006a6(1420));
			}
			set
			{
				this.f000a4c.m0006a7(1420, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06003CFF RID: 15615 RVA: 0x00142098 File Offset: 0x00140298
		// (set) Token: 0x06003D00 RID: 15616 RVA: 0x001420B4 File Offset: 0x001402B4
		internal double p00031f
		{
			get
			{
				return c00026e.m000806((int)this.f000a4c.m0006a6(1292));
			}
			set
			{
				this.f000a4c.m0006a7(1292, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06003D01 RID: 15617 RVA: 0x001420D4 File Offset: 0x001402D4
		// (set) Token: 0x06003D02 RID: 15618 RVA: 0x001420F0 File Offset: 0x001402F0
		internal double p000320
		{
			get
			{
				return c00026e.m000806((int)this.f000a4c.m0006a6(1302));
			}
			set
			{
				this.f000a4c.m0006a7(1302, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06003D03 RID: 15619 RVA: 0x00142110 File Offset: 0x00140310
		// (set) Token: 0x06003D04 RID: 15620 RVA: 0x00142128 File Offset: 0x00140328
		internal HeightRule p000321
		{
			get
			{
				return (HeightRule)this.f000a4c.m0006a6(1430);
			}
			set
			{
				this.f000a4c.m0006a7(1430, value);
			}
		}

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06003D05 RID: 15621 RVA: 0x00142140 File Offset: 0x00140340
		// (set) Token: 0x06003D06 RID: 15622 RVA: 0x00142158 File Offset: 0x00140358
		internal HorizontalAlignment p000322
		{
			get
			{
				return (HorizontalAlignment)this.f000a4c.m0006a6(1290);
			}
			set
			{
				this.f000a4c.m0006a7(1290, value);
			}
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06003D07 RID: 15623 RVA: 0x00142170 File Offset: 0x00140370
		// (set) Token: 0x06003D08 RID: 15624 RVA: 0x00142188 File Offset: 0x00140388
		internal VerticalAlignment p0002ef
		{
			get
			{
				return (VerticalAlignment)this.f000a4c.m0006a6(1300);
			}
			set
			{
				this.f000a4c.m0006a7(1300, value);
			}
		}

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x06003D09 RID: 15625 RVA: 0x001421A0 File Offset: 0x001403A0
		// (set) Token: 0x06003D0A RID: 15626 RVA: 0x001421B8 File Offset: 0x001403B8
		internal bool p000323
		{
			get
			{
				return (bool)this.f000a4c.m0006a6(1520);
			}
			set
			{
				this.f000a4c.m0006a7(1520, value);
			}
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06003D0B RID: 15627 RVA: 0x001421D0 File Offset: 0x001403D0
		// (set) Token: 0x06003D0C RID: 15628 RVA: 0x001421E8 File Offset: 0x001403E8
		internal RelativeHorizontalPosition p000324
		{
			get
			{
				return (RelativeHorizontalPosition)this.f000a4c.m0006a6(1320);
			}
			set
			{
				this.f000a4c.m0006a7(1320, value);
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06003D0D RID: 15629 RVA: 0x00142200 File Offset: 0x00140400
		// (set) Token: 0x06003D0E RID: 15630 RVA: 0x00142218 File Offset: 0x00140418
		internal RelativeVerticalPosition p000325
		{
			get
			{
				return (RelativeVerticalPosition)this.f000a4c.m0006a6(1330);
			}
			set
			{
				this.f000a4c.m0006a7(1330, value);
			}
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06003D0F RID: 15631 RVA: 0x00142230 File Offset: 0x00140430
		// (set) Token: 0x06003D10 RID: 15632 RVA: 0x00142248 File Offset: 0x00140448
		internal WrapType p000326
		{
			get
			{
				return (WrapType)this.f000a4c.m0006a6(1340);
			}
			set
			{
				this.f000a4c.m0006a7(1340, value);
			}
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06003D11 RID: 15633 RVA: 0x00142260 File Offset: 0x00140460
		// (set) Token: 0x06003D12 RID: 15634 RVA: 0x0014227C File Offset: 0x0014047C
		internal double p000327
		{
			get
			{
				return c00026e.m000806((int)this.f000a4c.m0006a6(1500));
			}
			set
			{
				this.f000a4c.m0006a7(1500, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06003D13 RID: 15635 RVA: 0x0014229C File Offset: 0x0014049C
		// (set) Token: 0x06003D14 RID: 15636 RVA: 0x001422B8 File Offset: 0x001404B8
		internal double p000328
		{
			get
			{
				return c00026e.m000806((int)this.f000a4c.m0006a6(1490));
			}
			set
			{
				this.f000a4c.m0006a7(1490, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06003D15 RID: 15637 RVA: 0x001422D8 File Offset: 0x001404D8
		// (set) Token: 0x06003D16 RID: 15638 RVA: 0x001422F0 File Offset: 0x001404F0
		internal TextOrientation p000329
		{
			get
			{
				return (TextOrientation)this.f000a4c.m0006a6(1480);
			}
			set
			{
				this.f000a4c.m0006a7(1480, value);
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06003D17 RID: 15639 RVA: 0x00142308 File Offset: 0x00140508
		// (set) Token: 0x06003D18 RID: 15640 RVA: 0x00142320 File Offset: 0x00140520
		internal int p00032a
		{
			get
			{
				return (int)this.f000a4c.m0006a6(1450);
			}
			set
			{
				this.f000a4c.m0006a7(1450, value);
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06003D19 RID: 15641 RVA: 0x00142338 File Offset: 0x00140538
		// (set) Token: 0x06003D1A RID: 15642 RVA: 0x00142350 File Offset: 0x00140550
		internal enum00028b p00032b
		{
			get
			{
				return (enum00028b)this.f000a4c.m0006a6(1440);
			}
			set
			{
				this.f000a4c.m0006a7(1440, value);
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06003D1B RID: 15643 RVA: 0x00142368 File Offset: 0x00140568
		public Shading Shading
		{
			get
			{
				Shading shading = (Shading)this.f000a4c.m0006a3(1460);
				if (shading == null)
				{
					shading = new Shading(this, 1460);
					this.f000a4c.m0006a7(1460, shading);
				}
				return shading;
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06003D1C RID: 15644 RVA: 0x001423AC File Offset: 0x001405AC
		public BorderCollection Borders
		{
			get
			{
				if (this.f000f61 == null)
				{
					this.f000f61 = new BorderCollection(this, ParagraphFormat.f0015fd);
				}
				return this.f000f61;
			}
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06003D1D RID: 15645 RVA: 0x001423D0 File Offset: 0x001405D0
		// (set) Token: 0x06003D1E RID: 15646 RVA: 0x001423F0 File Offset: 0x001405F0
		public Style Style
		{
			get
			{
				if (this.f000545 == null)
				{
					return null;
				}
				return this.f000545.m000c6f(this.p0002ee, 0);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Document != this.f000545.Document)
				{
					throw new ArgumentException(string.Intern("This style belongs to a different document."));
				}
				if (value.Type != StyleType.Paragraph)
				{
					throw new ArgumentException(string.Intern("This style is not a paragraph style."));
				}
				this.p0002ee = value.p0002ee;
			}
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06003D1F RID: 15647 RVA: 0x00142458 File Offset: 0x00140658
		// (set) Token: 0x06003D20 RID: 15648 RVA: 0x00142468 File Offset: 0x00140668
		public string StyleName
		{
			get
			{
				return this.Style.Name;
			}
			set
			{
				this.Style = this.f000545.m000c70(value);
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06003D21 RID: 15649 RVA: 0x0014247C File Offset: 0x0014067C
		// (set) Token: 0x06003D22 RID: 15650 RVA: 0x0014248C File Offset: 0x0014068C
		public StyleIdentifier StyleIdentifier
		{
			get
			{
				return this.Style.StyleIdentifier;
			}
			set
			{
				this.Style = this.f000545.m000c71(value);
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06003D23 RID: 15651 RVA: 0x001424A0 File Offset: 0x001406A0
		// (set) Token: 0x06003D24 RID: 15652 RVA: 0x001424D8 File Offset: 0x001406D8
		internal int p0002ee
		{
			get
			{
				object obj = this.f000a4c.m0006a3(1000);
				if (obj == null)
				{
					return (int)c00028a.m0012dd(1000);
				}
				return (int)obj;
			}
			set
			{
				this.f000a4c.m0006a7(1000, value);
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06003D25 RID: 15653 RVA: 0x001424F0 File Offset: 0x001406F0
		public TabStopCollection TabStops
		{
			get
			{
				TabStopCollection tabStopCollection = (TabStopCollection)this.f000a4c.m0006a3(1140);
				if (tabStopCollection == null)
				{
					tabStopCollection = new TabStopCollection();
					this.f000a4c.m0006a7(1140, tabStopCollection);
				}
				return tabStopCollection;
			}
		}

		// Token: 0x06003D26 RID: 15654 RVA: 0x00142530 File Offset: 0x00140730
		object i000274.m000818(int p0)
		{
			return this.f000a4c.m0006a3(p0);
		}

		// Token: 0x06003D27 RID: 15655 RVA: 0x00142540 File Offset: 0x00140740
		object i000274.m000819(int p0)
		{
			return this.f000a4c.m0006a5(p0);
		}

		// Token: 0x06003D28 RID: 15656 RVA: 0x00142550 File Offset: 0x00140750
		void i000274.m00081a(int p0, object p1)
		{
			this.f000a4c.m0006a7(p0, p1);
		}

		// Token: 0x06003D29 RID: 15657 RVA: 0x00142560 File Offset: 0x00140760
		object i0001d9.m00069c(int p0)
		{
			return this.f000a4c.m0006a5(p0);
		}

		// Token: 0x04002C21 RID: 11297
		internal const float f0015fc = 14f;

		// Token: 0x04002C22 RID: 11298
		private readonly i0001dc f000a4c;

		// Token: 0x04002C23 RID: 11299
		private readonly StyleCollection f000545;

		// Token: 0x04002C24 RID: 11300
		private BorderCollection f000f61;

		// Token: 0x04002C25 RID: 11301
		private static readonly SortedList f0015fd = new SortedList();
	}
}
