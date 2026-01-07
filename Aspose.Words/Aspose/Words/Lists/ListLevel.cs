using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.Lists
{
	// Token: 0x0200006A RID: 106
	public class ListLevel
	{
		// Token: 0x0600060D RID: 1549 RVA: 0x0000E980 File Offset: 0x0000CB80
		internal ListLevel(DocumentBase document, int levelNumber)
		{
			this.f0000cf = document;
			if (levelNumber >= 0 && levelNumber < 9)
			{
				this.f0015df = levelNumber;
			}
			else
			{
				this.f0015df = 0;
			}
			this.f0015e5 = levelNumber - 1;
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0000E9F8 File Offset: 0x0000CBF8
		internal ListLevel m0000f3(DocumentBase p0)
		{
			ListLevel listLevel = (ListLevel)base.MemberwiseClone();
			listLevel.f0000cf = p0;
			listLevel.f000ada = (c00028a)this.f000ada.Clone();
			listLevel.f000adb = (c0001fe)this.f000adb.Clone();
			listLevel.f000a0a = null;
			return listLevel;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x0000EA4C File Offset: 0x0000CC4C
		internal c0001fe m000875()
		{
			c0001fe c0001fe = new c0001fe();
			this.f000adb.m0006ef(c0001fe);
			return c0001fe;
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x0000EA6C File Offset: 0x0000CC6C
		internal c00028a m000c26()
		{
			c00028a c00028a = new c00028a();
			this.f000ada.m0006ef(c00028a);
			return c00028a;
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0000EA8C File Offset: 0x0000CC8C
		internal void m000c27(int p0)
		{
			if (ListLevel.m000c28(p0))
			{
				this.f0015e0 = p0;
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0000EAA0 File Offset: 0x0000CCA0
		private static bool m000c28(int p0)
		{
			return p0 >= 0 && p0 <= 32767;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0000EAB4 File Offset: 0x0000CCB4
		internal void m000c29(int p0)
		{
			if (ListLevel.m000c2a(p0))
			{
				this.f0015e5 = p0;
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0000EAC8 File Offset: 0x0000CCC8
		private static bool m000c2a(int p0)
		{
			return p0 >= -1 || p0 < 9;
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0000EAD8 File Offset: 0x0000CCD8
		internal void m000c2b(string p0)
		{
			if (ListLevel.m000c2c(p0))
			{
				this.f0015e2 = p0;
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0000EAEC File Offset: 0x0000CCEC
		private static bool m000c2c(string p0)
		{
			return p0 != null && p0.Length <= 30 && p0.IndexOf(char.MaxValue) < 0;
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0000EB0C File Offset: 0x0000CD0C
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x0000EB14 File Offset: 0x0000CD14
		public int StartAt
		{
			get
			{
				return this.f0015e0;
			}
			set
			{
				if (!ListLevel.m000c28(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.f0015e0 = value;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0000EB30 File Offset: 0x0000CD30
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x0000EB38 File Offset: 0x0000CD38
		public NumberStyle NumberStyle
		{
			get
			{
				return this.f0015e1;
			}
			set
			{
				this.f0015e1 = value;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0000EB44 File Offset: 0x0000CD44
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x0000EB4C File Offset: 0x0000CD4C
		public string NumberFormat
		{
			get
			{
				return this.f0015e2;
			}
			set
			{
				if (!ListLevel.m000c2c(value))
				{
					throw new ArgumentException("value");
				}
				this.f0015e2 = value;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0000EB68 File Offset: 0x0000CD68
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x0000EB70 File Offset: 0x0000CD70
		public ListLevelAlignment Alignment
		{
			get
			{
				return this.f0015e3;
			}
			set
			{
				this.f0015e3 = value;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x0000EB7C File Offset: 0x0000CD7C
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x0000EB84 File Offset: 0x0000CD84
		public bool IsLegal
		{
			get
			{
				return this.f0015e4;
			}
			set
			{
				this.f0015e4 = value;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x0000EB90 File Offset: 0x0000CD90
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x0000EB98 File Offset: 0x0000CD98
		public int RestartAfterLevel
		{
			get
			{
				return this.f0015e5;
			}
			set
			{
				if (!ListLevel.m000c2a(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.f0015e5 = value;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x0000EBB4 File Offset: 0x0000CDB4
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x0000EBBC File Offset: 0x0000CDBC
		public ListTrailingCharacter TrailingCharacter
		{
			get
			{
				return this.f0015e6;
			}
			set
			{
				this.f0015e6 = value;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0000EBC8 File Offset: 0x0000CDC8
		public Font Font
		{
			get
			{
				if (this.f000a0a == null)
				{
					this.f000a0a = new Font(this.f000adb, this.f0000cf.Styles);
				}
				return this.f000a0a;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0000EBF4 File Offset: 0x0000CDF4
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x0000EC44 File Offset: 0x0000CE44
		public double TabPosition
		{
			get
			{
				if (this.f000ada.p00021c != null && this.f000ada.p00021c.Count > 0)
				{
					return this.f000ada.p00021c[0].Position;
				}
				return 0.0;
			}
			set
			{
				if (this.f000ada.p00021c == null)
				{
					this.f000ada.p00021c = new TabStopCollection();
				}
				this.f000ada.p00021c.Clear();
				this.f000ada.p00021c.Add(value, TabAlignment.List, TabLeader.None);
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0000EC94 File Offset: 0x0000CE94
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x0000ECB4 File Offset: 0x0000CEB4
		public double NumberPosition
		{
			get
			{
				return c00026e.m000806(this.f000ada.p0005d3 + this.f000ada.p0005d4);
			}
			set
			{
				this.f000ada.p0005d4 = c00026e.m00040b(value) - this.f000ada.p0005d3;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0000ECD4 File Offset: 0x0000CED4
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x0000ECE8 File Offset: 0x0000CEE8
		public double TextPosition
		{
			get
			{
				return c00026e.m000806(this.f000ada.p0005d3);
			}
			set
			{
				double numberPosition = this.NumberPosition;
				this.f000ada.p0005d3 = c00026e.m00040b(value);
				this.NumberPosition = numberPosition;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0000ED14 File Offset: 0x0000CF14
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x0000ED3C File Offset: 0x0000CF3C
		public Style LinkedStyle
		{
			get
			{
				if (this.f0015d8 == 4095)
				{
					return null;
				}
				return this.f0000cf.Styles.m000c6b(this.f0015d8, true);
			}
			set
			{
				if (value == null)
				{
					this.f0015d8 = 4095;
					return;
				}
				if (value.Type != StyleType.Paragraph)
				{
					throw new ArgumentException(string.Intern("The style must be a paragraph style."));
				}
				if (value.Document != this.f0000cf)
				{
					throw new ArgumentException(string.Intern("The style must belong to this document."));
				}
				this.f0015d8 = value.p0002ee;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0000EDA0 File Offset: 0x0000CFA0
		internal bool p0002f7
		{
			get
			{
				NumberStyle numberStyle = this.NumberStyle;
				if (numberStyle == NumberStyle.Bullet || numberStyle == NumberStyle.None)
				{
					foreach (char c in this.NumberFormat)
					{
						if (c > '\b')
						{
							return true;
						}
					}
					return false;
				}
				return this.NumberFormat.Length != 0;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0000EE00 File Offset: 0x0000D000
		internal c00028a p00017d
		{
			get
			{
				return this.f000ada;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0000EE08 File Offset: 0x0000D008
		internal c0001fe p00017e
		{
			get
			{
				return this.f000adb;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0000EE10 File Offset: 0x0000D010
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x0000EE18 File Offset: 0x0000D018
		internal int p0002f8
		{
			get
			{
				return this.f0015e7;
			}
			set
			{
				this.f0015e7 = value;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0000EE24 File Offset: 0x0000D024
		internal bool p0002f9
		{
			get
			{
				return this.p0002fa != null;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0000EE34 File Offset: 0x0000D034
		internal Shape p0002fa
		{
			get
			{
				if (this.f0015e7 >= 0 && this.f0015e7 < this.f0000cf.Lists.p0002f6)
				{
					return this.f0000cf.Lists.m000c25(this.f0015e7);
				}
				return null;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0000EE70 File Offset: 0x0000D070
		internal int p0002fb
		{
			get
			{
				return this.f0015df;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0000EE78 File Offset: 0x0000D078
		internal bool p0002fc
		{
			get
			{
				return this.f0015e5 != this.f0015df - 1;
			}
		}

		// Token: 0x04000386 RID: 902
		private const int f0015d7 = 30;

		// Token: 0x04000387 RID: 903
		internal int f0015d8 = 4095;

		// Token: 0x04000388 RID: 904
		internal bool f0015d9;

		// Token: 0x04000389 RID: 905
		internal bool f0015da;

		// Token: 0x0400038A RID: 906
		internal bool f0015db;

		// Token: 0x0400038B RID: 907
		internal bool f0015dc;

		// Token: 0x0400038C RID: 908
		internal int f0015dd;

		// Token: 0x0400038D RID: 909
		internal int f0015de;

		// Token: 0x0400038E RID: 910
		private DocumentBase f0000cf;

		// Token: 0x0400038F RID: 911
		private readonly int f0015df;

		// Token: 0x04000390 RID: 912
		private int f0015e0 = 1;

		// Token: 0x04000391 RID: 913
		private NumberStyle f0015e1;

		// Token: 0x04000392 RID: 914
		private string f0015e2 = "";

		// Token: 0x04000393 RID: 915
		private ListLevelAlignment f0015e3;

		// Token: 0x04000394 RID: 916
		private bool f0015e4;

		// Token: 0x04000395 RID: 917
		private int f0015e5;

		// Token: 0x04000396 RID: 918
		private ListTrailingCharacter f0015e6;

		// Token: 0x04000397 RID: 919
		private c00028a f000ada = new c00028a();

		// Token: 0x04000398 RID: 920
		private c0001fe f000adb = new c0001fe();

		// Token: 0x04000399 RID: 921
		private int f0015e7 = -1;

		// Token: 0x0400039A RID: 922
		private Font f000a0a;
	}
}
