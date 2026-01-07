using System;
using System.ComponentModel;
using System.Drawing;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x0200000B RID: 11
	[Localizable(true)]
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class ExplorerBarFormatStyle : IJanusXmlLayoutsSupport
	{
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600020A RID: 522 RVA: 0x00010090 File Offset: 0x0000E290
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00010093 File Offset: 0x0000E293
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00010096 File Offset: 0x0000E296
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0001009C File Offset: 0x0000E29C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (PredefinedStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒼᓝᓢᓕᓎ"), typeof(PredefinedStyle), PredefinedStyle.None);
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓙᓑᓊ"), typeof(int), -1);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), this.b());
			this.a = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.c = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝ"), typeof(Color), this.c);
			this.c = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.a = (BackgroundGradientMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝᒶᓘᓍᓎ"), typeof(BackgroundGradientMode), BackgroundGradientMode.Empty);
			this.a = (BackgroundThemeStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒽᓑᓎᓖᓎᒼᓝᓢᓕᓎ"), typeof(BackgroundThemeStyle), this.a());
			this.c = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓕᓎᓗᓍ"), typeof(float), -1f);
			this.b = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓕᓎᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝ"), typeof(float), -1f);
			this.a = (Font)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝ"), typeof(Font), null);
			this.a = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒫᓘᓕᓍ"), typeof(TriState), this.a());
			this.b = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒲᓝᓊᓕᓒᓌ"), typeof(TriState), TriState.Empty);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
			this.a = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒫᓘᓕᓍ"), typeof(float), 0f);
			this.d = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒼᓝᓛᓒᓔᓎᓘᓞᓝ"), typeof(TriState), TriState.Empty);
			this.c = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒾᓗᓍᓎᓛᓕᓒᓗᓎ"), typeof(TriState), TriState.Empty);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), typeof(Color), this.c());
			this.b = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(Color), AlphaMode.Empty);
			this.a = (ForegroundThemeStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒽᓑᓎᓖᓎᒼᓝᓢᓕᓎ"), typeof(ForegroundThemeStyle), this.a());
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00010430 File Offset: 0x0000E630
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != PredefinedStyle.None)
			{
				info.AddValue(global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒪᓕᓙᓑᓊ"), this.a);
			}
			if (!this.a.IsEmpty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.a != AlphaMode.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.a);
			}
			if (this.c != Color.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝ"), this.c);
			}
			if (this.c != AlphaMode.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.c);
			}
			if (this.a != BackgroundGradientMode.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != this.a())
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒽᓑᓎᓖᓎᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.c != -1f)
			{
				info.AddValue(global::a.a("ᒫᓕᓎᓗᓍ"), this.c);
			}
			if (this.BlendGradient != -1f)
			{
				info.AddValue(global::a.a("ᒫᓕᓎᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝ"), this.b);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝ"), this.a);
			}
			if (this.a != this.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒫᓘᓕᓍ"), this.a);
			}
			if (this.b != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒲᓝᓊᓕᓒᓌ"), this.b);
			}
			if (this.a != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒷᓊᓖᓎ"), this.a);
			}
			if (this.a != 0f)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒼᓒᓣᓎ"), this.a);
			}
			if (this.d != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒼᓝᓛᓒᓔᓎᓘᓞᓝ"), this.d);
			}
			if (this.c != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒾᓗᓍᓎᓛᓕᓒᓗᓎ"), this.c);
			}
			if (!this.b.IsEmpty)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), this.b);
			}
			if (this.b != AlphaMode.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.b);
			}
			if (this.a != this.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒽᓑᓎᓖᓎᒼᓝᓢᓕᓎ"), this.a);
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00010734 File Offset: 0x0000E934
		internal ExplorerBarFormatStyle(JNSA owner)
		{
			this.a = owner;
			this.Reset();
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0001079C File Offset: 0x0000E99C
		internal ExplorerBarFormatStyle(PredefinedStyle predefinedStyle)
		{
			this.Reset();
			this.a = predefinedStyle;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00010804 File Offset: 0x0000EA04
		internal ExplorerBarFormatStyle(JNSA owner, PredefinedStyle predefinedStyle)
		{
			this.a = owner;
			this.a = predefinedStyle;
			this.Reset();
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00010870 File Offset: 0x0000EA70
		internal ExplorerBarFormatStyle()
		{
			this.Reset();
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000213 RID: 531 RVA: 0x000108CE File Offset: 0x0000EACE
		[Browsable(false)]
		public ExplorerBar ExplorerBar
		{
			get
			{
				if (this.a == null)
				{
					return null;
				}
				return this.a.ExplorerBar;
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x000108E8 File Offset: 0x0000EAE8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = Color.Empty;
			this.a = AlphaMode.Empty;
			this.c = Color.Empty;
			this.a = BackgroundGradientMode.Empty;
			this.c = AlphaMode.Empty;
			this.b = -1f;
			this.a = null;
			this.a = this.a();
			this.b = TriState.Empty;
			this.a = global::a.a("");
			this.a = 0f;
			this.d = TriState.Empty;
			this.c = TriState.Empty;
			this.b = Color.Empty;
			this.b = AlphaMode.Empty;
			this.c = -1f;
			this.a = -1;
			this.a = this.a();
			this.a = this.a();
		}

		// Token: 0x06000215 RID: 533 RVA: 0x000109AC File Offset: 0x0000EBAC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return this.a != BackgroundGradientMode.Empty || this.c != AlphaMode.Empty || this.b != -1f || this.c != Color.Empty || !this.a.IsEmpty || this.a != AlphaMode.Empty || this.a != null || this.a != this.a() || this.b != TriState.Empty || this.d != TriState.Empty || this.FontUnderline != TriState.Empty || !this.b.IsEmpty || this.b != AlphaMode.Empty || this.c != -1f || this.a != -1 || this.a != this.a() || this.a != this.a();
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00010A98 File Offset: 0x0000EC98
		internal bool a()
		{
			return this.a == BackgroundGradientMode.Empty && this.c == AlphaMode.Empty && this.b == -1f && !(this.c != Color.Empty) && this.a.IsEmpty && this.a == AlphaMode.Empty && this.a == null && this.a == TriState.Empty && this.b == TriState.Empty && !(this.a != global::a.a("")) && this.a == 0f && this.d == TriState.Empty && this.c == TriState.Empty && this.b.IsEmpty && this.b == AlphaMode.Empty && this.c == -1f && this.a == this.a() && this.a == this.a();
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00010B98 File Offset: 0x0000ED98
		public ExplorerBarFormatStyle(ExplorerBarFormatStyle baseStyle)
		{
			this.a = baseStyle.a;
			this.a = baseStyle.BackColor;
			this.a = baseStyle.BackgroundGradientMode;
			this.c = baseStyle.BackColorGradient;
			this.b = baseStyle.b;
			this.c = baseStyle.c;
			this.a = baseStyle.a;
			if (baseStyle.a != null)
			{
				this.a = (Font)baseStyle.a.Clone();
				this.a = TriState.Empty;
				this.b = TriState.Empty;
				this.a = 0f;
				this.a = global::a.a("");
				this.d = TriState.Empty;
				this.c = TriState.Empty;
			}
			else
			{
				this.a = null;
				this.a = baseStyle.a;
				this.b = baseStyle.b;
				this.a = baseStyle.a;
				this.a = baseStyle.a;
				this.d = baseStyle.d;
				this.c = baseStyle.c;
			}
			this.a = baseStyle.a;
			this.a = baseStyle.a;
			this.a = baseStyle.a;
			this.a = false;
			this.b = baseStyle.ForeColor;
			this.b = baseStyle.b;
			this.c = baseStyle.c;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00010D39 File Offset: 0x0000EF39
		internal void a(int A_1, AlphaMode A_2, AlphaMode A_3)
		{
			this.a = A_1;
			this.a = A_2;
			this.b = A_3;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00010D50 File Offset: 0x0000EF50
		internal ExplorerBarFormatStyle a(ExplorerBarFormatStyle A_1)
		{
			if (A_1 == null || (A_1.a == PredefinedStyle.None && A_1.a()))
			{
				return this;
			}
			ExplorerBarFormatStyle explorerBarFormatStyle = new ExplorerBarFormatStyle(this);
			if (A_1.a != -1)
			{
				explorerBarFormatStyle.a = A_1.a;
			}
			if (A_1.BackgroundGradientMode != BackgroundGradientMode.Empty)
			{
				explorerBarFormatStyle.a = A_1.BackgroundGradientMode;
			}
			if (A_1.c != AlphaMode.Empty)
			{
				explorerBarFormatStyle.c = A_1.c;
			}
			if (A_1.b != -1f)
			{
				explorerBarFormatStyle.b = A_1.b;
			}
			if (A_1.BackColorGradient != Color.Empty)
			{
				explorerBarFormatStyle.c = A_1.BackColorGradient;
			}
			if (!A_1.BackColor.IsEmpty)
			{
				explorerBarFormatStyle.a = A_1.BackColor;
			}
			if (A_1.a != AlphaMode.Empty)
			{
				explorerBarFormatStyle.a = A_1.a;
			}
			if (!A_1.ForeColor.IsEmpty)
			{
				explorerBarFormatStyle.b = A_1.ForeColor;
			}
			if (A_1.b != AlphaMode.Empty)
			{
				explorerBarFormatStyle.b = A_1.b;
			}
			if (A_1.a != null)
			{
				explorerBarFormatStyle.a = A_1.a;
				this.a = false;
			}
			if (A_1.a != BackgroundThemeStyle.Empty)
			{
				explorerBarFormatStyle.a = A_1.a;
			}
			if (A_1.a != ForegroundThemeStyle.Empty)
			{
				explorerBarFormatStyle.a = A_1.a;
			}
			if (A_1.c != -1f)
			{
				explorerBarFormatStyle.c = A_1.c;
			}
			if (A_1.a != null)
			{
				explorerBarFormatStyle.a = (Font)A_1.a.Clone();
			}
			else
			{
				if (A_1.a != TriState.Empty)
				{
					explorerBarFormatStyle.a = A_1.a;
				}
				if (A_1.b != TriState.Empty)
				{
					explorerBarFormatStyle.b = A_1.b;
				}
				if (A_1.a != global::a.a(""))
				{
					explorerBarFormatStyle.a = A_1.a;
				}
				if (A_1.a != 0f)
				{
					explorerBarFormatStyle.a = A_1.a;
				}
				if (A_1.d != TriState.Empty)
				{
					explorerBarFormatStyle.d = A_1.d;
				}
				if (A_1.c != TriState.Empty)
				{
					explorerBarFormatStyle.c = A_1.c;
				}
				if (explorerBarFormatStyle.a != null)
				{
					explorerBarFormatStyle.a();
				}
			}
			return explorerBarFormatStyle;
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00010F67 File Offset: 0x0000F167
		// (set) Token: 0x0600021B RID: 539 RVA: 0x00010F6F File Offset: 0x0000F16F
		[Description("Gets or sets a value specifying the level of alpha (transparency).")]
		[DefaultValue(-1)]
		public int Alpha
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < -1 || value > 255)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600021C RID: 540 RVA: 0x00010F99 File Offset: 0x0000F199
		// (set) Token: 0x0600021D RID: 541 RVA: 0x00010FB5 File Offset: 0x0000F1B5
		[Description("The background color for this ExplorerBarFormatStyle.")]
		public Color BackColor
		{
			get
			{
				if (this.a.IsEmpty)
				{
					return this.f;
				}
				return this.a;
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

		// Token: 0x0600021E RID: 542 RVA: 0x00010FD2 File Offset: 0x0000F1D2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColor()
		{
			this.BackColor = Color.Empty;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00010FDF File Offset: 0x0000F1DF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00010FEF File Offset: 0x0000F1EF
		internal PredefinedStyle a()
		{
			return this.a;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00010FF7 File Offset: 0x0000F1F7
		internal void a(PredefinedStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00011000 File Offset: 0x0000F200
		private BackgroundThemeStyle a()
		{
			switch (this.a)
			{
			case PredefinedStyle.GroupHeader:
				return BackgroundThemeStyle.GroupHeader;
			case PredefinedStyle.GroupBackground:
				return BackgroundThemeStyle.Items;
			case PredefinedStyle.SpecialGroupHeader:
				return BackgroundThemeStyle.SpecialGroupHeader;
			default:
				return BackgroundThemeStyle.Empty;
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00011034 File Offset: 0x0000F234
		private ForegroundThemeStyle a()
		{
			switch (this.a)
			{
			case PredefinedStyle.GroupHeader:
				return ForegroundThemeStyle.GroupHeader;
			case PredefinedStyle.GroupBackground:
				return ForegroundThemeStyle.Item;
			case PredefinedStyle.SpecialGroupHeader:
				return ForegroundThemeStyle.SpecialGroupHeader;
			default:
				return ForegroundThemeStyle.Empty;
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00011065 File Offset: 0x0000F265
		private Color a()
		{
			return this.e;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0001106D File Offset: 0x0000F26D
		private void a(Color A_1)
		{
			this.e = A_1;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00011076 File Offset: 0x0000F276
		private BackgroundGradientMode a()
		{
			return this.b;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0001107E File Offset: 0x0000F27E
		private void a(BackgroundGradientMode A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00011087 File Offset: 0x0000F287
		private Color b()
		{
			return this.f;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0001108F File Offset: 0x0000F28F
		private void b(Color A_1)
		{
			this.f = A_1;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00011098 File Offset: 0x0000F298
		private TriState a()
		{
			if (this.a == PredefinedStyle.GroupHeader || this.a == PredefinedStyle.SpecialGroupHeader)
			{
				return TriState.True;
			}
			return TriState.Empty;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000110AF File Offset: 0x0000F2AF
		private Color c()
		{
			return this.d;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x000110B7 File Offset: 0x0000F2B7
		private void c(Color A_1)
		{
			this.d = A_1;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600022D RID: 557 RVA: 0x000110C0 File Offset: 0x0000F2C0
		// (set) Token: 0x0600022E RID: 558 RVA: 0x000110C8 File Offset: 0x0000F2C8
		[Description("Specifies the level of alpha (transparency) to use in the background.")]
		[DefaultValue(AlphaMode.Empty)]
		public AlphaMode BackColorAlphaMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600022F RID: 559 RVA: 0x000110FD File Offset: 0x0000F2FD
		// (set) Token: 0x06000230 RID: 560 RVA: 0x00011119 File Offset: 0x0000F319
		[Description("The foreground color for this ExplorerBarFormatStyle.")]
		public Color ForeColor
		{
			get
			{
				if (this.b.IsEmpty)
				{
					return this.d;
				}
				return this.b;
			}
			set
			{
				if (value != this.b)
				{
					this.b = value;
					this.b();
				}
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00011136 File Offset: 0x0000F336
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetForeColor()
		{
			this.ForeColor = Color.Empty;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00011143 File Offset: 0x0000F343
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000233 RID: 563 RVA: 0x00011153 File Offset: 0x0000F353
		// (set) Token: 0x06000234 RID: 564 RVA: 0x0001115B File Offset: 0x0000F35B
		[DefaultValue(AlphaMode.Empty)]
		[Description("Specifies the level of alpha (transparency) to use in the foreground.")]
		public AlphaMode ForeColorAlphaMode
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value != this.b)
				{
					this.b = value;
					this.b();
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00011173 File Offset: 0x0000F373
		// (set) Token: 0x06000236 RID: 566 RVA: 0x0001117B File Offset: 0x0000F37B
		[Description("The Font object used by this ExplorerBarFormatStyle.")]
		[DefaultValue(null)]
		public Font Font
		{
			get
			{
				return this.a;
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

		// Token: 0x06000237 RID: 567 RVA: 0x00011194 File Offset: 0x0000F394
		internal Font a(Font A_1)
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a == TriState.Empty && this.b == TriState.Empty && this.a == global::a.a("") && this.a == 0f && this.d == TriState.Empty && this.c == TriState.Empty)
			{
				return A_1;
			}
			Font result;
			try
			{
				this.a = (Font)A_1.Clone();
				this.a();
				result = this.a;
			}
			catch
			{
				this.a = null;
				result = A_1;
			}
			return result;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00011234 File Offset: 0x0000F434
		private void a()
		{
			if (this.a != null)
			{
				string name = this.a.Name;
				float sizeInPoints = this.a.SizeInPoints;
				FontStyle fontStyle = FontStyle.Regular;
				if (this.a != null && this.a.Length > 0)
				{
					name = this.a;
				}
				if (this.a > 0f)
				{
					sizeInPoints = this.a;
				}
				bool flag;
				if (this.a == TriState.Empty)
				{
					flag = this.a.Bold;
				}
				else
				{
					flag = (this.a != TriState.False);
				}
				bool flag2;
				if (this.b == TriState.Empty)
				{
					flag2 = this.a.Italic;
				}
				else
				{
					flag2 = (this.b != TriState.False);
				}
				bool flag3;
				if (this.d == TriState.Empty)
				{
					flag3 = this.a.Strikeout;
				}
				else
				{
					flag3 = (this.d != TriState.False);
				}
				bool flag4;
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
				this.a.Dispose();
				this.a = null;
				this.a = new Font(name, sizeInPoints, fontStyle);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000239 RID: 569 RVA: 0x00011379 File Offset: 0x0000F579
		// (set) Token: 0x0600023A RID: 570 RVA: 0x00011384 File Offset: 0x0000F584
		[Description("Indicates whether the Font object of this ExplorerBarFormatStyle is bold.")]
		public TriState FontBold
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TriState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.a != null)
					{
						this.a();
					}
					this.b();
				}
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x000113D2 File Offset: 0x0000F5D2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFontBold()
		{
			return this.a != this.a();
		}

		// Token: 0x0600023C RID: 572 RVA: 0x000113E5 File Offset: 0x0000F5E5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFontBold()
		{
			this.FontBold = this.a();
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600023D RID: 573 RVA: 0x000113F3 File Offset: 0x0000F5F3
		// (set) Token: 0x0600023E RID: 574 RVA: 0x000113FC File Offset: 0x0000F5FC
		[Description("Indicates whether the Font object of this ExplorerBarFormatStyle is italic.")]
		[DefaultValue(TriState.Empty)]
		public TriState FontItalic
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TriState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					if (this.a != null)
					{
						this.a();
					}
					this.b();
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0001144A File Offset: 0x0000F64A
		// (set) Token: 0x06000240 RID: 576 RVA: 0x00011454 File Offset: 0x0000F654
		[Description("Indicates whether the Font object of this ExplorerBarFormatStyle is underlined.")]
		[DefaultValue(TriState.Empty)]
		public TriState FontUnderline
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TriState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.c)
				{
					this.c = value;
					if (this.a != null)
					{
						this.a();
					}
					this.b();
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000241 RID: 577 RVA: 0x000114A2 File Offset: 0x0000F6A2
		// (set) Token: 0x06000242 RID: 578 RVA: 0x000114AC File Offset: 0x0000F6AC
		[Description("Indicates whether the Font object of this ExplorerBarFormatStyle specifies a horizontal line through the font.")]
		[DefaultValue(TriState.Empty)]
		public TriState FontStrikeout
		{
			get
			{
				return this.d;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TriState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.d)
				{
					this.d = value;
					if (this.a != null)
					{
						this.a();
					}
					this.b();
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000243 RID: 579 RVA: 0x000114FA File Offset: 0x0000F6FA
		// (set) Token: 0x06000244 RID: 580 RVA: 0x00011502 File Offset: 0x0000F702
		[DefaultValue("")]
		[Description("The face name of the font used by the ExplorerBarFormatSrtyle class.")]
		public string FontName
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					if (!Enum.IsDefined(typeof(TriState), value))
					{
						throw new InvalidEnumArgumentException();
					}
					this.b();
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000245 RID: 581 RVA: 0x00011537 File Offset: 0x0000F737
		// (set) Token: 0x06000246 RID: 582 RVA: 0x0001153F File Offset: 0x0000F73F
		[DefaultValue(0f)]
		[Description("The size of the Font object used by this ExplorerBarFormatStyle object.")]
		public float FontSize
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 0f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00011565 File Offset: 0x0000F765
		private void b()
		{
			if (this.ExplorerBar != null && this.a)
			{
				this.ExplorerBar.m();
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00011582 File Offset: 0x0000F782
		private void c()
		{
			if (this.ExplorerBar != null && this.a)
			{
				this.ExplorerBar.Invalidate();
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x000115A0 File Offset: 0x0000F7A0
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
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00011618 File Offset: 0x0000F818
		internal Brush a(Rectangle A_1)
		{
			Brush result;
			if (this.b() && A_1.Width > 0 && A_1.Height > 0)
			{
				A_1.X--;
				A_1.Width++;
				Color a_ = this.a(this.d(), this.BackColor, this.b(), this.a, this.a);
				Color a_2 = this.a(this.d(), this.BackColorGradient, this.a(), this.a, this.c);
				result = JNSE.a(a_, a_2, A_1, this.BackgroundGradientMode);
			}
			else if (this.b() != 0f && !this.BackColor.IsEmpty)
			{
				result = new SolidBrush(this.a(this.BackColor, this.d(), this.b(), this.a, this.a));
			}
			else
			{
				if (this.BackColor.IsEmpty)
				{
					return null;
				}
				result = new SolidBrush(Color.FromArgb(this.a(this.a, this.a), this.BackColor));
			}
			return result;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00011742 File Offset: 0x0000F942
		internal Brush b(Rectangle A_1)
		{
			if (this.a == null || this.b())
			{
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				return this.a(A_1);
			}
			return this.a;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0001177C File Offset: 0x0000F97C
		internal int a(int A_1, AlphaMode A_2)
		{
			if (A_2 == AlphaMode.UseAlpha)
			{
				if (A_1 == -1)
				{
					return 255;
				}
				return A_1;
			}
			else
			{
				if (A_2 == AlphaMode.Transparent)
				{
					return 0;
				}
				return 255;
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00011799 File Offset: 0x0000F999
		internal Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.BackColor);
			}
			return this.a;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x000117BC File Offset: 0x0000F9BC
		private Color a(Color A_1, Color A_2, float A_3, int A_4, AlphaMode A_5)
		{
			if (A_1 == Color.Empty)
			{
				return A_2;
			}
			if (A_2 == Color.Empty)
			{
				return A_1;
			}
			float num = (float)A_1.R * A_3 + (float)A_2.R * (1f - A_3);
			int num2 = (int)Math.Round((double)num, 0);
			float num3 = (float)A_1.G * A_3 + (float)A_2.G * (1f - A_3);
			int num4 = (int)Math.Round((double)num3, 0);
			float num5 = (float)A_1.B * A_3 + (float)A_2.B * (1f - A_3);
			int num6 = (int)Math.Round((double)num5, 0);
			if (num2 > 255)
			{
				num2 = 255;
			}
			if (num4 > 255)
			{
				num4 = 255;
			}
			if (num6 > 255)
			{
				num6 = 255;
			}
			if (A_5 == AlphaMode.Empty)
			{
				A_5 = AlphaMode.Opaque;
			}
			switch (A_5)
			{
			case AlphaMode.Transparent:
				return Color.Transparent;
			case AlphaMode.UseAlpha:
				if (this.a == -1 || this.a > 255)
				{
					this.a = 255;
				}
				return Color.FromArgb(this.a, num2, num4, num6);
			default:
				return Color.FromArgb(num2, num4, num6);
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000118E6 File Offset: 0x0000FAE6
		internal bool b()
		{
			return this.BackgroundGradientMode != BackgroundGradientMode.Empty && this.BackgroundGradientMode != BackgroundGradientMode.Solid;
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000250 RID: 592 RVA: 0x000118FE File Offset: 0x0000FAFE
		// (set) Token: 0x06000251 RID: 593 RVA: 0x0001191A File Offset: 0x0000FB1A
		[Description("Specifies the background color used in a linear gradient pathern.")]
		public Color BackColorGradient
		{
			get
			{
				if (this.c.IsEmpty)
				{
					return this.a();
				}
				return this.c;
			}
			set
			{
				if (value != this.c)
				{
					this.c = value;
					this.b();
				}
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00011937 File Offset: 0x0000FB37
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorGradient()
		{
			this.BackColorGradient = Color.Empty;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00011944 File Offset: 0x0000FB44
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorGradient()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000254 RID: 596 RVA: 0x00011954 File Offset: 0x0000FB54
		// (set) Token: 0x06000255 RID: 597 RVA: 0x0001195C File Offset: 0x0000FB5C
		[Description("Specifies the level of alpha (transparency) to use in the background of the second color in a linear gradient pattern.")]
		[DefaultValue(AlphaMode.Empty)]
		public AlphaMode BackColorGradientAlphaMode
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.c)
				{
					this.c = value;
					this.b();
				}
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00011991 File Offset: 0x0000FB91
		// (set) Token: 0x06000257 RID: 599 RVA: 0x00011999 File Offset: 0x0000FB99
		[Description("Indicates the percentage of the BlendColor to blend with the BackColorGradient.")]
		[DefaultValue(-1f)]
		public float BlendGradient
		{
			get
			{
				return this.b;
			}
			set
			{
				if ((value < 0f || value > 1f) && value != -1f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.b();
				}
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x000119CF File Offset: 0x0000FBCF
		internal float a()
		{
			if (this.b != -1f)
			{
				return this.b;
			}
			if (this.ExplorerBar != null)
			{
				return this.ExplorerBar.DefaultBlend;
			}
			return 0f;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x000119FE File Offset: 0x0000FBFE
		internal Brush a()
		{
			if (this.b == null)
			{
				this.b = JNSE.a(this.ForeColor, this.a, this.b);
			}
			return this.b;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00011A2C File Offset: 0x0000FC2C
		internal Brush a(Color A_1)
		{
			if (this.ForeColor.IsEmpty)
			{
				return JNSE.a(A_1, this.a, this.b);
			}
			return JNSE.a(this.ForeColor, this.a, this.b);
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600025B RID: 603 RVA: 0x00011A73 File Offset: 0x0000FC73
		// (set) Token: 0x0600025C RID: 604 RVA: 0x00011A7B File Offset: 0x0000FC7B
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
				if ((value < 0f || value > 1f) && value != -1f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.c)
				{
					this.c = value;
					this.b();
				}
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00011AB1 File Offset: 0x0000FCB1
		// (set) Token: 0x0600025E RID: 606 RVA: 0x00011AB9 File Offset: 0x0000FCB9
		[Description("Determines which predefined foreground is used to draw an area when using themes.")]
		public ForegroundThemeStyle ForegroundThemeStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00011AD1 File Offset: 0x0000FCD1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForegroundThemeStyle()
		{
			return !this.a().Equals(this.a);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00011AF1 File Offset: 0x0000FCF1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetForegroundThemeStyle()
		{
			this.a = this.a();
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00011AFF File Offset: 0x0000FCFF
		// (set) Token: 0x06000262 RID: 610 RVA: 0x00011B07 File Offset: 0x0000FD07
		[Description("Determines which predefined background is used to draw an area when using themes.")]
		public BackgroundThemeStyle BackgroundThemeStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00011B1F File Offset: 0x0000FD1F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackgroundThemeStyle()
		{
			return !this.a().Equals(this.a);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00011B3F File Offset: 0x0000FD3F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackgroundThemeStyle()
		{
			this.a = this.a();
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00011B4D File Offset: 0x0000FD4D
		internal float b()
		{
			if (this.c != -1f)
			{
				return this.c;
			}
			if (this.ExplorerBar != null)
			{
				return this.ExplorerBar.DefaultBlend;
			}
			return 0f;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00011B7C File Offset: 0x0000FD7C
		// (set) Token: 0x06000267 RID: 615 RVA: 0x00011B93 File Offset: 0x0000FD93
		[Description("Specifies if a linear gradient will be applied and its direction.")]
		public BackgroundGradientMode BackgroundGradientMode
		{
			get
			{
				if (this.a == BackgroundGradientMode.Empty)
				{
					return this.b;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00011BAB File Offset: 0x0000FDAB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackgroundGradientMode()
		{
			return this.a != BackgroundGradientMode.Empty;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00011BB9 File Offset: 0x0000FDB9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackgroundGradientMode()
		{
			this.BackgroundGradientMode = BackgroundGradientMode.Empty;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00011BC2 File Offset: 0x0000FDC2
		internal Color d()
		{
			if (this.ExplorerBar != null)
			{
				return this.ExplorerBar.BlendColor;
			}
			return SystemColors.Window;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00011BDD File Offset: 0x0000FDDD
		internal VisualStyle a()
		{
			return this.a;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00011BE5 File Offset: 0x0000FDE5
		internal void a(VisualStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00011BF0 File Offset: 0x0000FDF0
		internal void a(JNSP A_1)
		{
			this.f = Color.Empty;
			this.e = Color.Empty;
			this.b = BackgroundGradientMode.Empty;
			this.d = Color.Empty;
			this.c = TriState.Empty;
			switch (this.a)
			{
			case PredefinedStyle.GroupHeader:
				this.f = A_1.e;
				this.e = A_1.f;
				this.b = A_1.a;
				this.d = A_1.g;
				break;
			case PredefinedStyle.GroupBackground:
				this.f = A_1.c;
				this.e = A_1.d;
				this.b = A_1.d;
				this.d = A_1.b;
				break;
			case PredefinedStyle.SpecialGroupHeader:
				this.f = A_1.h;
				this.e = A_1.i;
				this.b = A_1.b;
				this.d = A_1.j;
				break;
			case PredefinedStyle.ControlBackground:
				this.f = A_1.k;
				this.e = A_1.l;
				this.b = A_1.c;
				break;
			case PredefinedStyle.Hot:
				this.f = A_1.m;
				this.b = A_1.e;
				return;
			case PredefinedStyle.Selected:
				this.f = A_1.o;
				this.b = A_1.e;
				return;
			case PredefinedStyle.Pressed:
				this.f = A_1.n;
				this.b = A_1.e;
				return;
			case PredefinedStyle.Disabled:
				this.d = A_1.p;
				break;
			}
			if (this.d.IsEmpty && this.ExplorerBar != null)
			{
				this.d = this.ExplorerBar.ForeColor;
			}
			this.c();
		}

		// Token: 0x040000BE RID: 190
		public const int AlphaEmpty = -1;

		// Token: 0x040000BF RID: 191
		internal JNSA a;

		// Token: 0x040000C0 RID: 192
		private int a = -1;

		// Token: 0x040000C1 RID: 193
		private Color a;

		// Token: 0x040000C2 RID: 194
		private PredefinedStyle a;

		// Token: 0x040000C3 RID: 195
		private AlphaMode a;

		// Token: 0x040000C4 RID: 196
		internal Color b;

		// Token: 0x040000C5 RID: 197
		private AlphaMode b;

		// Token: 0x040000C6 RID: 198
		private Font a;

		// Token: 0x040000C7 RID: 199
		private TriState a;

		// Token: 0x040000C8 RID: 200
		private TriState b;

		// Token: 0x040000C9 RID: 201
		internal TriState c;

		// Token: 0x040000CA RID: 202
		private TriState d;

		// Token: 0x040000CB RID: 203
		private string a;

		// Token: 0x040000CC RID: 204
		private float a;

		// Token: 0x040000CD RID: 205
		private bool a = true;

		// Token: 0x040000CE RID: 206
		private Brush a;

		// Token: 0x040000CF RID: 207
		private Pen a;

		// Token: 0x040000D0 RID: 208
		private Color c;

		// Token: 0x040000D1 RID: 209
		private AlphaMode c;

		// Token: 0x040000D2 RID: 210
		private float b = -1f;

		// Token: 0x040000D3 RID: 211
		private Brush b;

		// Token: 0x040000D4 RID: 212
		private float c = -1f;

		// Token: 0x040000D5 RID: 213
		private ForegroundThemeStyle a;

		// Token: 0x040000D6 RID: 214
		private BackgroundThemeStyle a;

		// Token: 0x040000D7 RID: 215
		private BackgroundGradientMode a;

		// Token: 0x040000D8 RID: 216
		private VisualStyle a;

		// Token: 0x040000D9 RID: 217
		internal Color d = Color.Empty;

		// Token: 0x040000DA RID: 218
		private Color e = Color.Empty;

		// Token: 0x040000DB RID: 219
		private Color f = Color.Empty;

		// Token: 0x040000DC RID: 220
		private BackgroundGradientMode b;
	}
}
