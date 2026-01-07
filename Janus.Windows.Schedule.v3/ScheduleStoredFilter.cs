using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000048 RID: 72
	[TypeConverter(typeof(ScheduleStoredFilterConverter))]
	public class ScheduleStoredFilter : JNSP, IFilterCondition, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x00047DEB File Offset: 0x00045FEB
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x00047DF3 File Offset: 0x00045FF3
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x00047DF6 File Offset: 0x00045FF6
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00047DFC File Offset: 0x00045FFC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), typeof(string), global::a.a(""));
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝ"), typeof(bool), false);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text2 != null)
				{
					try
					{
						Type type = Type.GetType(text2);
						this.a = PropertyValue.ConvertValue(text, type);
						goto IL_F8;
					}
					catch
					{
						this.a = text;
						goto IL_F8;
					}
				}
				this.a = text;
			}
			IL_F8:
			PropertyValue propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				this.a = new ScheduleFilterCondition();
				this.a.a = this;
				propertyValue.DeserializeObject(this.a);
			}
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00047F48 File Offset: 0x00046148
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.b != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), this.b);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.a);
			}
			if (this.a)
			{
				info.AddValue(global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝ"), this.a);
			}
			if (this.a != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.a != null)
			{
				if (!(this.a is string))
				{
					info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x0004806A File Offset: 0x0004626A
		// (set) Token: 0x0600092B RID: 2347 RVA: 0x00048072 File Offset: 0x00046272
		[Description("Represents the key used to identify an object in a colletion.")]
		[DefaultValue("")]
		public string Key
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x0004807B File Offset: 0x0004627B
		[Browsable(false)]
		public int Index
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x00048083 File Offset: 0x00046283
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x0004808B File Offset: 0x0004628B
		[DefaultValue("")]
		[Description("Specifies the description of the stored filter")]
		public string Description
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x00048094 File Offset: 0x00046294
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x0004809C File Offset: 0x0004629C
		[TypeConverter("System.ComponentModel.StringConverter")]
		[DefaultValue(null)]
		[Description("Represents an object that contains data to associate with the ScheduleStoredFilter class.")]
		public object Tag
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x000480A5 File Offset: 0x000462A5
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x000480B0 File Offset: 0x000462B0
		[Description("The ScheduleFilterCondition associated to this instance.")]
		[DefaultValue(null)]
		[Editor(typeof(FilterConditionEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(FilterConditionConverter))]
		public ScheduleFilterCondition FilterCondition
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && value.a != null)
				{
					throw new InvalidOperationException(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᓗᓘᓝᓑᓎᓛᒉᓘᓋᓓᓎᓌᓝᒗᑳᒾᓜᓎᒉᓊᒉᓌᓕᓘᓗᓎᒉᓘᓏᒉᓝᓑᓎᒉᒼᓌᓑᓎᓍᓞᓕᓎᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᓝᓘᒉᓋᓎᒉᓊᓋᓕᓎᒉᓝᓘᒉᓜᓝᓘᓛᓎᓍᒉᓒᓝᒉᓒᓗᒉᓝᓑᓒᓜᒉᓘᓋᓓᓎᓌᓝᒗ"));
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.a != null)
					{
						this.a.a = this;
					}
				}
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x000480FC File Offset: 0x000462FC
		internal ScheduleStoredFilterCollection a()
		{
			return this.a;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00048104 File Offset: 0x00046304
		internal void a(ScheduleStoredFilterCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x0004810D File Offset: 0x0004630D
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

		// Token: 0x06000936 RID: 2358 RVA: 0x00048124 File Offset: 0x00046324
		internal bool a()
		{
			return this.a;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0004812C File Offset: 0x0004632C
		internal void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x040003E2 RID: 994
		private string a = global::a.a("");

		// Token: 0x040003E3 RID: 995
		internal int a = -1;

		// Token: 0x040003E4 RID: 996
		private string b = global::a.a("");

		// Token: 0x040003E5 RID: 997
		private object a;

		// Token: 0x040003E6 RID: 998
		private ScheduleFilterCondition a;

		// Token: 0x040003E7 RID: 999
		private ScheduleStoredFilterCollection a;

		// Token: 0x040003E8 RID: 1000
		private bool a;
	}
}
