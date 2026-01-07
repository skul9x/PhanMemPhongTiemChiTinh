using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Data;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000056 RID: 86
	public class TimeLineStoredFilter : JanusStoredFilterBase, IFilterCondition, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0003184A File Offset: 0x0002FA4A
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.Key;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x00031852 File Offset: 0x0002FA52
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x00031855 File Offset: 0x0002FA55
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00031858 File Offset: 0x0002FA58
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.Description = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), typeof(string), global::a.a(""));
			this.a((bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝ"), typeof(bool), false));
			this.Key = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text2 != null)
				{
					try
					{
						Type type = Type.GetType(text2);
						this.Tag = PropertyValue.ConvertValue(text, type);
						goto IL_F8;
					}
					catch
					{
						this.Tag = text;
						goto IL_F8;
					}
				}
				this.Tag = text;
			}
			IL_F8:
			PropertyValue propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				this.FilterCondition = new TimeLineFilterCondition();
				this.FilterCondition.a(this);
				propertyValue.DeserializeObject(this.FilterCondition);
			}
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x000319A4 File Offset: 0x0002FBA4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.Description != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), this.Description);
			}
			if (this.FilterCondition != null)
			{
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.FilterCondition);
			}
			if (this.a())
			{
				info.AddValue(global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝ"), this.a());
			}
			if (this.Key != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.Key);
			}
			if (this.Tag != null)
			{
				if (!(this.Tag is string))
				{
					info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.Tag.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒽᓊᓐ"), this.Tag);
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x00031A9F File Offset: 0x0002FC9F
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x00031AA7 File Offset: 0x0002FCA7
		[Description("Represents the key used to identify an object in a colletion.")]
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

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x00031AB0 File Offset: 0x0002FCB0
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x00031AB8 File Offset: 0x0002FCB8
		[Description("The description of the stored filter.")]
		[DefaultValue("")]
		public string Description
		{
			get
			{
				return base.BaseDescription;
			}
			set
			{
				base.BaseDescription = value;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x00031AC1 File Offset: 0x0002FCC1
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x00031AC9 File Offset: 0x0002FCC9
		[Description("Represents an object that contains data to associate with the field.")]
		[TypeConverter("System.ComponentModel.StringConverter")]
		[DefaultValue(null)]
		public object Tag
		{
			get
			{
				return base.BaseTag;
			}
			set
			{
				base.BaseTag = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x00031AD2 File Offset: 0x0002FCD2
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x00031ADF File Offset: 0x0002FCDF
		[Editor(typeof(FilterConditionEditor), typeof(UITypeEditor))]
		[Description("The TimeLineFilterCondition instance associated to this instance.")]
		[TypeConverter(typeof(FilterConditionConverter))]
		[DefaultValue(null)]
		public TimeLineFilterCondition FilterCondition
		{
			get
			{
				return (TimeLineFilterCondition)base.BaseFilterCondition;
			}
			set
			{
				base.BaseFilterCondition = value;
			}
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x00031AE8 File Offset: 0x0002FCE8
		internal TimeLineStoredFilterCollection a()
		{
			return (TimeLineStoredFilterCollection)base.BaseParentCollection;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00031AF5 File Offset: 0x0002FCF5
		internal void a(TimeLineStoredFilterCollection A_1)
		{
			base.BaseSetParentCollection(A_1);
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x00031B00 File Offset: 0x0002FD00
		[Browsable(false)]
		public TimeLine TimeLine
		{
			get
			{
				JNSK jnsk = base.BaseTable as JNSK;
				if (jnsk != null)
				{
					return jnsk.a();
				}
				return null;
			}
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00031B24 File Offset: 0x0002FD24
		internal bool a()
		{
			return base.BaseIsCurrent;
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00031B2C File Offset: 0x0002FD2C
		internal void a(bool A_1)
		{
			base.BaseIsCurrent = A_1;
		}
	}
}
