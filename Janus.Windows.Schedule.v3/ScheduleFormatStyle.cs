using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200001B RID: 27
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	[Localizable(true)]
	public class ScheduleFormatStyle : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00034C27 File Offset: 0x00032E27
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00034C2F File Offset: 0x00032E2F
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00034C32 File Offset: 0x00032E32
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00034C38 File Offset: 0x00032E38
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
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓙᓑᓊ"), typeof(int), -1);
			this.b = (AlphaMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00034EE4 File Offset: 0x000330E4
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
			if (!this.b.IsEmpty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝ"), this.b);
			}
			if (this.a != BackgroundGradientMode.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒰᓛᓊᓍᓒᓎᓗᓝᒶᓘᓍᓎ"), this.a);
			}
			if (this.b != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.b);
			}
			if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒪᓕᓙᓑᓊ"), this.a);
			}
			if (this.b != AlphaMode.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.b);
			}
			if (this.a != AlphaMode.Empty)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.a);
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00035122 File Offset: 0x00033322
		public ScheduleFormatStyle() : this(PredefinedStyle.None)
		{
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0003512C File Offset: 0x0003332C
		internal ScheduleFormatStyle(PredefinedStyle predefinedStyle)
		{
			this.a = global::a.a("");
			this.a = 1f;
			this.a = true;
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.a = VisualStyle.Standard;
			this.b = -1f;
			this.c = -1f;
			base..ctor();
			this.a = predefinedStyle;
			this.a = false;
			this.Reset();
			this.a = true;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x000351BC File Offset: 0x000333BC
		internal ScheduleFormatStyle(JNSM owner, PredefinedStyle predefinedStyle)
		{
			this.a = global::a.a("");
			this.a = 1f;
			this.a = true;
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.a = VisualStyle.Standard;
			this.b = -1f;
			this.c = -1f;
			base..ctor();
			this.a = owner;
			this.a = predefinedStyle;
			this.a = false;
			this.Reset();
			this.a = true;
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00035251 File Offset: 0x00033451
		[Browsable(false)]
		public Schedule Schedule
		{
			get
			{
				if (this.a == null)
				{
					return null;
				}
				return this.a.Schedule;
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00035268 File Offset: 0x00033468
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = Color.Empty;
			this.a = -1;
			this.a = AlphaMode.Empty;
			this.b = AlphaMode.Empty;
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
			this.a(VisualStyle.Default, null, Office2007ColorScheme.Default, Color.Empty, null);
			this.b();
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0003530C File Offset: 0x0003350C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return !this.a.IsEmpty || this.a != null || this.a != TriState.Empty || this.b != TriState.Empty || this.d != TriState.Empty || this.c != TriState.Empty || !this.c.IsEmpty || this.a != 1f || this.b != -1f || this.c != -1f || !this.b.IsEmpty || this.a != BackgroundGradientMode.Empty || this.a != -1 || this.a != AlphaMode.Empty || this.b != AlphaMode.Empty;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x000353CF File Offset: 0x000335CF
		internal bool a()
		{
			return (this.a == PredefinedStyle.None || !(this.a is Schedule)) && this.b();
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x000353F0 File Offset: 0x000335F0
		internal bool b()
		{
			return this.a.IsEmpty && this.a == TriState.Empty && this.b == TriState.Empty && this.d == TriState.Empty && this.c == TriState.Empty && this.c.IsEmpty && this.b == -1f && this.c == -1f && this.b.IsEmpty && this.a == BackgroundGradientMode.Empty && this.a == -1 && this.a == AlphaMode.Empty && this.b == AlphaMode.Empty;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0003549C File Offset: 0x0003369C
		public ScheduleFormatStyle(ScheduleFormatStyle baseStyle)
		{
			this.a = global::a.a("");
			this.a = 1f;
			this.a = true;
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.a = VisualStyle.Standard;
			this.b = -1f;
			this.c = -1f;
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
			this.a = baseStyle.a;
			this.a = baseStyle.a;
			this.b = baseStyle.b;
			if (this.a == -1 && baseStyle.a != null)
			{
				this.a = baseStyle.a.DefaultAlpha;
			}
			if (this.a == AlphaMode.Empty && baseStyle.a != null)
			{
				this.a = baseStyle.a.BackColorAlphaMode;
			}
			if (this.b == AlphaMode.Empty && baseStyle.a != null)
			{
				this.b = baseStyle.a.ForeColorAlphaMode;
			}
			this.a = false;
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00035678 File Offset: 0x00033878
		internal ScheduleFormatStyle a()
		{
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle();
			scheduleFormatStyle.a = PredefinedStyle.None;
			scheduleFormatStyle.a = this.BackColor;
			if (this.a != null)
			{
				scheduleFormatStyle.a = (Font)this.a.Clone();
				scheduleFormatStyle.a = TriState.Empty;
				scheduleFormatStyle.b = TriState.Empty;
				scheduleFormatStyle.d = TriState.Empty;
				scheduleFormatStyle.c = TriState.Empty;
			}
			else
			{
				scheduleFormatStyle.a = this.a;
				scheduleFormatStyle.b = this.b;
				scheduleFormatStyle.d = this.d;
				scheduleFormatStyle.c = this.c;
			}
			scheduleFormatStyle.a = this.a;
			scheduleFormatStyle.a = this.a;
			scheduleFormatStyle.b = this.b;
			scheduleFormatStyle.c = this.ForeColor;
			scheduleFormatStyle.a = this.a;
			scheduleFormatStyle.b = this.b;
			scheduleFormatStyle.c = this.c;
			scheduleFormatStyle.b = this.BackColorGradient;
			scheduleFormatStyle.a = this.BackgroundGradientMode;
			return scheduleFormatStyle;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00035777 File Offset: 0x00033977
		internal float a()
		{
			return this.a;
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0003577F File Offset: 0x0003397F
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

		// Token: 0x060005FA RID: 1530 RVA: 0x000357B4 File Offset: 0x000339B4
		internal ScheduleFormatStyle a(ScheduleFormatStyle A_1)
		{
			if (A_1 == null || (A_1.a == PredefinedStyle.None && A_1.b()))
			{
				return this;
			}
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this);
			if (A_1.a != 1f)
			{
				scheduleFormatStyle.a = A_1.a;
			}
			if (!A_1.BackColor.IsEmpty)
			{
				scheduleFormatStyle.a = A_1.BackColor;
			}
			if (A_1.a != -1)
			{
				scheduleFormatStyle.a = A_1.a;
			}
			if (A_1.a != AlphaMode.Empty)
			{
				scheduleFormatStyle.a = A_1.a;
			}
			if (A_1.b != AlphaMode.Empty)
			{
				scheduleFormatStyle.b = A_1.b;
			}
			if (!A_1.ForeColor.IsEmpty)
			{
				scheduleFormatStyle.c = A_1.ForeColor;
			}
			if (A_1.b != -1f)
			{
				scheduleFormatStyle.b = A_1.b;
			}
			if (A_1.c != -1f)
			{
				scheduleFormatStyle.c = A_1.c;
			}
			if (!A_1.BackColorGradient.IsEmpty)
			{
				scheduleFormatStyle.b = A_1.BackColorGradient;
			}
			if (A_1.BackgroundGradientMode != BackgroundGradientMode.Empty)
			{
				scheduleFormatStyle.a = A_1.BackgroundGradientMode;
			}
			if (A_1.a != null)
			{
				scheduleFormatStyle.a = A_1.a;
			}
			else
			{
				if (A_1.a != TriState.Empty)
				{
					scheduleFormatStyle.a = A_1.a;
				}
				if (A_1.b != TriState.Empty)
				{
					scheduleFormatStyle.b = A_1.b;
				}
				if (A_1.d != TriState.Empty)
				{
					scheduleFormatStyle.d = A_1.d;
				}
				if (A_1.c != TriState.Empty)
				{
					scheduleFormatStyle.c = A_1.c;
				}
				if (scheduleFormatStyle.a != null)
				{
					scheduleFormatStyle.a();
				}
			}
			return scheduleFormatStyle;
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00035942 File Offset: 0x00033B42
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x0003595E File Offset: 0x00033B5E
		[Description("The background color of this ScheduleFormatStyle.")]
		public Color BackColor
		{
			get
			{
				if (this.a.IsEmpty)
				{
					return this.d;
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

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x0003597B File Offset: 0x00033B7B
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x00035997 File Offset: 0x00033B97
		[Description("Specifies the background color used in a linear gradient pathern.")]
		public Color BackColorGradient
		{
			get
			{
				if (this.b.IsEmpty)
				{
					return this.e;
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

		// Token: 0x060005FF RID: 1535 RVA: 0x000359B4 File Offset: 0x00033BB4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorGradient()
		{
			this.BackColorGradient = Color.Empty;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x000359C1 File Offset: 0x00033BC1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorGradient()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x000359D1 File Offset: 0x00033BD1
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x000359E8 File Offset: 0x00033BE8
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

		// Token: 0x06000603 RID: 1539 RVA: 0x00035A00 File Offset: 0x00033C00
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackgroundGradientMode()
		{
			return !this.a.Equals(BackgroundGradientMode.Empty);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00035A1B File Offset: 0x00033C1B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackgroundGradientMode()
		{
			this.BackgroundGradientMode = BackgroundGradientMode.Empty;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00035A24 File Offset: 0x00033C24
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColor()
		{
			this.BackColor = Color.Empty;
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00035A31 File Offset: 0x00033C31
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x00035A41 File Offset: 0x00033C41
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x00035A5D File Offset: 0x00033C5D
		[Description("Specifies the foreground color of the ScheduleFormatStyle.")]
		public Color ForeColor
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
					this.b();
				}
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00035A7A File Offset: 0x00033C7A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetForeColor()
		{
			this.ForeColor = Color.Empty;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00035A87 File Offset: 0x00033C87
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00035A97 File Offset: 0x00033C97
		internal Font a()
		{
			return this.a;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00035A9F File Offset: 0x00033C9F
		internal void a(Font A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.b();
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00035AB7 File Offset: 0x00033CB7
		private void b(Font A_1)
		{
			if (this.a == 1f)
			{
				this.a = A_1;
				return;
			}
			this.a = new Font(A_1.FontFamily, A_1.Size * this.a);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00035AEC File Offset: 0x00033CEC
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

		// Token: 0x0600060F RID: 1551 RVA: 0x00035B74 File Offset: 0x00033D74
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

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00035C9E File Offset: 0x00033E9E
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x00035CA8 File Offset: 0x00033EA8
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

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x00035CF6 File Offset: 0x00033EF6
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x00035D00 File Offset: 0x00033F00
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
					this.b();
				}
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00035D50 File Offset: 0x00033F50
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

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x00035DF6 File Offset: 0x00033FF6
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x00035E00 File Offset: 0x00034000
		[Description("Specifies whether the Font object used is underlined.")]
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

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x00035E4E File Offset: 0x0003404E
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x00035E58 File Offset: 0x00034058
		[Description("Specifies whether the Font object used has a horizontal line through the font.")]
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

		// Token: 0x06000619 RID: 1561 RVA: 0x00035EA6 File Offset: 0x000340A6
		private void b()
		{
			if (this.a && this.a != null)
			{
				this.a.InvalidateFormatStyleLayout();
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00035EC4 File Offset: 0x000340C4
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

		// Token: 0x0600061B RID: 1563 RVA: 0x00035F1F File Offset: 0x0003411F
		internal bool c()
		{
			return this.BackgroundGradientMode != BackgroundGradientMode.Empty && this.BackgroundGradientMode != BackgroundGradientMode.Solid;
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00035F38 File Offset: 0x00034138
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

		// Token: 0x0600061D RID: 1565 RVA: 0x0003607C File Offset: 0x0003427C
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

		// Token: 0x0600061E RID: 1566 RVA: 0x000360D4 File Offset: 0x000342D4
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

		// Token: 0x0600061F RID: 1567 RVA: 0x000361AC File Offset: 0x000343AC
		internal int a()
		{
			AlphaMode backColorAlphaMode = this.a;
			if (backColorAlphaMode == AlphaMode.Empty && this.a != null)
			{
				backColorAlphaMode = this.a.BackColorAlphaMode;
			}
			switch (backColorAlphaMode)
			{
			case AlphaMode.Transparent:
				return 0;
			case AlphaMode.UseAlpha:
				if (this.a != -1)
				{
					return this.a;
				}
				if (this.a != null)
				{
					return this.a.DefaultAlpha;
				}
				return 255;
			default:
				return 255;
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0003621C File Offset: 0x0003441C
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

		// Token: 0x06000621 RID: 1569 RVA: 0x0003627C File Offset: 0x0003447C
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

		// Token: 0x06000622 RID: 1570 RVA: 0x000362C6 File Offset: 0x000344C6
		internal PredefinedStyle a()
		{
			return this.a;
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x000362CE File Offset: 0x000344CE
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x000362D6 File Offset: 0x000344D6
		[Description("Indicates the percentage of the BlendColor to blend with the BackColor.")]
		[DefaultValue(-1f)]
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

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0003630C File Offset: 0x0003450C
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x00036314 File Offset: 0x00034514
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

		// Token: 0x06000627 RID: 1575 RVA: 0x0003634A File Offset: 0x0003454A
		internal float b()
		{
			if (this.b != -1f)
			{
				return this.b;
			}
			if (this.a != null)
			{
				return this.a.DefaultBlend;
			}
			return 0f;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00036379 File Offset: 0x00034579
		internal string a()
		{
			return this.b;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00036381 File Offset: 0x00034581
		internal void a(string A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0003638A File Offset: 0x0003458A
		internal float c()
		{
			if (this.c != -1f)
			{
				return this.c;
			}
			if (this.a != null)
			{
				return this.a.DefaultBlend;
			}
			return 0f;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000363B9 File Offset: 0x000345B9
		internal Color a()
		{
			if (this.a != null)
			{
				return this.a.BlendColor;
			}
			return SystemColors.Window;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x000363D4 File Offset: 0x000345D4
		internal Color b()
		{
			if (this.BackColor.IsEmpty && this.b() == 0f)
			{
				return this.BackColor;
			}
			return this.a(this.a(), this.BackColor, this.b());
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0003641F File Offset: 0x0003461F
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x00036427 File Offset: 0x00034627
		[DefaultValue(-1)]
		[Description("Represents the alpha component that will be applied to colors in the FormatStyle.")]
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

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00036451 File Offset: 0x00034651
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x00036459 File Offset: 0x00034659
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
					this.b();
				}
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0003648E File Offset: 0x0003468E
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x00036496 File Offset: 0x00034696
		[Description("Determines how alpha should be combined with the foreground color.")]
		[DefaultValue(AlphaMode.Empty)]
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
					this.b();
				}
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x000364CC File Offset: 0x000346CC
		internal void a(Office2007ColorScheme A_1, Color A_2, Office2007ControlRenderer A_3)
		{
			if (A_1 == Office2007ColorScheme.Default)
			{
				A_1 = JNSW.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (A_2.IsEmpty)
			{
				A_2 = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			switch (A_1)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				switch (this.a)
				{
				case PredefinedStyle.Hour:
					this.d = Color.FromArgb(230, 237, 247);
					return;
				case PredefinedStyle.Appointment:
				case PredefinedStyle.Day:
					break;
				case PredefinedStyle.AllDay:
					this.d = Color.FromArgb(165, 191, 225);
					return;
				case PredefinedStyle.TimeNavigator:
					this.d = Color.FromArgb(227, 239, 255);
					this.f = A_3.ControlTextColor;
					return;
				case PredefinedStyle.Header:
					this.d = Color.FromArgb(229, 236, 246);
					this.e = Color.FromArgb(210, 223, 240);
					this.b = BackgroundGradientMode.Vertical;
					return;
				case PredefinedStyle.Selected:
					this.d = Color.FromArgb(41, 76, 122);
					this.b = BackgroundGradientMode.Solid;
					return;
				case PredefinedStyle.SelectedInactive:
					this.d = A_3.SelectedInactiveBackColor;
					this.b = BackgroundGradientMode.Solid;
					return;
				case PredefinedStyle.Trailing:
					this.f = A_3.DisabledTextColor;
					return;
				case PredefinedStyle.WorkHour:
					this.d = Color.FromArgb(255, 255, 255);
					return;
				case PredefinedStyle.AlternatingDay:
					this.d = Color.FromArgb(165, 191, 225);
					return;
				default:
					return;
				}
				break;
			case Office2007ColorScheme.Silver:
			case Office2007ColorScheme.Black:
				switch (this.a)
				{
				case PredefinedStyle.Hour:
					this.d = Color.FromArgb(232, 234, 236);
					return;
				case PredefinedStyle.Appointment:
				case PredefinedStyle.Day:
					break;
				case PredefinedStyle.AllDay:
					this.d = Color.FromArgb(199, 203, 209);
					return;
				case PredefinedStyle.TimeNavigator:
					this.d = Color.FromArgb(240, 241, 242);
					this.f = A_3.ControlTextColor;
					return;
				case PredefinedStyle.Header:
					this.d = Color.FromArgb(220, 223, 226);
					this.e = Color.FromArgb(206, 209, 214);
					this.b = BackgroundGradientMode.Vertical;
					return;
				case PredefinedStyle.Selected:
					this.d = Color.FromArgb(76, 83, 92);
					this.b = BackgroundGradientMode.Solid;
					return;
				case PredefinedStyle.SelectedInactive:
					this.d = A_3.SelectedInactiveBackColor;
					this.b = BackgroundGradientMode.Solid;
					return;
				case PredefinedStyle.Trailing:
					this.f = A_3.DisabledTextColor;
					return;
				case PredefinedStyle.WorkHour:
					this.d = Color.FromArgb(255, 255, 255);
					return;
				case PredefinedStyle.AlternatingDay:
					this.d = Color.FromArgb(199, 203, 209);
					return;
				default:
					return;
				}
				break;
			case Office2007ColorScheme.Custom:
				this.a(A_2, A_3);
				break;
			default:
				return;
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000367A8 File Offset: 0x000349A8
		private void a(Color A_1, Office2007ControlRenderer A_2)
		{
			float brightness = A_1.GetBrightness();
			if ((double)brightness <= 0.25)
			{
				A_1 = JNSW.a(A_1, Color.White, 10);
			}
			else if ((double)brightness >= 0.75)
			{
				A_1 = JNSW.a(A_1, Color.Black, 20);
			}
			switch (this.a)
			{
			case PredefinedStyle.Hour:
				this.d = JNSW.a(A_1, Color.White, 90);
				return;
			case PredefinedStyle.Appointment:
			case PredefinedStyle.Day:
				break;
			case PredefinedStyle.AllDay:
				this.d = JNSW.a(A_1, Color.White, 65);
				return;
			case PredefinedStyle.TimeNavigator:
				this.d = JNSW.a(A_1, Color.White, 80);
				this.f = A_2.ControlTextColor;
				return;
			case PredefinedStyle.Header:
				this.d = JNSW.a(A_1, Color.White, 85);
				this.e = JNSW.a(A_1, Color.White, 80);
				this.b = BackgroundGradientMode.Vertical;
				return;
			case PredefinedStyle.Selected:
				A_1 = JNSW.a(A_1, Color.White, 20);
				this.d = JNSW.a(A_1, Color.Black, 15);
				this.b = BackgroundGradientMode.Solid;
				return;
			case PredefinedStyle.SelectedInactive:
				this.d = A_2.SelectedInactiveBackColor;
				this.b = BackgroundGradientMode.Solid;
				return;
			case PredefinedStyle.Trailing:
				this.f = A_2.DisabledTextColor;
				return;
			case PredefinedStyle.WorkHour:
				this.d = Color.FromArgb(255, 255, 255);
				return;
			case PredefinedStyle.AlternatingDay:
				this.d = JNSW.a(A_1, Color.White, 65);
				break;
			default:
				return;
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00036924 File Offset: 0x00034B24
		internal void a(VisualStyle A_1, JanusColorScheme A_2, Office2007ColorScheme A_3, Color A_4, Office2007ControlRenderer A_5)
		{
			Color a_;
			Color color;
			Color a_2;
			Color a_3;
			Color color2;
			Color color3;
			Color color4;
			if (A_2 != null)
			{
				a_ = A_2.ControlColor;
				color = A_2.ControlDarkColor;
				a_2 = A_2.WindowColor;
				a_3 = A_2.HighlightColor;
				color2 = A_2.ControlTextColor;
				color3 = A_2.WindowTextColor;
				color4 = A_2.GrayTextColor;
			}
			else
			{
				a_ = SystemColors.Control;
				a_2 = SystemColors.Window;
				color = SystemColors.ControlDark;
				a_3 = SystemColors.Highlight;
				color2 = SystemColors.ControlText;
				color3 = SystemColors.HighlightText;
				color4 = SystemColors.GrayText;
			}
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.b = BackgroundGradientMode.Empty;
			this.f = Color.Empty;
			this.a = A_1;
			if (A_1 == VisualStyle.Office2007)
			{
				this.a(A_3, A_4, A_5);
				return;
			}
			if (A_1 == VisualStyle.Office2003 || A_1 == VisualStyle.VS2005)
			{
				switch (this.a)
				{
				case PredefinedStyle.Hour:
					this.d = Color.FromArgb(255, 244, 188);
					break;
				case PredefinedStyle.Appointment:
					this.d = a_2;
					break;
				case PredefinedStyle.AllDay:
					this.d = color;
					break;
				case PredefinedStyle.TimeNavigator:
					this.d = JNSW.a(a_, a_2, 0.27f);
					this.e = a_;
					this.b = BackgroundGradientMode.Horizontal;
					break;
				case PredefinedStyle.Header:
					this.d = JNSW.a(a_, a_2, 0.27f);
					this.e = a_;
					this.b = BackgroundGradientMode.Vertical;
					break;
				case PredefinedStyle.Selected:
					this.d = JNSW.a(a_3, a_2, 0.5f);
					this.b = BackgroundGradientMode.Solid;
					this.f = color3;
					break;
				case PredefinedStyle.SelectedInactive:
					this.d = a_;
					this.b = BackgroundGradientMode.Solid;
					this.f = color2;
					break;
				case PredefinedStyle.Trailing:
					this.f = color4;
					this.d = Color.Empty;
					break;
				case PredefinedStyle.WorkHour:
					this.d = Color.FromArgb(255, 255, 213);
					break;
				default:
					this.d = Color.Empty;
					break;
				}
			}
			else
			{
				switch (this.a)
				{
				case PredefinedStyle.Hour:
					this.d = Color.FromArgb(192, 192, 0);
					break;
				case PredefinedStyle.Appointment:
					this.d = a_2;
					break;
				case PredefinedStyle.AllDay:
					this.d = color;
					break;
				case PredefinedStyle.TimeNavigator:
					this.d = a_;
					break;
				case PredefinedStyle.Header:
					this.d = a_;
					break;
				case PredefinedStyle.Selected:
					this.d = a_3;
					this.b = BackgroundGradientMode.Solid;
					this.f = color3;
					break;
				case PredefinedStyle.SelectedInactive:
					this.d = a_;
					this.b = BackgroundGradientMode.Solid;
					this.f = color2;
					break;
				case PredefinedStyle.Trailing:
					this.f = color4;
					this.d = Color.Empty;
					break;
				case PredefinedStyle.WorkHour:
					this.d = Color.FromArgb(255, 255, 192);
					break;
				default:
					this.d = Color.Empty;
					break;
				}
			}
			this.b();
		}

		// Token: 0x04000256 RID: 598
		internal JNSM a;

		// Token: 0x04000257 RID: 599
		internal string a;

		// Token: 0x04000258 RID: 600
		private float a;

		// Token: 0x04000259 RID: 601
		private Color a;

		// Token: 0x0400025A RID: 602
		private Color b;

		// Token: 0x0400025B RID: 603
		private BackgroundGradientMode a;

		// Token: 0x0400025C RID: 604
		private Color c;

		// Token: 0x0400025D RID: 605
		private Font a;

		// Token: 0x0400025E RID: 606
		internal TriState a;

		// Token: 0x0400025F RID: 607
		private TriState b;

		// Token: 0x04000260 RID: 608
		private TriState c;

		// Token: 0x04000261 RID: 609
		private TriState d;

		// Token: 0x04000262 RID: 610
		private bool a;

		// Token: 0x04000263 RID: 611
		private Brush a;

		// Token: 0x04000264 RID: 612
		private Brush b;

		// Token: 0x04000265 RID: 613
		private PredefinedStyle a;

		// Token: 0x04000266 RID: 614
		private Color d;

		// Token: 0x04000267 RID: 615
		private Color e;

		// Token: 0x04000268 RID: 616
		private Color f;

		// Token: 0x04000269 RID: 617
		private BackgroundGradientMode b;

		// Token: 0x0400026A RID: 618
		internal VisualStyle a;

		// Token: 0x0400026B RID: 619
		private float b;

		// Token: 0x0400026C RID: 620
		private float c;

		// Token: 0x0400026D RID: 621
		private string b;

		// Token: 0x0400026E RID: 622
		private int a;

		// Token: 0x0400026F RID: 623
		private AlphaMode a;

		// Token: 0x04000270 RID: 624
		private AlphaMode b;
	}
}
