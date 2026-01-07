using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Data;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000022 RID: 34
	public class TimeLineGroup : JanusGroupBase, JNSA, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00024758 File Offset: 0x00022958
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				if (this.a == global::a.a(""))
				{
					return global::a.a("ᒰᓛᓘᓞᓙ") + this.Index;
				}
				return this.a;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x00024792 File Offset: 0x00022992
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00024795 File Offset: 0x00022995
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00024798 File Offset: 0x00022998
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			if (this.TimeLine != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num >= 0 && num < this.TimeLine.Fields.Count)
				{
					this.Field = this.TimeLine.Fields[num];
				}
			}
			this.GroupFormatString = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), typeof(string), null);
			this.GroupPrefix = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒹᓛᓎᓏᓒᓡ"), typeof(string), null);
			this.SortOrder = (SortOrder)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓘᓛᓝᒸᓛᓍᓎᓛ"), typeof(SortOrder), SortOrder.Ascending);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.GroupFormatMode = (FormatMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), typeof(FormatMode), FormatMode.UseDefault);
			this.GroupInterval = (GroupInterval)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒲᓗᓝᓎᓛᓟᓊᓕ"), typeof(GroupInterval), GroupInterval.Default);
			info.DeserializeObject(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.FormatStyle);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00024914 File Offset: 0x00022B14
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.Field != null && this.Field.Index != -1)
			{
				info.AddValue(global::a.a("ᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡ"), this.Field.Index);
			}
			if (this.GroupFormatString != null)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), this.GroupFormatString);
			}
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒹᓛᓎᓏᓒᓡ"), this.b);
			}
			if (this.SortOrder != SortOrder.Ascending)
			{
				info.AddValue(global::a.a("ᒼᓘᓛᓝᒸᓛᓍᓎᓛ"), this.SortOrder);
			}
			if (this.a != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.ShouldSerializeFormatStyle())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.GroupFormatMode != FormatMode.UseDefault)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), this.GroupFormatMode);
			}
			if (this.ShouldSerializeGroupInterval())
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒲᓗᓝᓎᓛᓟᓊᓕ"), this.GroupInterval);
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00024A47 File Offset: 0x00022C47
		public TimeLineGroup(TimeLineField field) : base(field)
		{
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00024A70 File Offset: 0x00022C70
		public TimeLineGroup()
		{
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00024A98 File Offset: 0x00022C98
		public TimeLineGroup(TimeLineField field, SortOrder sortOrder) : base(field, JNSAI.a(sortOrder))
		{
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00024AC7 File Offset: 0x00022CC7
		[Browsable(false)]
		public TimeLine TimeLine
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a();
				}
				if (this.a() != null)
				{
					return this.a().a();
				}
				return null;
			}
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00024AF2 File Offset: 0x00022CF2
		internal TimeLineGroupCollection a()
		{
			return (TimeLineGroupCollection)base.BaseParentCollection;
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00024AFF File Offset: 0x00022CFF
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x00024B0C File Offset: 0x00022D0C
		[TypeConverter(typeof(FieldConverter))]
		[DefaultValue(null)]
		[Editor(typeof(FieldEditor), typeof(UITypeEditor))]
		[Description("Represents the TimeLineField in which the grouping occurs.")]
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

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00024B15 File Offset: 0x00022D15
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DefaultValue(null)]
		[Description("The TimeLineFormatStyle object that will be applied to the group rows of this group.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new TimeLineFormatStyle(this, PredefinedStyle.None);
				}
				return this.a;
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00024B32 File Offset: 0x00022D32
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFormatStyle()
		{
			if (this.a != null)
			{
				this.a = null;
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00024B43 File Offset: 0x00022D43
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFormatStyle()
		{
			return this.a != null && !this.a.c();
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x00024B5D File Offset: 0x00022D5D
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x00024B65 File Offset: 0x00022D65
		[DefaultValue("")]
		[Description("Indicates the format to use when rendering group row values.")]
		public string GroupFormatString
		{
			get
			{
				return base.BaseGroupFormatString;
			}
			set
			{
				base.BaseGroupFormatString = value;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00024B6E File Offset: 0x00022D6E
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x00024B7B File Offset: 0x00022D7B
		[Description("Determines how values will be formatted in group header rows.")]
		public FormatMode GroupFormatMode
		{
			get
			{
				return JNSAI.a(base.BaseGroupFormatMode);
			}
			set
			{
				base.BaseGroupFormatMode = JNSAI.a(value);
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x00024B89 File Offset: 0x00022D89
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x00024B96 File Offset: 0x00022D96
		[Description("Determines thow groups should be calculated")]
		[DefaultValue(GroupInterval.Default)]
		public GroupInterval GroupInterval
		{
			get
			{
				return JNSAI.a(base.BaseGroupInterval);
			}
			set
			{
				base.BaseGroupInterval = JNSAI.a(value);
			}
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00024BA4 File Offset: 0x00022DA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGroupInterval()
		{
			return base.ShouldSerializeBaseGroupInterval();
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00024BAC File Offset: 0x00022DAC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGroupInterval()
		{
			this.GroupInterval = GroupInterval.Default;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00024BB5 File Offset: 0x00022DB5
		internal bool a(TimeLine A_1)
		{
			return A_1 == null || (this.Field != null && A_1 == this.Field.TimeLine);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00024BD7 File Offset: 0x00022DD7
		internal void a(TimeLineGroupCollection A_1)
		{
			base.BaseSetParentCollection(A_1);
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x00024BE0 File Offset: 0x00022DE0
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x00024BE8 File Offset: 0x00022DE8
		[DefaultValue("")]
		[Description("Represents the key used to identify an object in a colletion.")]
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

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00024BF1 File Offset: 0x00022DF1
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x00024BFE File Offset: 0x00022DFE
		[Description("Indicates the order in which groups will be sorted.")]
		[DefaultValue(SortOrder.Ascending)]
		public SortOrder SortOrder
		{
			get
			{
				return JNSAI.a(base.BaseSortOrder);
			}
			set
			{
				base.BaseSortOrder = JNSAI.a(value);
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00024C0C File Offset: 0x00022E0C
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x00024C14 File Offset: 0x00022E14
		[DefaultValue("")]
		[Description("Represents the string displayed in a group header row before the group row value.")]
		public string GroupPrefix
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
				}
			}
		}

		// Token: 0x04000217 RID: 535
		private TimeLineFormatStyle a;

		// Token: 0x04000218 RID: 536
		internal TimeLineGroupCollection a;

		// Token: 0x04000219 RID: 537
		private string a = global::a.a("");

		// Token: 0x0400021A RID: 538
		private string b = global::a.a("");
	}
}
