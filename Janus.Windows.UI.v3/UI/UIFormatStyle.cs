using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI
{
	// Token: 0x02000033 RID: 51
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class UIFormatStyle : IJanusXmlLayoutsSupport
	{
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x00033D61 File Offset: 0x00031F61
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x00033D64 File Offset: 0x00031F64
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x00033D67 File Offset: 0x00031F67
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00033D6C File Offset: 0x00031F6C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓙᓑᓊ"), typeof(int), -1);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (BackgroundImageDrawMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), typeof(BackgroundImageDrawMode), BackgroundImageDrawMode.Empty);
			this.a = (Font)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝ"), typeof(Font), null);
			if (this.a != null)
			{
				this.b = true;
			}
			this.a = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒫᓘᓕᓍ"), typeof(TriState), TriState.Empty);
			this.b = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒲᓝᓊᓕᓒᓌ"), typeof(TriState), TriState.Empty);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒷᓊᓖᓎ"), typeof(string), string.Empty);
			this.b = (float)((int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒼᓒᓣᓎ"), typeof(int), 0));
			this.d = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒼᓝᓛᓒᓔᓎᓘᓞᓝ"), typeof(TriState), TriState.Empty);
			this.c = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒾᓗᓍᓎᓛᓕᓒᓗᓎ"), typeof(TriState), TriState.Empty);
			this.c = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.b = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.c = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓕᓎᓗᓍ"), typeof(float), -1f);
			this.d = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓕᓎᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝ"), typeof(float), -1f);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝ"), typeof(Color), Color.Empty);
			this.a = (BackgroundGradientMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝᒶᓘᓍᓎ"), typeof(BackgroundGradientMode), BackgroundGradientMode.Empty);
			this.a = this.b();
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x000340A4 File Offset: 0x000322A4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒪᓕᓙᓑᓊ"), this.a);
			}
			if (this.a != Color.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), this.a);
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
			if (this.a != null && this.b)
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
			if (this.a != string.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒷᓊᓖᓎ"), this.a);
			}
			if (this.b != 0f)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒼᓒᓣᓎ"), this.b);
			}
			if (this.d != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒼᓝᓛᓒᓔᓎᓘᓞᓝ"), this.d);
			}
			if (this.c != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒾᓗᓍᓎᓛᓕᓒᓗᓎ"), this.c);
			}
			if (this.c != Color.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), this.c);
			}
			if (this.b != AlphaMode.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.b);
			}
			if (this.c != -1f)
			{
				info.AddValue(global::a.a("ᒫᓕᓎᓗᓍ"), this.c);
			}
			if (this.d != -1f)
			{
				info.AddValue(global::a.a("ᒫᓕᓎᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝ"), this.d);
			}
			if (this.b != Color.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝ"), this.b);
			}
			if (this.a != BackgroundGradientMode.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝᒶᓘᓍᓎ"), this.a);
			}
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00034358 File Offset: 0x00032558
		public UIFormatStyle()
		{
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x00034398 File Offset: 0x00032598
		internal UIFormatStyle(IFormatStyleOwner owner)
		{
			this.a = owner;
			this.Reset();
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x000343F0 File Offset: 0x000325F0
		internal object a()
		{
			return this.a;
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x000343F8 File Offset: 0x000325F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = -1;
			this.a = Color.Empty;
			this.a = AlphaMode.Empty;
			this.a = null;
			this.a = BackgroundImageDrawMode.Empty;
			this.a = null;
			this.a = TriState.Empty;
			this.b = TriState.Empty;
			this.a = global::a.a("");
			this.b = 0f;
			this.d = TriState.Empty;
			this.c = TriState.Empty;
			this.c = Color.Empty;
			this.b = AlphaMode.Empty;
			this.a = 1f;
			this.c = -1f;
			this.d = -1f;
			this.b = Color.Empty;
			this.a = BackgroundGradientMode.Empty;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x000344AF File Offset: 0x000326AF
		internal bool a()
		{
			return this.a;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x000344B8 File Offset: 0x000326B8
		internal bool b()
		{
			return this.a == -1 && this.BackColor.IsEmpty && this.a == AlphaMode.Empty && this.a == null && this.a == BackgroundImageDrawMode.Empty && this.a == null && this.FontBold == TriState.Empty && this.b == TriState.Empty && !(this.a != global::a.a("")) && this.b == 0f && this.d == TriState.Empty && this.c == TriState.Empty && this.ForeColor.IsEmpty && this.b == AlphaMode.Empty && this.Blend == -1f && this.BlendGradient == -1f && this.BackColorGradient.IsEmpty && this.BackgroundGradientMode == BackgroundGradientMode.Empty;
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x000345B4 File Offset: 0x000327B4
		internal UIFormatStyle(UIFormatStyle formatStyle)
		{
			this.a = formatStyle.Alpha;
			this.a = formatStyle.BackColor;
			this.a = formatStyle.BackColorAlphaMode;
			this.a = formatStyle.a;
			this.a = formatStyle.a;
			if (formatStyle.a != null)
			{
				this.a = (Font)formatStyle.a.Clone();
				this.a = TriState.Empty;
				this.b = TriState.Empty;
				this.b = 0f;
				this.a = global::a.a("");
				this.d = TriState.Empty;
				this.c = TriState.Empty;
				this.b = true;
			}
			else
			{
				this.a = null;
				this.a = formatStyle.FontBold;
				this.b = formatStyle.b;
				this.a = formatStyle.a;
				this.b = formatStyle.b;
				this.d = formatStyle.d;
				this.c = formatStyle.c;
			}
			this.c = formatStyle.ForeColor;
			this.b = formatStyle.b;
			this.a = formatStyle.a;
			this.c = formatStyle.Blend;
			this.d = formatStyle.BlendGradient;
			this.b = formatStyle.BackColorGradient;
			this.a = formatStyle.BackgroundGradientMode;
			this.a = formatStyle.a;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00034748 File Offset: 0x00032948
		internal float a()
		{
			return this.a;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00034750 File Offset: 0x00032950
		internal void a(float A_1)
		{
			if (A_1 < 0f || A_1 > 1f)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.a = A_1;
			if (this.a != null)
			{
				this.a(this.a);
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00034784 File Offset: 0x00032984
		internal UIFormatStyle a(UIFormatStyle A_1, bool A_2)
		{
			if (A_1 == null || A_1.a())
			{
				return this;
			}
			UIFormatStyle uiformatStyle = new UIFormatStyle(this);
			if (A_1.a != 1f)
			{
				uiformatStyle.a = A_1.a;
			}
			if (!A_2)
			{
				if (A_1.Alpha != -1)
				{
					uiformatStyle.a = A_1.Alpha;
				}
				if (!A_1.BackColor.IsEmpty)
				{
					uiformatStyle.a = A_1.BackColor;
				}
				if (A_1.BackColorAlphaMode != AlphaMode.Empty)
				{
					uiformatStyle.a = A_1.BackColorAlphaMode;
				}
				if (A_1.a != null)
				{
					uiformatStyle.a = A_1.a;
				}
				if (A_1.a != BackgroundImageDrawMode.Empty)
				{
					uiformatStyle.a = A_1.a;
				}
				if (A_1.Blend != -1f)
				{
					uiformatStyle.c = A_1.Blend;
				}
				if (A_1.BlendGradient != -1f)
				{
					uiformatStyle.d = A_1.BlendGradient;
				}
				if (A_1.BackColorGradient != Color.Empty)
				{
					uiformatStyle.b = A_1.BackColorGradient;
				}
				if (A_1.BackgroundGradientMode != BackgroundGradientMode.Empty)
				{
					uiformatStyle.a = A_1.BackgroundGradientMode;
				}
			}
			if (!A_1.ForeColor.IsEmpty)
			{
				uiformatStyle.c = A_1.ForeColor;
			}
			if (A_1.b != AlphaMode.Empty)
			{
				uiformatStyle.b = A_1.b;
			}
			if (A_1.a != null)
			{
				uiformatStyle.a = (Font)A_1.a.Clone();
				uiformatStyle.b = true;
			}
			else
			{
				if (A_1.FontBold != TriState.Empty)
				{
					uiformatStyle.a = A_1.FontBold;
				}
				if (A_1.b != TriState.Empty)
				{
					uiformatStyle.b = A_1.b;
				}
				if (A_1.a != global::a.a(""))
				{
					uiformatStyle.a = A_1.a;
				}
				if (A_1.b != 0f)
				{
					uiformatStyle.b = A_1.b;
				}
				if (A_1.d != TriState.Empty)
				{
					uiformatStyle.d = A_1.d;
				}
				if (A_1.c != TriState.Empty)
				{
					uiformatStyle.c = A_1.c;
				}
				if (uiformatStyle.a != null)
				{
					uiformatStyle.a();
				}
			}
			if (!A_1.a)
			{
				uiformatStyle.a = false;
			}
			return uiformatStyle;
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00034999 File Offset: 0x00032B99
		internal UIFormatStyle a(UIFormatStyle A_1)
		{
			return this.a(A_1, false);
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x000349A3 File Offset: 0x00032BA3
		// (set) Token: 0x06000A59 RID: 2649 RVA: 0x000349AB File Offset: 0x00032BAB
		[Description("Represents the alpha component that will be applied to the colors in the FormatStyle.")]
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
					this.a(value == -1);
				}
			}
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x000349D9 File Offset: 0x00032BD9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAlpha()
		{
			this.Alpha = -1;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x000349E2 File Offset: 0x00032BE2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAlpha()
		{
			return this.a != -1;
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x000349F0 File Offset: 0x00032BF0
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x000349F8 File Offset: 0x00032BF8
		[Description("Represents the background color of the UIFormatStyle.")]
		public Color BackColor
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
					this.a(value.IsEmpty);
				}
			}
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00034A1C File Offset: 0x00032C1C
		internal Color a()
		{
			if (this.b() != 0f && !this.BackColor.IsEmpty)
			{
				return this.a(this.d(), this.BackColor, this.b());
			}
			if (!this.BackColor.IsEmpty)
			{
				return this.BackColor;
			}
			return Color.Empty;
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00034A7C File Offset: 0x00032C7C
		internal Color b()
		{
			if (this.c() != 0f && !this.BackColorGradient.IsEmpty)
			{
				return this.a(this.d(), this.BackColorGradient, this.c());
			}
			if (!this.BackColorGradient.IsEmpty)
			{
				return this.BackColorGradient;
			}
			return SystemColors.Window;
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x00034ADB File Offset: 0x00032CDB
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x00034AE3 File Offset: 0x00032CE3
		[Description("Represents the background color used in a linear gradient pattern.")]
		public Color BackColorGradient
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
					this.a(value.IsEmpty);
				}
			}
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00034B07 File Offset: 0x00032D07
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorGradient()
		{
			this.BackColorGradient = Color.Empty;
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00034B14 File Offset: 0x00032D14
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorGradient()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x00034B24 File Offset: 0x00032D24
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x00034B2C File Offset: 0x00032D2C
		[Description("Specifies if a linear gradient will be applied and its direction.")]
		public BackgroundGradientMode BackgroundGradientMode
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
					this.a(value == BackgroundGradientMode.Empty);
				}
			}
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00034B48 File Offset: 0x00032D48
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackgroundGradientMode()
		{
			return this.a != BackgroundGradientMode.Empty;
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00034B56 File Offset: 0x00032D56
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackgroundGradientMode()
		{
			this.BackgroundGradientMode = BackgroundGradientMode.Empty;
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00034B5F File Offset: 0x00032D5F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColor()
		{
			this.BackColor = Color.Empty;
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00034B6C File Offset: 0x00032D6C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00034B7C File Offset: 0x00032D7C
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x00034B84 File Offset: 0x00032D84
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
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.a(value == AlphaMode.Empty);
				}
			}
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x00034BBD File Offset: 0x00032DBD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorAlphaMode()
		{
			this.BackColorAlphaMode = AlphaMode.Empty;
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00034BC6 File Offset: 0x00032DC6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorAlphaMode()
		{
			return this.a != AlphaMode.Empty;
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00034BD4 File Offset: 0x00032DD4
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x00034BDC File Offset: 0x00032DDC
		[Description("Specifies the foreground color of the UIFormatStyle.")]
		public Color ForeColor
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value != this.c)
				{
					this.c = value;
					this.a(this.c.IsEmpty);
				}
			}
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00034C04 File Offset: 0x00032E04
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetForeColor()
		{
			this.ForeColor = Color.Empty;
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00034C11 File Offset: 0x00032E11
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00034C21 File Offset: 0x00032E21
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x00034C29 File Offset: 0x00032E29
		[DefaultValue(AlphaMode.Empty)]
		[Description("Determines how Alpha should be combined with the foreground color.")]
		public AlphaMode ForeColorAlphaMode
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.a(this.b == AlphaMode.Empty);
				}
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x00034C67 File Offset: 0x00032E67
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x00034C6F File Offset: 0x00032E6F
		[Description("Represent the font used to draw a text.")]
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
					this.b = (value != null);
					this.a(!this.b);
				}
			}
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00034C9D File Offset: 0x00032E9D
		private void a(Font A_1)
		{
			if (this.a == 1f)
			{
				this.a = A_1;
				return;
			}
			this.a = new Font(A_1.FontFamily, A_1.Size * this.a);
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00034CD4 File Offset: 0x00032ED4
		internal Font a(Font A_1)
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a != TriState.Empty || this.b != TriState.Empty || this.a.Length > 0 || this.b != 0f || this.d != TriState.Empty || this.c != TriState.Empty)
			{
				this.a = (Font)A_1.Clone();
				this.a();
				return this.a;
			}
			if (this.a == 1f)
			{
				return A_1;
			}
			this.a = (Font)A_1.Clone();
			this.a();
			return this.a;
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x00034D75 File Offset: 0x00032F75
		// (set) Token: 0x06000A79 RID: 2681 RVA: 0x00034D7D File Offset: 0x00032F7D
		[DefaultValue(null)]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[Description("Represent the background image")]
		public Image BackgroundImage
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
					this.a(value == null);
				}
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x00034D99 File Offset: 0x00032F99
		// (set) Token: 0x06000A7B RID: 2683 RVA: 0x00034DA1 File Offset: 0x00032FA1
		[Description("Determines how the background image is drawn.")]
		[DefaultValue(BackgroundImageDrawMode.Empty)]
		public BackgroundImageDrawMode BackgroundImageDrawMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(BackgroundImageDrawMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.a(value == BackgroundImageDrawMode.Empty);
				}
			}
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00034DDC File Offset: 0x00032FDC
		private void a()
		{
			if (this.a != null)
			{
				string name = this.a.Name;
				float num = this.a.SizeInPoints;
				FontStyle fontStyle = FontStyle.Regular;
				if (this.a != null && this.a.Length > 0)
				{
					name = this.a;
				}
				if (this.b > 0f)
				{
					num = this.b;
				}
				bool flag;
				if (this.FontBold == TriState.Empty)
				{
					flag = this.a.Bold;
				}
				else
				{
					flag = (this.FontBold != TriState.False);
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
				if (this.a != 1f)
				{
					num *= this.a;
				}
				this.a.Dispose();
				this.a = null;
				this.a = new Font(name, num, fontStyle);
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x00034F37 File Offset: 0x00033137
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x00034F40 File Offset: 0x00033140
		[Description("Indicate whether the Font object used is bold.")]
		[DefaultValue(TriState.Empty)]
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
					this.a(value == TriState.Empty);
				}
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00034F92 File Offset: 0x00033192
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x00034F9C File Offset: 0x0003319C
		[Description("Indicates whether the Font object used is italic.")]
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
					this.a(value == TriState.Empty);
				}
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00034FEE File Offset: 0x000331EE
		// (set) Token: 0x06000A82 RID: 2690 RVA: 0x00034FF8 File Offset: 0x000331F8
		[DefaultValue(TriState.Empty)]
		[Description("Indicates whether the Font object used is underline")]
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
					this.a(this.c == TriState.Empty);
				}
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x0003504F File Offset: 0x0003324F
		// (set) Token: 0x06000A84 RID: 2692 RVA: 0x00035058 File Offset: 0x00033258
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
					this.a(value == TriState.Empty);
				}
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x000350AA File Offset: 0x000332AA
		// (set) Token: 0x06000A86 RID: 2694 RVA: 0x000350B2 File Offset: 0x000332B2
		[DefaultValue("")]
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
					this.a(this.a.Length == 0);
				}
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x000350DD File Offset: 0x000332DD
		// (set) Token: 0x06000A88 RID: 2696 RVA: 0x000350E5 File Offset: 0x000332E5
		[DefaultValue(0f)]
		public float FontSize
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value < 0f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.a(value == 0f);
				}
			}
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00035113 File Offset: 0x00033313
		private void a(bool A_1)
		{
			if (!A_1)
			{
				this.a = false;
			}
			else if (!this.a)
			{
				this.a = this.b();
			}
			if (this.a != null)
			{
				this.a.PropertyChange();
			}
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00035148 File Offset: 0x00033348
		internal void b()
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

		// Token: 0x06000A8B RID: 2699 RVA: 0x000351AB File Offset: 0x000333AB
		private bool c()
		{
			return this.BackgroundGradientMode != BackgroundGradientMode.Empty && this.BackgroundGradientMode != BackgroundGradientMode.Solid;
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x000351C4 File Offset: 0x000333C4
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
					A_1.Y--;
					A_1.Height++;
					if (A_1.Width > 0 && A_1.Height > 0)
					{
						this.a = JNSBD.a(this.a(this.d(), this.BackColor, this.b()), this.a(this.d(), this.BackColorGradient, this.c()), A_1, this.BackgroundGradientMode, this.Alpha, this.BackColorAlphaMode);
					}
				}
				else if (this.b() != 0f && !this.BackColor.IsEmpty)
				{
					this.a = JNSBD.a(this.a(this.d(), this.BackColor, this.b()), this.Alpha, this.BackColorAlphaMode);
				}
				else
				{
					this.a = JNSBD.a(this.BackColor, this.Alpha, this.BackColorAlphaMode);
				}
			}
			return this.a;
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00035320 File Offset: 0x00033520
		internal Color a(Color A_1, Color A_2, float A_3)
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
			return Color.FromArgb(num2, num4, num6);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x000353F8 File Offset: 0x000335F8
		internal Color c()
		{
			if (this.ForeColorAlphaMode == AlphaMode.Transparent)
			{
				return Color.Empty;
			}
			if (this.ForeColorAlphaMode == AlphaMode.UseAlpha)
			{
				if (this.a == -1)
				{
					this.a = 255;
				}
				return Color.FromArgb(this.a, this.ForeColor);
			}
			return this.ForeColor;
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00035449 File Offset: 0x00033649
		internal Brush a()
		{
			if (this.b == null)
			{
				this.b = JNSBD.a(this.ForeColor, this.a, this.b);
			}
			return this.b;
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00035478 File Offset: 0x00033678
		internal Color a(bool A_1, bool A_2, JanusColorScheme A_3)
		{
			Color a_ = JNSBD.a(ColorName.Control, A_3);
			Color a_2 = JNSBD.a(ColorName.Window, A_3);
			Color color = JNSBD.a(ColorName.Highlight, A_3);
			if (A_1 && A_2)
			{
				Color a_3 = JNSBD.a(color, a_2, 0.5f);
				if (JNSBD.a(a_3, this.BackColor))
				{
					return color;
				}
				return this.BackColor;
			}
			else
			{
				if (JNSBD.a(color, this.BackColor))
				{
					return this.BackColor;
				}
				if (A_2)
				{
					Color a_3 = JNSBD.a(a_, color, 0.8f);
					a_3 = JNSBD.a(a_3, a_2, 0.53f);
					if (JNSBD.a(a_3, this.BackColor))
					{
						return color;
					}
				}
				else if (A_1)
				{
					Color a_3 = JNSBD.a(a_, color, 0.1f);
					Color a_4 = JNSBD.a(a_3, a_2, 0.33f);
					float num = (float)(a_4.R + a_4.G + a_4.B) / 3f / 255f;
					if (num >= 0.85f)
					{
						float num2 = num - 0.45f;
						a_4 = JNSBD.a(JNSBD.a(a_3, Color.Black, 1f - num2), a_2, 0.33f);
					}
					if (JNSBD.a(a_4, this.BackColor))
					{
						return color;
					}
				}
				return this.BackColor;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x0003559D File Offset: 0x0003379D
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x000355A8 File Offset: 0x000337A8
		[DefaultValue(-1f)]
		[Description("Indicates the percentage of the Window color to blend with the BackColor.")]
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
					this.a(this.c == -1f);
				}
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x000355F6 File Offset: 0x000337F6
		// (set) Token: 0x06000A94 RID: 2708 RVA: 0x000355FE File Offset: 0x000337FE
		[DefaultValue(-1f)]
		[Description("Indicates the percentage of the Window color to blend with the BackColorGradient.")]
		public float BlendGradient
		{
			get
			{
				return this.d;
			}
			set
			{
				if ((value < 0f || value > 1f) && value != -1f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.d)
				{
					this.d = value;
					this.a(value == -1f);
				}
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0003563C File Offset: 0x0003383C
		internal float b()
		{
			if (this.Blend == -1f)
			{
				return 0f;
			}
			return this.Blend;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00035657 File Offset: 0x00033857
		internal float c()
		{
			if (this.BlendGradient == -1f)
			{
				return 0f;
			}
			return this.BlendGradient;
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00035672 File Offset: 0x00033872
		internal Color d()
		{
			return SystemColors.Window;
		}

		// Token: 0x040002E0 RID: 736
		internal IFormatStyleOwner a;

		// Token: 0x040002E1 RID: 737
		private bool a = true;

		// Token: 0x040002E2 RID: 738
		private float a = 1f;

		// Token: 0x040002E3 RID: 739
		private int a;

		// Token: 0x040002E4 RID: 740
		private Color a;

		// Token: 0x040002E5 RID: 741
		private Color b;

		// Token: 0x040002E6 RID: 742
		private BackgroundGradientMode a;

		// Token: 0x040002E7 RID: 743
		private AlphaMode a;

		// Token: 0x040002E8 RID: 744
		private Color c;

		// Token: 0x040002E9 RID: 745
		private AlphaMode b;

		// Token: 0x040002EA RID: 746
		private bool b;

		// Token: 0x040002EB RID: 747
		private Font a;

		// Token: 0x040002EC RID: 748
		private Image a;

		// Token: 0x040002ED RID: 749
		private BackgroundImageDrawMode a;

		// Token: 0x040002EE RID: 750
		private TriState a;

		// Token: 0x040002EF RID: 751
		private TriState b;

		// Token: 0x040002F0 RID: 752
		private TriState c;

		// Token: 0x040002F1 RID: 753
		private TriState d;

		// Token: 0x040002F2 RID: 754
		private string a = global::a.a("");

		// Token: 0x040002F3 RID: 755
		private float b;

		// Token: 0x040002F4 RID: 756
		private Brush a;

		// Token: 0x040002F5 RID: 757
		private Brush b;

		// Token: 0x040002F6 RID: 758
		private float c = -1f;

		// Token: 0x040002F7 RID: 759
		private float d = -1f;
	}
}
