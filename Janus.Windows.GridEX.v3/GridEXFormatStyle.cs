using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000026 RID: 38
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class GridEXFormatStyle : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x0004A18E File Offset: 0x0004838E
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				if (this.a is GridEXFormatStyleCollection)
				{
					return this.a;
				}
				return null;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0004A1A5 File Offset: 0x000483A5
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x0004A1A8 File Offset: 0x000483A8
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0004A1AC File Offset: 0x000483AC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (PredefinedStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒼᓝᓢᓕᓎ"), typeof(PredefinedStyle), PredefinedStyle.None);
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓙᓑᓊ"), typeof(int), -1);
			this.a = (Appearance)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), typeof(Appearance), this.a());
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), this.d());
			this.d = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), typeof(Color), this.c());
			this.c = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝ"), typeof(Color), this.b());
			this.a = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (BackgroundImageDrawMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), typeof(BackgroundImageDrawMode), BackgroundImageDrawMode.Empty);
			this.a = (Font)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝ"), typeof(Font), null);
			this.a = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒫᓘᓕᓍ"), typeof(TriState), TriState.Empty);
			this.b = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒲᓝᓊᓕᓒᓌ"), typeof(TriState), TriState.Empty);
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒷᓊᓖᓎ"), typeof(string), string.Empty);
			this.b = (float)((int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒼᓒᓣᓎ"), typeof(int), 0));
			this.d = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒼᓝᓛᓒᓔᓎᓘᓞᓝ"), typeof(TriState), TriState.Empty);
			this.c = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒾᓗᓍᓎᓛᓕᓒᓗᓎ"), typeof(TriState), this.a());
			this.b = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.a = (ImageHorizontalAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒱᓘᓛᓒᓣᓘᓗᓝᓊᓕᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(ImageHorizontalAlignment), ImageHorizontalAlignment.Empty);
			this.a = (ImageVerticalAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒿᓎᓛᓝᓒᓌᓊᓕᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(ImageVerticalAlignment), ImageVerticalAlignment.Empty);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.b = (TextAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓒᓗᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(TextAlignment), this.a());
			this.a = (TextAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(TextAlignment), this.b());
			this.c = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓕᓎᓗᓍ"), typeof(float), -1f);
			this.d = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓕᓎᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝ"), typeof(float), -1f);
			this.a = (BackgroundGradientMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝᒶᓘᓍᓎ"), typeof(BackgroundGradientMode), BackgroundGradientMode.Empty);
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0004A60C File Offset: 0x0004880C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒪᓕᓙᓑᓊ"), this.a);
			}
			if (this.a != this.a())
			{
				info.AddValue(global::a.a("ᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), this.a);
			}
			if (this.ShouldSerializeBackColor())
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), this.BackColor);
			}
			if (this.ShouldSerializeForeColor())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), this.d);
			}
			if (this.ShouldSerializeBackColorGradient())
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝ"), this.c);
			}
			if (this.a != AlphaMode.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.a != BackgroundImageDrawMode.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝ"), this.a);
			}
			if (this.a != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒫᓘᓕᓍ"), this.a);
			}
			if (this.b != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒲᓝᓊᓕᓒᓌ"), this.b);
			}
			if (this.b != string.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒷᓊᓖᓎ"), this.b);
			}
			if (this.b != 0f)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒼᓒᓣᓎ"), this.b);
			}
			if (this.d != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒼᓝᓛᓒᓔᓎᓘᓞᓝ"), this.d);
			}
			if (this.c != this.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒾᓗᓍᓎᓛᓕᓒᓗᓎ"), this.c);
			}
			if (this.b != AlphaMode.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.b);
			}
			if (this.a != ImageHorizontalAlignment.Empty)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒱᓘᓛᓒᓣᓘᓗᓝᓊᓕᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.a != ImageVerticalAlignment.Empty)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒿᓎᓛᓝᓒᓌᓊᓕᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.a != string.Empty)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.b != this.a())
			{
				info.AddValue(global::a.a("ᒵᓒᓗᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.b);
			}
			if (this.a != PredefinedStyle.None)
			{
				info.AddValue(global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != this.b())
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.c != -1f)
			{
				info.AddValue(global::a.a("ᒫᓕᓎᓗᓍ"), this.c);
			}
			if (this.d != -1f)
			{
				info.AddValue(global::a.a("ᒫᓕᓎᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝ"), this.d);
			}
			if (this.a != BackgroundGradientMode.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝᒶᓘᓍᓎ"), this.a);
			}
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0004A9AC File Offset: 0x00048BAC
		public GridEXFormatStyle() : this(null, PredefinedStyle.None)
		{
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0004A9B8 File Offset: 0x00048BB8
		internal GridEXFormatStyle(IFormatStyleOwner owner, PredefinedStyle predefinedStyle)
		{
			this.a = 1f;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.g = Color.Empty;
			this.c = -1f;
			this.d = -1f;
			base..ctor();
			this.a = global::a.a("");
			this.a = owner;
			this.a = predefinedStyle;
			this.b();
			this.Reset();
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0004AA37 File Offset: 0x00048C37
		public bool IsReadOnly()
		{
			return this.a;
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0004AA3F File Offset: 0x00048C3F
		internal void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0004AA48 File Offset: 0x00048C48
		private void a()
		{
			if (this.a)
			{
				throw new InvalidOperationException(global::a.a("ᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓌᓑᓊᓗᓐᓎᓍᒉᓒᓏᒉᓝᓑᓎᒉᒰᓛᓒᓍᒮᓁᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒉᓒᓜᒉᓛᓎᓊᓍᒉᓘᓗᓕᓢᒗ"));
			}
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0004AA62 File Offset: 0x00048C62
		internal bool a()
		{
			return this.a != null && this.a is GridEXFormatStyleCollection;
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0004AA7C File Offset: 0x00048C7C
		internal object a()
		{
			return this.a;
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x0004AA84 File Offset: 0x00048C84
		[Browsable(false)]
		public GridEX GridEX
		{
			get
			{
				if (this.a == null)
				{
					return null;
				}
				return this.a.GridEX;
			}
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0004AA9C File Offset: 0x00048C9C
		public void Reset()
		{
			this.a();
			this.a = -1;
			this.a = this.a();
			this.b = this.d();
			this.c = this.b();
			this.d = this.c();
			this.a = AlphaMode.Empty;
			this.a = null;
			this.a = BackgroundImageDrawMode.Empty;
			this.a = null;
			this.a = TriState.Empty;
			this.b = TriState.Empty;
			this.b = global::a.a("");
			this.b = 0f;
			this.d = TriState.Empty;
			this.c = this.a();
			this.b = AlphaMode.Empty;
			this.a = ImageHorizontalAlignment.Empty;
			this.a = ImageVerticalAlignment.Empty;
			this.b = this.a();
			this.a = this.b();
			this.a = 1f;
			this.c = -1f;
			this.d = -1f;
			this.a = BackgroundGradientMode.Empty;
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0004AB93 File Offset: 0x00048D93
		internal void b()
		{
			this.c(this.e());
			this.a(this.f());
			this.b(this.g());
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0004ABBC File Offset: 0x00048DBC
		internal bool b()
		{
			return this.a == -1 && this.a == this.a() && !this.d && !(this.b != this.d()) && this.c.IsEmpty && this.d.IsEmpty && this.a == AlphaMode.Empty && this.a == null && this.a == BackgroundImageDrawMode.Empty && this.a == null && this.a == TriState.Empty && this.b == TriState.Empty && (this.b == null || this.b.Length <= 0) && this.b == 0f && this.d == TriState.Empty && this.c == this.a() && this.b == AlphaMode.Empty && this.a == ImageHorizontalAlignment.Empty && this.a == ImageVerticalAlignment.Empty && this.b == this.a() && this.a == this.b() && this.c == -1f && this.d == -1f && this.a == BackgroundGradientMode.Empty;
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0004AD08 File Offset: 0x00048F08
		public GridEXFormatStyle(GridEXFormatStyle formatStyle)
		{
			this.a = 1f;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.g = Color.Empty;
			this.c = -1f;
			this.d = -1f;
			base..ctor();
			this.a = formatStyle.a;
			this.a = global::a.a("");
			this.a = PredefinedStyle.None;
			this.a = formatStyle.a;
			this.a = formatStyle.a;
			this.BackColor = formatStyle.BackColor;
			this.BackColorGradient = formatStyle.BackColorGradient;
			this.ForeColor = formatStyle.ForeColor;
			this.a = formatStyle.a;
			this.a = formatStyle.a;
			this.a = formatStyle.a;
			if (formatStyle.a != null)
			{
				this.a = (Font)formatStyle.a.Clone();
				this.a = TriState.Empty;
				this.b = TriState.Empty;
				this.b = 0f;
				this.b = global::a.a("");
				this.d = TriState.Empty;
				this.c = TriState.Empty;
			}
			else
			{
				this.a = null;
				this.a = formatStyle.a;
				this.b = formatStyle.b;
				this.b = formatStyle.b;
				this.b = formatStyle.b;
				this.d = formatStyle.d;
				this.c = formatStyle.c;
			}
			this.b = formatStyle.b;
			this.a = formatStyle.a;
			this.a = formatStyle.a;
			this.a = formatStyle.a;
			this.b = formatStyle.b;
			this.a = formatStyle.a;
			this.c = formatStyle.c;
			this.d = formatStyle.d;
			this.a = formatStyle.a;
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x0004AEF2 File Offset: 0x000490F2
		internal float a()
		{
			return this.a;
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0004AEFA File Offset: 0x000490FA
		internal void a(float A_1)
		{
			if (A_1 < 0f || A_1 > 1f)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.a = A_1;
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0004AF1C File Offset: 0x0004911C
		internal GridEXFormatStyle a(int A_1, AlphaMode A_2, AlphaMode A_3, Color A_4)
		{
			GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle(this);
			this.a = A_4;
			if (gridEXFormatStyle.a == -1)
			{
				gridEXFormatStyle.a = A_1;
			}
			if (gridEXFormatStyle.a == AlphaMode.Empty)
			{
				gridEXFormatStyle.a = A_2;
			}
			if (gridEXFormatStyle.b == AlphaMode.Empty)
			{
				gridEXFormatStyle.b = A_3;
			}
			return gridEXFormatStyle;
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0004AF68 File Offset: 0x00049168
		internal GridEXFormatStyle a(GridEXFormatStyle A_1, bool A_2, bool A_3)
		{
			if (A_1 == null || (A_1.a == PredefinedStyle.None && A_1.b()))
			{
				return this;
			}
			GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle(this);
			if (A_1.a != 1f)
			{
				gridEXFormatStyle.a = A_1.a;
			}
			if (!A_2)
			{
				if (A_1.a != -1)
				{
					gridEXFormatStyle.a = A_1.a;
				}
				if (A_1.a != Appearance.Empty)
				{
					gridEXFormatStyle.a = A_1.a;
				}
				if (A_3)
				{
					if (!A_1.BackColor.IsEmpty)
					{
						gridEXFormatStyle.BackColor = A_1.BackColor;
					}
					if (A_1.BackColorGradient != Color.Empty)
					{
						gridEXFormatStyle.BackColorGradient = A_1.BackColorGradient;
					}
				}
				else
				{
					if (!A_1.b.IsEmpty)
					{
						gridEXFormatStyle.BackColor = A_1.b;
					}
					if (A_1.c != Color.Empty)
					{
						gridEXFormatStyle.BackColorGradient = A_1.c;
					}
				}
				if (A_1.a != AlphaMode.Empty)
				{
					gridEXFormatStyle.a = A_1.a;
				}
				if (A_1.a != null)
				{
					gridEXFormatStyle.a = A_1.a;
				}
				if (A_1.a != BackgroundImageDrawMode.Empty)
				{
					gridEXFormatStyle.a = A_1.a;
				}
				if (A_1.a != TextAlignment.Empty)
				{
					gridEXFormatStyle.a = A_1.a;
				}
				if (A_1.b != TextAlignment.Empty)
				{
					gridEXFormatStyle.b = A_1.b;
				}
				if (A_1.c != -1f)
				{
					gridEXFormatStyle.c = A_1.c;
				}
				if (A_1.d != -1f)
				{
					gridEXFormatStyle.d = A_1.d;
				}
				if (A_1.a != BackgroundGradientMode.Empty)
				{
					gridEXFormatStyle.a = A_1.a;
				}
			}
			if (A_3)
			{
				if (!A_1.ForeColor.IsEmpty)
				{
					gridEXFormatStyle.ForeColor = A_1.ForeColor;
				}
			}
			else if (!A_1.d.IsEmpty)
			{
				gridEXFormatStyle.ForeColor = A_1.d;
			}
			if (A_1.b != AlphaMode.Empty)
			{
				gridEXFormatStyle.b = A_1.b;
			}
			if (A_1.a != ImageHorizontalAlignment.Empty)
			{
				gridEXFormatStyle.a = A_1.a;
			}
			if (A_1.a != ImageVerticalAlignment.Empty)
			{
				gridEXFormatStyle.a = A_1.a;
			}
			if (A_1.a != null)
			{
				gridEXFormatStyle.a = (Font)A_1.a.Clone();
			}
			if (A_1.a != TriState.Empty)
			{
				gridEXFormatStyle.a = A_1.a;
			}
			if (A_1.b != TriState.Empty)
			{
				gridEXFormatStyle.b = A_1.b;
			}
			if (A_1.b != global::a.a(""))
			{
				gridEXFormatStyle.b = A_1.b;
			}
			if (A_1.b != 0f)
			{
				gridEXFormatStyle.b = A_1.b;
			}
			if (A_1.d != TriState.Empty)
			{
				gridEXFormatStyle.d = A_1.d;
			}
			if (A_1.c != TriState.Empty)
			{
				gridEXFormatStyle.c = A_1.c;
			}
			if (gridEXFormatStyle.a != null)
			{
				gridEXFormatStyle.b(false);
			}
			return gridEXFormatStyle;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0004B229 File Offset: 0x00049429
		internal GridEXFormatStyle a(GridEXFormatStyle A_1)
		{
			return this.a(A_1, false, true);
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x0004B234 File Offset: 0x00049434
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x0004B23C File Offset: 0x0004943C
		[Description("The key used to identify an object in a colletion.")]
		[DefaultValue("")]
		public string Key
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a();
				this.a = value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x0004B24B File Offset: 0x0004944B
		// (set) Token: 0x060008F0 RID: 2288 RVA: 0x0004B253 File Offset: 0x00049453
		[DefaultValue(-1)]
		[Description("Indicates the alpha component that will be applied to colors in the FormatStyle.")]
		public int Alpha
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a();
				if (value < -1 || value > 255)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x0004B283 File Offset: 0x00049483
		// (set) Token: 0x060008F2 RID: 2290 RVA: 0x0004B28B File Offset: 0x0004948B
		[Description("Represents the background color of the GridEXFormatStyle.")]
		public Color BackColor
		{
			get
			{
				return this.b;
			}
			set
			{
				this.a();
				if (value != this.b)
				{
					this.b = value;
					this.d = (this.b != this.g);
					this.c();
				}
			}
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0004B2C8 File Offset: 0x000494C8
		internal Color a()
		{
			if (this.b() != 0f && !this.BackColor.IsEmpty)
			{
				return this.a(this.h(), this.BackColor, this.b());
			}
			if (!this.BackColor.IsEmpty)
			{
				return Color.FromArgb(255, this.BackColor);
			}
			if (this.GridEX != null)
			{
				return this.GridEX.BackColor;
			}
			return SystemColors.Window;
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x0004B345 File Offset: 0x00049545
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x0004B34D File Offset: 0x0004954D
		[Description("Specifies the background color used in a linear gradient pathern.")]
		public Color BackColorGradient
		{
			get
			{
				return this.c;
			}
			set
			{
				this.a();
				if (value != this.c)
				{
					this.c = value;
					this.c();
				}
			}
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0004B370 File Offset: 0x00049570
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorGradient()
		{
			this.a();
			this.c = this.b();
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0004B384 File Offset: 0x00049584
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorGradient()
		{
			return !this.c.Equals(this.b());
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x0004B3A5 File Offset: 0x000495A5
		// (set) Token: 0x060008F9 RID: 2297 RVA: 0x0004B3AD File Offset: 0x000495AD
		[Description("Specifies if a linear gradient will be applied and its direction.")]
		[DefaultValue(BackgroundGradientMode.Empty)]
		public BackgroundGradientMode BackgroundGradientMode
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a();
				if (this.a != value)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0004B3CB File Offset: 0x000495CB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColor()
		{
			this.a();
			this.b = this.d();
			this.c();
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0004B3E5 File Offset: 0x000495E5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.b.Equals(this.d());
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0004B406 File Offset: 0x00049606
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x0004B40E File Offset: 0x0004960E
		[Description("Determines how alpha should be combined with the background color.")]
		[DefaultValue(AlphaMode.Empty)]
		public AlphaMode BackColorAlphaMode
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a();
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x0004B449 File Offset: 0x00049649
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x0004B451 File Offset: 0x00049651
		[Description("Specifies the foreground color of the GridEXFormatStyle.")]
		public Color ForeColor
		{
			get
			{
				return this.d;
			}
			set
			{
				this.a();
				if (value != this.d)
				{
					this.d = value;
					this.c();
				}
			}
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0004B474 File Offset: 0x00049674
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetForeColor()
		{
			this.a();
			this.d = this.c();
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0004B488 File Offset: 0x00049688
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return !this.d.Equals(this.c());
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x0004B4A9 File Offset: 0x000496A9
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x0004B4B1 File Offset: 0x000496B1
		[DefaultValue(AlphaMode.Empty)]
		[Description("Determines how alpha should be combined with the foreground color.")]
		public AlphaMode ForeColorAlphaMode
		{
			get
			{
				return this.b;
			}
			set
			{
				this.a();
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.c();
				}
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0004B4EC File Offset: 0x000496EC
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x0004B4F4 File Offset: 0x000496F4
		[DefaultValue(null)]
		[Description("Represent the font used to draw a text.")]
		public Font Font
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a();
				if (value != this.a)
				{
					this.a = value;
					this.b = (value != null);
					this.c();
				}
			}
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0004B520 File Offset: 0x00049720
		private void a(Font A_1)
		{
			if (this.a == 1f)
			{
				this.a = A_1;
				return;
			}
			FontStyle fontStyle = FontStyle.Regular;
			if (A_1.Bold)
			{
				fontStyle |= FontStyle.Bold;
			}
			if (A_1.Italic)
			{
				fontStyle |= FontStyle.Italic;
			}
			if (A_1.Strikeout)
			{
				fontStyle |= FontStyle.Strikeout;
			}
			if (A_1.Underline)
			{
				fontStyle |= FontStyle.Underline;
			}
			this.a = new Font(A_1.FontFamily, A_1.Size * this.a, fontStyle);
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0004B594 File Offset: 0x00049794
		internal Font a(Font A_1)
		{
			if (this.a == 1f)
			{
				if (this.a != null)
				{
					return this.a;
				}
				if (this.a == TriState.Empty && this.b == TriState.Empty && this.b == global::a.a("") && this.b == 0f && this.d == TriState.Empty && this.c == TriState.Empty)
				{
					return A_1;
				}
				this.a = (Font)A_1.Clone();
				this.b(false);
				return this.a;
			}
			else
			{
				Font result;
				if (this.a != null)
				{
					result = (Font)this.a.Clone();
					this.b(true);
					Font result2 = this.a;
					this.a = result;
					return result2;
				}
				this.a = (Font)A_1.Clone();
				this.b(true);
				result = this.a;
				this.a = null;
				return result;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0004B67B File Offset: 0x0004987B
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x0004B683 File Offset: 0x00049883
		[Description("Specifies the 3D style used to draw a grid area.")]
		public Appearance Appearance
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a();
				if (!Enum.IsDefined(typeof(Appearance), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0004B6BE File Offset: 0x000498BE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAppearance()
		{
			this.Appearance = this.a();
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0004B6CC File Offset: 0x000498CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAppearance()
		{
			return this.a != this.a();
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x0004B6DF File Offset: 0x000498DF
		// (set) Token: 0x0600090D RID: 2317 RVA: 0x0004B6E7 File Offset: 0x000498E7
		[Description("Represents the background image.")]
		[DefaultValue(null)]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		public Image BackgroundImage
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a();
				this.a = value;
				this.c();
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0004B6FC File Offset: 0x000498FC
		// (set) Token: 0x0600090F RID: 2319 RVA: 0x0004B704 File Offset: 0x00049904
		[Description("Determines the horizontal alignment of the image.")]
		[DefaultValue(ImageHorizontalAlignment.Empty)]
		public ImageHorizontalAlignment ImageHorizontalAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a();
				if (!Enum.IsDefined(typeof(ImageHorizontalAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0004B73F File Offset: 0x0004993F
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x0004B747 File Offset: 0x00049947
		[DefaultValue(ImageVerticalAlignment.Empty)]
		[Description("Determines the vertical alignment of the image.")]
		public ImageVerticalAlignment ImageVerticalAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a();
				if (!Enum.IsDefined(typeof(ImageVerticalAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0004B782 File Offset: 0x00049982
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x0004B78A File Offset: 0x0004998A
		[Description("Determines the way a background image is drawn.")]
		[DefaultValue(BackgroundImageDrawMode.Empty)]
		public BackgroundImageDrawMode BackgroundImageDrawMode
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a();
				if (!Enum.IsDefined(typeof(BackgroundImageDrawMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0004B7C8 File Offset: 0x000499C8
		private void b(bool A_1)
		{
			if (this.a != null)
			{
				string name = this.a.Name;
				float num = this.a.SizeInPoints;
				bool flag = this.a.Bold;
				bool flag2 = this.a.Italic;
				bool flag3 = this.a.Strikeout;
				bool flag4 = this.a.Underline;
				FontStyle fontStyle = FontStyle.Regular;
				if (this.b != null && this.b.Length > 0)
				{
					name = this.b;
				}
				if (this.b > 0f)
				{
					num = this.b;
				}
				if (this.a == TriState.Empty)
				{
					flag = this.a.Bold;
				}
				else
				{
					flag = (this.a != TriState.False);
				}
				if (this.b == TriState.Empty)
				{
					flag2 = this.a.Italic;
				}
				else
				{
					flag2 = (this.b != TriState.False);
				}
				if (this.d == TriState.Empty)
				{
					flag3 = this.a.Strikeout;
				}
				else
				{
					flag3 = (this.d != TriState.False);
				}
				if (this.c == TriState.Empty)
				{
					flag4 = this.a.Underline;
				}
				else
				{
					flag4 = (this.c != TriState.False);
				}
				if (flag)
				{
					fontStyle |= FontStyle.Bold;
				}
				if (flag2)
				{
					fontStyle |= FontStyle.Italic;
				}
				if (flag3)
				{
					fontStyle |= FontStyle.Strikeout;
				}
				if (flag4)
				{
					fontStyle |= FontStyle.Underline;
				}
				if (A_1 && this.a != 1f)
				{
					num *= this.a;
				}
				this.a.Dispose();
				this.a = null;
				this.a = new Font(name, num, fontStyle);
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x0004B958 File Offset: 0x00049B58
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x0004B960 File Offset: 0x00049B60
		[Description("Indicates whether the Font object used is bold.")]
		[DefaultValue(TriState.Empty)]
		public TriState FontBold
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a();
				if (!Enum.IsDefined(typeof(TriState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.a != null)
					{
						this.b(false);
					}
					this.c();
				}
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x0004B9B5 File Offset: 0x00049BB5
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x0004B9C0 File Offset: 0x00049BC0
		[DefaultValue(TriState.Empty)]
		[Description("Indicates whether the Font object used is italic.")]
		public TriState FontItalic
		{
			get
			{
				return this.b;
			}
			set
			{
				this.a();
				if (!Enum.IsDefined(typeof(TriState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					if (this.a != null)
					{
						this.b(false);
					}
					this.c();
				}
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x0004BA15 File Offset: 0x00049C15
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x0004BA20 File Offset: 0x00049C20
		[Description("Indicates whether the Font object used is underlined.")]
		public TriState FontUnderline
		{
			get
			{
				return this.c;
			}
			set
			{
				this.a();
				if (!Enum.IsDefined(typeof(TriState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.c)
				{
					this.c = value;
					if (this.a != null)
					{
						this.b(false);
					}
					this.c();
				}
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0004BA75 File Offset: 0x00049C75
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x0004BA80 File Offset: 0x00049C80
		[DefaultValue(TriState.Empty)]
		[Description("Indicates whether the Font object used has a horizontal line through the font.")]
		public TriState FontStrikeout
		{
			get
			{
				return this.d;
			}
			set
			{
				this.a();
				if (!Enum.IsDefined(typeof(TriState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.d)
				{
					this.d = value;
					if (this.a != null)
					{
						this.b(false);
					}
					this.c();
				}
			}
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0004BAD5 File Offset: 0x00049CD5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFontUnderline()
		{
			this.a();
			this.FontUnderline = this.a();
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0004BAE9 File Offset: 0x00049CE9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFontUnderline()
		{
			return this.c != this.a();
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x0004BAFC File Offset: 0x00049CFC
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x0004BB04 File Offset: 0x00049D04
		[DefaultValue("")]
		[Description("Indicates the face name of the font used in the GridEXFormatStyle object.")]
		public string FontName
		{
			get
			{
				return this.b;
			}
			set
			{
				this.a();
				if (value != this.b)
				{
					this.b = value;
					this.c();
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x0004BB27 File Offset: 0x00049D27
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x0004BB2F File Offset: 0x00049D2F
		[DefaultValue(0f)]
		[Description("The size of the font used in the GridEXFormatStyle object.")]
		public float FontSize
		{
			get
			{
				return this.b;
			}
			set
			{
				this.a();
				if (value < 0f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.c();
				}
			}
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0004BB5B File Offset: 0x00049D5B
		private void c()
		{
			if (this.a != null)
			{
				this.a.InvalidateFormatStyleLayout();
			}
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0004BB70 File Offset: 0x00049D70
		internal void d()
		{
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
			if (this.a != null && !this.b)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0004BBD3 File Offset: 0x00049DD3
		private bool c()
		{
			return this.a != BackgroundGradientMode.Empty && this.a != BackgroundGradientMode.Solid;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0004BBEC File Offset: 0x00049DEC
		internal Brush a(Rectangle A_1)
		{
			if (this.a == null || this.c())
			{
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				if (this.c())
				{
					A_1.X--;
					A_1.Width++;
					if (A_1.Width > 0 && A_1.Height > 0)
					{
						this.a = JNSDI.a(this.a(this.h(), this.BackColor, this.b()), this.a(this.h(), this.BackColorGradient, this.c()), A_1, this.a, this.a, this.a);
					}
				}
				else if (this.b() != 0f && !this.BackColor.IsEmpty)
				{
					this.a = JNSDI.a(this.a(this.h(), this.BackColor, this.b()), this.a, this.a);
				}
				else
				{
					this.a = JNSDI.a(this.BackColor, this.a, this.a);
				}
			}
			return this.a;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0004BD2C File Offset: 0x00049F2C
		internal Brush b(Rectangle A_1)
		{
			Brush result = null;
			if (this.c())
			{
				A_1.X--;
				A_1.Width++;
				A_1.Y--;
				A_1.Height++;
				if (A_1.Width > 0 && A_1.Height > 0)
				{
					result = JNSDI.a(this.a(this.h(), this.BackColor, this.b()), this.a(this.h(), this.BackColorGradient, this.c()), A_1, this.a, this.a, this.a);
				}
			}
			else if (this.b() != 0f && !this.BackColor.IsEmpty)
			{
				result = JNSDI.a(this.a(this.h(), this.BackColor, this.b()), this.a, this.a);
			}
			else
			{
				result = JNSDI.a(this.BackColor, this.a, this.a);
			}
			return result;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0004BE4C File Offset: 0x0004A04C
		internal GridEXFormatStyle a(GridEXPrintDocument A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle(this);
			if (!A_1.PrintCellBackground)
			{
				gridEXFormatStyle.BackColor = Color.Empty;
				gridEXFormatStyle.BackColorGradient = Color.Empty;
				gridEXFormatStyle.BackgroundGradientMode = BackgroundGradientMode.Solid;
				gridEXFormatStyle.BackgroundImage = null;
			}
			if (A_1.TranslateSystemColors)
			{
				this.c = true;
				gridEXFormatStyle.BackColor = this.a(gridEXFormatStyle.BackColor);
				gridEXFormatStyle.BackColorGradient = this.a(gridEXFormatStyle.c);
				gridEXFormatStyle.ForeColor = this.a(this.d);
				if (gridEXFormatStyle.d == Color.White && !A_1.PrintCellBackground)
				{
					gridEXFormatStyle.ForeColor = Color.Black;
				}
			}
			return gridEXFormatStyle;
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0004BEF8 File Offset: 0x0004A0F8
		internal Color a(Color A_1)
		{
			if (A_1.IsSystemColor)
			{
				switch (A_1.ToKnownColor())
				{
				case KnownColor.ActiveBorder:
				case KnownColor.Control:
				case KnownColor.ControlLight:
				case KnownColor.InactiveBorder:
				case KnownColor.Menu:
				case KnownColor.ScrollBar:
					return Color.LightGray;
				case KnownColor.ActiveCaption:
				case KnownColor.ControlDarkDark:
				case KnownColor.ControlText:
				case KnownColor.Highlight:
				case KnownColor.HotTrack:
				case KnownColor.InactiveCaptionText:
				case KnownColor.InfoText:
				case KnownColor.MenuText:
				case KnownColor.WindowFrame:
				case KnownColor.WindowText:
					return Color.Black;
				case KnownColor.ActiveCaptionText:
				case KnownColor.HighlightText:
				case KnownColor.InactiveCaption:
				case KnownColor.Info:
				case KnownColor.Window:
					return Color.White;
				case KnownColor.AppWorkspace:
				case KnownColor.ControlDark:
				case KnownColor.Desktop:
				case KnownColor.GrayText:
					return Color.Gray;
				case KnownColor.ControlLightLight:
					return Color.FromArgb(244, 244, 244);
				}
			}
			return A_1;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0004BFBC File Offset: 0x0004A1BC
		private Color a(Color A_1, Color A_2, float A_3)
		{
			if (A_1 == Color.Empty)
			{
				return A_2;
			}
			if (A_2 == Color.Empty)
			{
				return A_1;
			}
			int red = (int)((float)A_1.R * A_3 + (float)A_2.R * (1f - A_3));
			int green = (int)((float)A_1.G * A_3 + (float)A_2.G * (1f - A_3));
			int blue = (int)((float)A_1.B * A_3 + (float)A_2.B * (1f - A_3));
			return Color.FromArgb(red, green, blue);
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0004C046 File Offset: 0x0004A246
		internal Brush a()
		{
			if (this.b == null)
			{
				this.b = JNSDI.a(this.ForeColor, this.a, this.b);
			}
			return this.b;
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x0004C073 File Offset: 0x0004A273
		// (set) Token: 0x0600092D RID: 2349 RVA: 0x0004C07B File Offset: 0x0004A27B
		[Description("Determines how the text is aligned.")]
		public TextAlignment TextAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a();
				if (!Enum.IsDefined(typeof(TextAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0004C0B6 File Offset: 0x0004A2B6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTextAlignment()
		{
			this.a();
			this.TextAlignment = this.b();
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0004C0CA File Offset: 0x0004A2CA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTextAlignment()
		{
			return this.a != this.b();
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x0004C0DD File Offset: 0x0004A2DD
		// (set) Token: 0x06000931 RID: 2353 RVA: 0x0004C0E5 File Offset: 0x0004A2E5
		[Description("Determines how the line(s) of text are aligned.")]
		public TextAlignment LineAlignment
		{
			get
			{
				return this.b;
			}
			set
			{
				this.a();
				if (!Enum.IsDefined(typeof(TextAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.c();
				}
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0004C120 File Offset: 0x0004A320
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLineAlignment()
		{
			this.a();
			this.LineAlignment = this.a();
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0004C134 File Offset: 0x0004A334
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLineAlignment()
		{
			return this.b != this.a();
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0004C147 File Offset: 0x0004A347
		[Browsable(false)]
		public PredefinedStyle PredefinedStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0004C14F File Offset: 0x0004A34F
		internal Color b()
		{
			return this.e;
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0004C157 File Offset: 0x0004A357
		internal void a(Color A_1)
		{
			if (this.e != A_1)
			{
				if (this.c == this.e)
				{
					this.c = A_1;
				}
				this.e = A_1;
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0004C188 File Offset: 0x0004A388
		internal Color c()
		{
			return this.f;
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0004C190 File Offset: 0x0004A390
		internal void b(Color A_1)
		{
			if (this.f != A_1)
			{
				if (this.d == this.f)
				{
					this.d = A_1;
				}
				this.f = A_1;
			}
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0004C1C1 File Offset: 0x0004A3C1
		internal Color d()
		{
			return this.g;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0004C1CC File Offset: 0x0004A3CC
		internal void c(Color A_1)
		{
			if (this.g != A_1)
			{
				if (this.b == this.g)
				{
					this.b = A_1;
				}
				this.g = A_1;
				this.d = (this.b != this.g);
			}
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0004C220 File Offset: 0x0004A420
		private Color e()
		{
			if (this.a != PredefinedStyle.None && this.a != null && this.a.GridEX != null)
			{
				Color color = this.a.GridEX.a(this.a);
				if (color != Color.Empty)
				{
					return color;
				}
			}
			switch (this.a)
			{
			case PredefinedStyle.RowFormatStyle:
				return SystemColors.Window;
			case PredefinedStyle.AlternatingRowFormatStyle:
				return SystemColors.Control;
			case PredefinedStyle.HeaderFormatStyle:
			case PredefinedStyle.GroupByBoxInfoFormatStyle:
			case PredefinedStyle.GroupRowFormatStyle:
			case PredefinedStyle.CardCaptionFormatStyle:
			case PredefinedStyle.SelectedInactiveFormatStyle:
				return SystemColors.Control;
			case PredefinedStyle.GroupByBoxFormatStyle:
				return SystemColors.ControlDark;
			case PredefinedStyle.SelectedFormatStyle:
				return SystemColors.Highlight;
			}
			return Color.Empty;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0004C2E0 File Offset: 0x0004A4E0
		private Appearance a()
		{
			PredefinedStyle predefinedStyle = this.a;
			if (predefinedStyle == PredefinedStyle.HeaderFormatStyle)
			{
				return Appearance.RaisedLight;
			}
			return Appearance.Empty;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0004C2FC File Offset: 0x0004A4FC
		private Color f()
		{
			if (this.a != PredefinedStyle.None && this.a != null && this.a.GridEX != null)
			{
				return this.a.GridEX.b(this.a);
			}
			return Color.Empty;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0004C344 File Offset: 0x0004A544
		private Color g()
		{
			if (this.a != PredefinedStyle.None && this.a != null && this.a.GridEX != null)
			{
				Color color = this.a.GridEX.c(this.a);
				if (color != Color.Empty)
				{
					return color;
				}
			}
			switch (this.a)
			{
			case PredefinedStyle.RowFormatStyle:
				return SystemColors.WindowText;
			case PredefinedStyle.HeaderFormatStyle:
			case PredefinedStyle.GroupRowFormatStyle:
			case PredefinedStyle.CardCaptionFormatStyle:
			case PredefinedStyle.SelectedInactiveFormatStyle:
				return SystemColors.ControlText;
			case PredefinedStyle.PreviewRowFormatStyle:
			case PredefinedStyle.LinkFormatStyle:
				return Color.Blue;
			case PredefinedStyle.SelectedFormatStyle:
				return SystemColors.HighlightText;
			case PredefinedStyle.RowWithErrorsFormatStyle:
				return Color.Red;
			}
			return Color.Empty;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0004C40C File Offset: 0x0004A60C
		private TriState a()
		{
			if (this.a == PredefinedStyle.LinkFormatStyle)
			{
				return TriState.True;
			}
			return TriState.Empty;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0004C41C File Offset: 0x0004A61C
		private TextAlignment a()
		{
			PredefinedStyle predefinedStyle = this.a;
			switch (predefinedStyle)
			{
			case PredefinedStyle.RowFormatStyle:
			case PredefinedStyle.AlternatingRowFormatStyle:
			case PredefinedStyle.GroupByBoxInfoFormatStyle:
			case PredefinedStyle.GroupRowFormatStyle:
				break;
			case PredefinedStyle.NewRowFormatStyle:
			case PredefinedStyle.HeaderFormatStyle:
			case PredefinedStyle.GroupByBoxFormatStyle:
				return TextAlignment.Empty;
			default:
				switch (predefinedStyle)
				{
				case PredefinedStyle.CardCaptionFormatStyle:
				case PredefinedStyle.CardColumnHeaderFormatStyle:
					break;
				default:
					return TextAlignment.Empty;
				}
				break;
			}
			return TextAlignment.Center;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0004C46C File Offset: 0x0004A66C
		private TextAlignment b()
		{
			PredefinedStyle predefinedStyle = this.a;
			switch (predefinedStyle)
			{
			case PredefinedStyle.RowFormatStyle:
			case PredefinedStyle.AlternatingRowFormatStyle:
			case PredefinedStyle.GroupByBoxInfoFormatStyle:
			case PredefinedStyle.GroupRowFormatStyle:
				break;
			case PredefinedStyle.NewRowFormatStyle:
			case PredefinedStyle.HeaderFormatStyle:
			case PredefinedStyle.GroupByBoxFormatStyle:
				return TextAlignment.Empty;
			default:
				switch (predefinedStyle)
				{
				case PredefinedStyle.CardCaptionFormatStyle:
				case PredefinedStyle.CardColumnHeaderFormatStyle:
					break;
				default:
					return TextAlignment.Empty;
				}
				break;
			}
			return TextAlignment.Near;
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x0004C4BA File Offset: 0x0004A6BA
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x0004C4C2 File Offset: 0x0004A6C2
		[Description("Indicates the percentage of the BlendColor to blend with the BackColor.")]
		[DefaultValue(-1f)]
		public float Blend
		{
			get
			{
				return this.c;
			}
			set
			{
				this.a();
				if ((value < 0f || value > 1f) && value != -1f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.c)
				{
					this.c = value;
					this.c();
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x0004C4FE File Offset: 0x0004A6FE
		// (set) Token: 0x06000945 RID: 2373 RVA: 0x0004C506 File Offset: 0x0004A706
		[DefaultValue(-1f)]
		[Description("Indicates the percentage of the BlendColor to blend with the BackColorGradient.")]
		public float BlendGradient
		{
			get
			{
				return this.d;
			}
			set
			{
				this.a();
				if ((value < 0f || value > 1f) && value != -1f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.d)
				{
					this.d = value;
					this.c();
				}
			}
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0004C542 File Offset: 0x0004A742
		internal float b()
		{
			if (this.c != -1f)
			{
				return this.c;
			}
			if (this.GridEX != null)
			{
				return this.GridEX.DefaultBlend;
			}
			return 0f;
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0004C571 File Offset: 0x0004A771
		internal float c()
		{
			if (this.d != -1f)
			{
				return this.d;
			}
			if (this.GridEX != null)
			{
				return this.GridEX.DefaultBlend;
			}
			return 0f;
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0004C5A0 File Offset: 0x0004A7A0
		internal Color h()
		{
			Color color = this.a;
			if (color == Color.Empty)
			{
				color = SystemColors.Window;
			}
			if (this.c)
			{
				color = this.a(color);
			}
			return color;
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0004C5D8 File Offset: 0x0004A7D8
		internal Color i()
		{
			if (this.BackColor.IsEmpty && this.b() == 0f)
			{
				return this.BackColor;
			}
			Color color;
			if (this.b() == 0f)
			{
				color = this.BackColor;
			}
			else
			{
				color = this.a(this.h(), this.BackColor, this.b());
			}
			switch (this.a)
			{
			case AlphaMode.Transparent:
				color = Color.FromArgb(0, color);
				break;
			case AlphaMode.UseAlpha:
				if (this.a != 255 && this.a != -1)
				{
					color = Color.FromArgb(this.a, color);
				}
				break;
			}
			return color;
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0004C680 File Offset: 0x0004A880
		internal bool d()
		{
			return this.a == AlphaMode.Transparent || this.a == AlphaMode.UseAlpha || (!this.b.IsEmpty && this.b.A != byte.MaxValue) || (this.a != BackgroundGradientMode.Empty && this.a != BackgroundGradientMode.Solid && !this.c.IsEmpty && this.c.A != byte.MaxValue);
		}

		// Token: 0x0400030C RID: 780
		private bool a;

		// Token: 0x0400030D RID: 781
		internal IFormatStyleOwner a;

		// Token: 0x0400030E RID: 782
		private float a;

		// Token: 0x0400030F RID: 783
		private Color a;

		// Token: 0x04000310 RID: 784
		private string a;

		// Token: 0x04000311 RID: 785
		private int a;

		// Token: 0x04000312 RID: 786
		private Color b;

		// Token: 0x04000313 RID: 787
		private Color c;

		// Token: 0x04000314 RID: 788
		private BackgroundGradientMode a;

		// Token: 0x04000315 RID: 789
		private AlphaMode a;

		// Token: 0x04000316 RID: 790
		private Color d;

		// Token: 0x04000317 RID: 791
		private AlphaMode b;

		// Token: 0x04000318 RID: 792
		private bool b;

		// Token: 0x04000319 RID: 793
		private Font a;

		// Token: 0x0400031A RID: 794
		private Appearance a;

		// Token: 0x0400031B RID: 795
		private Image a;

		// Token: 0x0400031C RID: 796
		private ImageHorizontalAlignment a;

		// Token: 0x0400031D RID: 797
		private ImageVerticalAlignment a;

		// Token: 0x0400031E RID: 798
		private BackgroundImageDrawMode a;

		// Token: 0x0400031F RID: 799
		private TriState a;

		// Token: 0x04000320 RID: 800
		private TriState b;

		// Token: 0x04000321 RID: 801
		private TriState c;

		// Token: 0x04000322 RID: 802
		private TriState d;

		// Token: 0x04000323 RID: 803
		private string b;

		// Token: 0x04000324 RID: 804
		private float b;

		// Token: 0x04000325 RID: 805
		private Brush a;

		// Token: 0x04000326 RID: 806
		private bool c;

		// Token: 0x04000327 RID: 807
		private Brush b;

		// Token: 0x04000328 RID: 808
		private TextAlignment a;

		// Token: 0x04000329 RID: 809
		private TextAlignment b;

		// Token: 0x0400032A RID: 810
		private PredefinedStyle a;

		// Token: 0x0400032B RID: 811
		private Color e;

		// Token: 0x0400032C RID: 812
		private Color f;

		// Token: 0x0400032D RID: 813
		private bool d;

		// Token: 0x0400032E RID: 814
		private Color g;

		// Token: 0x0400032F RID: 815
		private float c;

		// Token: 0x04000330 RID: 816
		private float d;
	}
}
