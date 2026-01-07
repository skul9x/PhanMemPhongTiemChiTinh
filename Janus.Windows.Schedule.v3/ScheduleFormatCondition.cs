using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200002D RID: 45
	[TypeConverter(typeof(ScheduleFormatConditionConverter))]
	public class ScheduleFormatCondition : JNSM, ICloneable, JNSP, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x000414A5 File Offset: 0x0003F6A5
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x000414AD File Offset: 0x0003F6AD
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x000414B0 File Offset: 0x0003F6B0
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x000414B4 File Offset: 0x0003F6B4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			if (this.Schedule != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num >= 0 && num < this.Schedule.Fields.Count)
				{
					this.a = this.Schedule.Fields[num];
				}
			}
			this.a = (ConditionOperator)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᒸᓙᓎᓛᓊᓝᓘᓛ"), typeof(ConditionOperator), ConditionOperator.Equal);
			this.e = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(bool), true);
			this.a = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒚ"), typeof(string), null);
			this.b = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒛ"), typeof(string), null);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			PropertyValue propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				this.a = new ScheduleFilterCondition();
				this.a.a = this;
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a = null;
			}
			this.b = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒚ"), typeof(int), -1);
			this.c = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒛ"), typeof(int), -1);
			this.d = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒜ"), typeof(int), -1);
			this.e = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒝ"), typeof(int), -1);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒚ"), typeof(string), global::a.a(""));
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒛ"), typeof(string), global::a.a(""));
			this.d = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒜ"), typeof(string), global::a.a(""));
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒝ"), typeof(string), global::a.a(""));
			info.DeserializeObject(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.FormatStyle);
			this.a();
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x000417D8 File Offset: 0x0003F9D8
		internal void a()
		{
			if (this.a != null && this.a.Type != typeof(string))
			{
				if (this.a != null)
				{
					this.a = PropertyValue.ConvertValue((string)this.a, this.a.Type);
				}
				if (this.b != null)
				{
					this.b = PropertyValue.ConvertValue((string)this.b, this.a.Type);
				}
			}
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00041858 File Offset: 0x0003FA58
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡ"), this.a.a);
			}
			if (this.a != ConditionOperator.Equal)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᒸᓙᓎᓛᓊᓝᓘᓛ"), this.a);
			}
			if (this.ShouldSerializeFormatStyle())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (!this.a.IsEmpty)
			{
				info.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.e.Length > 0)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.e);
			}
			if (!this.b)
			{
				info.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.b);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒚ"), this.a);
			}
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒛ"), this.b);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.a);
			}
			if (this.b != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒚ"), this.b);
			}
			if (this.c != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒛ"), this.c);
			}
			if (this.d != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒜ"), this.d);
			}
			if (this.e != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒝ"), this.e);
			}
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒚ"), this.a);
			}
			if (this.b.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒛ"), this.b);
			}
			if (this.d.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒜ"), this.d);
			}
			if (this.c.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒝ"), this.c);
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x00041AB7 File Offset: 0x0003FCB7
		int JNSM.DefaultAlpha
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x00041ABA File Offset: 0x0003FCBA
		AlphaMode JNSM.BackColorAlphaMode
		{
			get
			{
				return AlphaMode.Empty;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00041ABD File Offset: 0x0003FCBD
		float JNSM.DefaultBlend
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x00041AC4 File Offset: 0x0003FCC4
		Color JNSM.BlendColor
		{
			get
			{
				return Color.Empty;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00041ACB File Offset: 0x0003FCCB
		AlphaMode JNSM.ForeColorAlphaMode
		{
			get
			{
				return AlphaMode.Empty;
			}
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00041ACE File Offset: 0x0003FCCE
		void JNSM.InvalidateFormatStyleLayout()
		{
			if (this.Schedule != null)
			{
				((JNSM)this.Schedule).InvalidateFormatStyleLayout();
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x00041AE3 File Offset: 0x0003FCE3
		Schedule JNSM.Schedule
		{
			get
			{
				return this.Schedule;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00041AEB File Offset: 0x0003FCEB
		Schedule JNSP.Schedule
		{
			get
			{
				return this.Schedule;
			}
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00041AF3 File Offset: 0x0003FCF3
		public ScheduleFormatCondition() : this(null, ConditionOperator.Equal, null, null)
		{
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00041AFF File Offset: 0x0003FCFF
		public ScheduleFormatCondition(ScheduleField field, ConditionOperator conditionOperator, object value) : this(field, conditionOperator, value, null)
		{
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00041B0C File Offset: 0x0003FD0C
		public ScheduleFormatCondition(ScheduleField field, ConditionOperator conditionOperator, object value1, object value2)
		{
			this.a = field;
			this.a = conditionOperator;
			this.a = value1;
			this.b = value2;
			this.a = -1;
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00041BC8 File Offset: 0x0003FDC8
		[Browsable(false)]
		public int Index
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x00041BD0 File Offset: 0x0003FDD0
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x00041BD8 File Offset: 0x0003FDD8
		[DefaultValue(true)]
		[Description("Determines whether the format style associated to this ScheduleFormatCondition should be merged with the format style of another ScheduleFormatCondition")]
		public bool AllowMerge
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

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x00041BF0 File Offset: 0x0003FDF0
		// (set) Token: 0x06000799 RID: 1945 RVA: 0x00041BF8 File Offset: 0x0003FDF8
		[Description("Determines whether to apply the ScheduleFormatCondition in the appointments of the Schedule.")]
		[DefaultValue(true)]
		public bool Enabled
		{
			get
			{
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

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00041C10 File Offset: 0x0003FE10
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x00041C18 File Offset: 0x0003FE18
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ImageKeyConverter))]
		[Description("The key accessor for the image in the ImageList will be the first image in the appointments that match the condition.")]
		[DefaultValue("")]
		public string ImageKey1
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.a != value)
				{
					this.a = value;
					this.b = -1;
					this.b();
				}
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00041C4B File Offset: 0x0003FE4B
		// (set) Token: 0x0600079D RID: 1949 RVA: 0x00041C53 File Offset: 0x0003FE53
		[DefaultValue("")]
		[Description("The key accessor for the image in the ImageList that will be the second image in the appointments that match the condition.")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ImageKeyConverter))]
		public string ImageKey2
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.b != value)
				{
					this.b = value;
					this.c = -1;
					this.b();
				}
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x00041C86 File Offset: 0x0003FE86
		// (set) Token: 0x0600079F RID: 1951 RVA: 0x00041C8E File Offset: 0x0003FE8E
		[TypeConverter(typeof(ImageKeyConverter))]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Description("The key accessor for the image in the ImageList that will be the forth image in the appointments that match the condition.")]
		public string ImageKey4
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.c != value)
				{
					this.c = value;
					this.e = -1;
					this.b();
				}
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00041CC1 File Offset: 0x0003FEC1
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x00041CC9 File Offset: 0x0003FEC9
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[TypeConverter(typeof(ImageKeyConverter))]
		[Description("The key accessor for the image in the ImageList that will be the third image in the appointments that match the condition.")]
		public string ImageKey3
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.d != value)
				{
					this.d = value;
					this.d = -1;
					this.b();
				}
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00041CFC File Offset: 0x0003FEFC
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x00041D04 File Offset: 0x0003FF04
		[Description("Represents the image list index value of the first image that will be applied to the appointments that match the condition.")]
		[DefaultValue(-1)]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ImageIndexConverter))]
		public int ImageIndex1
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.a = global::a.a("");
					this.b();
				}
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x00041D2C File Offset: 0x0003FF2C
		// (set) Token: 0x060007A5 RID: 1957 RVA: 0x00041D34 File Offset: 0x0003FF34
		[TypeConverter(typeof(ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[Description("Represents the image list index value of the second image that will be applied to the appointments that match the condition.")]
		public int ImageIndex2
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.b = global::a.a("");
					this.b();
				}
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x00041D5C File Offset: 0x0003FF5C
		// (set) Token: 0x060007A7 RID: 1959 RVA: 0x00041D64 File Offset: 0x0003FF64
		[DefaultValue(-1)]
		[TypeConverter(typeof(ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Description("Represents the image list index value of the third image that will be applied to the appointments that match the condition.")]
		public int ImageIndex3
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					this.d = global::a.a("");
					this.b();
				}
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00041D8C File Offset: 0x0003FF8C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFormatStyle()
		{
			this.FormatStyle.Reset();
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00041D99 File Offset: 0x0003FF99
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFormatStyle()
		{
			return this.a != null && (this.a.a != this || !this.a.b());
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x00041DC3 File Offset: 0x0003FFC3
		// (set) Token: 0x060007AB RID: 1963 RVA: 0x00041DCB File Offset: 0x0003FFCB
		[DefaultValue(-1)]
		[TypeConverter(typeof(ImageIndexConverter))]
		[Description("Represents the image list index value of the forth image that will be applied to the appointments that match the condition.")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		public int ImageIndex4
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					this.c = global::a.a("");
					this.b();
				}
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00041DF4 File Offset: 0x0003FFF4
		public object Clone()
		{
			ScheduleFormatCondition scheduleFormatCondition = new ScheduleFormatCondition(this.a, this.a, this.a, this.b);
			scheduleFormatCondition.b = this.b;
			scheduleFormatCondition.a = this.FormatStyle.a();
			scheduleFormatCondition.a.a = scheduleFormatCondition;
			scheduleFormatCondition.b = this.b;
			scheduleFormatCondition.c = this.c;
			scheduleFormatCondition.d = this.d;
			scheduleFormatCondition.e = this.e;
			scheduleFormatCondition.a = this.a;
			scheduleFormatCondition.b = this.b;
			scheduleFormatCondition.d = this.d;
			scheduleFormatCondition.c = this.c;
			scheduleFormatCondition.a = -1;
			scheduleFormatCondition.e = this.e;
			return scheduleFormatCondition;
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x00041EBC File Offset: 0x000400BC
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x00041EC4 File Offset: 0x000400C4
		[Editor(typeof(FieldEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[TypeConverter(typeof(FieldConverter))]
		[Description("Represents the ScheduleField to compare the value(s).")]
		public ScheduleField Field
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

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x00041EDC File Offset: 0x000400DC
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x00041EE4 File Offset: 0x000400E4
		[DefaultValue(ConditionOperator.Equal)]
		[Description("Represents the operator used for comparison.")]
		public ConditionOperator ConditionOperator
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

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00041EFC File Offset: 0x000400FC
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x00041F04 File Offset: 0x00040104
		[Description("Represents the object value to compare")]
		[TypeConverter(typeof(StringConverter))]
		[DefaultValue(null)]
		public object Value1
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

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00041F1C File Offset: 0x0004011C
		// (set) Token: 0x060007B4 RID: 1972 RVA: 0x00041F24 File Offset: 0x00040124
		[TypeConverter(typeof(StringConverter))]
		[Description("The object value to compare when the condition operator requires two values.")]
		[DefaultValue(null)]
		public object Value2
		{
			get
			{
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

		// Token: 0x060007B5 RID: 1973 RVA: 0x00041F3C File Offset: 0x0004013C
		internal bool a(Schedule A_1)
		{
			return A_1 == null || this.a != null || this.a != null;
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00041F56 File Offset: 0x00040156
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x00041F5E File Offset: 0x0004015E
		[Description("Represents the color of the border for to the appointments that match the condition.")]
		public Color BorderColor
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

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x00041F7B File Offset: 0x0004017B
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x00041F98 File Offset: 0x00040198
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The ScheduleFormatStyle object that will be applied to the appointments that match the condition.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DefaultValue(null)]
		public ScheduleFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ScheduleFormatStyle(this, PredefinedStyle.None);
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

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00041FB0 File Offset: 0x000401B0
		// (set) Token: 0x060007BB RID: 1979 RVA: 0x00041FB8 File Offset: 0x000401B8
		[DefaultValue("")]
		[Description("Represents the key used to identify an object in a colletion.")]
		public string Key
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x00041FC1 File Offset: 0x000401C1
		// (set) Token: 0x060007BD RID: 1981 RVA: 0x00041FC9 File Offset: 0x000401C9
		[Description("The ScheduleFilterCondition that appointments need to meet in order to apply the FormatStyle associated to this instance in them.")]
		[Editor(typeof(FilterConditionEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(FilterConditionConverter))]
		[DefaultValue(null)]
		public ScheduleFilterCondition FilterCondition
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.a = null;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.a = this;
					}
				}
			}
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00042004 File Offset: 0x00040204
		internal bool a(ScheduleAppointment A_1)
		{
			object dataRow = A_1.DataRow;
			if (this.Schedule == null || (this.a == null && this.a == null))
			{
				return true;
			}
			if (this.a != null)
			{
				return this.a.a(A_1);
			}
			if (this.a == null)
			{
				return false;
			}
			object obj;
			if (A_1.d())
			{
				obj = A_1.GetValue(this.a);
			}
			else
			{
				if (dataRow == null)
				{
					return false;
				}
				obj = this.Schedule.a(A_1, this.a);
			}
			if (!JNSW.a(this.a) && !JNSW.a(obj))
			{
				this.a = Convert.ChangeType(this.a, obj.GetType());
			}
			if (!JNSW.a(this.b) && !JNSW.a(obj))
			{
				this.b = Convert.ChangeType(this.b, obj.GetType());
			}
			switch (this.a)
			{
			case ConditionOperator.Equal:
				return JNSW.a(obj, this.a, null, this.a.CompareIgnoreCase) == 0;
			case ConditionOperator.NotEqual:
				return JNSW.a(obj, this.a, null) != 0;
			case ConditionOperator.GreaterThan:
				return JNSW.a(obj, this.a, null) > 0;
			case ConditionOperator.LessThan:
				return JNSW.a(obj, this.a, null) < 0;
			case ConditionOperator.GreaterThanOrEqualTo:
				return JNSW.a(obj, this.a, null) >= 0;
			case ConditionOperator.LessThanOrEqualTo:
				return JNSW.a(obj, this.a, null) <= 0;
			case ConditionOperator.Between:
				return JNSW.a(obj, this.a, null) >= 0 && JNSW.a(obj, this.b, null) <= 0;
			case ConditionOperator.NotBetween:
				return JNSW.a(obj, this.a, null) < 0 || JNSW.a(obj, this.b, null) > 0;
			case ConditionOperator.Contains:
				return JNSW.a(obj, this.a);
			case ConditionOperator.NotContains:
				return !JNSW.a(obj, this.a);
			case ConditionOperator.BeginsWith:
				return JNSW.c(obj, this.a);
			case ConditionOperator.EndsWith:
				return JNSW.b(obj, this.a);
			case ConditionOperator.IsNull:
				return obj == null || Convert.IsDBNull(obj);
			case ConditionOperator.NotIsNull:
				return obj != null && !Convert.IsDBNull(obj);
			case ConditionOperator.IsEmpty:
			{
				bool flag = obj == null || Convert.IsDBNull(obj);
				return flag || (obj is string && (string)obj == global::a.a(""));
			}
			case ConditionOperator.NotIsEmpty:
			{
				bool flag = obj == null || Convert.IsDBNull(obj);
				return !flag && (!(obj is string) || !((string)obj == global::a.a("")));
			}
			default:
				return false;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x000422AA File Offset: 0x000404AA
		[Browsable(false)]
		public Schedule Schedule
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a;
				}
				return null;
			}
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x000422C1 File Offset: 0x000404C1
		internal void b()
		{
			if (this.a != null)
			{
				this.a.a.Invalidate();
			}
		}

		// Token: 0x0400034C RID: 844
		internal int a;

		// Token: 0x0400034D RID: 845
		private bool a = true;

		// Token: 0x0400034E RID: 846
		private bool b = true;

		// Token: 0x0400034F RID: 847
		private string a = global::a.a("");

		// Token: 0x04000350 RID: 848
		private string b = global::a.a("");

		// Token: 0x04000351 RID: 849
		private string c = global::a.a("");

		// Token: 0x04000352 RID: 850
		private string d = global::a.a("");

		// Token: 0x04000353 RID: 851
		private int b = -1;

		// Token: 0x04000354 RID: 852
		private int c = -1;

		// Token: 0x04000355 RID: 853
		private int d = -1;

		// Token: 0x04000356 RID: 854
		private int e = -1;

		// Token: 0x04000357 RID: 855
		private ScheduleField a;

		// Token: 0x04000358 RID: 856
		private ConditionOperator a;

		// Token: 0x04000359 RID: 857
		private object a;

		// Token: 0x0400035A RID: 858
		private object b;

		// Token: 0x0400035B RID: 859
		private Color a = Color.Empty;

		// Token: 0x0400035C RID: 860
		private ScheduleFormatStyle a;

		// Token: 0x0400035D RID: 861
		private string e = global::a.a("");

		// Token: 0x0400035E RID: 862
		private ScheduleFilterCondition a;

		// Token: 0x0400035F RID: 863
		internal ScheduleFormatConditionCollection a;
	}
}
