using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000DC RID: 220
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class UIControlAppearance : IJanusXmlLayoutsSupport
	{
		// Token: 0x060018D2 RID: 6354 RVA: 0x000A019C File Offset: 0x0009E39C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (ButtonAppearance)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), typeof(ButtonAppearance), ButtonAppearance.Light3D);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒽᓎᓡᓝᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.j = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒫᓊᓜᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.k = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.c = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.h = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓒᓗᓍᓘᓠᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.i = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓒᓗᓍᓘᓠᒽᓎᓡᓝᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍ"), typeof(float), 0.667f);
			this.b = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒼᓎᓕᓎᓌᓝᓎᓍᒫᓕᓎᓗᓍ"), typeof(float), 0.5f);
			this.c();
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x000A0384 File Offset: 0x0009E584
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != ButtonAppearance.Light3D)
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
			if (!this.j.IsEmpty)
			{
				info.AddValue(global::a.a("ᒱᓘᓟᓎᓛᒫᓊᓜᓎᒬᓘᓕᓘᓛ"), this.j);
			}
			if (!this.k.IsEmpty)
			{
				info.AddValue(global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), this.k);
			}
			if (!this.c.IsEmpty)
			{
				info.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒬᓘᓕᓘᓛ"), this.c);
			}
			if (!this.h.IsEmpty)
			{
				info.AddValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒬᓘᓕᓘᓛ"), this.h);
			}
			if (!this.i.IsEmpty)
			{
				info.AddValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒽᓎᓡᓝᒬᓘᓕᓘᓛ"), this.i);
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

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x000A051D File Offset: 0x0009E71D
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x000A0520 File Offset: 0x0009E720
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x000A0523 File Offset: 0x0009E723
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x000A0528 File Offset: 0x0009E728
		internal UIControlAppearance(JNSAB owner)
		{
			this.a = owner;
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x000A05D8 File Offset: 0x0009E7D8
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
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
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
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x000A06E9 File Offset: 0x0009E8E9
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
			this.c();
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x000A06F8 File Offset: 0x0009E8F8
		private void b()
		{
			if (this.a != null)
			{
				this.a();
				this.a.OnControlStyleChanged();
			}
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x000A0714 File Offset: 0x0009E914
		internal bool a()
		{
			return this.a != ButtonAppearance.Regular || this.a != 0.667f || this.b != 0.5f || this.ShouldSerializeControlColor() || this.ShouldSerializeControlTextColor() || this.ShouldSerializeHoverBaseColor() || this.ShouldSerializeScrollBarColor() || this.ShouldSerializeWindowColor() || this.ShouldSerializeWindowTextColor() || this.ShouldSerializeHoverBlendColor();
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x000A0784 File Offset: 0x0009E984
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = ButtonAppearance.Regular;
			this.a = 0.667f;
			this.b = 0.5f;
			this.ResetControlColor();
			this.ResetControlTextColor();
			this.ResetHoverBaseColor();
			this.ResetScrollBarColor();
			this.ResetWindowColor();
			this.ResetWindowTextColor();
			this.ResetHoverBlendColor();
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x000A07D8 File Offset: 0x0009E9D8
		// (set) Token: 0x060018DE RID: 6366 RVA: 0x000A07E0 File Offset: 0x0009E9E0
		[DefaultValue(ButtonAppearance.Light3D)]
		public ButtonAppearance ButtonAppearance
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ButtonAppearance), value))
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

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x000A0815 File Offset: 0x0009EA15
		// (set) Token: 0x060018E0 RID: 6368 RVA: 0x000A0837 File Offset: 0x0009EA37
		public Color ControlColor
		{
			get
			{
				if (this.a.IsEmpty)
				{
					return JNSBD.a(ColorName.Control, this.a);
				}
				return this.a;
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

		// Token: 0x060018E1 RID: 6369 RVA: 0x000A0854 File Offset: 0x0009EA54
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlColor()
		{
			this.ControlColor = Color.Empty;
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x000A0861 File Offset: 0x0009EA61
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x000A0874 File Offset: 0x0009EA74
		private void c()
		{
			this.c(ControlPaint.Dark(this.ControlColor, 0f));
			this.d(ControlPaint.DarkDark(this.ControlColor));
			this.a(ControlPaint.Light(this.ControlColor, 0f));
			this.b(ControlPaint.LightLight(this.ControlColor));
			this.b();
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x000A08D5 File Offset: 0x0009EAD5
		internal Brush a()
		{
			if (this.a == null)
			{
				this.a = new SolidBrush(this.ControlColor);
			}
			return this.a;
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x000A08F6 File Offset: 0x0009EAF6
		// (set) Token: 0x060018E6 RID: 6374 RVA: 0x000A0918 File Offset: 0x0009EB18
		public Color ControlTextColor
		{
			get
			{
				if (this.b.IsEmpty)
				{
					return JNSBD.a(ColorName.ControlText, this.a);
				}
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.b();
				}
			}
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x000A0935 File Offset: 0x0009EB35
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlTextColor()
		{
			this.ControlTextColor = Color.Empty;
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x000A0942 File Offset: 0x0009EB42
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlTextColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x000A0952 File Offset: 0x0009EB52
		internal Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.ControlTextColor);
			}
			return this.a;
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x000A0973 File Offset: 0x0009EB73
		// (set) Token: 0x060018EB RID: 6379 RVA: 0x000A0995 File Offset: 0x0009EB95
		public Color ScrollBarColor
		{
			get
			{
				if (this.c.IsEmpty)
				{
					return JNSBD.a(ColorName.Control, this.a);
				}
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.b();
				}
			}
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x000A09B2 File Offset: 0x0009EBB2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetScrollBarColor()
		{
			this.ScrollBarColor = Color.Empty;
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x000A09BF File Offset: 0x0009EBBF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeScrollBarColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x000A09D0 File Offset: 0x0009EBD0
		internal Brush b()
		{
			if (this.b == null)
			{
				if (this.ScrollBarColor.ToArgb() == this.ControlColor.ToArgb() || this.ScrollBarColor.Equals(SystemColors.Control))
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
									bitmap.SetPixel(i, j, this.b());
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

		// Token: 0x060018EF RID: 6383 RVA: 0x000A0B10 File Offset: 0x0009ED10
		internal Color a()
		{
			return this.d;
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x000A0B18 File Offset: 0x0009ED18
		internal void a(Color A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
			}
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x000A0B2F File Offset: 0x0009ED2F
		internal Pen b()
		{
			if (this.b == null)
			{
				this.b = new Pen(this.d);
			}
			return this.b;
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x000A0B50 File Offset: 0x0009ED50
		internal Color b()
		{
			return this.e;
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x000A0B58 File Offset: 0x0009ED58
		internal void b(Color A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
			}
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x000A0B6F File Offset: 0x0009ED6F
		internal Pen c()
		{
			if (this.c == null)
			{
				this.c = new Pen(this.e);
			}
			return this.c;
		}

		// Token: 0x060018F5 RID: 6389 RVA: 0x000A0B90 File Offset: 0x0009ED90
		internal Color c()
		{
			return this.f;
		}

		// Token: 0x060018F6 RID: 6390 RVA: 0x000A0B98 File Offset: 0x0009ED98
		internal void c(Color A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
			}
		}

		// Token: 0x060018F7 RID: 6391 RVA: 0x000A0BAF File Offset: 0x0009EDAF
		internal Pen d()
		{
			if (this.d == null)
			{
				this.d = new Pen(this.f);
			}
			return this.d;
		}

		// Token: 0x060018F8 RID: 6392 RVA: 0x000A0BD0 File Offset: 0x0009EDD0
		internal Color d()
		{
			return this.g;
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x000A0BD8 File Offset: 0x0009EDD8
		internal void d(Color A_1)
		{
			this.g = A_1;
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x000A0BE1 File Offset: 0x0009EDE1
		internal Pen e()
		{
			if (this.e == null)
			{
				this.e = new Pen(this.g);
			}
			return this.e;
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x060018FB RID: 6395 RVA: 0x000A0C02 File Offset: 0x0009EE02
		// (set) Token: 0x060018FC RID: 6396 RVA: 0x000A0C24 File Offset: 0x0009EE24
		public Color WindowColor
		{
			get
			{
				if (this.h.IsEmpty)
				{
					return JNSBD.a(ColorName.Window, this.a);
				}
				return this.h;
			}
			set
			{
				if (value != this.h)
				{
					this.h = value;
					this.b();
				}
			}
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x000A0C41 File Offset: 0x0009EE41
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWindowColor()
		{
			this.WindowColor = Color.Empty;
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x000A0C4E File Offset: 0x0009EE4E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWindowColor()
		{
			return !this.h.IsEmpty;
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x060018FF RID: 6399 RVA: 0x000A0C5E File Offset: 0x0009EE5E
		// (set) Token: 0x06001900 RID: 6400 RVA: 0x000A0C80 File Offset: 0x0009EE80
		public Color WindowTextColor
		{
			get
			{
				if (this.i.IsEmpty)
				{
					return JNSBD.a(ColorName.WindowText, this.a);
				}
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					this.i = value;
					this.b();
				}
			}
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x000A0C9D File Offset: 0x0009EE9D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWindowTextColor()
		{
			this.WindowTextColor = Color.Empty;
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x000A0CAA File Offset: 0x0009EEAA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWindowTextColor()
		{
			return !this.i.IsEmpty;
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001903 RID: 6403 RVA: 0x000A0CBA File Offset: 0x0009EEBA
		// (set) Token: 0x06001904 RID: 6404 RVA: 0x000A0CDC File Offset: 0x0009EEDC
		public Color HoverBaseColor
		{
			get
			{
				if (this.j.IsEmpty)
				{
					return JNSBD.a(ColorName.Highlight, this.a);
				}
				return this.j;
			}
			set
			{
				if (this.j != value)
				{
					this.j = value;
					this.b();
				}
			}
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x000A0CF9 File Offset: 0x0009EEF9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverBaseColor()
		{
			this.HoverBaseColor = Color.Empty;
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x000A0D06 File Offset: 0x0009EF06
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverBaseColor()
		{
			return !this.j.IsEmpty;
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001907 RID: 6407 RVA: 0x000A0D16 File Offset: 0x0009EF16
		// (set) Token: 0x06001908 RID: 6408 RVA: 0x000A0D38 File Offset: 0x0009EF38
		public Color HoverBlendColor
		{
			get
			{
				if (this.k.IsEmpty)
				{
					return JNSBD.a(ColorName.Window, this.a);
				}
				return this.k;
			}
			set
			{
				if (!this.k.Equals(value))
				{
					this.k = value;
					this.b();
				}
			}
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x000A0D60 File Offset: 0x0009EF60
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverBlendColor()
		{
			this.k = Color.Empty;
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x000A0D6D File Offset: 0x0009EF6D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverBlendColor()
		{
			return !this.k.IsEmpty;
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600190B RID: 6411 RVA: 0x000A0D7D File Offset: 0x0009EF7D
		// (set) Token: 0x0600190C RID: 6412 RVA: 0x000A0D85 File Offset: 0x0009EF85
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
				}
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x000A0DC1 File Offset: 0x0009EFC1
		// (set) Token: 0x0600190E RID: 6414 RVA: 0x000A0DC9 File Offset: 0x0009EFC9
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
				}
			}
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x000A0E05 File Offset: 0x0009F005
		internal Brush c()
		{
			if (this.c == null)
			{
				this.c = new SolidBrush(this.a(this.HoverBlendColor, this.HoverBaseColor, this.a));
			}
			return this.c;
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x000A0E38 File Offset: 0x0009F038
		internal Brush d()
		{
			if (this.d == null)
			{
				this.d = new SolidBrush(this.a(this.HoverBlendColor, this.HoverBaseColor, this.b));
			}
			return this.d;
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x000A0E6C File Offset: 0x0009F06C
		internal Pen f()
		{
			if (this.f == null)
			{
				this.f = new Pen(this.HoverBaseColor);
			}
			return this.f;
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x000A0E90 File Offset: 0x0009F090
		private Color a(Color A_1, Color A_2, float A_3)
		{
			int red = (int)((float)A_1.R * A_3 + (float)A_2.R * (1f - A_3));
			int green = (int)((float)A_1.G * A_3 + (float)A_2.G * (1f - A_3));
			int blue = (int)((float)A_1.B * A_3 + (float)A_2.B * (1f - A_3));
			return Color.FromArgb(red, green, blue);
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x000A0EFC File Offset: 0x0009F0FC
		internal void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			Brush brush = this.a();
			this.a();
			if (A_4)
			{
				switch (this.a)
				{
				case ButtonAppearance.Regular:
					A_2 = JNSBD.a(A_1, this.d(), A_2);
					break;
				case ButtonAppearance.Light3D:
				case ButtonAppearance.PopUp:
					A_2 = JNSBD.a(A_1, this, A_2, Janus.Windows.UI.BorderStyle.SunkenLight3D);
					break;
				case ButtonAppearance.Flat:
				case ButtonAppearance.FlatBorderless:
					brush = this.d();
					A_2 = JNSBD.a(A_1, this.f(), A_2);
					break;
				}
			}
			else
			{
				switch (this.a)
				{
				case ButtonAppearance.Regular:
					A_2 = JNSBD.a(A_1, this, A_2, Janus.Windows.UI.BorderStyle.Raised);
					break;
				case ButtonAppearance.Light3D:
					A_2 = JNSBD.a(A_1, this, A_2, Janus.Windows.UI.BorderStyle.RaisedLight3D);
					break;
				case ButtonAppearance.Flat:
					if (A_3)
					{
						A_2 = JNSBD.a(A_1, this.f(), A_2);
						brush = this.c();
					}
					else
					{
						if (this.a != null)
						{
							using (Pen pen = new Pen(this.a.FlatBorderColor))
							{
								A_2 = JNSBD.a(A_1, pen, A_2);
								break;
							}
						}
						A_2 = JNSBD.a(A_1, this.d(), A_2);
					}
					break;
				case ButtonAppearance.FlatBorderless:
					if (A_3)
					{
						A_2 = JNSBD.a(A_1, this.f(), A_2);
						brush = this.c();
					}
					break;
				case ButtonAppearance.PopUp:
					if (A_3)
					{
						A_2 = JNSBD.a(A_1, this, A_2, Janus.Windows.UI.BorderStyle.RaisedLight3D);
					}
					else
					{
						if (this.a != null)
						{
							using (Pen pen2 = new Pen(this.a.FlatBorderColor))
							{
								A_2 = JNSBD.a(A_1, pen2, A_2);
								break;
							}
						}
						A_2 = JNSBD.a(A_1, this.d(), A_2);
					}
					break;
				}
			}
			A_1.FillRectangle(brush, A_2);
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x000A10BC File Offset: 0x0009F2BC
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
				this.a(A_1, A_2.Width, A_2, A_3, this.d());
				return;
			}
			A_2.Offset(1, 1);
			this.a(A_1, A_2.Width, A_2, A_3, this.c());
			A_2.Offset(-1, -1);
			this.a(A_1, A_2.Width, A_2, A_3, this.d());
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x000A1158 File Offset: 0x0009F358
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
				this.b(A_1, A_2.Height, A_2, A_3, this.d());
				return;
			}
			A_2.Offset(1, 1);
			this.b(A_1, A_2.Height, A_2, A_3, this.c());
			A_2.Offset(-1, -1);
			this.b(A_1, A_2.Height, A_2, A_3, this.d());
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x000A11F2 File Offset: 0x0009F3F2
		internal bool b()
		{
			return this.a == ButtonAppearance.Flat || this.a == ButtonAppearance.FlatBorderless;
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x000A1209 File Offset: 0x0009F409
		internal bool a(bool A_1)
		{
			return A_1 || (this.a == ButtonAppearance.Flat || this.a == ButtonAppearance.FlatBorderless || this.a == ButtonAppearance.PopUp);
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x000A1230 File Offset: 0x0009F430
		private void a(Graphics A_1, int A_2, Rectangle A_3, int A_4, Pen A_5)
		{
			int i = A_2 / 2;
			if (A_2 > A_3.Height)
			{
				i = A_3.Height / 2;
			}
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

		// Token: 0x06001919 RID: 6425 RVA: 0x000A12E4 File Offset: 0x0009F4E4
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

		// Token: 0x040009EF RID: 2543
		internal const float _Deleted;

		// Token: 0x040009F0 RID: 2544
		internal const float $FD$785;

		// Token: 0x040009F1 RID: 2545
		private JanusColorScheme a;

		// Token: 0x040009F2 RID: 2546
		internal JNSAB a;

		// Token: 0x040009F3 RID: 2547
		private ButtonAppearance a = ButtonAppearance.Light3D;

		// Token: 0x040009F4 RID: 2548
		private Color a = Color.Empty;

		// Token: 0x040009F5 RID: 2549
		private Brush a;

		// Token: 0x040009F6 RID: 2550
		private Color b = Color.Empty;

		// Token: 0x040009F7 RID: 2551
		private Pen a;

		// Token: 0x040009F8 RID: 2552
		private Color c = Color.Empty;

		// Token: 0x040009F9 RID: 2553
		private Brush b;

		// Token: 0x040009FA RID: 2554
		private Color d = SystemColors.ControlLight;

		// Token: 0x040009FB RID: 2555
		private Pen b;

		// Token: 0x040009FC RID: 2556
		private Color e = SystemColors.ControlLightLight;

		// Token: 0x040009FD RID: 2557
		private Pen c;

		// Token: 0x040009FE RID: 2558
		private Color f = SystemColors.ControlDark;

		// Token: 0x040009FF RID: 2559
		private Pen d;

		// Token: 0x04000A00 RID: 2560
		private Color g = SystemColors.ControlDarkDark;

		// Token: 0x04000A01 RID: 2561
		private Pen e;

		// Token: 0x04000A02 RID: 2562
		private Color h = Color.Empty;

		// Token: 0x04000A03 RID: 2563
		private Color i = Color.Empty;

		// Token: 0x04000A04 RID: 2564
		private Color j = Color.Empty;

		// Token: 0x04000A05 RID: 2565
		private Color k = Color.Empty;

		// Token: 0x04000A06 RID: 2566
		private float a = 0.667f;

		// Token: 0x04000A07 RID: 2567
		private float b = 0.5f;

		// Token: 0x04000A08 RID: 2568
		private Brush c;

		// Token: 0x04000A09 RID: 2569
		private Brush d;

		// Token: 0x04000A0A RID: 2570
		private Pen f;
	}
}
