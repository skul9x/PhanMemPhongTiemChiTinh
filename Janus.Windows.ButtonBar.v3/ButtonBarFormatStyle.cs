using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000024 RID: 36
	[Localizable(true)]
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class ButtonBarFormatStyle : IJanusXmlLayoutsSupport
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00018963 File Offset: 0x00016B63
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00018966 File Offset: 0x00016B66
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00018969 File Offset: 0x00016B69
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0001896C File Offset: 0x00016B6C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (PredefinedStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒼᓝᓢᓕᓎ"), typeof(PredefinedStyle), PredefinedStyle.None);
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓙᓑᓊ"), typeof(int), -1);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.c = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝ"), typeof(Color), this.c);
			this.b = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.a = (BackgroundGradientMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝᒶᓘᓍᓎ"), typeof(BackgroundGradientMode), BackgroundGradientMode.Empty);
			this.b = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓕᓎᓗᓍ"), typeof(float), -1f);
			this.c = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓕᓎᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝ"), typeof(float), -1f);
			this.a = (Font)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝ"), typeof(Font), null);
			this.a = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒫᓘᓕᓍ"), typeof(TriState), TriState.Empty);
			this.b = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒲᓝᓊᓕᓒᓌ"), typeof(TriState), TriState.Empty);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
			this.a = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒫᓘᓕᓍ"), typeof(float), 0f);
			this.d = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒼᓝᓛᓒᓔᓎᓘᓞᓝ"), typeof(TriState), TriState.Empty);
			this.c = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒾᓗᓍᓎᓛᓕᓒᓗᓎ"), typeof(TriState), TriState.Empty);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.c = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(Color), AlphaMode.Empty);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00018C98 File Offset: 0x00016E98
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
			if (this.a != Color.Empty)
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
			if (this.b != AlphaMode.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.b);
			}
			if (this.a != BackgroundGradientMode.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝᒶᓘᓍᓎ"), this.a);
			}
			if (this.b != -1f)
			{
				info.AddValue(global::a.a("ᒫᓕᓎᓗᓍ"), this.b);
			}
			if (this.BlendGradient != -1f)
			{
				info.AddValue(global::a.a("ᒫᓕᓎᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝ"), this.c);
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
			if (this.b != Color.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), this.b);
			}
			if (this.c != AlphaMode.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.c);
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00018F50 File Offset: 0x00017150
		internal ButtonBarFormatStyle(JNSG owner, PredefinedStyle predefinedStyle)
		{
			this.a = owner;
			this.a = predefinedStyle;
			this.Reset();
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00018FDD File Offset: 0x000171DD
		internal ButtonBarFormatStyle(JNSG owner) : this(owner, PredefinedStyle.None)
		{
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00018FE7 File Offset: 0x000171E7
		internal ButtonBarFormatStyle() : this(PredefinedStyle.None)
		{
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00018FF0 File Offset: 0x000171F0
		internal ButtonBarFormatStyle(PredefinedStyle predefinedStyle)
		{
			this.a = predefinedStyle;
			this.Reset();
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00019076 File Offset: 0x00017276
		[Browsable(false)]
		public ButtonBar ButtonBar
		{
			get
			{
				if (this.a == null)
				{
					return null;
				}
				return this.a.ButtonBar;
			}
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0001908D File Offset: 0x0001728D
		internal PredefinedStyle a()
		{
			return this.a;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00019095 File Offset: 0x00017295
		internal void a(PredefinedStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x000190A0 File Offset: 0x000172A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = Color.Empty;
			this.a = BackgroundGradientMode.Empty;
			this.c = Color.Empty;
			this.c = -1f;
			this.b = AlphaMode.Empty;
			this.a = AlphaMode.Empty;
			this.a = null;
			this.a = TriState.Empty;
			this.b = TriState.Empty;
			this.a = global::a.a("");
			this.a = 0f;
			this.d = TriState.Empty;
			this.c = TriState.Empty;
			this.b = Color.Empty;
			this.c = AlphaMode.Empty;
			this.b = -1f;
			this.a = -1;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.b = BackgroundGradientMode.Empty;
			this.d = -1f;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0001916D File Offset: 0x0001736D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return !this.a();
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00019178 File Offset: 0x00017378
		internal bool a()
		{
			return this.a == -1 && !(this.BackColor != Color.Empty) && !(this.BackColorGradient != Color.Empty) && this.b == AlphaMode.Empty && this.BackgroundGradientMode == BackgroundGradientMode.Empty && this.c == -1f && this.a == AlphaMode.Empty && this.a == null && this.a == TriState.Empty && this.b == TriState.Empty && !(this.a != global::a.a("")) && this.a == 0f && this.d == TriState.Empty && this.c == TriState.Empty && !(this.b != Color.Empty) && this.c == AlphaMode.Empty && this.Blend == -1f;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00019270 File Offset: 0x00017470
		public ButtonBarFormatStyle(ButtonBarFormatStyle baseStyle)
		{
			this.a = baseStyle.a;
			this.a = baseStyle.BackColor;
			this.a = baseStyle.a;
			this.c = baseStyle.BackColorGradient;
			this.b = baseStyle.b;
			this.a = baseStyle.BackgroundGradientMode;
			this.c = baseStyle.c;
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
			this.b = baseStyle.ForeColor;
			this.c = baseStyle.c;
			this.b = baseStyle.Blend;
			this.a = baseStyle.a;
			this.a = false;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0001941A File Offset: 0x0001761A
		internal void a(int A_1, AlphaMode A_2, AlphaMode A_3)
		{
			this.a = A_1;
			this.a = A_2;
			this.c = A_3;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00019434 File Offset: 0x00017634
		internal ButtonBarFormatStyle a(ButtonBarFormatStyle A_1)
		{
			if (A_1 == null)
			{
				return this;
			}
			if (A_1.a())
			{
				this.a = A_1.a;
				return this;
			}
			ButtonBarFormatStyle buttonBarFormatStyle = new ButtonBarFormatStyle(this);
			if (A_1.a != -1)
			{
				buttonBarFormatStyle.a = A_1.a;
			}
			if (!A_1.BackColor.IsEmpty)
			{
				buttonBarFormatStyle.a = A_1.BackColor;
			}
			if (A_1.BackColorGradient != Color.Empty)
			{
				buttonBarFormatStyle.c = A_1.BackColorGradient;
			}
			if (A_1.c != -1f)
			{
				buttonBarFormatStyle.c = A_1.c;
			}
			if (A_1.b != AlphaMode.Empty)
			{
				buttonBarFormatStyle.b = A_1.b;
			}
			if (A_1.BackgroundGradientMode != BackgroundGradientMode.Empty)
			{
				buttonBarFormatStyle.a = A_1.BackgroundGradientMode;
			}
			if (A_1.a != AlphaMode.Empty)
			{
				buttonBarFormatStyle.a = A_1.a;
			}
			if (!A_1.ForeColor.IsEmpty)
			{
				buttonBarFormatStyle.b = A_1.ForeColor;
			}
			if (A_1.c != AlphaMode.Empty)
			{
				buttonBarFormatStyle.c = A_1.c;
			}
			if (A_1.Blend != -1f)
			{
				buttonBarFormatStyle.b = A_1.Blend;
			}
			if (A_1.a != null)
			{
				buttonBarFormatStyle.a = A_1.a;
				this.a = false;
			}
			if (A_1.a != null)
			{
				buttonBarFormatStyle.a = (Font)A_1.a.Clone();
			}
			else
			{
				if (A_1.a != TriState.Empty)
				{
					buttonBarFormatStyle.a = A_1.a;
				}
				if (A_1.b != TriState.Empty)
				{
					buttonBarFormatStyle.b = A_1.b;
				}
				if (A_1.a != global::a.a(""))
				{
					buttonBarFormatStyle.a = A_1.a;
				}
				if (A_1.a != 0f)
				{
					buttonBarFormatStyle.a = A_1.a;
				}
				if (A_1.d != TriState.Empty)
				{
					buttonBarFormatStyle.d = A_1.d;
				}
				if (A_1.c != TriState.Empty)
				{
					buttonBarFormatStyle.c = A_1.c;
				}
				if (buttonBarFormatStyle.a != null)
				{
					buttonBarFormatStyle.a();
				}
			}
			return buttonBarFormatStyle;
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00019629 File Offset: 0x00017829
		// (set) Token: 0x06000391 RID: 913 RVA: 0x00019631 File Offset: 0x00017831
		[DefaultValue(-1)]
		[Description("Gets or sets a value specifying the level of alpha (transparency).")]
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
					this.c();
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000392 RID: 914 RVA: 0x0001965B File Offset: 0x0001785B
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00019677 File Offset: 0x00017877
		[Description("The background color for this ButtonBarFormatStyle.")]
		public Color BackColor
		{
			get
			{
				if (this.a.IsEmpty)
				{
					return this.e;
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

		// Token: 0x06000394 RID: 916 RVA: 0x00019694 File Offset: 0x00017894
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColor()
		{
			this.BackColor = Color.Empty;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x000196A1 File Offset: 0x000178A1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000396 RID: 918 RVA: 0x000196B1 File Offset: 0x000178B1
		// (set) Token: 0x06000397 RID: 919 RVA: 0x000196B9 File Offset: 0x000178B9
		[DefaultValue(AlphaMode.Empty)]
		[Description("Specifies the level of alpha (transparency) to use in the background.")]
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
					this.c();
				}
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000398 RID: 920 RVA: 0x000196EE File Offset: 0x000178EE
		// (set) Token: 0x06000399 RID: 921 RVA: 0x000196F6 File Offset: 0x000178F6
		[DefaultValue(AlphaMode.Empty)]
		[Description("Specifies the level of alpha (transparency) to use in the background of the second color in a linear gradient pattern.")]
		public AlphaMode BackColorGradientAlphaMode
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
					this.c();
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0001972B File Offset: 0x0001792B
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00019747 File Offset: 0x00017947
		[Description("The foreground color for this ButtonBarFormatStyle.")]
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
					this.c();
				}
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00019764 File Offset: 0x00017964
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetForeColor()
		{
			this.ForeColor = Color.Empty;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00019771 File Offset: 0x00017971
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00019781 File Offset: 0x00017981
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00019789 File Offset: 0x00017989
		[Description("Specifies the level of alpha (transparency) to use in the foreground.")]
		[DefaultValue(AlphaMode.Empty)]
		public AlphaMode ForeColorAlphaMode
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
					this.c();
				}
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x000197A1 File Offset: 0x000179A1
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x000197A9 File Offset: 0x000179A9
		[DefaultValue(null)]
		[Description("The Font object used by this ButtonBarFormatStyle.")]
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
					this.c();
				}
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x000197C4 File Offset: 0x000179C4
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
			this.a = (Font)A_1.Clone();
			this.a();
			return this.a;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00019844 File Offset: 0x00017A44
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

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00019989 File Offset: 0x00017B89
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x00019994 File Offset: 0x00017B94
		[DefaultValue(TriState.Empty)]
		[Description("Indicates whether the Font object of this ButtonBarFormatStyle is bold.")]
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

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x000199E2 File Offset: 0x00017BE2
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x000199EC File Offset: 0x00017BEC
		[DefaultValue(TriState.Empty)]
		[Description("Indicates whether the Font object of this ButtonBarFormatStyle is italic.")]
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

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00019A3A File Offset: 0x00017C3A
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x00019A44 File Offset: 0x00017C44
		[Description("Indicates whether the Font object of this ButtonBarFormatStyle is underlined.")]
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

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00019A92 File Offset: 0x00017C92
		// (set) Token: 0x060003AB RID: 939 RVA: 0x00019A9C File Offset: 0x00017C9C
		[DefaultValue(TriState.Empty)]
		[Description("Indicates whether the Font object of this ButtonBarFormatStyle specifies a horizontal line through the font.")]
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

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00019AEA File Offset: 0x00017CEA
		// (set) Token: 0x060003AD RID: 941 RVA: 0x00019AF2 File Offset: 0x00017CF2
		[DefaultValue("")]
		[Description("The face name of the font used by the ButtonBarFormatSrtyle class.")]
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

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00019B27 File Offset: 0x00017D27
		// (set) Token: 0x060003AF RID: 943 RVA: 0x00019B2F File Offset: 0x00017D2F
		[DefaultValue(0f)]
		[Description("The size of the Font object used by this ButtonBarFormatStyle object.")]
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

		// Token: 0x060003B0 RID: 944 RVA: 0x00019B55 File Offset: 0x00017D55
		private void b()
		{
			if (this.ButtonBar != null && this.a)
			{
				this.ButtonBar.a(false);
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00019B73 File Offset: 0x00017D73
		private void c()
		{
			if (this.ButtonBar != null && this.a)
			{
				this.ButtonBar.Invalidate(true);
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00019B94 File Offset: 0x00017D94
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
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00019BF0 File Offset: 0x00017DF0
		private Brush a(Color A_1, Color A_2, Rectangle A_3, BackgroundGradientMode A_4)
		{
			switch (A_4)
			{
			case BackgroundGradientMode.Solid:
				return new SolidBrush(A_1);
			case BackgroundGradientMode.Horizontal:
				return new LinearGradientBrush(A_3, A_1, A_2, 0f);
			case BackgroundGradientMode.Vertical:
				return new LinearGradientBrush(A_3, A_1, A_2, 90f);
			case BackgroundGradientMode.Diagonal:
				return new LinearGradientBrush(A_3, A_1, A_2, 45f);
			case BackgroundGradientMode.DiagonalBackwards:
				return new LinearGradientBrush(A_3, A_1, A_2, 225f);
			default:
				return new SolidBrush(A_1);
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00019C63 File Offset: 0x00017E63
		internal bool b()
		{
			return this.BackgroundGradientMode != BackgroundGradientMode.Empty && this.BackgroundGradientMode != BackgroundGradientMode.Solid;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00019C7C File Offset: 0x00017E7C
		internal Brush a(Rectangle A_1)
		{
			Brush result;
			if (this.b() && A_1.Width > 0 && A_1.Height > 0)
			{
				Color a_ = this.a(this.a(), this.BackColor, this.b(), this.a, this.a);
				Color a_2 = this.a(this.a(), this.BackColorGradient, this.a(), this.a, this.b);
				result = this.a(a_, a_2, A_1, this.BackgroundGradientMode);
			}
			else if (this.b() != 0f && !this.BackColor.IsEmpty)
			{
				result = new SolidBrush(this.a(this.BackColor, this.a(), this.b(), this.a, this.a));
			}
			else if (this.BackColor.IsEmpty)
			{
				result = new SolidBrush(Color.Empty);
			}
			else
			{
				result = new SolidBrush(Color.FromArgb(this.a(this.a, this.a), this.BackColor));
			}
			return result;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00019D94 File Offset: 0x00017F94
		internal Brush b(Rectangle A_1)
		{
			if (this.a == null || this.b())
			{
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				if (this.b() && A_1.Width > 0 && A_1.Height > 0)
				{
					A_1.X--;
					A_1.Width++;
					Color a_ = this.a(this.a(), this.BackColor, this.b(), this.a, this.a);
					Color a_2 = this.a(this.a(), this.BackColorGradient, this.a(), this.a, this.b);
					this.a = this.a(a_, a_2, A_1, this.BackgroundGradientMode);
				}
				else if (this.b() != 0f && !this.BackColor.IsEmpty)
				{
					this.a = new SolidBrush(this.a(this.a(), this.BackColor, this.b(), this.a, this.a));
				}
				else
				{
					if (this.BackColor.IsEmpty)
					{
						return null;
					}
					this.a = new SolidBrush(Color.FromArgb(this.a(this.a, this.a), this.BackColor));
				}
			}
			return this.a;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00019F03 File Offset: 0x00018103
		private int a(int A_1, AlphaMode A_2)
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

		// Token: 0x060003B8 RID: 952 RVA: 0x00019F20 File Offset: 0x00018120
		private Color a(Color A_1, Color A_2, float A_3, int A_4, AlphaMode A_5)
		{
			int red = (int)((float)A_1.R * A_3 + (float)A_2.R * (1f - A_3));
			int green = (int)((float)A_1.G * A_3 + (float)A_2.G * (1f - A_3));
			int blue = (int)((float)A_1.B * A_3 + (float)A_2.B * (1f - A_3));
			if (A_5 == AlphaMode.Empty)
			{
				A_5 = AlphaMode.Opaque;
			}
			switch (A_5)
			{
			case AlphaMode.Transparent:
				return Color.Transparent;
			case AlphaMode.UseAlpha:
				if (this.a == -1)
				{
					this.a = 255;
				}
				return Color.FromArgb(this.a, red, green, blue);
			default:
				return Color.FromArgb(red, green, blue);
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00019FD4 File Offset: 0x000181D4
		internal Brush a(Color A_1)
		{
			if (!this.ForeColor.IsEmpty)
			{
				A_1 = this.ForeColor;
			}
			if (this.b == null)
			{
				this.b = JNSJ.a(A_1, this.a, this.c);
			}
			return this.b;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0001A020 File Offset: 0x00018220
		internal Color a(Color A_1)
		{
			if (this.ForeColor.IsEmpty)
			{
				return A_1;
			}
			return this.ForeColor;
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0001A045 File Offset: 0x00018245
		// (set) Token: 0x060003BC RID: 956 RVA: 0x0001A061 File Offset: 0x00018261
		[DefaultValue(-1f)]
		[Description("Indicates the percentage of the BlendColor to blend with the BackColor.")]
		public float Blend
		{
			get
			{
				if (this.b == -1f)
				{
					return this.d;
				}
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
					this.c();
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060003BD RID: 957 RVA: 0x0001A097 File Offset: 0x00018297
		// (set) Token: 0x060003BE RID: 958 RVA: 0x0001A0B3 File Offset: 0x000182B3
		[Description("Specifies the background color used in a linear gradient pathern.")]
		public Color BackColorGradient
		{
			get
			{
				if (this.c.IsEmpty)
				{
					return this.f;
				}
				return this.c;
			}
			set
			{
				if (value != this.c)
				{
					this.c = value;
					this.c();
				}
			}
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0001A0D0 File Offset: 0x000182D0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorGradient()
		{
			this.BackColorGradient = Color.Empty;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0001A0DD File Offset: 0x000182DD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorGradient()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0001A0ED File Offset: 0x000182ED
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x0001A104 File Offset: 0x00018304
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
					this.c();
				}
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0001A11C File Offset: 0x0001831C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackgroundGradientMode()
		{
			return this.a != BackgroundGradientMode.Empty;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0001A12A File Offset: 0x0001832A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackgroundGradientMode()
		{
			this.BackgroundGradientMode = BackgroundGradientMode.Empty;
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0001A133 File Offset: 0x00018333
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x0001A13B File Offset: 0x0001833B
		[DefaultValue(-1f)]
		[Description("Indicates the percentage of the BlendColor to blend with the BackColorGradient.")]
		public float BlendGradient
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
					this.c();
				}
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0001A171 File Offset: 0x00018371
		internal float a()
		{
			if (this.c != -1f)
			{
				return this.c;
			}
			if (this.ButtonBar != null)
			{
				return this.ButtonBar.DefaultBlend;
			}
			return 0f;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0001A1A0 File Offset: 0x000183A0
		internal float b()
		{
			if (this.Blend != -1f)
			{
				return this.Blend;
			}
			if (this.ButtonBar != null)
			{
				return this.ButtonBar.DefaultBlend;
			}
			return 0f;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0001A1CF File Offset: 0x000183CF
		internal Color a()
		{
			if (this.ButtonBar != null)
			{
				return this.ButtonBar.BlendColor;
			}
			return SystemColors.Window;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0001A1EA File Offset: 0x000183EA
		internal ButtonBarStyle a()
		{
			return this.a;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0001A1F2 File Offset: 0x000183F2
		internal void a(ButtonBarStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0001A1FB File Offset: 0x000183FB
		internal VisualStyle a()
		{
			return this.a;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0001A203 File Offset: 0x00018403
		internal void a(VisualStyle A_1)
		{
			this.a = A_1;
			if (this.a != VisualStyle.Default)
			{
				this.a = ButtonBarStyle.Default;
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0001A21C File Offset: 0x0001841C
		internal void a(ButtonBarStyle A_1, JanusColorScheme A_2, Office2007ControlRenderer A_3)
		{
			Color a_;
			Color a_2;
			Color color;
			Color color2;
			if (A_2 != null)
			{
				a_ = A_2.ControlColor;
				Color controlDarkColor = A_2.ControlDarkColor;
				a_2 = A_2.WindowColor;
				color = A_2.HighlightColor;
				color2 = A_2.GrayTextColor;
			}
			else
			{
				a_ = SystemColors.Control;
				a_2 = SystemColors.Window;
				Color controlDark = SystemColors.ControlDark;
				color = SystemColors.Highlight;
				color2 = SystemColors.GrayText;
			}
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.b = BackgroundGradientMode.Empty;
			this.d = -1f;
			if (this.a == PredefinedStyle.None)
			{
				return;
			}
			if (A_1 == ButtonBarStyle.Office2007)
			{
				if (A_3 != null)
				{
					if (this.a == PredefinedStyle.Disabled)
					{
						this.d = A_3.DisabledTextColor;
						return;
					}
					this.d = A_3.ControlTextColor;
				}
				return;
			}
			switch (this.a)
			{
			case PredefinedStyle.Selected:
				switch (A_1)
				{
				case ButtonBarStyle.OfficeXP:
				case ButtonBarStyle.CommonDialog:
				case ButtonBarStyle.Office2003:
				case ButtonBarStyle.VS2005:
					this.e = JNSJ.a(JNSJ.a(a_, color, 0.8f), a_2, 0.53f);
					this.b = BackgroundGradientMode.Solid;
					break;
				case ButtonBarStyle.VisualStudio:
					this.e = JNSJ.a(a_, a_2, 0.53f);
					this.b = BackgroundGradientMode.Solid;
					break;
				}
				break;
			case PredefinedStyle.Hot:
				switch (A_1)
				{
				case ButtonBarStyle.OfficeXP:
				case ButtonBarStyle.CommonDialog:
				case ButtonBarStyle.Office2003:
				case ButtonBarStyle.VS2005:
				{
					Color a_3 = JNSJ.a(a_, color, 0.1f);
					Color color3 = JNSJ.a(a_3, a_2, 0.33f);
					float num = (float)(color3.R + color3.G + color3.B) / 3f / 255f;
					if (num >= 0.85f)
					{
						float num2 = num - 0.45f;
						this.e = JNSJ.a(JNSJ.a(a_3, Color.Black, 1f - num2), a_2, 0.33f);
					}
					else
					{
						this.e = color3;
					}
					this.b = BackgroundGradientMode.Solid;
					break;
				}
				}
				break;
			case PredefinedStyle.Groups:
				if (A_1 == ButtonBarStyle.Office2003 || A_1 == ButtonBarStyle.VS2005)
				{
					this.e = a_2;
					this.f = a_;
					this.b = BackgroundGradientMode.Vertical;
				}
				break;
			case PredefinedStyle.GroupBackground:
				if (A_1 == ButtonBarStyle.Office2003 || A_1 == ButtonBarStyle.VS2005)
				{
					this.e = a_2;
					this.f = a_;
					this.b = BackgroundGradientMode.Horizontal;
				}
				else
				{
					this.e = a_;
					if (A_1 == ButtonBarStyle.OfficeXP || A_1 == ButtonBarStyle.CommonDialog)
					{
						this.d = 0.2f;
					}
				}
				break;
			case PredefinedStyle.Pressed:
				switch (A_1)
				{
				case ButtonBarStyle.OfficeXP:
				case ButtonBarStyle.CommonDialog:
				case ButtonBarStyle.Office2003:
				case ButtonBarStyle.VS2005:
					this.e = JNSJ.a(color, a_2, 0.5f);
					this.b = BackgroundGradientMode.Solid;
					break;
				case ButtonBarStyle.VisualStudio:
					this.e = Color.Empty;
					this.b = BackgroundGradientMode.Solid;
					break;
				}
				break;
			case PredefinedStyle.Disabled:
				this.d = color2;
				break;
			}
			this.c();
		}

		// Token: 0x04000194 RID: 404
		public const int AlphaEmpty = -1;

		// Token: 0x04000195 RID: 405
		internal JNSG a;

		// Token: 0x04000196 RID: 406
		private PredefinedStyle a;

		// Token: 0x04000197 RID: 407
		private bool a = true;

		// Token: 0x04000198 RID: 408
		private int a = -1;

		// Token: 0x04000199 RID: 409
		private Color a = Color.Empty;

		// Token: 0x0400019A RID: 410
		private AlphaMode a;

		// Token: 0x0400019B RID: 411
		private AlphaMode b;

		// Token: 0x0400019C RID: 412
		private Color b = Color.Empty;

		// Token: 0x0400019D RID: 413
		private AlphaMode c;

		// Token: 0x0400019E RID: 414
		private Font a;

		// Token: 0x0400019F RID: 415
		private TriState a;

		// Token: 0x040001A0 RID: 416
		private TriState b;

		// Token: 0x040001A1 RID: 417
		private TriState c;

		// Token: 0x040001A2 RID: 418
		private TriState d;

		// Token: 0x040001A3 RID: 419
		private string a;

		// Token: 0x040001A4 RID: 420
		private float a;

		// Token: 0x040001A5 RID: 421
		private Brush a;

		// Token: 0x040001A6 RID: 422
		private Brush b;

		// Token: 0x040001A7 RID: 423
		private float b = -1f;

		// Token: 0x040001A8 RID: 424
		private Color c;

		// Token: 0x040001A9 RID: 425
		private BackgroundGradientMode a;

		// Token: 0x040001AA RID: 426
		private float c = -1f;

		// Token: 0x040001AB RID: 427
		private Color d = Color.Empty;

		// Token: 0x040001AC RID: 428
		private Color e = Color.Empty;

		// Token: 0x040001AD RID: 429
		private Color f = Color.Empty;

		// Token: 0x040001AE RID: 430
		private BackgroundGradientMode b;

		// Token: 0x040001AF RID: 431
		private float d = -1f;

		// Token: 0x040001B0 RID: 432
		private ButtonBarStyle a;

		// Token: 0x040001B1 RID: 433
		private VisualStyle a;
	}
}
