using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Internal;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000004 RID: 4
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class TimeLineFormatStyle : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00005F6E File Offset: 0x0000416E
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00005F71 File Offset: 0x00004171
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00005F74 File Offset: 0x00004174
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00005F78 File Offset: 0x00004178
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (PredefinedStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒼᓝᓢᓕᓎ"), typeof(PredefinedStyle), PredefinedStyle.None);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒫᓘᓕᓍ"), typeof(TriState), TriState.Empty);
			this.b = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒲᓝᓊᓕᓒᓌ"), typeof(TriState), TriState.Empty);
			this.d = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒼᓝᓛᓒᓔᓎᓘᓞᓝ"), typeof(TriState), TriState.Empty);
			this.c = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝᒾᓗᓍᓎᓛᓕᓒᓗᓎ"), typeof(TriState), TriState.Empty);
			this.c = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.b = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓕᓎᓗᓍ"), typeof(float), -1f);
			this.c = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓕᓎᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝ"), typeof(float), -1f);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝ"), typeof(Color), Color.Empty);
			this.a = (BackgroundGradientMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝᒶᓘᓍᓎ"), typeof(BackgroundGradientMode), BackgroundGradientMode.Empty);
			this.a = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓙᓑᓊ"), typeof(int), -1);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (BackgroundImageDrawMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), typeof(BackgroundImageDrawMode), BackgroundImageDrawMode.Empty);
			this.a = (Font)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝ"), typeof(Font), null);
			this.b = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (BackgroundImageDrawMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), typeof(BackgroundImageDrawMode), BackgroundImageDrawMode.Empty);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000062BC File Offset: 0x000044BC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (!this.a.IsEmpty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.a != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒫᓘᓕᓍ"), this.a);
			}
			if (this.b != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒲᓝᓊᓕᓒᓌ"), this.b);
			}
			if (this.d != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒼᓝᓛᓒᓔᓎᓘᓞᓝ"), this.d);
			}
			if (this.c != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝᒾᓗᓍᓎᓛᓕᓒᓗᓎ"), this.c);
			}
			if (!this.c.IsEmpty)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), this.c);
			}
			if (this.a != PredefinedStyle.None)
			{
				info.AddValue(global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.b != -1f)
			{
				info.AddValue(global::a.a("ᒫᓕᓎᓗᓍ"), this.b);
			}
			if (this.c != -1f)
			{
				info.AddValue(global::a.a("ᒫᓕᓎᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝ"), this.c);
			}
			if (this.b != Color.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝ"), this.b);
			}
			if (this.a != BackgroundGradientMode.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝᒶᓘᓍᓎ"), this.a);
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
			if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒪᓕᓙᓑᓊ"), this.a);
			}
			if (this.b != AlphaMode.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.b);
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
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00006574 File Offset: 0x00004774
		public TimeLineFormatStyle() : this(PredefinedStyle.None)
		{
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00006580 File Offset: 0x00004780
		internal TimeLineFormatStyle(PredefinedStyle predefinedStyle)
		{
			this.a = global::a.a("");
			this.a = 1f;
			this.a = true;
			this.b = -1f;
			this.c = -1f;
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.a = VisualStyle.Standard;
			base..ctor();
			this.a = predefinedStyle;
			this.Reset();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00006600 File Offset: 0x00004800
		internal TimeLineFormatStyle(JNSA owner, PredefinedStyle predefinedStyle)
		{
			this.a = global::a.a("");
			this.a = 1f;
			this.a = true;
			this.b = -1f;
			this.c = -1f;
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.a = VisualStyle.Standard;
			base..ctor();
			this.a = owner;
			this.a = predefinedStyle;
			this.Reset();
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00006687 File Offset: 0x00004887
		// (set) Token: 0x06000054 RID: 84 RVA: 0x0000668F File Offset: 0x0000488F
		[DefaultValue(null)]
		public Image BackgroundImage
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				this.b();
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000055 RID: 85 RVA: 0x0000669E File Offset: 0x0000489E
		// (set) Token: 0x06000056 RID: 86 RVA: 0x000066A6 File Offset: 0x000048A6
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000057 RID: 87 RVA: 0x000066D0 File Offset: 0x000048D0
		// (set) Token: 0x06000058 RID: 88 RVA: 0x000066D8 File Offset: 0x000048D8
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000670D File Offset: 0x0000490D
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00006715 File Offset: 0x00004915
		[DefaultValue(AlphaMode.Empty)]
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005B RID: 91 RVA: 0x0000672D File Offset: 0x0000492D
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00006735 File Offset: 0x00004935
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
					this.b();
				}
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000676A File Offset: 0x0000496A
		internal TimeLine a()
		{
			if (this.a == null)
			{
				return null;
			}
			return this.a.TimeLine;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00006784 File Offset: 0x00004984
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = Color.Empty;
			this.a = null;
			this.a = TriState.Empty;
			this.b = TriState.Empty;
			this.d = TriState.Empty;
			this.c = TriState.Empty;
			this.c = Color.Empty;
			this.a = 1f;
			this.b = -1f;
			this.c = -1f;
			this.b = Color.Empty;
			this.a = BackgroundGradientMode.Empty;
			this.a = AlphaMode.Empty;
			this.a = -1;
			this.b = AlphaMode.Empty;
			this.a = null;
			this.a = BackgroundImageDrawMode.Empty;
			this.a(VisualStyle.Default, null, null);
			this.b();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00006830 File Offset: 0x00004A30
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return !this.a.IsEmpty || this.a != null || this.a != TriState.Empty || this.b != TriState.Empty || this.d != TriState.Empty || this.c != TriState.Empty || !this.c.IsEmpty || this.a != 1f || this.b != -1f || this.c != -1f || this.b != Color.Empty || this.a != BackgroundGradientMode.Empty || this.a != AlphaMode.Empty || this.a != -1 || this.b != AlphaMode.Empty || this.a != null || this.a != BackgroundImageDrawMode.Empty;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000690D File Offset: 0x00004B0D
		internal bool a()
		{
			return (this.a == PredefinedStyle.None || !(this.a is TimeLine)) && this.c();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000692C File Offset: 0x00004B2C
		internal bool b()
		{
			return this.a == TriState.Empty && this.b == TriState.Empty && this.c == TriState.Empty && this.d == TriState.Empty;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00006958 File Offset: 0x00004B58
		internal bool c()
		{
			return this.a.IsEmpty && this.a == TriState.Empty && this.b == TriState.Empty && this.d == TriState.Empty && this.c == TriState.Empty && this.c.IsEmpty && this.b == -1f && this.c == -1f && !(this.b != Color.Empty) && this.a == BackgroundGradientMode.Empty && this.a == null && this.a == BackgroundImageDrawMode.Empty && this.b == AlphaMode.Empty && this.a == AlphaMode.Empty && this.a == -1;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00006A1C File Offset: 0x00004C1C
		public TimeLineFormatStyle(TimeLineFormatStyle baseStyle)
		{
			this.a = global::a.a("");
			this.a = 1f;
			this.a = true;
			this.b = -1f;
			this.c = -1f;
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.a = VisualStyle.Standard;
			base..ctor();
			this.a = PredefinedStyle.None;
			this.a = baseStyle.BackColor;
			if (baseStyle.a != null)
			{
				this.a = (Font)baseStyle.a.Clone();
				this.a = TriState.Empty;
				this.b = TriState.Empty;
				this.d = TriState.Empty;
				this.c = TriState.Empty;
			}
			else
			{
				this.a = null;
				this.a = baseStyle.a;
				this.b = baseStyle.b;
				this.d = baseStyle.d;
				this.c = baseStyle.c;
			}
			this.c = baseStyle.ForeColor;
			this.a = baseStyle.a;
			this.b = baseStyle.b;
			this.c = baseStyle.c;
			this.b = baseStyle.BackColorGradient;
			this.a = baseStyle.BackgroundGradientMode;
			this.a = baseStyle.a;
			this.a = false;
			this.a = baseStyle.a;
			this.a = baseStyle.a;
			this.b = baseStyle.b;
			this.a = baseStyle.a;
			this.a = baseStyle.a;
			this.a = baseStyle.a;
			this.a = baseStyle.a;
			this.b = baseStyle.b;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00006BD0 File Offset: 0x00004DD0
		internal TimeLineFormatStyle(TimeLineFormatStyle baseStyle, int defaultAlphaLevel, AlphaMode defaultBackColorAlphaMode, AlphaMode defaultForeColorAlphaMode)
		{
			this.a = global::a.a("");
			this.a = 1f;
			this.a = true;
			this.b = -1f;
			this.c = -1f;
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.a = VisualStyle.Standard;
			base..ctor();
			this.a = PredefinedStyle.None;
			this.a = baseStyle.BackColor;
			if (baseStyle.a != null)
			{
				this.a = (Font)baseStyle.a.Clone();
				this.a = TriState.Empty;
				this.b = TriState.Empty;
				this.d = TriState.Empty;
				this.c = TriState.Empty;
			}
			else
			{
				this.a = null;
				this.a = baseStyle.a;
				this.b = baseStyle.b;
				this.d = baseStyle.d;
				this.c = baseStyle.c;
			}
			this.c = baseStyle.ForeColor;
			this.a = baseStyle.a;
			this.b = baseStyle.b;
			this.c = baseStyle.c;
			this.b = baseStyle.BackColorGradient;
			this.a = baseStyle.BackgroundGradientMode;
			this.a = baseStyle.a;
			this.a = false;
			this.a = baseStyle.a;
			this.a = baseStyle.a;
			this.b = baseStyle.b;
			this.a = baseStyle.a;
			this.a = baseStyle.a;
			if (this.a == -1)
			{
				this.a = defaultAlphaLevel;
			}
			if (this.a == AlphaMode.Empty)
			{
				this.a = defaultBackColorAlphaMode;
			}
			if (this.b == AlphaMode.Empty)
			{
				this.b = defaultForeColorAlphaMode;
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00006D90 File Offset: 0x00004F90
		internal TimeLineFormatStyle a()
		{
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle();
			timeLineFormatStyle.a = PredefinedStyle.None;
			timeLineFormatStyle.a = this.Alpha;
			timeLineFormatStyle.a = this.BackColorAlphaMode;
			timeLineFormatStyle.a = this.BackColor;
			if (this.a != null)
			{
				timeLineFormatStyle.a = (Font)this.a.Clone();
				timeLineFormatStyle.a = TriState.Empty;
				timeLineFormatStyle.b = TriState.Empty;
				timeLineFormatStyle.d = TriState.Empty;
				timeLineFormatStyle.c = TriState.Empty;
			}
			else
			{
				timeLineFormatStyle.a = this.a;
				timeLineFormatStyle.b = this.b;
				timeLineFormatStyle.d = this.d;
				timeLineFormatStyle.c = this.c;
			}
			timeLineFormatStyle.c = this.ForeColor;
			timeLineFormatStyle.a = this.a;
			timeLineFormatStyle.b = this.b;
			timeLineFormatStyle.c = this.c;
			timeLineFormatStyle.b = this.BackColorGradient;
			timeLineFormatStyle.a = this.BackgroundGradientMode;
			timeLineFormatStyle.a = this.BackgroundImage;
			timeLineFormatStyle.a = this.BackgroundImageDrawMode;
			return timeLineFormatStyle;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00006E9C File Offset: 0x0000509C
		internal static TimeLineFormatStyle a(TimeLineFormatStyle A_0, JNSZ A_1)
		{
			return new TimeLineFormatStyle(A_0, -1, AlphaMode.Empty, AlphaMode.Empty)
			{
				b = A_0.b(),
				c = A_0.c()
			};
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00006ECC File Offset: 0x000050CC
		internal float a()
		{
			return this.a;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00006ED4 File Offset: 0x000050D4
		internal void a(float A_1)
		{
			if (A_1 < 0f || A_1 > 2f)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.a = A_1;
			if (this.a != null)
			{
				this.b(this.a);
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00006F08 File Offset: 0x00005108
		internal TimeLineFormatStyle a(TimeLineFormatStyle A_1)
		{
			if (A_1 == null || (A_1.a == PredefinedStyle.None && A_1.c()))
			{
				return this;
			}
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(this, -1, AlphaMode.Empty, AlphaMode.Empty);
			if (A_1.a != 1f)
			{
				timeLineFormatStyle.a = A_1.a;
			}
			if (!A_1.BackColor.IsEmpty)
			{
				timeLineFormatStyle.a = A_1.BackColor;
			}
			if (!A_1.ForeColor.IsEmpty)
			{
				timeLineFormatStyle.c = A_1.ForeColor;
			}
			if (A_1.b != -1f)
			{
				timeLineFormatStyle.b = A_1.b;
			}
			if (A_1.c != -1f)
			{
				timeLineFormatStyle.c = A_1.c;
			}
			if (A_1.BackColorGradient != Color.Empty)
			{
				timeLineFormatStyle.b = A_1.BackColorGradient;
			}
			if (A_1.BackgroundGradientMode != BackgroundGradientMode.Empty)
			{
				timeLineFormatStyle.a = A_1.BackgroundGradientMode;
			}
			if (A_1.a != -1)
			{
				timeLineFormatStyle.a = A_1.a;
			}
			if (A_1.a != AlphaMode.Empty)
			{
				timeLineFormatStyle.a = A_1.a;
			}
			if (A_1.b != AlphaMode.Empty)
			{
				timeLineFormatStyle.b = A_1.b;
			}
			if (A_1.a != null)
			{
				timeLineFormatStyle.a = A_1.a;
			}
			if (A_1.a != BackgroundImageDrawMode.Empty)
			{
				timeLineFormatStyle.a = A_1.a;
			}
			if (A_1.a != null)
			{
				timeLineFormatStyle.a = A_1.a;
			}
			else
			{
				if (A_1.a != TriState.Empty)
				{
					timeLineFormatStyle.a = A_1.a;
				}
				if (A_1.b != TriState.Empty)
				{
					timeLineFormatStyle.b = A_1.b;
				}
				if (A_1.d != TriState.Empty)
				{
					timeLineFormatStyle.d = A_1.d;
				}
				if (A_1.c != TriState.Empty)
				{
					timeLineFormatStyle.c = A_1.c;
				}
				if (timeLineFormatStyle.a != null)
				{
					timeLineFormatStyle.a();
				}
			}
			return timeLineFormatStyle;
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600006A RID: 106 RVA: 0x000070C4 File Offset: 0x000052C4
		// (set) Token: 0x0600006B RID: 107 RVA: 0x000070E0 File Offset: 0x000052E0
		[Description("The background color of this TimeLineFormatStyle.")]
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
					this.b();
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000070FD File Offset: 0x000052FD
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00007119 File Offset: 0x00005319
		[Description("Specifies the background color used in a linear gradient pathern.")]
		public Color BackColorGradient
		{
			get
			{
				if (this.b.IsEmpty)
				{
					return this.f;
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

		// Token: 0x0600006E RID: 110 RVA: 0x00007136 File Offset: 0x00005336
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorGradient()
		{
			this.BackColorGradient = Color.Empty;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00007143 File Offset: 0x00005343
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorGradient()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00007153 File Offset: 0x00005353
		// (set) Token: 0x06000071 RID: 113 RVA: 0x0000716A File Offset: 0x0000536A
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

		// Token: 0x06000072 RID: 114 RVA: 0x00007182 File Offset: 0x00005382
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackgroundGradientMode()
		{
			return !this.a.Equals(BackgroundGradientMode.Empty);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000719D File Offset: 0x0000539D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackgroundGradientMode()
		{
			this.BackgroundGradientMode = BackgroundGradientMode.Empty;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000071A6 File Offset: 0x000053A6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColor()
		{
			this.BackColor = Color.Empty;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000071B3 File Offset: 0x000053B3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000076 RID: 118 RVA: 0x000071C3 File Offset: 0x000053C3
		// (set) Token: 0x06000077 RID: 119 RVA: 0x000071DF File Offset: 0x000053DF
		[Description("Specifies the foreground color of the TimeLineFormatStyle.")]
		public Color ForeColor
		{
			get
			{
				if (this.c.IsEmpty)
				{
					return this.d;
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

		// Token: 0x06000078 RID: 120 RVA: 0x000071FC File Offset: 0x000053FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetForeColor()
		{
			this.ForeColor = Color.Empty;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00007209 File Offset: 0x00005409
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00007219 File Offset: 0x00005419
		internal Font a()
		{
			return this.a;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00007221 File Offset: 0x00005421
		internal void a(Font A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.b();
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00007239 File Offset: 0x00005439
		private void b(Font A_1)
		{
			if (this.a == 1f)
			{
				this.a = A_1;
				return;
			}
			this.a = new Font(A_1.FontFamily, A_1.Size * this.a);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00007270 File Offset: 0x00005470
		internal Font a(Font A_1)
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a != TriState.Empty || this.b != TriState.Empty || this.d != TriState.Empty || this.c != TriState.Empty)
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

		// Token: 0x0600007E RID: 126 RVA: 0x000072F8 File Offset: 0x000054F8
		internal void a()
		{
			if (this.a != null)
			{
				string name = this.a.Name;
				float num = this.a.SizeInPoints;
				FontStyle fontStyle = FontStyle.Regular;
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
				if (this.a != 1f)
				{
					num *= this.a;
				}
				this.a.Dispose();
				this.a = null;
				this.a = new Font(name, num, fontStyle);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00007422 File Offset: 0x00005622
		// (set) Token: 0x06000080 RID: 128 RVA: 0x0000742C File Offset: 0x0000562C
		[DefaultValue(TriState.Empty)]
		[Description("Indicates whether the Font object used is bold.")]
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000747A File Offset: 0x0000567A
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00007484 File Offset: 0x00005684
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

		// Token: 0x06000083 RID: 131 RVA: 0x000074D4 File Offset: 0x000056D4
		private Brush a(Color A_1, Color A_2, Rectangle A_3, BackgroundGradientMode A_4, int A_5, AlphaMode A_6)
		{
			if (A_6 == AlphaMode.Empty)
			{
				A_6 = AlphaMode.Opaque;
			}
			switch (A_6)
			{
			case AlphaMode.Transparent:
				return null;
			case AlphaMode.UseAlpha:
				if (A_5 == -1)
				{
					A_5 = 255;
				}
				A_1 = Color.FromArgb(A_5, A_1);
				A_2 = Color.FromArgb(A_5, A_2);
				break;
			}
			switch (A_4)
			{
			case BackgroundGradientMode.Vertical:
				return new LinearGradientBrush(A_3, A_1, A_2, 90f);
			case BackgroundGradientMode.Horizontal:
				return new LinearGradientBrush(A_3, A_1, A_2, 0f);
			case BackgroundGradientMode.Diagonal:
				return new LinearGradientBrush(A_3, A_1, A_2, 45f);
			case BackgroundGradientMode.DiagonalBackwards:
				return new LinearGradientBrush(A_3, A_1, A_2, 225f);
			default:
				return new SolidBrush(A_1);
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000757C File Offset: 0x0000577C
		private Brush a(Color A_1, int A_2, AlphaMode A_3)
		{
			if (A_1 == Color.Empty)
			{
				return null;
			}
			if (A_3 == AlphaMode.Empty)
			{
				A_3 = AlphaMode.Opaque;
			}
			switch (A_3)
			{
			case AlphaMode.Transparent:
				return null;
			case AlphaMode.UseAlpha:
				if (A_2 == -1)
				{
					A_2 = 255;
				}
				return new SolidBrush(Color.FromArgb(A_2, A_1));
			default:
				return new SolidBrush(A_1);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000075D2 File Offset: 0x000057D2
		// (set) Token: 0x06000086 RID: 134 RVA: 0x000075DC File Offset: 0x000057DC
		[DefaultValue(TriState.Empty)]
		[Description("Specifies whether the Font object used is underlined.")]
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000087 RID: 135 RVA: 0x0000762A File Offset: 0x0000582A
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00007634 File Offset: 0x00005834
		[DefaultValue(TriState.Empty)]
		[Description("Specifies whether the Font object used has a horizontal line through the font.")]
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

		// Token: 0x06000089 RID: 137 RVA: 0x00007682 File Offset: 0x00005882
		internal void b()
		{
			if (this.a && this.a() != null)
			{
				this.a().Invalidate();
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000076A0 File Offset: 0x000058A0
		internal void c()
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

		// Token: 0x0600008B RID: 139 RVA: 0x000076FB File Offset: 0x000058FB
		internal bool d()
		{
			return this.BackgroundGradientMode != BackgroundGradientMode.Empty && this.BackgroundGradientMode != BackgroundGradientMode.Solid;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00007714 File Offset: 0x00005914
		internal Color a(Color A_1)
		{
			Color color = this.ForeColor;
			if (color == Color.Empty)
			{
				color = A_1;
			}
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
				return Color.FromArgb(this.a, color);
			}
			return color;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00007774 File Offset: 0x00005974
		internal Brush a(Rectangle A_1)
		{
			if (this.a == null || this.d())
			{
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				if (this.d())
				{
					A_1.X--;
					A_1.Width++;
					if (A_1.Width > 0 && A_1.Height > 0)
					{
						this.a = this.a(this.a(this.a(), this.BackColor, this.b()), this.a(this.a(), this.BackColorGradient, this.c()), A_1, this.BackgroundGradientMode, this.a, this.a);
					}
				}
				else if (this.b() != 0f && !this.BackColor.IsEmpty)
				{
					this.a = this.a(this.a(this.a(), this.BackColor, this.b()), this.a, this.a);
				}
				else
				{
					this.a = this.a(this.BackColor, this.a, this.a);
				}
			}
			return this.a;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000078B8 File Offset: 0x00005AB8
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

		// Token: 0x0600008F RID: 143 RVA: 0x00007944 File Offset: 0x00005B44
		internal int a()
		{
			AlphaMode defaultAlphaMode = this.a;
			if (defaultAlphaMode == AlphaMode.Empty)
			{
				if (this.a() != null && this.a().DefaultBackColorAlphaMode == AlphaMode.Empty)
				{
					defaultAlphaMode = this.a().DefaultAlphaMode;
				}
				return 255;
			}
			switch (defaultAlphaMode)
			{
			case AlphaMode.Transparent:
				return 0;
			case AlphaMode.UseAlpha:
				if (this.a != -1)
				{
					return this.a;
				}
				if (this.a() != null)
				{
					return this.a().DefaultAlpha;
				}
				return 255;
			default:
				return 255;
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000079CC File Offset: 0x00005BCC
		internal Brush a(Color A_1)
		{
			Color color = this.ForeColor;
			if (color == Color.Empty)
			{
				color = A_1;
			}
			if (this.b == null)
			{
				this.b = this.a(color, this.a, this.b);
			}
			return this.b;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00007A16 File Offset: 0x00005C16
		internal PredefinedStyle a()
		{
			return this.a;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00007A1E File Offset: 0x00005C1E
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00007A26 File Offset: 0x00005C26
		[DefaultValue(-1f)]
		[Description("Indicates the percentage of the BlendColor to blend with the BackColor.")]
		public float Blend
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

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00007A5C File Offset: 0x00005C5C
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00007A64 File Offset: 0x00005C64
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
					this.b();
				}
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00007A9A File Offset: 0x00005C9A
		internal float b()
		{
			if (this.b != -1f)
			{
				return this.b;
			}
			if (this.a() != null)
			{
				return this.a().DefaultBlend;
			}
			return 0f;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00007AC9 File Offset: 0x00005CC9
		internal float c()
		{
			if (this.c != -1f)
			{
				return this.c;
			}
			if (this.a() != null)
			{
				return this.a().DefaultBlend;
			}
			return 0f;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00007AF8 File Offset: 0x00005CF8
		internal Color a()
		{
			if (this.a() != null)
			{
				return this.a().BlendColor;
			}
			return SystemColors.Window;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00007B14 File Offset: 0x00005D14
		internal void a(VisualStyle A_1, JanusColorScheme A_2, Office2007ControlRenderer A_3)
		{
			Color a_;
			Color a_2;
			Color a_3;
			Color color;
			Color color2;
			Color color3;
			if (A_2 != null)
			{
				a_ = A_2.ControlColor;
				a_2 = A_2.WindowColor;
				a_3 = A_2.HighlightColor;
				color = A_2.ControlTextColor;
				color2 = A_2.HighlightTextColor;
				color3 = A_2.GrayTextColor;
			}
			else
			{
				a_ = SystemColors.Control;
				a_2 = SystemColors.Window;
				a_3 = SystemColors.Highlight;
				color = SystemColors.ControlText;
				color2 = SystemColors.HighlightText;
				color3 = SystemColors.GrayText;
			}
			this.d = Color.Empty;
			this.f = Color.Empty;
			this.b = BackgroundGradientMode.Empty;
			this.a = A_1;
			if (A_1 == VisualStyle.Office2007)
			{
				this.e = Color.Empty;
				if (A_3 != null)
				{
					switch (this.a)
					{
					case PredefinedStyle.Selected:
						this.e = A_3.SelectedBackColor;
						this.d = A_3.SelectedForeColor;
						return;
					case PredefinedStyle.SelectedInactive:
						this.d = A_3.SelectedInactiveForeColor;
						this.e = A_3.SelectedInactiveBackColor;
						break;
					case PredefinedStyle.Trailing:
						this.d = A_3.DisabledTextColor;
						return;
					case PredefinedStyle.Days:
						break;
					case PredefinedStyle.LowerScale:
					case PredefinedStyle.UpperScale:
						this.d = A_3.ControlTextColor;
						return;
					default:
						return;
					}
				}
				return;
			}
			switch (this.a)
			{
			case PredefinedStyle.Item:
				this.e = a_2;
				return;
			case PredefinedStyle.Selected:
				this.e = JNSAP.a(a_3, a_2, 0.5f);
				this.b = BackgroundGradientMode.Solid;
				this.d = color2;
				return;
			case PredefinedStyle.SelectedInactive:
				this.e = a_;
				this.b = BackgroundGradientMode.Solid;
				this.d = color;
				return;
			case PredefinedStyle.Trailing:
				this.d = color3;
				break;
			case PredefinedStyle.LowerScale:
				this.e = a_2;
				return;
			case PredefinedStyle.ItemBar:
				this.e = Color.Blue;
				return;
			case PredefinedStyle.EstimatedItemBar:
				this.e = Color.Yellow;
				return;
			}
			if (A_1 == VisualStyle.Office2003 || A_1 == VisualStyle.VS2005)
			{
				PredefinedStyle predefinedStyle = this.a;
				switch (predefinedStyle)
				{
				case PredefinedStyle.GroupRow:
					this.e = JNSAP.a(a_, a_2, 0.27f);
					this.f = a_;
					this.b = BackgroundGradientMode.Horizontal;
					return;
				case PredefinedStyle.RowHeader:
				case PredefinedStyle.Header:
					break;
				case PredefinedStyle.Item:
					goto IL_21E;
				default:
					if (predefinedStyle != PredefinedStyle.UpperScale)
					{
						goto IL_21E;
					}
					break;
				}
				this.e = JNSAP.a(a_, a_2, 0.27f);
				this.f = a_;
				this.b = BackgroundGradientMode.Vertical;
				return;
				IL_21E:
				this.e = Color.Empty;
				return;
			}
			PredefinedStyle predefinedStyle2 = this.a;
			switch (predefinedStyle2)
			{
			case PredefinedStyle.GroupRow:
			case PredefinedStyle.RowHeader:
			case PredefinedStyle.Header:
				break;
			case PredefinedStyle.Item:
				goto IL_259;
			default:
				if (predefinedStyle2 != PredefinedStyle.UpperScale)
				{
					goto IL_259;
				}
				break;
			}
			this.e = a_;
			return;
			IL_259:
			this.e = Color.Empty;
		}

		// Token: 0x04000024 RID: 36
		internal string a;

		// Token: 0x04000025 RID: 37
		private Image a;

		// Token: 0x04000026 RID: 38
		private int a;

		// Token: 0x04000027 RID: 39
		private AlphaMode a;

		// Token: 0x04000028 RID: 40
		private AlphaMode b;

		// Token: 0x04000029 RID: 41
		private BackgroundImageDrawMode a;

		// Token: 0x0400002A RID: 42
		internal JNSA a;

		// Token: 0x0400002B RID: 43
		private float a;

		// Token: 0x0400002C RID: 44
		private Color a;

		// Token: 0x0400002D RID: 45
		private Color b;

		// Token: 0x0400002E RID: 46
		private BackgroundGradientMode a;

		// Token: 0x0400002F RID: 47
		private Color c;

		// Token: 0x04000030 RID: 48
		private Font a;

		// Token: 0x04000031 RID: 49
		internal TriState a;

		// Token: 0x04000032 RID: 50
		private TriState b;

		// Token: 0x04000033 RID: 51
		private TriState c;

		// Token: 0x04000034 RID: 52
		private TriState d;

		// Token: 0x04000035 RID: 53
		private bool a;

		// Token: 0x04000036 RID: 54
		private Brush a;

		// Token: 0x04000037 RID: 55
		private Brush b;

		// Token: 0x04000038 RID: 56
		private PredefinedStyle a;

		// Token: 0x04000039 RID: 57
		private float b;

		// Token: 0x0400003A RID: 58
		private float c;

		// Token: 0x0400003B RID: 59
		private Color d;

		// Token: 0x0400003C RID: 60
		private Color e;

		// Token: 0x0400003D RID: 61
		private Color f;

		// Token: 0x0400003E RID: 62
		private BackgroundGradientMode b;

		// Token: 0x0400003F RID: 63
		internal VisualStyle a;
	}
}
