using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Data;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000057 RID: 87
	public class TimeLineGroupHeaderTotal : JanusGroupTotalBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x00031B35 File Offset: 0x0002FD35
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.Key;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x00031B3D File Offset: 0x0002FD3D
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x00031B40 File Offset: 0x0002FD40
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00031B44 File Offset: 0x0002FD44
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			if (this.TimeLine != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num >= 0 && num < this.TimeLine.Fields.Count)
				{
					this.Field = this.TimeLine.Fields[num];
				}
			}
			this.AggregateFunction = (AggregateFunction)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓐᓐᓛᓎᓐᓊᓝᓎᒯᓞᓗᓌᓝᓒᓘᓗ"), typeof(AggregateFunction), AggregateFunction.None);
			PropertyValue propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				TimeLineFilterCondition timeLineFilterCondition = new TimeLineFilterCondition();
				timeLineFilterCondition.a(this);
				propertyValue.DeserializeObject(timeLineFilterCondition);
				this.FilterCondition = timeLineFilterCondition;
			}
			this.a = (FormatMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), typeof(FormatMode), FormatMode.UseIFormattable);
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), typeof(string), global::a.a(""));
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓝᓊᓕᒹᓛᓎᓏᓒᓡ"), typeof(string), global::a.a("ᒑ"));
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓝᓊᓕᒼᓞᓏᓏᓒᓡ"), typeof(string), global::a.a("ᒒ"));
			this.Key = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00031CEC File Offset: 0x0002FEEC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.Field != null && this.Field.Index != -1)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ"), this.Field.Index);
			}
			if (this.AggregateFunction != AggregateFunction.None)
			{
				info.AddValue(global::a.a("ᒪᓐᓐᓛᓎᓐᓊᓝᓎᒯᓞᓗᓌᓝᓒᓘᓗ"), this.AggregateFunction);
			}
			if (this.FilterCondition != null)
			{
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.FilterCondition);
			}
			if (this.a != FormatMode.UseIFormattable)
			{
				info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), this.a);
			}
			if (this.c != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), this.c);
			}
			if (this.b != global::a.a("ᒑ"))
			{
				info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒹᓛᓎᓏᓒᓡ"), this.b);
			}
			if (this.a != global::a.a("ᒒ"))
			{
				info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒼᓞᓏᓏᓒᓡ"), this.a);
			}
			if (this.Key.Length > 0)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.Key);
			}
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00031E7E File Offset: 0x0003007E
		internal TimeLineGroupHeaderTotalCollection a()
		{
			return (TimeLineGroupHeaderTotalCollection)base.BaseParentCollection;
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00031E8B File Offset: 0x0003008B
		internal void a(TimeLineGroupHeaderTotalCollection A_1)
		{
			base.BaseSetParentCollection(A_1);
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x00031E94 File Offset: 0x00030094
		[Browsable(false)]
		public TimeLine TimeLine
		{
			get
			{
				if (this.a() != null)
				{
					return this.a().TimeLine;
				}
				return null;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00031EAB File Offset: 0x000300AB
		// (set) Token: 0x0600088A RID: 2186 RVA: 0x00031EB8 File Offset: 0x000300B8
		[Editor(typeof(FieldEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(FieldConverter))]
		[DefaultValue(null)]
		[Description("The TimeLineField object to summarize.")]
		public TimeLineField Field
		{
			get
			{
				return (TimeLineField)base.BaseField;
			}
			set
			{
				base.BaseField = value;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x00031EC1 File Offset: 0x000300C1
		// (set) Token: 0x0600088C RID: 2188 RVA: 0x00031ECE File Offset: 0x000300CE
		[Description("Indicates the aggregate function whose result will be shown in the total row.")]
		[DefaultValue(AggregateFunction.None)]
		public AggregateFunction AggregateFunction
		{
			get
			{
				return JNSAI.a(base.BaseAggregateFunction);
			}
			set
			{
				base.BaseAggregateFunction = JNSAI.a(value);
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x00031EDC File Offset: 0x000300DC
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x00031EE4 File Offset: 0x000300E4
		[Description("Indicates the string displayed after the total value.")]
		[DefaultValue(")")]
		public string TotalSuffix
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
				}
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x00031EFB File Offset: 0x000300FB
		// (set) Token: 0x06000890 RID: 2192 RVA: 0x00031F03 File Offset: 0x00030103
		[DefaultValue("(")]
		[Description("Indicates the string displayed before the total value")]
		public string TotalPrefix
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentException(global::a.a("ᒽᓘᓝᓊᓕᒹᓛᓎᓏᓒᓡᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒗ"));
				}
				if (this.b != value)
				{
					this.b = value;
				}
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x00031F2D File Offset: 0x0003012D
		// (set) Token: 0x06000892 RID: 2194 RVA: 0x00031F35 File Offset: 0x00030135
		[Description("Determines how values will be formatted.")]
		[DefaultValue(FormatMode.UseIFormattable)]
		public FormatMode TotalFormatMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FormatMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x00031F64 File Offset: 0x00030164
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x00031F6C File Offset: 0x0003016C
		[DefaultValue("")]
		[Description("Indicates the format to use when rendering total values.")]
		public string TotalFormatString
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentException(global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒗ"));
				}
				if (value != this.c)
				{
					this.c = value;
				}
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x00031F96 File Offset: 0x00030196
		// (set) Token: 0x06000896 RID: 2198 RVA: 0x00031FA3 File Offset: 0x000301A3
		[Description("Represents the TimeLineFilterCondition that rows need to meet in order to include them in the summary operation.")]
		[DefaultValue(null)]
		[TypeConverter(typeof(FilterConditionConverter))]
		[Editor(typeof(FilterConditionEditor), typeof(UITypeEditor))]
		public TimeLineFilterCondition FilterCondition
		{
			get
			{
				return (TimeLineFilterCondition)base.BaseCondition;
			}
			set
			{
				base.BaseCondition = value;
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00031FAC File Offset: 0x000301AC
		internal bool a(TimeLine A_1)
		{
			if (this.AggregateFunction == AggregateFunction.None)
			{
				return false;
			}
			if (this.Field == null)
			{
				if (this.AggregateFunction != AggregateFunction.Count)
				{
					return false;
				}
				if (this.FilterCondition != null && !this.FilterCondition.a(A_1))
				{
					return false;
				}
			}
			else if (this.FilterCondition != null && !this.FilterCondition.a(this.Field.TimeLine))
			{
				return false;
			}
			return true;
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x00032011 File Offset: 0x00030211
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x00032019 File Offset: 0x00030219
		[Description("The key used to identify an object in a colletion.")]
		[DefaultValue("")]
		public string Key
		{
			get
			{
				return base.BaseKey;
			}
			set
			{
				base.BaseKey = value;
			}
		}

		// Token: 0x04000381 RID: 897
		private string a = global::a.a("ᒒ");

		// Token: 0x04000382 RID: 898
		private string b = global::a.a("ᒑ");

		// Token: 0x04000383 RID: 899
		private FormatMode a = FormatMode.UseIFormattable;

		// Token: 0x04000384 RID: 900
		private string c = global::a.a("");
	}
}
