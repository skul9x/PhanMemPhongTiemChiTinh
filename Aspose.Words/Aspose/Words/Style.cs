using System;
using System.Diagnostics;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x0200065F RID: 1631
	public class Style : i0001dc, i0001ff
	{
		// Token: 0x06003EC6 RID: 16070 RVA: 0x001454E4 File Offset: 0x001436E4
		protected Style(StyleType styleType)
		{
			this.f000041 = styleType;
		}

		// Token: 0x06003EC7 RID: 16071 RVA: 0x0014554C File Offset: 0x0014374C
		internal static Style m000c57(StyleType p0)
		{
			switch (p0)
			{
			case StyleType.Paragraph:
			case StyleType.Character:
			case StyleType.List:
				return new Style(p0);
			case StyleType.Table:
				return new c000214();
			default:
				throw new InvalidOperationException(string.Intern("Unknown style type."));
			}
		}

		// Token: 0x06003EC8 RID: 16072 RVA: 0x00145594 File Offset: 0x00143794
		internal static Style m000c57(StyleType p0, int p1, StyleIdentifier p2, string p3)
		{
			Style style = Style.m000c57(p0);
			style.f001658 = p1;
			style.f001659 = p2;
			style.f00055e = p3;
			style.f00165b = p1;
			return style;
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06003EC9 RID: 16073 RVA: 0x001455C8 File Offset: 0x001437C8
		public string Name
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06003ECA RID: 16074 RVA: 0x001455D0 File Offset: 0x001437D0
		public StyleIdentifier StyleIdentifier
		{
			get
			{
				return this.f001659;
			}
		}

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06003ECB RID: 16075 RVA: 0x001455D8 File Offset: 0x001437D8
		public bool IsHeading
		{
			get
			{
				return this.StyleIdentifier >= StyleIdentifier.Heading1 && this.StyleIdentifier <= StyleIdentifier.Heading9;
			}
		}

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06003ECC RID: 16076 RVA: 0x001455F4 File Offset: 0x001437F4
		public StyleType Type
		{
			get
			{
				return this.f000041;
			}
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06003ECD RID: 16077 RVA: 0x001455FC File Offset: 0x001437FC
		public DocumentBase Document
		{
			get
			{
				if (this.f000545 == null)
				{
					return null;
				}
				return this.f000545.Document;
			}
		}

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06003ECE RID: 16078 RVA: 0x00145614 File Offset: 0x00143814
		// (set) Token: 0x06003ECF RID: 16079 RVA: 0x00145638 File Offset: 0x00143838
		public string BaseStyle
		{
			get
			{
				Style style = this.m000c5c();
				if (style == null)
				{
					return "";
				}
				return style.Name;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.f000041 != StyleType.Character && this.f000041 != StyleType.Paragraph)
				{
					throw new InvalidOperationException(string.Intern("This property is only allowed for character and paragraph styles."));
				}
				if (this.f001659 == StyleIdentifier.Normal || this.f001659 == StyleIdentifier.DefaultParagraphFont)
				{
					throw new InvalidOperationException(string.Intern("The built-in styles Normal and Default Paragraph Font cannot be based on any style."));
				}
				if (value == "")
				{
					this.f00165a = 4095;
					return;
				}
				Style style = this.f000545.m000c70(value);
				this.m000c61(style, true);
				this.f00165a = style.p0002ee;
			}
		}

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06003ED0 RID: 16080 RVA: 0x001456D8 File Offset: 0x001438D8
		// (set) Token: 0x06003ED1 RID: 16081 RVA: 0x001456FC File Offset: 0x001438FC
		public string NextParagraphStyle
		{
			get
			{
				Style style = this.m000c5d();
				if (style == null)
				{
					return "";
				}
				return style.Name;
			}
			set
			{
				if (this.f000041 != StyleType.Paragraph)
				{
					throw new InvalidOperationException(string.Intern("This property is allowed only for paragraph styles."));
				}
				c0001c3.m000651(value, "value");
				Style style = this.f000545.m000c70(value);
				this.f00165b = style.p0002ee;
			}
		}

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06003ED2 RID: 16082 RVA: 0x00145748 File Offset: 0x00143948
		public bool BuiltIn
		{
			get
			{
				return this.f001659 != StyleIdentifier.User;
			}
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06003ED3 RID: 16083 RVA: 0x0014575C File Offset: 0x0014395C
		public Font Font
		{
			get
			{
				if (this.f000041 != StyleType.Character && this.f000041 != StyleType.Paragraph)
				{
					return null;
				}
				if (this.f001664 == null)
				{
					this.f001664 = new Font(this, this.f000545);
				}
				return this.f001664;
			}
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06003ED4 RID: 16084 RVA: 0x00145794 File Offset: 0x00143994
		public ParagraphFormat ParagraphFormat
		{
			get
			{
				if (this.f000041 != StyleType.Paragraph)
				{
					return null;
				}
				if (this.f001665 == null)
				{
					this.f001665 = new ParagraphFormat(this, this.Styles);
				}
				return this.f001665;
			}
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06003ED5 RID: 16085 RVA: 0x001457C4 File Offset: 0x001439C4
		public List List
		{
			get
			{
				if (this.f000041 != StyleType.List)
				{
					return null;
				}
				if (this.Document == null)
				{
					return null;
				}
				return this.Document.Lists.m000c14(this.f000ada.p0002f2);
			}
		}

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06003ED6 RID: 16086 RVA: 0x001457F8 File Offset: 0x001439F8
		public ListFormat ListFormat
		{
			get
			{
				if (this.f000041 != StyleType.Paragraph)
				{
					return null;
				}
				if (this.Document == null)
				{
					return null;
				}
				if (this.f001666 == null)
				{
					this.f001666 = new ListFormat(this, this.Document.Lists);
				}
				return this.f001666;
			}
		}

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06003ED7 RID: 16087 RVA: 0x00145834 File Offset: 0x00143A34
		internal int p0002ee
		{
			get
			{
				return this.f001658;
			}
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06003ED8 RID: 16088 RVA: 0x0014583C File Offset: 0x00143A3C
		// (set) Token: 0x06003ED9 RID: 16089 RVA: 0x00145844 File Offset: 0x00143A44
		internal int p00033c
		{
			get
			{
				return this.f00165a;
			}
			set
			{
				this.f00165a = value;
				this.m000c5f();
			}
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06003EDA RID: 16090 RVA: 0x00145854 File Offset: 0x00143A54
		// (set) Token: 0x06003EDB RID: 16091 RVA: 0x0014585C File Offset: 0x00143A5C
		internal int p00033d
		{
			get
			{
				return this.f00165b;
			}
			set
			{
				this.f00165b = value;
			}
		}

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06003EDC RID: 16092 RVA: 0x00145868 File Offset: 0x00143A68
		// (set) Token: 0x06003EDD RID: 16093 RVA: 0x00145870 File Offset: 0x00143A70
		internal int p00033e
		{
			get
			{
				return this.f001662;
			}
			set
			{
				this.f001662 = value;
				this.m000c5f();
			}
		}

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x06003EDE RID: 16094 RVA: 0x00145880 File Offset: 0x00143A80
		// (set) Token: 0x06003EDF RID: 16095 RVA: 0x00145888 File Offset: 0x00143A88
		internal int p00033f
		{
			get
			{
				return this.f001663;
			}
			set
			{
				this.f001663 = value;
			}
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06003EE0 RID: 16096 RVA: 0x00145894 File Offset: 0x00143A94
		// (set) Token: 0x06003EE1 RID: 16097 RVA: 0x0014589C File Offset: 0x00143A9C
		internal bool p000340
		{
			get
			{
				return this.f00165c;
			}
			set
			{
				this.f00165c = value;
			}
		}

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x06003EE2 RID: 16098 RVA: 0x001458A8 File Offset: 0x00143AA8
		// (set) Token: 0x06003EE3 RID: 16099 RVA: 0x001458B0 File Offset: 0x00143AB0
		internal bool p000341
		{
			get
			{
				return this.f00165d;
			}
			set
			{
				this.f00165d = value;
			}
		}

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06003EE4 RID: 16100 RVA: 0x001458BC File Offset: 0x00143ABC
		// (set) Token: 0x06003EE5 RID: 16101 RVA: 0x001458C4 File Offset: 0x00143AC4
		internal bool p0001d3
		{
			get
			{
				return this.f000c86;
			}
			set
			{
				this.f000c86 = value;
			}
		}

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06003EE6 RID: 16102 RVA: 0x001458D0 File Offset: 0x00143AD0
		// (set) Token: 0x06003EE7 RID: 16103 RVA: 0x001458D8 File Offset: 0x00143AD8
		internal bool p0001d1
		{
			get
			{
				return this.f000c84;
			}
			set
			{
				this.f000c84 = value;
			}
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06003EE8 RID: 16104 RVA: 0x001458E4 File Offset: 0x00143AE4
		// (set) Token: 0x06003EE9 RID: 16105 RVA: 0x001458EC File Offset: 0x00143AEC
		internal bool p0001d5
		{
			get
			{
				return this.f000c88;
			}
			set
			{
				this.f000c88 = value;
			}
		}

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06003EEA RID: 16106 RVA: 0x001458F8 File Offset: 0x00143AF8
		// (set) Token: 0x06003EEB RID: 16107 RVA: 0x00145900 File Offset: 0x00143B00
		internal bool p0001d2
		{
			get
			{
				return this.f000c85;
			}
			set
			{
				this.f000c85 = value;
			}
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06003EEC RID: 16108 RVA: 0x0014590C File Offset: 0x00143B0C
		// (set) Token: 0x06003EED RID: 16109 RVA: 0x00145914 File Offset: 0x00143B14
		internal int p0001d4
		{
			get
			{
				return this.f000c87;
			}
			set
			{
				this.f000c87 = value;
			}
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06003EEE RID: 16110 RVA: 0x00145920 File Offset: 0x00143B20
		// (set) Token: 0x06003EEF RID: 16111 RVA: 0x00145928 File Offset: 0x00143B28
		internal bool p000342
		{
			get
			{
				return this.f00165e;
			}
			set
			{
				this.f00165e = value;
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06003EF0 RID: 16112 RVA: 0x00145934 File Offset: 0x00143B34
		// (set) Token: 0x06003EF1 RID: 16113 RVA: 0x0014593C File Offset: 0x00143B3C
		internal bool p000343
		{
			get
			{
				return this.f00165f;
			}
			set
			{
				this.f00165f = value;
			}
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06003EF2 RID: 16114 RVA: 0x00145948 File Offset: 0x00143B48
		// (set) Token: 0x06003EF3 RID: 16115 RVA: 0x00145950 File Offset: 0x00143B50
		internal bool p000344
		{
			get
			{
				return this.f001660;
			}
			set
			{
				this.f001660 = value;
			}
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06003EF4 RID: 16116 RVA: 0x0014595C File Offset: 0x00143B5C
		// (set) Token: 0x06003EF5 RID: 16117 RVA: 0x00145964 File Offset: 0x00143B64
		internal bool p000345
		{
			get
			{
				return this.f001661;
			}
			set
			{
				this.f001661 = value;
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06003EF6 RID: 16118 RVA: 0x00145970 File Offset: 0x00143B70
		public StyleCollection Styles
		{
			get
			{
				return this.f000545;
			}
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06003EF7 RID: 16119 RVA: 0x00145978 File Offset: 0x00143B78
		internal c00028a p00017d
		{
			get
			{
				return this.f000ada;
			}
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06003EF8 RID: 16120 RVA: 0x00145980 File Offset: 0x00143B80
		internal c0001fe p00017e
		{
			get
			{
				return this.f000adb;
			}
		}

		// Token: 0x06003EF9 RID: 16121 RVA: 0x00145988 File Offset: 0x00143B88
		internal virtual Style m0000f3()
		{
			Style style = (Style)base.MemberwiseClone();
			style.f000ada = (c00028a)this.f000ada.Clone();
			style.f000adb = (c0001fe)this.f000adb.Clone();
			style.f000545 = null;
			style.f001664 = null;
			style.f001665 = null;
			style.f001666 = null;
			return style;
		}

		// Token: 0x06003EFA RID: 16122 RVA: 0x001459EC File Offset: 0x00143BEC
		internal void m000c58(StyleCollection p0)
		{
			this.f000545 = p0;
		}

		// Token: 0x06003EFB RID: 16123 RVA: 0x001459F8 File Offset: 0x00143BF8
		internal void m000c59(StyleType p0)
		{
			this.f000041 = p0;
		}

		// Token: 0x06003EFC RID: 16124 RVA: 0x00145A04 File Offset: 0x00143C04
		internal void m000c0d(string p0)
		{
			this.f00055e = p0;
		}

		// Token: 0x06003EFD RID: 16125 RVA: 0x00145A10 File Offset: 0x00143C10
		internal void m000c5a(int p0)
		{
			this.f001658 = p0;
			this.m000c5f();
			switch (this.f000041)
			{
			case StyleType.Paragraph:
			case StyleType.List:
				this.f000ada.p0002ee = p0;
				return;
			case StyleType.Character:
				this.f000adb.p0002ee = p0;
				break;
			case StyleType.Table:
				break;
			default:
				return;
			}
		}

		// Token: 0x06003EFE RID: 16126 RVA: 0x00145A64 File Offset: 0x00143C64
		internal void m000c5b(StyleIdentifier p0)
		{
			this.f001659 = p0;
		}

		// Token: 0x06003EFF RID: 16127 RVA: 0x00145A70 File Offset: 0x00143C70
		internal Style m000c5c()
		{
			this.m000c5f();
			if (this.f00165a == 4095)
			{
				return null;
			}
			return this.f000545.m000c6f(this.f00165a, 4095);
		}

		// Token: 0x06003F00 RID: 16128 RVA: 0x00145AA0 File Offset: 0x00143CA0
		internal Style m000c5d()
		{
			if (this.f00165b == 4095)
			{
				return null;
			}
			return this.f000545.m000c6f(this.f00165b, 4095);
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x00145AC8 File Offset: 0x00143CC8
		internal Style m000c5e()
		{
			this.m000c5f();
			if (this.f001662 == 4095)
			{
				return null;
			}
			return this.f000545.m000c6f(this.f001662, 4095);
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x00145AF8 File Offset: 0x00143CF8
		private void m000c5f()
		{
			if (this.f00165a == this.f001658)
			{
				this.f00165a = 4095;
			}
			if (this.f001662 == this.f001658)
			{
				this.f001662 = 4095;
			}
		}

		// Token: 0x06003F03 RID: 16131 RVA: 0x00145B2C File Offset: 0x00143D2C
		internal void m000c60()
		{
			if (!this.m000c61(this.m000c5c(), false))
			{
				this.f00165a = 4095;
			}
		}

		// Token: 0x06003F04 RID: 16132 RVA: 0x00145B48 File Offset: 0x00143D48
		private bool m000c61(Style p0, bool p1)
		{
			while (p0 != null)
			{
				if (p0.f000041 != this.f000041)
				{
					if (p1)
					{
						throw new InvalidOperationException(string.Intern("Cannot base a style on a style of different type."));
					}
					return false;
				}
				else if (p0.f001658 == this.f001658)
				{
					if (p1)
					{
						throw new InvalidOperationException(string.Intern("This operation will create a circular reference between styles."));
					}
					return false;
				}
				else
				{
					p0 = p0.m000c5c();
				}
			}
			return true;
		}

		// Token: 0x06003F05 RID: 16133 RVA: 0x00145BB0 File Offset: 0x00143DB0
		internal void m000c62(c00028a p0)
		{
			Style style = this.m000c5c();
			if (style != null)
			{
				style.m000c62(p0);
			}
			if (this.f000ada.p0005d0)
			{
				ListLevel listLevel = this.Document.Lists.m000c1e(this.f000ada.p0002f2, this.f000ada.p000093);
				listLevel.p00017d.m0006ef(p0);
			}
			this.f000ada.m0006ef(p0);
		}

		// Token: 0x06003F06 RID: 16134 RVA: 0x00145C1C File Offset: 0x00143E1C
		internal c00028a m000c26()
		{
			c00028a c00028a = new c00028a();
			this.m000c62(c00028a);
			return c00028a;
		}

		// Token: 0x06003F07 RID: 16135 RVA: 0x00145C38 File Offset: 0x00143E38
		internal void m000876(c0001fe p0)
		{
			Style style = this.m000c5c();
			if (style != null)
			{
				style.m000876(p0);
			}
			this.f000adb.m0006ef(p0);
		}

		// Token: 0x06003F08 RID: 16136 RVA: 0x00145C64 File Offset: 0x00143E64
		internal c0001fe m000875()
		{
			c0001fe c0001fe = new c0001fe();
			this.m000876(c0001fe);
			return c0001fe;
		}

		// Token: 0x06003F09 RID: 16137 RVA: 0x00145C80 File Offset: 0x00143E80
		internal object m000c63(int p0, bool p1)
		{
			object obj = this.f000adb.m0006ed(p0);
			if (obj == null)
			{
				return this.m000c64(p0, p1);
			}
			if (!(obj is enum000165))
			{
				return obj;
			}
			enum000165 @enum = (enum000165)obj;
			switch (@enum)
			{
			case enum000165.f000723:
			case enum000165.f000724:
				return obj;
			default:
				switch (@enum)
				{
				case enum000165.f000725:
					return this.m000c64(p0, true);
				case enum000165.f000726:
					return c000272.m000815((enum000165)this.m000c64(p0, true));
				default:
					throw new InvalidOperationException(string.Intern("Unknown BoolEx value."));
				}
				break;
			}
		}

		// Token: 0x06003F0A RID: 16138 RVA: 0x00145D10 File Offset: 0x00143F10
		private object m000c64(int p0, bool p1)
		{
			Style style = this.m000c5c();
			if (style != null)
			{
				return style.m000c63(p0, p1);
			}
			if (p1)
			{
				return this.f000545.p000348.m0006a1(p0);
			}
			return null;
		}

		// Token: 0x06003F0B RID: 16139 RVA: 0x00145D48 File Offset: 0x00143F48
		object i0001dc.m0006a3(int p0)
		{
			return this.m0006a3(p0);
		}

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06003F0C RID: 16140 RVA: 0x00145D54 File Offset: 0x00143F54
		int i0001dc.p000346
		{
			get
			{
				return this.f000ada.p000006;
			}
		}

		// Token: 0x06003F0D RID: 16141 RVA: 0x00145D64 File Offset: 0x00143F64
		void i0001dc.m0006a4(int p0, out int p1, out object p2)
		{
			p1 = this.f000ada.m00006c(p0);
			p2 = this.f000ada.m00006b(p0);
		}

		// Token: 0x06003F0E RID: 16142 RVA: 0x00145D84 File Offset: 0x00143F84
		object i0001dc.m0006a5(int p0)
		{
			return this.m0006a5(p0);
		}

		// Token: 0x06003F0F RID: 16143 RVA: 0x00145D90 File Offset: 0x00143F90
		object i0001dc.m0006a6(int p0)
		{
			return this.m0006a6(p0);
		}

		// Token: 0x06003F10 RID: 16144 RVA: 0x00145D9C File Offset: 0x00143F9C
		void i0001dc.m0006a7(int p0, object p1)
		{
			this.f000ada.SetAttr(p0, p1);
		}

		// Token: 0x06003F11 RID: 16145 RVA: 0x00145DAC File Offset: 0x00143FAC
		void i0001dc.m0006a8(int p0)
		{
			this.f000ada.m000071(p0);
		}

		// Token: 0x06003F12 RID: 16146 RVA: 0x00145DBC File Offset: 0x00143FBC
		void i0001dc.m0006a9()
		{
			this.f000ada.ClearAttrs();
		}

		// Token: 0x06003F13 RID: 16147 RVA: 0x00145DCC File Offset: 0x00143FCC
		internal object m0006a5(int p0)
		{
			Style style = this.m000c5c();
			if (style == null)
			{
				return c00028a.m0012dd(p0);
			}
			return style.m0006a6(p0);
		}

		// Token: 0x06003F14 RID: 16148 RVA: 0x00145DF4 File Offset: 0x00143FF4
		internal object m0006a3(int p0)
		{
			return this.f000ada.m0006ed(p0);
		}

		// Token: 0x06003F15 RID: 16149 RVA: 0x00145E04 File Offset: 0x00144004
		internal object m0006a6(int p0)
		{
			object obj = this.m0006a3(p0);
			if (obj == null)
			{
				return this.m0006a5(p0);
			}
			return obj;
		}

		// Token: 0x06003F16 RID: 16150 RVA: 0x00145E28 File Offset: 0x00144028
		object i0001ff.m0006cd(int p0)
		{
			return this.f000adb.m0006ed(p0);
		}

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06003F17 RID: 16151 RVA: 0x00145E38 File Offset: 0x00144038
		int i0001ff.p0002d9
		{
			get
			{
				return this.f000adb.p000006;
			}
		}

		// Token: 0x06003F18 RID: 16152 RVA: 0x00145E48 File Offset: 0x00144048
		void i0001ff.m0006ce(int p0, out int p1, out object p2)
		{
			p1 = this.f000adb.m00006c(p0);
			p2 = this.f000adb.m00006b(p0);
		}

		// Token: 0x06003F19 RID: 16153 RVA: 0x00145E68 File Offset: 0x00144068
		object i0001ff.m0006cf(int p0)
		{
			return this.m000c64(p0, true);
		}

		// Token: 0x06003F1A RID: 16154 RVA: 0x00145E74 File Offset: 0x00144074
		void i0001ff.m0006d0(int p0, object p1)
		{
			this.f000adb.SetAttr(p0, p1);
		}

		// Token: 0x06003F1B RID: 16155 RVA: 0x00145E84 File Offset: 0x00144084
		void i0001ff.m0006d1()
		{
			this.f000adb.ClearAttrs();
		}

		// Token: 0x06003F1C RID: 16156 RVA: 0x00145E94 File Offset: 0x00144094
		[Conditional("ASPOSE_EDITOR")]
		private static void m000c65(c000212 p0, object p1)
		{
		}

		// Token: 0x04002CE5 RID: 11493
		internal const int f001653 = 99;

		// Token: 0x04002CE6 RID: 11494
		internal byte[] f001654;

		// Token: 0x04002CE7 RID: 11495
		internal bool f001655;

		// Token: 0x04002CE8 RID: 11496
		internal bool f001656;

		// Token: 0x04002CE9 RID: 11497
		internal bool f001657;

		// Token: 0x04002CEA RID: 11498
		private int f001658 = 4095;

		// Token: 0x04002CEB RID: 11499
		private StyleIdentifier f001659 = StyleIdentifier.Nil;

		// Token: 0x04002CEC RID: 11500
		private StyleType f000041;

		// Token: 0x04002CED RID: 11501
		private int f00165a = 4095;

		// Token: 0x04002CEE RID: 11502
		private int f00165b = 4095;

		// Token: 0x04002CEF RID: 11503
		private bool f00165c;

		// Token: 0x04002CF0 RID: 11504
		private bool f00165d;

		// Token: 0x04002CF1 RID: 11505
		private bool f000c86;

		// Token: 0x04002CF2 RID: 11506
		private bool f000c84;

		// Token: 0x04002CF3 RID: 11507
		private bool f000c88;

		// Token: 0x04002CF4 RID: 11508
		private bool f000c85;

		// Token: 0x04002CF5 RID: 11509
		private int f000c87;

		// Token: 0x04002CF6 RID: 11510
		private bool f00165e;

		// Token: 0x04002CF7 RID: 11511
		private bool f00165f;

		// Token: 0x04002CF8 RID: 11512
		private bool f001660;

		// Token: 0x04002CF9 RID: 11513
		private bool f001661;

		// Token: 0x04002CFA RID: 11514
		private int f001662 = 4095;

		// Token: 0x04002CFB RID: 11515
		private int f001663;

		// Token: 0x04002CFC RID: 11516
		private string f00055e;

		// Token: 0x04002CFD RID: 11517
		private c00028a f000ada = new c00028a();

		// Token: 0x04002CFE RID: 11518
		private c0001fe f000adb = new c0001fe();

		// Token: 0x04002CFF RID: 11519
		private StyleCollection f000545;

		// Token: 0x04002D00 RID: 11520
		private Font f001664;

		// Token: 0x04002D01 RID: 11521
		private ParagraphFormat f001665;

		// Token: 0x04002D02 RID: 11522
		private ListFormat f001666;
	}
}
