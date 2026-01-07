using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000021 RID: 33
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class ControlStyle : IJanusXmlLayoutsSupport
	{
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060003DC RID: 988 RVA: 0x000181E2 File Offset: 0x000163E2
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060003DD RID: 989 RVA: 0x000181E5 File Offset: 0x000163E5
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060003DE RID: 990 RVA: 0x000181E8 File Offset: 0x000163E8
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x000181EC File Offset: 0x000163EC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (ScrollBarAppearance)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), typeof(ScrollBarAppearance), ScrollBarAppearance.Light3D);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒽᓎᓡᓝᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.i = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒫᓊᓜᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.j = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.d = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍ"), typeof(float), 0.667f);
			this.b = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒼᓎᓕᓎᓌᓝᓎᓍᒫᓕᓎᓗᓍ"), typeof(float), 0.5f);
			this.c();
			this.d();
			this.k();
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00018380 File Offset: 0x00016580
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != ScrollBarAppearance.Light3D)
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
			if (!this.j.IsEmpty)
			{
				info.AddValue(global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), this.j);
			}
			if (!this.d.IsEmpty)
			{
				info.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒬᓘᓕᓘᓛ"), this.d);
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

		// Token: 0x060003E1 RID: 993 RVA: 0x000184CC File Offset: 0x000166CC
		internal ControlStyle(JNSL owner)
		{
			this.a = owner;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00018578 File Offset: 0x00016778
		internal void a()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
			if (this.f() != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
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
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			if (this.g != null)
			{
				this.g.Dispose();
				this.g = null;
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
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			this.a = null;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x000186F8 File Offset: 0x000168F8
		private void b()
		{
			if (this.a != null)
			{
				this.a.Invalidate();
			}
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00018710 File Offset: 0x00016910
		internal bool a()
		{
			return this.a != ScrollBarAppearance.Regular || this.a != 0.667f || this.b != 0.5f || this.ShouldSerializeControlColor() || this.ShouldSerializeControlTextColor() || this.ShouldSerializeHoverBaseColor() || this.ShouldSerializeScrollBarColor() || this.ShouldSerializeHoverBlendColor();
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0001876D File Offset: 0x0001696D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = ScrollBarAppearance.Regular;
			this.a = 0.667f;
			this.b = 0.5f;
			this.ResetControlColor();
			this.ResetControlTextColor();
			this.ResetHoverBaseColor();
			this.ResetScrollBarColor();
			this.ResetHoverBlendColor();
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x000187AA File Offset: 0x000169AA
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x000187B2 File Offset: 0x000169B2
		[DefaultValue(ScrollBarAppearance.Light3D)]
		[Description("Determines the appearance of the buttons of the scroll bar.")]
		public ScrollBarAppearance ButtonAppearance
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ScrollBarAppearance), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x000187E7 File Offset: 0x000169E7
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x00018816 File Offset: 0x00016A16
		[Description("Specifies the background color of the buttons of the scroll bar.")]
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
					this.c();
				}
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00018833 File Offset: 0x00016A33
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlColor()
		{
			this.ControlColor = Color.Empty;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00018840 File Offset: 0x00016A40
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00018850 File Offset: 0x00016A50
		private void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.ControlColor == SystemColors.Control || this.ControlColor == SystemColors.Window)
			{
				this.d(SystemColors.ControlDark);
				this.e(SystemColors.ControlDarkDark);
				this.b(SystemColors.ControlLight);
				this.c(SystemColors.ControlLightLight);
			}
			else
			{
				this.d(ControlPaint.Dark(this.ControlColor, 0f));
				this.e(ControlPaint.DarkDark(this.ControlColor));
				this.b(ControlPaint.Light(this.ControlColor, 0f));
				this.c(ControlPaint.LightLight(this.ControlColor));
			}
			this.e();
			this.b();
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00018923 File Offset: 0x00016B23
		internal Brush a()
		{
			if (this.a == null)
			{
				this.a = new SolidBrush(this.ControlColor);
			}
			return this.a;
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00018944 File Offset: 0x00016B44
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x00018973 File Offset: 0x00016B73
		[Description("Specifies the foreground color of the buttons of the scroll bar.")]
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
					this.d();
				}
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00018990 File Offset: 0x00016B90
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlTextColor()
		{
			this.ControlTextColor = Color.Empty;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001899D File Offset: 0x00016B9D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlTextColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x000189AD File Offset: 0x00016BAD
		private void d()
		{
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
			this.b();
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x000189E9 File Offset: 0x00016BE9
		internal Brush b()
		{
			if (this.b == null)
			{
				this.b = new SolidBrush(this.ControlTextColor);
			}
			return this.b;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00018A0A File Offset: 0x00016C0A
		internal Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.ControlTextColor);
			}
			return this.a;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00018A2B File Offset: 0x00016C2B
		internal Color a()
		{
			return this.c;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00018A33 File Offset: 0x00016C33
		internal void a(Color A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				if (this.b != null)
				{
					this.b.Dispose();
					this.b = null;
				}
				this.b();
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00018A6A File Offset: 0x00016C6A
		internal Pen b()
		{
			if (this.b == null)
			{
				this.b = new Pen(this.c);
			}
			return this.b;
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00018A8B File Offset: 0x00016C8B
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00018ABA File Offset: 0x00016CBA
		[Description("Represents the background color of the scroll bar.")]
		public Color ScrollBarColor
		{
			get
			{
				if (!this.d.IsEmpty)
				{
					return this.d;
				}
				if (this.a != null)
				{
					return this.a.ControlColor;
				}
				return SystemColors.ScrollBar;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					this.e();
				}
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00018AD7 File Offset: 0x00016CD7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetScrollBarColor()
		{
			this.ScrollBarColor = Color.Empty;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00018AE4 File Offset: 0x00016CE4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeScrollBarColor()
		{
			return !this.d.IsEmpty;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00018AF4 File Offset: 0x00016CF4
		internal Brush c()
		{
			if (this.c == null)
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
									bitmap.SetPixel(i, j, this.f);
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
									bitmap.SetPixel(i, j, this.f);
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
					this.c = new TextureBrush(bitmap);
					bitmap.Dispose();
					bitmap = null;
				}
				else
				{
					this.c = new SolidBrush(this.ScrollBarColor);
				}
			}
			return this.c;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00018C34 File Offset: 0x00016E34
		private void e()
		{
			this.f();
			this.b();
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00018C42 File Offset: 0x00016E42
		internal void f()
		{
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00018C5E File Offset: 0x00016E5E
		internal Color b()
		{
			return this.e;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00018C66 File Offset: 0x00016E66
		internal void b(Color A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.g();
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00018C83 File Offset: 0x00016E83
		internal Pen c()
		{
			if (this.c == null)
			{
				this.c = new Pen(this.e);
			}
			return this.c;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00018CA4 File Offset: 0x00016EA4
		private void g()
		{
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			this.b();
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00018CC6 File Offset: 0x00016EC6
		internal Color c()
		{
			return this.f;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00018CCE File Offset: 0x00016ECE
		internal void c(Color A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				this.h();
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00018CEB File Offset: 0x00016EEB
		internal Pen d()
		{
			if (this.d == null)
			{
				this.d = new Pen(this.f);
			}
			return this.d;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00018D0C File Offset: 0x00016F0C
		internal Brush d()
		{
			if (this.d == null)
			{
				this.d = new SolidBrush(this.f);
			}
			return this.d;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00018D30 File Offset: 0x00016F30
		private void h()
		{
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			this.e();
			this.b();
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00018D7D File Offset: 0x00016F7D
		internal Color d()
		{
			return this.g;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00018D85 File Offset: 0x00016F85
		internal void d(Color A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				this.i();
			}
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00018DA2 File Offset: 0x00016FA2
		internal Pen e()
		{
			if (this.e == null)
			{
				this.e = new Pen(this.g);
			}
			return this.e;
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00018DC3 File Offset: 0x00016FC3
		internal Brush e()
		{
			if (this.e == null)
			{
				this.e = new SolidBrush(this.g);
			}
			return this.e;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00018DE4 File Offset: 0x00016FE4
		private void i()
		{
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
			this.b();
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00018E06 File Offset: 0x00017006
		internal Color e()
		{
			return this.h;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00018E0E File Offset: 0x0001700E
		internal void e(Color A_1)
		{
			if (this.h != A_1)
			{
				this.h = A_1;
				this.j();
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00018E2B File Offset: 0x0001702B
		internal Pen f()
		{
			if (this.f == null)
			{
				this.f = new Pen(this.h);
			}
			return this.f;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00018E4C File Offset: 0x0001704C
		private void j()
		{
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			this.e();
			this.b();
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00018E74 File Offset: 0x00017074
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00018EA3 File Offset: 0x000170A3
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
					this.k();
				}
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00018EC0 File Offset: 0x000170C0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverBaseColor()
		{
			this.HoverBaseColor = Color.Empty;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00018ECD File Offset: 0x000170CD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverBaseColor()
		{
			return !this.i.IsEmpty;
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00018EDD File Offset: 0x000170DD
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00018F0C File Offset: 0x0001710C
		[Description("Represents the color that will be blended with the HoverBaseColor when a flat appearance is used.")]
		public Color HoverBlendColor
		{
			get
			{
				if (!this.j.IsEmpty)
				{
					return this.j;
				}
				if (this.a != null)
				{
					return this.a.WindowColor;
				}
				return SystemColors.Window;
			}
			set
			{
				if (this.j != value)
				{
					this.j = value;
					this.k();
				}
			}
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00018F29 File Offset: 0x00017129
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverBlendColor()
		{
			this.HoverBlendColor = Color.Empty;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00018F36 File Offset: 0x00017136
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverBlendColor()
		{
			return !this.j.IsEmpty;
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00018F46 File Offset: 0x00017146
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x00018F50 File Offset: 0x00017150
		[DefaultValue(0.667f)]
		[Description("Represents the percentage of the HoverBlendColor to blend whit the HoverBaseColor.")]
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
					this.k();
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00018F9D File Offset: 0x0001719D
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x00018FA8 File Offset: 0x000171A8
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
					this.k();
				}
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00018FF5 File Offset: 0x000171F5
		internal Brush f()
		{
			if (this.f == null)
			{
				this.f = new SolidBrush(JNSE.a(this.HoverBlendColor, this.HoverBaseColor, this.a));
			}
			return this.f;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00019027 File Offset: 0x00017227
		internal Brush g()
		{
			if (this.g == null)
			{
				this.g = new SolidBrush(JNSE.a(this.HoverBlendColor, this.HoverBaseColor, this.b));
			}
			return this.g;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0001905A File Offset: 0x0001725A
		internal Pen g()
		{
			if (this.g == null)
			{
				this.g = new Pen(this.HoverBaseColor);
			}
			return this.g;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0001907C File Offset: 0x0001727C
		private void k()
		{
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			if (this.g != null)
			{
				this.g.Dispose();
				this.g = null;
			}
			if (this.g != null)
			{
				this.g.Dispose();
				this.g = null;
			}
			this.b();
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x000190DD File Offset: 0x000172DD
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
			this.c();
			this.d();
			this.k();
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x000190F8 File Offset: 0x000172F8
		internal void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			Brush brush = this.a();
			this.a();
			if (A_4)
			{
				switch (this.a)
				{
				case ScrollBarAppearance.Regular:
					A_2 = JNSE.a(A_1, this.e(), A_2);
					break;
				case ScrollBarAppearance.Light3D:
				case ScrollBarAppearance.PopUp:
					A_2 = JNSE.a(A_1, this, A_2, BorderStyle.SunkenLight3D);
					break;
				case ScrollBarAppearance.Flat:
				case ScrollBarAppearance.FlatBorderless:
					brush = this.g();
					A_2 = JNSE.a(A_1, this.g(), A_2);
					break;
				}
			}
			else
			{
				switch (this.a)
				{
				case ScrollBarAppearance.Regular:
					A_2 = JNSE.a(A_1, this, A_2, BorderStyle.Raised);
					break;
				case ScrollBarAppearance.Light3D:
					A_2 = JNSE.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					break;
				case ScrollBarAppearance.Flat:
					if (A_3)
					{
						A_2 = JNSE.a(A_1, this.g(), A_2);
						brush = this.f();
					}
					else if (this.a != null)
					{
						A_2 = JNSE.a(A_1, this.b(), A_2);
					}
					else
					{
						A_2 = JNSE.a(A_1, this.e(), A_2);
					}
					break;
				case ScrollBarAppearance.FlatBorderless:
					if (A_3)
					{
						A_2 = JNSE.a(A_1, this.g(), A_2);
						brush = this.f();
					}
					break;
				case ScrollBarAppearance.PopUp:
					if (A_3)
					{
						A_2 = JNSE.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					}
					else if (this.a != null)
					{
						A_2 = JNSE.a(A_1, this.b(), A_2);
					}
					else
					{
						A_2 = JNSE.a(A_1, this.e(), A_2);
					}
					break;
				}
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
			}
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00019268 File Offset: 0x00017468
		internal void b(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			Brush brush = this.a();
			this.a();
			if (A_4)
			{
				switch (this.a)
				{
				case ScrollBarAppearance.Regular:
					A_2 = JNSE.a(A_1, this.e(), A_2);
					break;
				case ScrollBarAppearance.Light3D:
				case ScrollBarAppearance.PopUp:
					A_2 = JNSE.a(A_1, this, A_2, BorderStyle.SunkenLight3D);
					break;
				case ScrollBarAppearance.Flat:
				case ScrollBarAppearance.FlatBorderless:
					brush = this.g();
					A_2 = JNSE.a(A_1, this.g(), A_2);
					break;
				}
			}
			else
			{
				switch (this.a)
				{
				case ScrollBarAppearance.Regular:
					A_2 = JNSE.a(A_1, this, A_2, BorderStyle.Raised);
					break;
				case ScrollBarAppearance.Light3D:
					A_2 = JNSE.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					break;
				case ScrollBarAppearance.Flat:
					if (A_3)
					{
						A_2 = JNSE.a(A_1, this.g(), A_2);
						brush = this.f();
					}
					else if (this.a != null)
					{
						A_2 = JNSE.a(A_1, this.b(), A_2);
					}
					else
					{
						A_2 = JNSE.a(A_1, this.e(), A_2);
					}
					break;
				case ScrollBarAppearance.FlatBorderless:
					if (A_3)
					{
						A_2 = JNSE.a(A_1, this.g(), A_2);
						brush = this.f();
					}
					break;
				case ScrollBarAppearance.PopUp:
					if (A_3)
					{
						A_2 = JNSE.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					}
					else if (this.a != null)
					{
						A_2 = JNSE.a(A_1, this.b(), A_2);
					}
					else
					{
						A_2 = JNSE.a(A_1, this.e(), A_2);
					}
					break;
				}
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
			}
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x000193D8 File Offset: 0x000175D8
		internal void a(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5, bool A_6)
		{
			if (A_4 && !this.b())
			{
				A_2.Offset(1, 1);
			}
			if (A_6)
			{
				this.a(A_1, A_2.Width, A_2, A_3, this.a());
				return;
			}
			if (this.b())
			{
				this.a(A_1, A_2.Width, A_2, A_3, this.e());
				return;
			}
			A_2.Offset(1, 1);
			this.a(A_1, A_2.Width, A_2, A_3, this.d());
			A_2.Offset(-1, -1);
			this.a(A_1, A_2.Width, A_2, A_3, this.e());
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00019472 File Offset: 0x00017672
		internal void a(Graphics A_1, Rectangle A_2, int A_3)
		{
			this.a(A_1, A_2.Height, A_2, A_3, this.a());
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001948C File Offset: 0x0001768C
		internal void b(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5, bool A_6)
		{
			if (A_4 && !this.b())
			{
				A_2.Offset(1, 1);
			}
			if (A_6)
			{
				this.b(A_1, A_2.Height, A_2, A_3, this.a());
				return;
			}
			if (this.b())
			{
				this.b(A_1, A_2.Height, A_2, A_3, this.e());
				return;
			}
			A_2.Offset(1, 1);
			this.b(A_1, A_2.Height, A_2, A_3, this.d());
			A_2.Offset(-1, -1);
			this.b(A_1, A_2.Height, A_2, A_3, this.e());
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00019526 File Offset: 0x00017726
		internal bool b()
		{
			return this.a == ScrollBarAppearance.Flat || this.a == ScrollBarAppearance.FlatBorderless;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0001953D File Offset: 0x0001773D
		internal bool c()
		{
			return this.a;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00019545 File Offset: 0x00017745
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.b();
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0001955D File Offset: 0x0001775D
		internal bool d()
		{
			return (this.c() && JNSD.a(false)) || (this.a == ScrollBarAppearance.Flat || this.a == ScrollBarAppearance.FlatBorderless || this.a == ScrollBarAppearance.PopUp);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00019590 File Offset: 0x00017790
		private void a(Graphics A_1, int A_2, int A_3, int A_4, int A_5, Pen A_6)
		{
			for (int i = 0; i < A_5; i++)
			{
				A_1.DrawLine(A_6, A_2 + i, A_3, A_2 + i, A_3 + A_4 - 1);
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x000195C0 File Offset: 0x000177C0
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

		// Token: 0x0600042D RID: 1069 RVA: 0x00019660 File Offset: 0x00017860
		private void b(Graphics A_1, int A_2, Rectangle A_3, int A_4, Pen A_5)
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
				num2 = A_3.Left + (A_3.Width - num) / 2;
			}
			else
			{
				num2 = A_3.Left + (A_3.Width - num) / 2 + num - 1;
			}
			int num3 = A_3.Top + (A_3.Height - i) / 2;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_1.DrawLine(A_5, num2 - A_4, num3, num2, num3);
				}
				else
				{
					A_1.DrawLine(A_5, num2, num3, num2, num3 + i - 1);
				}
				num2 += A_4;
				i -= 2;
				num3++;
			}
		}

		// Token: 0x040001CD RID: 461
		internal const float _Deleted;

		// Token: 0x040001CE RID: 462
		internal const float $FD$203;

		// Token: 0x040001CF RID: 463
		internal JNSL a;

		// Token: 0x040001D0 RID: 464
		internal JanusColorScheme a;

		// Token: 0x040001D1 RID: 465
		private ScrollBarAppearance a = ScrollBarAppearance.Light3D;

		// Token: 0x040001D2 RID: 466
		private Color a = Color.Empty;

		// Token: 0x040001D3 RID: 467
		private Brush a;

		// Token: 0x040001D4 RID: 468
		private Color b = Color.Empty;

		// Token: 0x040001D5 RID: 469
		private Brush b;

		// Token: 0x040001D6 RID: 470
		private Pen a;

		// Token: 0x040001D7 RID: 471
		private Color c = SystemColors.WindowFrame;

		// Token: 0x040001D8 RID: 472
		private Pen b;

		// Token: 0x040001D9 RID: 473
		private Color d = Color.Empty;

		// Token: 0x040001DA RID: 474
		private Brush c;

		// Token: 0x040001DB RID: 475
		private Color e = SystemColors.ControlLight;

		// Token: 0x040001DC RID: 476
		private Pen c;

		// Token: 0x040001DD RID: 477
		private Color f = SystemColors.ControlLightLight;

		// Token: 0x040001DE RID: 478
		private Pen d;

		// Token: 0x040001DF RID: 479
		private Brush d;

		// Token: 0x040001E0 RID: 480
		private Color g = SystemColors.ControlDark;

		// Token: 0x040001E1 RID: 481
		private Pen e;

		// Token: 0x040001E2 RID: 482
		private Brush e;

		// Token: 0x040001E3 RID: 483
		private Color h = SystemColors.ControlDarkDark;

		// Token: 0x040001E4 RID: 484
		private Pen f;

		// Token: 0x040001E5 RID: 485
		private Color i = Color.Empty;

		// Token: 0x040001E6 RID: 486
		private Color j = Color.Empty;

		// Token: 0x040001E7 RID: 487
		private float a = 0.667f;

		// Token: 0x040001E8 RID: 488
		private float b = 0.5f;

		// Token: 0x040001E9 RID: 489
		private Brush f;

		// Token: 0x040001EA RID: 490
		private Brush g;

		// Token: 0x040001EB RID: 491
		private Pen g;

		// Token: 0x040001EC RID: 492
		private bool a = true;
	}
}
