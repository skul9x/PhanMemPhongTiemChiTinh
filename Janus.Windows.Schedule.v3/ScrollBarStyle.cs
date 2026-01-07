using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000023 RID: 35
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class ScrollBarStyle : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00037929 File Offset: 0x00035B29
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0003792C File Offset: 0x00035B2C
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0003792F File Offset: 0x00035B2F
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00037934 File Offset: 0x00035B34
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (Appearance)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), typeof(Appearance), Appearance.Light3D);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒽᓎᓡᓝᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.i = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒫᓊᓜᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.h = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.c = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍ"), typeof(float), 0.667f);
			this.b = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒼᓎᓕᓎᓌᓝᓎᓍᒫᓕᓎᓗᓍ"), typeof(float), 0.5f);
			this.b();
			this.c();
			this.i();
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00037AC8 File Offset: 0x00035CC8
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != Appearance.Light3D)
			{
				info.AddValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), this.a);
			}
			if (!this.a.IsEmpty)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒬᓘᓕᓘᓛ"), this.a);
			}
			if (!this.b.IsEmpty)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒽᓎᓡᓝᒬᓘᓕᓘᓛ"), this.b);
			}
			if (!this.i.IsEmpty)
			{
				info.AddValue(global::a.a("ᒱᓘᓟᓎᓛᒫᓊᓜᓎᒬᓘᓕᓘᓛ"), this.i);
			}
			if (!this.h.IsEmpty)
			{
				info.AddValue(global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), this.h);
			}
			if (!this.c.IsEmpty)
			{
				info.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒬᓘᓕᓘᓛ"), this.c);
			}
			if (this.a != 0.667f)
			{
				info.AddValue(global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍ"), this.a);
			}
			if (this.b != 0.5f)
			{
				info.AddValue(global::a.a("ᒱᓘᓟᓎᓛᒼᓎᓕᓎᓌᓝᓎᓍᒫᓕᓎᓗᓍ"), this.b);
			}
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00037C14 File Offset: 0x00035E14
		internal ScrollBarStyle(ScrollableBase owner)
		{
			this.a = owner;
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00037CB0 File Offset: 0x00035EB0
		internal ScrollBarStyle()
		{
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00037D43 File Offset: 0x00035F43
		private void a()
		{
			if (this.a != null)
			{
				this.a.b();
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x00037D58 File Offset: 0x00035F58
		// (set) Token: 0x0600068A RID: 1674 RVA: 0x00037D60 File Offset: 0x00035F60
		[DefaultValue(Appearance.Light3D)]
		[Description("Determines the appearance of the buttons of the scroll bar.")]
		public Appearance ButtonAppearance
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Appearance), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00037D95 File Offset: 0x00035F95
		internal bool a()
		{
			return this.c() || (this.a == Appearance.Flat || this.a == Appearance.FlatBorderless || this.a == Appearance.PopUp);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00037DBE File Offset: 0x00035FBE
		internal bool b()
		{
			return this.a == Appearance.Flat || this.a == Appearance.FlatBorderless;
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x00037DD4 File Offset: 0x00035FD4
		// (set) Token: 0x0600068E RID: 1678 RVA: 0x00037E03 File Offset: 0x00036003
		[Description("The background color of the buttons of the ScrollBar.")]
		public Color ControlColor
		{
			get
			{
				if (!this.a.IsEmpty)
				{
					return this.a;
				}
				if (this.a != null)
				{
					return this.a.ControlColor;
				}
				return SystemColors.Control;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00037E20 File Offset: 0x00036020
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00037E30 File Offset: 0x00036030
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlColor()
		{
			this.ControlColor = Color.Empty;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00037E40 File Offset: 0x00036040
		private void b()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.c(ControlPaint.Dark(this.ControlColor, 0f));
			this.d(ControlPaint.DarkDark(this.ControlColor));
			this.a(ControlPaint.Light(this.ControlColor, 0f));
			this.b(ControlPaint.LightLight(this.ControlColor));
			this.d();
			this.a();
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00037EC1 File Offset: 0x000360C1
		internal SolidBrush a()
		{
			if (this.a == null)
			{
				this.a = new SolidBrush(this.ControlColor);
			}
			return this.a;
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x00037EE2 File Offset: 0x000360E2
		// (set) Token: 0x06000694 RID: 1684 RVA: 0x00037F11 File Offset: 0x00036111
		[Description("The foreground color of the buttons of the ScrollBar.")]
		public Color ControlTextColor
		{
			get
			{
				if (!this.b.IsEmpty)
				{
					return this.b;
				}
				if (this.a != null)
				{
					return this.a.ControlTextColor;
				}
				return SystemColors.ControlText;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.c();
				}
			}
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00037F2E File Offset: 0x0003612E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlTextColor()
		{
			return !this.b.Equals(Color.Empty);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00037F4E File Offset: 0x0003614E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlTextColor()
		{
			this.ControlTextColor = Color.Empty;
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00037F5B File Offset: 0x0003615B
		private void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.a();
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00037F97 File Offset: 0x00036197
		internal Brush a()
		{
			if (this.a == null)
			{
				this.a = new SolidBrush(this.ControlTextColor);
			}
			return this.a;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00037FB8 File Offset: 0x000361B8
		internal Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.ControlTextColor);
			}
			return this.a;
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x00037FD9 File Offset: 0x000361D9
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x00038008 File Offset: 0x00036208
		[Description("The background color of the ScrollBar.")]
		public Color ScrollBarColor
		{
			get
			{
				if (!this.c.IsEmpty)
				{
					return this.c;
				}
				if (this.a != null)
				{
					return this.a.ControlColor;
				}
				return SystemColors.ScrollBar;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.d();
				}
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00038025 File Offset: 0x00036225
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeScrollBarColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00038035 File Offset: 0x00036235
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetScrollBarColor()
		{
			this.ScrollBarColor = Color.Empty;
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00038044 File Offset: 0x00036244
		internal Brush b()
		{
			if (this.b == null)
			{
				if (this.ScrollBarColor.ToArgb() == this.ControlColor.ToArgb() || this.ScrollBarColor.Equals(SystemColors.ScrollBar))
				{
					Bitmap bitmap = new Bitmap(8, 8);
					for (int i = 0; i < bitmap.Width; i += 2)
					{
						for (int j = 0; j < bitmap.Height; j++)
						{
							try
							{
								if (j % 2 == 0)
								{
									bitmap.SetPixel(i, j, this.ControlColor);
								}
								else
								{
									bitmap.SetPixel(i, j, this.e);
								}
							}
							catch
							{
							}
						}
					}
					for (int i = 1; i < bitmap.Width; i += 2)
					{
						for (int j = 0; j < bitmap.Height; j++)
						{
							try
							{
								if (j % 2 == 0)
								{
									bitmap.SetPixel(i, j, this.e);
								}
								else
								{
									bitmap.SetPixel(i, j, this.ControlColor);
								}
							}
							catch
							{
							}
						}
					}
					this.b = new TextureBrush(bitmap);
					bitmap.Dispose();
					bitmap = null;
				}
				else
				{
					this.b = new SolidBrush(this.ScrollBarColor);
				}
			}
			return this.b;
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00038184 File Offset: 0x00036384
		private void d()
		{
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			this.a();
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x000381A6 File Offset: 0x000363A6
		internal Color a()
		{
			return this.d;
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x000381AE File Offset: 0x000363AE
		internal void a(Color A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.e();
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x000381CB File Offset: 0x000363CB
		internal Pen b()
		{
			if (this.b == null)
			{
				this.b = new Pen(this.d);
			}
			return this.b;
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x000381EC File Offset: 0x000363EC
		private void e()
		{
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			this.a();
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0003820E File Offset: 0x0003640E
		internal Color b()
		{
			return this.e;
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00038216 File Offset: 0x00036416
		internal void b(Color A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.f();
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00038234 File Offset: 0x00036434
		internal Pen c()
		{
			if (this.c == null)
			{
				if (this.a != null)
				{
					this.c = new Pen(this.a.FlatBorderColor);
				}
				else
				{
					this.c = new Pen(ControlPaint.Dark(this.ControlColor, 0f));
				}
			}
			return this.c;
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0003828A File Offset: 0x0003648A
		internal Pen d()
		{
			if (this.d == null)
			{
				this.d = new Pen(this.e);
			}
			return this.d;
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x000382AB File Offset: 0x000364AB
		internal Brush c()
		{
			if (this.c == null)
			{
				this.c = new SolidBrush(this.e);
			}
			return this.c;
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x000382CC File Offset: 0x000364CC
		private void f()
		{
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			this.d();
			this.a();
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00038319 File Offset: 0x00036519
		internal Color c()
		{
			return this.f;
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00038321 File Offset: 0x00036521
		internal void c(Color A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				this.g();
			}
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x0003833E File Offset: 0x0003653E
		internal Pen e()
		{
			if (this.e == null)
			{
				this.e = new Pen(this.f);
			}
			return this.e;
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0003835F File Offset: 0x0003655F
		internal Brush d()
		{
			if (this.d == null)
			{
				this.d = new SolidBrush(this.f);
			}
			return this.d;
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00038380 File Offset: 0x00036580
		private void g()
		{
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
			this.a();
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x000383A2 File Offset: 0x000365A2
		internal Color d()
		{
			return this.g;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x000383AA File Offset: 0x000365AA
		internal void d(Color A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				this.h();
			}
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x000383C7 File Offset: 0x000365C7
		internal Pen f()
		{
			if (this.f == null)
			{
				this.f = new Pen(this.g);
			}
			return this.f;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x000383E8 File Offset: 0x000365E8
		private void h()
		{
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			this.d();
			this.a();
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00038410 File Offset: 0x00036610
		// (set) Token: 0x060006B4 RID: 1716 RVA: 0x0003843F File Offset: 0x0003663F
		public Color HoverBlendColor
		{
			get
			{
				if (!this.h.IsEmpty)
				{
					return this.h;
				}
				if (this.a != null)
				{
					return this.a.WindowColor;
				}
				return SystemColors.Window;
			}
			set
			{
				if (this.h != value)
				{
					this.h = value;
					this.i();
				}
			}
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0003845C File Offset: 0x0003665C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverBlendColor()
		{
			return !this.h.IsEmpty;
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0003846C File Offset: 0x0003666C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverBlendColor()
		{
			this.HoverBlendColor = Color.Empty;
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00038479 File Offset: 0x00036679
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x00038484 File Offset: 0x00036684
		[Description("Represents the percentage of the HoverBlendColor to blend whit the HoverBaseColor.")]
		[DefaultValue(0.667f)]
		public float HoverBlend
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 0f || value > 1f)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᓟᓊᓕᓞᓎ"), global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒙᒉᓊᓗᓍᒉᒚ"));
				}
				if (this.a != value)
				{
					this.a = value;
					this.i();
				}
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x000384D1 File Offset: 0x000366D1
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x00038500 File Offset: 0x00036700
		[Description("Represents the color that will be blended with the HoverBlendColor when a flat apperance is used.")]
		public Color HoverBaseColor
		{
			get
			{
				if (!this.i.IsEmpty)
				{
					return this.i;
				}
				if (this.a != null)
				{
					return this.a.HighlightColor;
				}
				return SystemColors.Highlight;
			}
			set
			{
				if (this.i != value)
				{
					this.i = value;
					this.i();
				}
			}
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0003851D File Offset: 0x0003671D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverBaseColor()
		{
			this.HoverBaseColor = Color.Empty;
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0003852A File Offset: 0x0003672A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverBaseColor()
		{
			return !this.i.IsEmpty;
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x0003853A File Offset: 0x0003673A
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x00038544 File Offset: 0x00036744
		[Description("Represents the percentage of the HoverBlendColor to blend with the HoverBaseColor when the mouse is captured by the button.")]
		[DefaultValue(0.5f)]
		public float HoverSelectedBlend
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value < 0f || value > 1f)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᓟᓊᓕᓞᓎ"), global::a.a("ᒱᓘᓟᓎᓛᒼᓎᓕᓎᓌᓝᓎᓍᒫᓕᓎᓗᓍᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒙᒉᓊᓗᓍᒉᒚ"));
				}
				if (this.b != value)
				{
					this.b = value;
					this.i();
				}
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00038591 File Offset: 0x00036791
		internal SolidBrush b()
		{
			if (this.b == null)
			{
				this.b = new SolidBrush(this.a(this.HoverBlendColor, this.HoverBaseColor, this.a));
			}
			return this.b;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x000385C4 File Offset: 0x000367C4
		internal SolidBrush c()
		{
			if (this.c == null)
			{
				this.c = new SolidBrush(JNSW.a(this.HoverBlendColor, this.HoverBaseColor, this.b));
			}
			return this.c;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x000385F7 File Offset: 0x000367F7
		internal Pen g()
		{
			if (this.g == null)
			{
				this.g = new Pen(this.HoverBaseColor);
			}
			return this.g;
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00038618 File Offset: 0x00036818
		private Color a(Color A_1, Color A_2, float A_3)
		{
			int red = (int)((float)A_1.R * A_3 + (float)A_2.R * (1f - A_3));
			int green = (int)((float)A_1.G * A_3 + (float)A_2.G * (1f - A_3));
			int blue = (int)((float)A_1.B * A_3 + (float)A_2.B * (1f - A_3));
			return Color.FromArgb(red, green, blue);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00038684 File Offset: 0x00036884
		private void i()
		{
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.g != null)
			{
				this.g.Dispose();
				this.g = null;
			}
			this.a();
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x000386E5 File Offset: 0x000368E5
		internal void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			this.a(A_1, A_2, A_3, A_4, this.ButtonAppearance);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x000386F8 File Offset: 0x000368F8
		internal void b(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			Brush brush = this.a();
			this.a();
			if (A_4)
			{
				switch (this.a)
				{
				case Appearance.Flat:
				case Appearance.FlatBorderless:
					brush = this.c();
					A_2 = JNSW.a(A_1, this.g(), A_2);
					break;
				case Appearance.Regular:
					A_2 = JNSW.a(A_1, this.e(), A_2);
					break;
				case Appearance.PopUp:
				case Appearance.Light3D:
					A_2 = JNSW.a(A_1, this, A_2, BorderStyle.SunkenLight3D);
					break;
				}
			}
			else
			{
				switch (this.a)
				{
				case Appearance.Flat:
					if (A_3)
					{
						A_2 = JNSW.a(A_1, this.g(), A_2);
						brush = this.b();
					}
					else if (this.a != null)
					{
						A_2 = JNSW.a(A_1, this.c(), A_2);
					}
					else
					{
						A_2 = JNSW.a(A_1, this.e(), A_2);
					}
					break;
				case Appearance.FlatBorderless:
					if (A_3)
					{
						A_2 = JNSW.a(A_1, this.g(), A_2);
						brush = this.b();
					}
					break;
				case Appearance.Regular:
					A_2 = JNSW.a(A_1, this, A_2, BorderStyle.Raised);
					break;
				case Appearance.PopUp:
					if (A_3)
					{
						A_2 = JNSW.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					}
					else if (this.a != null)
					{
						A_2 = JNSW.a(A_1, this.c(), A_2);
					}
					else
					{
						A_2 = JNSW.a(A_1, this.e(), A_2);
					}
					break;
				case Appearance.Light3D:
					A_2 = JNSW.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					break;
				}
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00038868 File Offset: 0x00036A68
		internal void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, Appearance A_5)
		{
			Brush brush = this.a();
			this.a();
			if (A_4)
			{
				switch (A_5)
				{
				case Appearance.Flat:
				case Appearance.FlatBorderless:
					A_2 = JNSW.a(A_1, this.c(), A_2);
					break;
				case Appearance.Regular:
					A_2 = JNSW.a(A_1, this.e(), A_2);
					break;
				case Appearance.PopUp:
				case Appearance.Light3D:
					A_2 = JNSW.a(A_1, this, A_2, BorderStyle.SunkenLight3D);
					break;
				}
			}
			else
			{
				switch (A_5)
				{
				case Appearance.Flat:
					if (A_3)
					{
						A_2 = JNSW.a(A_1, this.c(), A_2);
					}
					else
					{
						A_2 = JNSW.a(A_1, this.c(), A_2);
					}
					break;
				case Appearance.FlatBorderless:
					if (A_3)
					{
						A_2 = JNSW.a(A_1, this.c(), A_2);
					}
					break;
				case Appearance.Regular:
					A_2 = JNSW.a(A_1, this, A_2, BorderStyle.Raised);
					break;
				case Appearance.PopUp:
					if (A_3)
					{
						A_2 = JNSW.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					}
					else
					{
						A_2 = JNSW.a(A_1, this.f(), A_2);
					}
					break;
				case Appearance.Light3D:
					A_2 = JNSW.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					break;
				}
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00038980 File Offset: 0x00036B80
		internal void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, Appearance A_5, Color A_6, Brush A_7)
		{
			Pen pen = this.e;
			Pen pen2 = this.b;
			Pen pen3 = this.f;
			Pen pen4 = this.d;
			if (A_6 != this.ControlColor)
			{
				this.e = new Pen(ControlPaint.Dark(A_6, 0f));
				this.b = new Pen(ControlPaint.Light(A_6, 0f));
				this.f = new Pen(ControlPaint.DarkDark(A_6));
				this.d = new Pen(ControlPaint.LightLight(A_6));
			}
			if (A_4)
			{
				switch (A_5)
				{
				case Appearance.Flat:
					A_2 = JNSW.a(A_1, this.c(), A_2);
					break;
				case Appearance.Regular:
					A_2 = JNSW.a(A_1, this.e(), A_2);
					break;
				case Appearance.PopUp:
				case Appearance.Light3D:
					A_2 = JNSW.a(A_1, this, A_2, BorderStyle.SunkenLight3D);
					break;
				}
			}
			else
			{
				switch (A_5)
				{
				case Appearance.Flat:
					if (A_3)
					{
						A_2 = JNSW.a(A_1, this.c(), A_2);
					}
					else
					{
						A_2 = JNSW.a(A_1, this.c(), A_2);
					}
					break;
				case Appearance.Regular:
					A_2 = JNSW.a(A_1, this, A_2, BorderStyle.Raised);
					break;
				case Appearance.PopUp:
					if (A_3)
					{
						A_2 = JNSW.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					}
					else
					{
						A_2 = JNSW.a(A_1, this.e(), A_2);
					}
					break;
				case Appearance.Light3D:
					A_2 = JNSW.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					break;
				}
			}
			if (this.ControlColor != A_6)
			{
				this.e.Dispose();
				this.b.Dispose();
				this.f.Dispose();
				this.d.Dispose();
				this.e = pen;
				this.b = pen2;
				this.f = pen3;
				this.d = pen4;
			}
			if (A_7 != null)
			{
				A_1.FillRectangle(A_7, A_2);
			}
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00038B4C File Offset: 0x00036D4C
		internal void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, Appearance A_5, Color A_6)
		{
			Brush brush = null;
			Pen pen = this.e;
			Pen pen2 = this.b;
			Pen pen3 = this.f;
			Pen pen4 = this.d;
			this.e = new Pen(ControlPaint.Dark(A_6, 0f));
			this.b = new Pen(ControlPaint.Light(A_6, 0f));
			this.f = new Pen(ControlPaint.DarkDark(A_6));
			this.d = new Pen(ControlPaint.LightLight(A_6));
			if (A_4)
			{
				switch (A_5)
				{
				case Appearance.Flat:
					brush = this.c();
					A_2 = JNSW.a(A_1, this.c(), A_2);
					break;
				case Appearance.Regular:
					A_2 = JNSW.a(A_1, this.e(), A_2);
					break;
				case Appearance.PopUp:
				case Appearance.Light3D:
					A_2 = JNSW.a(A_1, this, A_2, BorderStyle.SunkenLight3D);
					break;
				}
			}
			else
			{
				switch (A_5)
				{
				case Appearance.Flat:
					if (A_3)
					{
						A_2 = JNSW.a(A_1, this.c(), A_2);
						brush = this.b();
					}
					break;
				case Appearance.Regular:
					A_2 = JNSW.a(A_1, this, A_2, BorderStyle.Raised);
					break;
				case Appearance.PopUp:
					if (A_3)
					{
						A_2 = JNSW.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					}
					else
					{
						A_2 = JNSW.a(A_1, this.e(), A_2);
					}
					break;
				case Appearance.Light3D:
					A_2 = JNSW.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					break;
				}
			}
			this.e.Dispose();
			this.b.Dispose();
			this.f.Dispose();
			this.d.Dispose();
			this.e = pen;
			this.b = pen2;
			this.f = pen3;
			this.d = pen4;
			if (brush == null)
			{
				if (A_6 != Color.Empty)
				{
					brush = new SolidBrush(A_6);
					A_1.FillRectangle(brush, A_2);
					brush.Dispose();
					return;
				}
			}
			else
			{
				A_1.FillRectangle(brush, A_2);
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00038D20 File Offset: 0x00036F20
		internal void a(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5, bool A_6)
		{
			if (A_4 && this.a != Appearance.Flat)
			{
				A_2.Offset(1, 1);
			}
			if (!A_6)
			{
				if (this.a == Appearance.Flat)
				{
					this.a(A_1, A_2.Width, A_2, A_3, this.e());
					return;
				}
				A_2.Offset(1, 1);
				this.a(A_1, A_2.Width, A_2, A_3, this.d());
				A_2.Offset(-1, -1);
				this.a(A_1, A_2.Width, A_2, A_3, this.e());
				return;
			}
			else
			{
				if (this.ButtonAppearance == Appearance.Flat && A_5)
				{
					A_2.Offset(1, 1);
					this.a(A_1, A_2.Width, A_2, A_3, this.e());
					A_2.Offset(-2, -2);
					this.a(A_1, A_2.Width, A_2, A_3, this.a());
					return;
				}
				this.a(A_1, A_2.Width, A_2, A_3, this.a());
				return;
			}
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00038E08 File Offset: 0x00037008
		internal void a(Graphics A_1, Rectangle A_2)
		{
			Pen pen = this.a();
			int width = A_2.Width;
			int i = width / 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2;
			int num2 = A_2.Top;
			int num3 = A_2.Left;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_1.DrawLine(pen, num3, num2 - 1, num3, num2);
				}
				else
				{
					A_1.DrawLine(pen, num3, num2, num3 + i - 1, num2);
				}
				num3++;
				i -= 2;
				num2++;
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00038E80 File Offset: 0x00037080
		internal void b(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5, bool A_6)
		{
			this.a(A_1, A_2, this.ControlTextColor, A_3, A_4, A_5, A_6, this.a);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00038EA8 File Offset: 0x000370A8
		internal void a(Graphics A_1, Rectangle A_2, Color A_3, int A_4, bool A_5, bool A_6, bool A_7, Appearance A_8)
		{
			if (A_5 && A_8 != Appearance.Flat)
			{
				A_2.Offset(1, 1);
			}
			if (!A_7)
			{
				if (A_8 == Appearance.Flat)
				{
					this.a(A_1, this.c(), A_2.Height, A_2, A_4);
					return;
				}
				A_2.Offset(1, 1);
				this.a(A_1, this.b(), A_2.Height, A_2, A_4);
				A_2.Offset(-1, -1);
				this.a(A_1, A_3, A_2.Height, A_2, A_4);
				return;
			}
			else
			{
				if (A_8 == Appearance.Flat && A_6)
				{
					A_2.Offset(1, 1);
					this.a(A_1, this.c(), A_2.Height, A_2, A_4);
					A_2.Offset(-2, -2);
					this.a(A_1, A_3, A_2.Height, A_2, A_4);
					return;
				}
				this.a(A_1, A_3, A_2.Height, A_2, A_4);
				return;
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00038F7C File Offset: 0x0003717C
		internal void j()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.g != null)
			{
				this.g.Dispose();
				this.g = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x000390F8 File Offset: 0x000372F8
		private void a(Graphics A_1, int A_2, int A_3, int A_4, int A_5, Pen A_6)
		{
			for (int i = 0; i < A_5; i++)
			{
				A_1.DrawLine(A_6, A_2 + i, A_3, A_2 + i, A_3 + A_4 - 1);
			}
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00039128 File Offset: 0x00037328
		private void a(Graphics A_1, int A_2, Rectangle A_3, int A_4, Pen A_5)
		{
			int i = A_2 / 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_4 > 0)
			{
				num2 = A_3.Top + (A_3.Height - num) / 2;
			}
			else
			{
				num2 = A_3.Top + (A_3.Height - num) / 2 + num - 1;
			}
			int num3 = A_3.Left + (A_3.Width - i) / 2;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_1.DrawLine(A_5, num3, num2 - A_4, num3, num2);
				}
				else
				{
					A_1.DrawLine(A_5, num3, num2, num3 + i - 1, num2);
				}
				num3++;
				i -= 2;
				num2 += A_4;
			}
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x000391C7 File Offset: 0x000373C7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.ControlColor = Color.Empty;
			this.ControlTextColor = Color.Empty;
			this.ScrollBarColor = Color.Empty;
			this.HoverBaseColor = Color.Empty;
			this.HoverBlendColor = Color.Empty;
			this.ButtonAppearance = Appearance.Light3D;
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00039208 File Offset: 0x00037408
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return !this.a.IsEmpty || !this.b.IsEmpty || !this.c.IsEmpty || !this.h.IsEmpty || !this.i.IsEmpty || this.a != Appearance.Light3D;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0003926C File Offset: 0x0003746C
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
			this.b();
			this.c();
			this.i();
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00039288 File Offset: 0x00037488
		private void a(Graphics A_1, Color A_2, int A_3, Rectangle A_4, int A_5)
		{
			Pen pen = new Pen(A_2);
			int i = A_3 / 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_5 > 0)
			{
				num2 = A_4.Left + (A_4.Width - num) / 2;
			}
			else
			{
				num2 = A_4.Left + (A_4.Width - num) / 2 + num - 1;
			}
			int num3 = A_4.Top + (A_4.Height - i) / 2;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_1.DrawLine(pen, num2 - A_5, num3, num2, num3);
				}
				else
				{
					A_1.DrawLine(pen, num2, num3, num2, num3 + i - 1);
				}
				num2 += A_5;
				i -= 2;
				num3++;
			}
			pen.Dispose();
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0003933C File Offset: 0x0003753C
		internal bool c()
		{
			return this.a == null || ((this.a.ThemedAreas & ThemedArea.ScrollBars) != ThemedArea.None && JNSAV.a(false));
		}

		// Token: 0x040002BC RID: 700
		internal const float _Deleted;

		// Token: 0x040002BD RID: 701
		internal const float $FD$19F;

		// Token: 0x040002BE RID: 702
		private ScrollableBase a;

		// Token: 0x040002BF RID: 703
		private JanusColorScheme a;

		// Token: 0x040002C0 RID: 704
		private Appearance a = Appearance.Light3D;

		// Token: 0x040002C1 RID: 705
		private Color a = Color.Empty;

		// Token: 0x040002C2 RID: 706
		private SolidBrush a;

		// Token: 0x040002C3 RID: 707
		internal Color b = Color.Empty;

		// Token: 0x040002C4 RID: 708
		private Brush a;

		// Token: 0x040002C5 RID: 709
		private Pen a;

		// Token: 0x040002C6 RID: 710
		private Color c = Color.Empty;

		// Token: 0x040002C7 RID: 711
		private Brush b;

		// Token: 0x040002C8 RID: 712
		private Color d = SystemColors.ControlLight;

		// Token: 0x040002C9 RID: 713
		private Pen b;

		// Token: 0x040002CA RID: 714
		private Color e = SystemColors.ControlLightLight;

		// Token: 0x040002CB RID: 715
		private Pen c;

		// Token: 0x040002CC RID: 716
		private Pen d;

		// Token: 0x040002CD RID: 717
		private Brush c;

		// Token: 0x040002CE RID: 718
		private Color f = SystemColors.ControlDark;

		// Token: 0x040002CF RID: 719
		private Pen e;

		// Token: 0x040002D0 RID: 720
		private Brush d;

		// Token: 0x040002D1 RID: 721
		private Color g = SystemColors.ControlDarkDark;

		// Token: 0x040002D2 RID: 722
		private Pen f;

		// Token: 0x040002D3 RID: 723
		private Color h = Color.Empty;

		// Token: 0x040002D4 RID: 724
		private float a = 0.667f;

		// Token: 0x040002D5 RID: 725
		private Color i = Color.Empty;

		// Token: 0x040002D6 RID: 726
		private float b = 0.5f;

		// Token: 0x040002D7 RID: 727
		private SolidBrush b;

		// Token: 0x040002D8 RID: 728
		private SolidBrush c;

		// Token: 0x040002D9 RID: 729
		private Pen g;
	}
}
