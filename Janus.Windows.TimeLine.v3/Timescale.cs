using System;
using System.ComponentModel;
using System.Drawing;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000008 RID: 8
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class Timescale : IJanusXmlLayoutsSupport
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0001B8D6 File Offset: 0x00019AD6
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0001B8D9 File Offset: 0x00019AD9
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0001B8DC File Offset: 0x00019ADC
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0001B8E0 File Offset: 0x00019AE0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != 1)
			{
				info.AddValue(global::a.a("ᒬᓘᓞᓗᓝ"), this.a);
			}
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒬᓞᓜᓝᓘᓖᒯᓘᓛᓖᓊᓝ"), this.a);
			}
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝ"), this.b);
			}
			if (this.b != this.a)
			{
				info.AddValue(global::a.a("ᒲᓗᓝᓎᓛᓟᓊᓕ"), this.b);
			}
			if (this.a != null && this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0001B9A8 File Offset: 0x00019BA8
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓞᓗᓝ"), typeof(int), 1);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓞᓜᓝᓘᓖᒯᓘᓛᓖᓊᓝ"), typeof(string), global::a.a(""));
			object propertyValue = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝ"), typeof(Font), null);
			if (propertyValue != null)
			{
				this.b = (Font)propertyValue;
			}
			else
			{
				this.b = null;
			}
			this.b = (TimeLineInterval)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓗᓝᓎᓛᓟᓊᓕ"), typeof(TimeLineInterval), this.a);
			info.DeserializeObject(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.FormatStyle);
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0001BA8C File Offset: 0x00019C8C
		internal bool a()
		{
			return this.a != 1 || this.a.Length > 0 || this.b != null || this.b != this.a || (this.a != null && this.a.ShouldSerialize());
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0001BAE8 File Offset: 0x00019CE8
		internal Timescale(TimeLine timeLine, Font defaultFont, TimeLineInterval defaultInterval)
		{
			this.a = timeLine;
			this.a = defaultFont;
			this.a = defaultInterval;
			this.b = defaultInterval;
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0001BB55 File Offset: 0x00019D55
		// (set) Token: 0x06000327 RID: 807 RVA: 0x0001BB60 File Offset: 0x00019D60
		[DefaultValue(1)]
		[Description("Specifies the frequency of unit labels on the timescale.")]
		public int Count
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentException();
				}
				if (this.a == value)
				{
					return;
				}
				int num = this.a;
				this.a = value;
				if (this.d())
				{
					this.a();
					return;
				}
				this.a = num;
				throw new ArgumentException(global::a.a("ᒪᓗᒉᓞᓙᓙᓎᓛᒉᓝᓒᓎᓛᒉᓑᓊᓜᒉᓕᓎᓜᓜᒉᓝᓒᓖᓎᒉᓙᓎᓛᒉᓝᓒᓌᓔᒉᓝᓑᓊᓗᒉᓘᓗᓎᒉᓘᓏᒉᓝᓑᓎᒉᓝᓒᓎᓛᓜᒉᓋᓎᓕᓘᓠᒉᓒᓝᒗ"));
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0001BBB4 File Offset: 0x00019DB4
		// (set) Token: 0x06000329 RID: 809 RVA: 0x0001BBBC File Offset: 0x00019DBC
		[Description("Indicates the custom date-time format string for this timescale")]
		[DefaultValue("")]
		public string CustomFormat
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
					this.a();
				}
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0001BBD9 File Offset: 0x00019DD9
		[Description("Represents the TimeLineFormatStyle used to draw this Timescale in the TimeLine control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new TimeLineFormatStyle(this.a, PredefinedStyle.None);
				}
				return this.a;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0001BBFB File Offset: 0x00019DFB
		// (set) Token: 0x0600032C RID: 812 RVA: 0x0001BC12 File Offset: 0x00019E12
		[Description("Represents the font of the text displayed by the timescale.")]
		public Font Font
		{
			get
			{
				if (this.b != null)
				{
					return this.b;
				}
				return this.a;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.a();
				}
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0001BC2A File Offset: 0x00019E2A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFont()
		{
			return this.b != null;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0001BC38 File Offset: 0x00019E38
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFont()
		{
			this.Font = null;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0001BC41 File Offset: 0x00019E41
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeInterval()
		{
			return this.b != this.a;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0001BC54 File Offset: 0x00019E54
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetInterval()
		{
			this.Interval = this.a;
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0001BC62 File Offset: 0x00019E62
		// (set) Token: 0x06000332 RID: 818 RVA: 0x0001BC6C File Offset: 0x00019E6C
		[Localizable(true)]
		[Description("Specifies the time interval in which the timescale is divided.")]
		public TimeLineInterval Interval
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TimeLineInterval), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.b == value)
				{
					return;
				}
				TimeLineInterval timeLineInterval = this.b;
				this.b = value;
				if (this.d())
				{
					this.a();
					return;
				}
				this.b = timeLineInterval;
				throw new ArgumentException(global::a.a("ᒪᓗᒉᓞᓙᓙᓎᓛᒉᓝᓒᓎᓛᒉᓑᓊᓜᒉᓕᓎᓜᓜᒉᓝᓒᓖᓎᒉᓙᓎᓛᒉᓝᓒᓌᓔᒉᓝᓑᓊᓗᒉᓘᓗᓎᒉᓘᓏᒉᓝᓑᓎᒉᓝᓒᓎᓛᓜᒉᓋᓎᓕᓘᓠᒉᓒᓝᒗ"));
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0001BCD3 File Offset: 0x00019ED3
		internal bool b()
		{
			return this.a;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0001BCDB File Offset: 0x00019EDB
		internal void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0001BCE4 File Offset: 0x00019EE4
		internal Rectangle a()
		{
			return this.a;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0001BCEC File Offset: 0x00019EEC
		internal void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0001BCF5 File Offset: 0x00019EF5
		internal int a()
		{
			return this.b;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0001BCFD File Offset: 0x00019EFD
		internal void a(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0001BD06 File Offset: 0x00019F06
		internal bool c()
		{
			return this.b;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0001BD0E File Offset: 0x00019F0E
		internal void b(bool A_1)
		{
			this.b = true;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0001BD17 File Offset: 0x00019F17
		private void a()
		{
			this.b = true;
			if (this.a != null)
			{
				this.a.O();
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0001BD33 File Offset: 0x00019F33
		private bool d()
		{
			return this.a == null || this.a.a(this.a.TimescaleTiers);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0001BD55 File Offset: 0x00019F55
		internal void b()
		{
			this.c = this.a;
			this.c = this.b;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0001BD6F File Offset: 0x00019F6F
		internal void c()
		{
			this.a = this.c;
			this.b = this.c;
		}

		// Token: 0x04000119 RID: 281
		private const string _Deleted;

		// Token: 0x0400011A RID: 282
		private TimeLine a;

		// Token: 0x0400011B RID: 283
		private Font a;

		// Token: 0x0400011C RID: 284
		private TimeLineInterval a = TimeLineInterval.Month;

		// Token: 0x0400011D RID: 285
		private int a = 1;

		// Token: 0x0400011E RID: 286
		private string a = global::a.a("");

		// Token: 0x0400011F RID: 287
		private TimeLineFormatStyle a;

		// Token: 0x04000120 RID: 288
		private Font b;

		// Token: 0x04000121 RID: 289
		private TimeLineInterval b = TimeLineInterval.Month;

		// Token: 0x04000122 RID: 290
		private bool a;

		// Token: 0x04000123 RID: 291
		private Rectangle a = Rectangle.Empty;

		// Token: 0x04000124 RID: 292
		private int b;

		// Token: 0x04000125 RID: 293
		private bool b = true;

		// Token: 0x04000126 RID: 294
		private int c = 1;

		// Token: 0x04000127 RID: 295
		private TimeLineInterval c;
	}
}
