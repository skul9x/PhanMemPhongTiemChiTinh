using System;
using System.ComponentModel;
using System.Drawing;

namespace Janus.Windows.Common
{
	// Token: 0x02000013 RID: 19
	[TypeConverter(typeof(JanusColorSchemeConverter))]
	[Serializable]
	public class JanusColorScheme
	{
		// Token: 0x06000104 RID: 260 RVA: 0x00006DA8 File Offset: 0x00005DA8
		public JanusColorScheme() : this(global::a.a(""))
		{
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00006DBA File Offset: 0x00005DBA
		public JanusColorScheme(string name)
		{
			this.u = Color.Empty;
			base..ctor();
			this.b(name);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006DD4 File Offset: 0x00005DD4
		public JanusColorScheme(string name, Color controlColor)
		{
			this.u = Color.Empty;
			base..ctor();
			this.b(name);
			this.SetColors(controlColor);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00006DF8 File Offset: 0x00005DF8
		public void SetColors(Color controlColor)
		{
			this.r = false;
			this.d = controlColor;
			this.h = JanusColorScheme.a(controlColor, Color.Black, 0.66f);
			this.g = Color.Black;
			this.e = this.h;
			this.k = Color.White;
			this.i = Color.White;
			this.j = Color.Black;
			this.c = Color.White;
			this.f = Color.Black;
			this.l = this.h;
			this.m = Color.White;
			this.p = this.d;
			this.q = this.h;
			this.n = Color.White;
			this.o = Color.Black;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00006EBC File Offset: 0x00005EBC
		private static Color a(Color A_0, Color A_1, float A_2)
		{
			int red = (int)((float)A_0.R * A_2 + (float)A_1.R * (1f - A_2));
			int green = (int)((float)A_0.G * A_2 + (float)A_1.G * (1f - A_2));
			int blue = (int)((float)A_0.B * A_2 + (float)A_1.B * (1f - A_2));
			return Color.FromArgb(red, green, blue);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00006F28 File Offset: 0x00005F28
		private void b(string A_1)
		{
			this.b = A_1;
			this.r = true;
			this.s = VisualStyle.Office2003;
			this.ResetColors();
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00006F45 File Offset: 0x00005F45
		private void c()
		{
			if (!this.v && this.a != null)
			{
				this.a.a(this);
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00006F63 File Offset: 0x00005F63
		internal JanusColorSchemeCollection d()
		{
			return this.a;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00006F6B File Offset: 0x00005F6B
		internal void e(JanusColorSchemeCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00006F74 File Offset: 0x00005F74
		public void ResetColors()
		{
			this.c = SystemColors.Window;
			this.d = SystemColors.Control;
			this.e = SystemColors.Highlight;
			this.k = SystemColors.HighlightText;
			this.f = SystemColors.WindowText;
			this.g = SystemColors.ControlText;
			this.h = SystemColors.ControlDark;
			this.i = SystemColors.Info;
			this.j = SystemColors.InfoText;
			this.m = SystemColors.ActiveCaptionText;
			this.l = SystemColors.ActiveCaption;
			this.p = SystemColors.Control;
			this.q = SystemColors.GrayText;
			this.o = SystemColors.MenuText;
			this.n = SystemColors.Menu;
			this.c();
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600010E RID: 270 RVA: 0x0000702C File Offset: 0x0000602C
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00007034 File Offset: 0x00006034
		public string Name
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000110 RID: 272 RVA: 0x0000703D File Offset: 0x0000603D
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00007045 File Offset: 0x00006045
		[DefaultValue(true)]
		public bool UseThemes
		{
			get
			{
				return this.r;
			}
			set
			{
				if (this.r != value)
				{
					this.r = value;
					this.c();
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000112 RID: 274 RVA: 0x0000705D File Offset: 0x0000605D
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00007065 File Offset: 0x00006065
		[DefaultValue(VisualStyle.Office2003)]
		public VisualStyle VisualStyle
		{
			get
			{
				return this.s;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.s != value)
				{
					this.s = value;
					this.c();
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000114 RID: 276 RVA: 0x0000709A File Offset: 0x0000609A
		// (set) Token: 0x06000115 RID: 277 RVA: 0x000070A2 File Offset: 0x000060A2
		[DefaultValue(Office2007ColorScheme.Default)]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				return this.t;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Office2007ColorScheme), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.t != value)
				{
					this.t = value;
					this.c();
				}
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000116 RID: 278 RVA: 0x000070D7 File Offset: 0x000060D7
		// (set) Token: 0x06000117 RID: 279 RVA: 0x000070DF File Offset: 0x000060DF
		public Color Office2007CustomColor
		{
			get
			{
				return this.u;
			}
			set
			{
				if (!value.IsEmpty)
				{
					this.f(value);
				}
				if (this.u != value)
				{
					this.u = value;
					this.c();
				}
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000710C File Offset: 0x0000610C
		private void f(Color A_1)
		{
			if (A_1.IsEmpty)
			{
				throw new ArgumentException(global::a.a("ᒬᓘᓕᓘᓛᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓎᓖᓙᓝᓢ"));
			}
			if (A_1.A != 255)
			{
				throw new ArgumentException(global::a.a("ᒬᓘᓕᓘᓛᒉᓖᓞᓜᓝᒉᓋᓎᒉᓜᓘᓕᓒᓍ"));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00007145 File Offset: 0x00006145
		// (set) Token: 0x0600011A RID: 282 RVA: 0x0000714D File Offset: 0x0000614D
		public Color MenuColor
		{
			get
			{
				return this.n;
			}
			set
			{
				this.f(value);
				if (this.n != value)
				{
					this.n = value;
					this.c();
				}
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00007171 File Offset: 0x00006171
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMenuColor()
		{
			return this.n != SystemColors.Menu;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00007183 File Offset: 0x00006183
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMenuColor()
		{
			this.MenuColor = SystemColors.Menu;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00007190 File Offset: 0x00006190
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00007198 File Offset: 0x00006198
		public Color MenuTextColor
		{
			get
			{
				return this.o;
			}
			set
			{
				this.f(value);
				if (this.o != value)
				{
					this.o = value;
					this.c();
				}
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000071BC File Offset: 0x000061BC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMenuTextColor()
		{
			return this.o != SystemColors.MenuText;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000071CE File Offset: 0x000061CE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMenuTextColor()
		{
			this.MenuTextColor = SystemColors.MenuText;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000121 RID: 289 RVA: 0x000071DB File Offset: 0x000061DB
		// (set) Token: 0x06000122 RID: 290 RVA: 0x000071E3 File Offset: 0x000061E3
		public Color DisabledColor
		{
			get
			{
				return this.p;
			}
			set
			{
				this.f(value);
				if (this.p != value)
				{
					this.p = value;
					this.c();
				}
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00007207 File Offset: 0x00006207
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDisabledColor()
		{
			return this.p != SystemColors.Control;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00007219 File Offset: 0x00006219
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDisabledColor()
		{
			this.DisabledColor = SystemColors.Control;
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00007226 File Offset: 0x00006226
		// (set) Token: 0x06000126 RID: 294 RVA: 0x0000722E File Offset: 0x0000622E
		public Color GrayTextColor
		{
			get
			{
				return this.q;
			}
			set
			{
				this.f(value);
				if (this.q != value)
				{
					this.q = value;
					this.c();
				}
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00007252 File Offset: 0x00006252
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGrayTextColor()
		{
			return this.q != SystemColors.GrayText;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00007264 File Offset: 0x00006264
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGrayTextColor()
		{
			this.GrayTextColor = SystemColors.GrayText;
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00007271 File Offset: 0x00006271
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00007279 File Offset: 0x00006279
		public Color ActiveCaptionColor
		{
			get
			{
				return this.l;
			}
			set
			{
				this.f(value);
				if (this.l != value)
				{
					this.l = value;
					this.c();
				}
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000729D File Offset: 0x0000629D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeActiveCaptionColor()
		{
			return this.l != SystemColors.ActiveCaption;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000072AF File Offset: 0x000062AF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetActiveCaptionColor()
		{
			this.ActiveCaptionColor = SystemColors.ActiveCaption;
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000072BC File Offset: 0x000062BC
		// (set) Token: 0x0600012E RID: 302 RVA: 0x000072C4 File Offset: 0x000062C4
		public Color ActiveCaptionTextColor
		{
			get
			{
				return this.m;
			}
			set
			{
				this.f(value);
				if (this.m != value)
				{
					this.m = value;
					this.c();
				}
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000072E8 File Offset: 0x000062E8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeActiveCaptionTextColor()
		{
			return this.m != SystemColors.ActiveCaptionText;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000072FA File Offset: 0x000062FA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetActiveCaptionTextColor()
		{
			this.ActiveCaptionTextColor = SystemColors.ActiveCaptionText;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00007307 File Offset: 0x00006307
		// (set) Token: 0x06000132 RID: 306 RVA: 0x0000730F File Offset: 0x0000630F
		public Color WindowColor
		{
			get
			{
				return this.c;
			}
			set
			{
				this.f(value);
				if (this.c != value)
				{
					this.c = value;
					this.c();
				}
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00007333 File Offset: 0x00006333
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWindowColor()
		{
			return this.c != SystemColors.Window;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00007345 File Offset: 0x00006345
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWindowColor()
		{
			this.WindowColor = SystemColors.Window;
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00007352 File Offset: 0x00006352
		// (set) Token: 0x06000136 RID: 310 RVA: 0x0000735A File Offset: 0x0000635A
		public Color ControlColor
		{
			get
			{
				return this.d;
			}
			set
			{
				this.f(value);
				if (this.d != value)
				{
					this.d = value;
					this.c();
				}
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000737E File Offset: 0x0000637E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlColor()
		{
			return this.d != SystemColors.Control;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00007390 File Offset: 0x00006390
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlColor()
		{
			this.ControlColor = SystemColors.Control;
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000139 RID: 313 RVA: 0x0000739D File Offset: 0x0000639D
		// (set) Token: 0x0600013A RID: 314 RVA: 0x000073A5 File Offset: 0x000063A5
		public Color HighlightTextColor
		{
			get
			{
				return this.k;
			}
			set
			{
				this.f(value);
				if (this.k != value)
				{
					this.k = value;
					this.c();
				}
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000073C9 File Offset: 0x000063C9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHighlighTextColor()
		{
			return this.k != SystemColors.Highlight;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000073DB File Offset: 0x000063DB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHighlightTextColor()
		{
			this.HighlightTextColor = SystemColors.Highlight;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600013D RID: 317 RVA: 0x000073E8 File Offset: 0x000063E8
		// (set) Token: 0x0600013E RID: 318 RVA: 0x000073F0 File Offset: 0x000063F0
		public Color WindowTextColor
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f(value);
				if (this.f != value)
				{
					this.f = value;
					this.c();
				}
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00007414 File Offset: 0x00006414
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWindowTextColor()
		{
			return this.f != SystemColors.WindowText;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00007426 File Offset: 0x00006426
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWindowTextColor()
		{
			this.WindowTextColor = SystemColors.WindowText;
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00007433 File Offset: 0x00006433
		// (set) Token: 0x06000142 RID: 322 RVA: 0x0000743B File Offset: 0x0000643B
		public Color ControlTextColor
		{
			get
			{
				return this.g;
			}
			set
			{
				this.f(value);
				if (this.g != value)
				{
					this.g = value;
					this.c();
				}
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000745F File Offset: 0x0000645F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlTextColor()
		{
			return this.g != SystemColors.ControlText;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00007471 File Offset: 0x00006471
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlTextColor()
		{
			this.ControlTextColor = SystemColors.ControlText;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000747E File Offset: 0x0000647E
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00007486 File Offset: 0x00006486
		public Color ControlDarkColor
		{
			get
			{
				return this.h;
			}
			set
			{
				this.f(value);
				if (this.h != value)
				{
					this.h = value;
					this.c();
				}
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000074AA File Offset: 0x000064AA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlDarkColor()
		{
			return this.h != SystemColors.ControlDark;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000074BC File Offset: 0x000064BC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlDarkColor()
		{
			this.ControlDarkColor = SystemColors.ControlDark;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000149 RID: 329 RVA: 0x000074C9 File Offset: 0x000064C9
		// (set) Token: 0x0600014A RID: 330 RVA: 0x000074D1 File Offset: 0x000064D1
		public Color HighlightColor
		{
			get
			{
				return this.e;
			}
			set
			{
				this.f(value);
				if (this.e != value)
				{
					this.e = value;
					this.c();
				}
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000074F5 File Offset: 0x000064F5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHighlightColor()
		{
			return this.e != SystemColors.Highlight;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00007507 File Offset: 0x00006507
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHighlightColor()
		{
			this.HighlightColor = SystemColors.Highlight;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00007514 File Offset: 0x00006514
		// (set) Token: 0x0600014E RID: 334 RVA: 0x0000751C File Offset: 0x0000651C
		public Color InfoColor
		{
			get
			{
				return this.i;
			}
			set
			{
				this.f(value);
				if (this.InfoColor != value)
				{
					this.i = value;
					this.c();
				}
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00007540 File Offset: 0x00006540
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeInfoColor()
		{
			return this.i != SystemColors.Info;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00007552 File Offset: 0x00006552
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetInfoColor()
		{
			this.InfoColor = SystemColors.Info;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0000755F File Offset: 0x0000655F
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00007567 File Offset: 0x00006567
		public Color InfoTextColor
		{
			get
			{
				return this.j;
			}
			set
			{
				this.f(value);
				if (this.j != value)
				{
					this.j = value;
					this.c();
				}
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000758B File Offset: 0x0000658B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeInfoTextColor()
		{
			return this.j != SystemColors.InfoText;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000759D File Offset: 0x0000659D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetInfoTextColor()
		{
			this.InfoTextColor = SystemColors.InfoText;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000075AA File Offset: 0x000065AA
		public void BeginEdit()
		{
			this.v = true;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x000075B3 File Offset: 0x000065B3
		public void EndEdit()
		{
			this.v = false;
			this.c();
		}

		// Token: 0x04000079 RID: 121
		internal const string _Deleted;

		// Token: 0x0400007A RID: 122
		internal const string $FD$1C8;

		// Token: 0x0400007B RID: 123
		private JanusColorSchemeCollection a;

		// Token: 0x0400007C RID: 124
		private string b;

		// Token: 0x0400007D RID: 125
		private Color c;

		// Token: 0x0400007E RID: 126
		private Color d;

		// Token: 0x0400007F RID: 127
		private Color e;

		// Token: 0x04000080 RID: 128
		private Color f;

		// Token: 0x04000081 RID: 129
		private Color g;

		// Token: 0x04000082 RID: 130
		private Color h;

		// Token: 0x04000083 RID: 131
		private Color i;

		// Token: 0x04000084 RID: 132
		private Color j;

		// Token: 0x04000085 RID: 133
		private Color k;

		// Token: 0x04000086 RID: 134
		private Color l;

		// Token: 0x04000087 RID: 135
		private Color m;

		// Token: 0x04000088 RID: 136
		private Color n;

		// Token: 0x04000089 RID: 137
		private Color o;

		// Token: 0x0400008A RID: 138
		private Color p;

		// Token: 0x0400008B RID: 139
		private Color q;

		// Token: 0x0400008C RID: 140
		private bool r;

		// Token: 0x0400008D RID: 141
		private VisualStyle s;

		// Token: 0x0400008E RID: 142
		private Office2007ColorScheme t;

		// Token: 0x0400008F RID: 143
		private Color u;

		// Token: 0x04000090 RID: 144
		private bool v;
	}
}
