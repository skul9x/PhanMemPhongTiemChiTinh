using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Data;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200001D RID: 29
	public class TimeLineFormatCondition : JanusConditionBase, JNSA, ICloneable, IJanusXmlLayoutsSupport, IConditionOwner
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x00023ABC File Offset: 0x00021CBC
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x00023AC4 File Offset: 0x00021CC4
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x00023AC7 File Offset: 0x00021CC7
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00023ACC File Offset: 0x00021CCC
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
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.ConditionOperator = (ConditionOperator)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᒸᓙᓎᓛᓊᓝᓘᓛ"), typeof(ConditionOperator), ConditionOperator.Equal);
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(bool), true);
			this.Value1 = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒚ"), typeof(string), null);
			this.Value2 = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒛ"), typeof(string), null);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒶᓎᓛᓐᓎ"), typeof(bool), true);
			PropertyValue propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				this.a = new TimeLineFilterCondition();
				this.a.a(this);
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a = null;
			}
			info.DeserializeObject(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.FormatStyle);
			info.DeserializeObject(global::a.a("ᒲᓝᓎᓖᓜᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.ItemsBarFormatStyle);
			info.DeserializeObject(global::a.a("ᒲᓝᓎᓖᓜᒮᓜᓝᓒᓖᓊᓝᓎᓍᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.ItemsEstimatedBarFormatStyle);
			this.a();
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00023D0C File Offset: 0x00021F0C
		internal void a()
		{
			if (this.Field != null && this.Field.Type != typeof(string) && this.Field.CompareTarget == FieldCompareTarget.Value)
			{
				if (this.Value1 != null && this.Value1 is string)
				{
					this.Value1 = PropertyValue.ConvertValue((string)this.Value1, this.Field.Type);
				}
				if (this.Value2 != null && this.Value2 is string)
				{
					this.Value2 = PropertyValue.ConvertValue((string)this.Value2, this.Field.Type);
				}
			}
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00023DB4 File Offset: 0x00021FB4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.Field != null)
			{
				info.AddValue(global::a.a("ᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡ"), this.Field.Index);
			}
			if (this.ConditionOperator != ConditionOperator.Equal)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᒸᓙᓎᓛᓊᓝᓘᓛ"), this.ConditionOperator);
			}
			if (this.ShouldSerializeFormatStyle())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.ShouldSerializeItemsBarFormatStyle())
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.ShouldSerializeItemsEstimatedBarFormatStyle())
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒮᓜᓝᓒᓖᓊᓝᓎᓍᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			}
			if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.a);
			}
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.a);
			}
			if (this.b != string.Empty)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.b);
			}
			if (!this.b)
			{
				info.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.b);
			}
			if (this.Value1 != null)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒚ"), this.Value1);
			}
			if (this.Value2 != null)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒛ"), this.Value2);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.a);
			}
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒶᓎᓛᓐᓎ"), this.a);
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00023F76 File Offset: 0x00022176
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00023F7E File Offset: 0x0002217E
		[Description("Determines whether the format style associated to this TimeLineFormatCondition should be merged with the format style of another TimeLineFormatCondition")]
		[DefaultValue(true)]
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

		// Token: 0x060004D8 RID: 1240 RVA: 0x00023F96 File Offset: 0x00022196
		public TimeLineFormatCondition() : this(null, ConditionOperator.Equal, null, null)
		{
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00023FA2 File Offset: 0x000221A2
		public TimeLineFormatCondition(TimeLineField field, ConditionOperator conditionOperator, object value) : this(field, conditionOperator, value, null)
		{
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00023FB0 File Offset: 0x000221B0
		public TimeLineFormatCondition(TimeLineField field, ConditionOperator conditionOperator, object value1, object value2) : base(field, JNSAI.a(conditionOperator), value1, value2)
		{
			this.b = -1;
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x00024010 File Offset: 0x00022210
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x00024018 File Offset: 0x00022218
		[DefaultValue(null)]
		[Editor(typeof(FilterConditionEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(FilterConditionConverter))]
		[Description("The TimeLineFilterCondition that rows need to meet in order to apply the FormatStyle associated to this instance in them.")]
		public TimeLineFilterCondition FilterCondition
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
						this.a.a(null);
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.a(this);
					}
				}
			}
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00024052 File Offset: 0x00022252
		internal TimeLineFormatConditionCollection a()
		{
			return this.a;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0002405A File Offset: 0x0002225A
		internal void a(TimeLineFormatConditionCollection A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				if (this.a == null)
				{
					this.b = -1;
				}
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x0002407B File Offset: 0x0002227B
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x00024083 File Offset: 0x00022283
		[DefaultValue(-1)]
		[Description("Represents the image list index value of the image that will be displayed in the items that match the condition")]
		[TypeConverter(typeof(ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		public int ImageIndex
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
					this.a = global::a.a("");
					this.b();
				}
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x000240AB File Offset: 0x000222AB
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x000240B3 File Offset: 0x000222B3
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[Description("Represents the image list index value of the image that will be displayed in the items that match the condition")]
		[DefaultValue("")]
		[TypeConverter(typeof(ImageKeyConverter))]
		public string ImageKey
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
					this.a = -1;
					this.b();
				}
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x000240E6 File Offset: 0x000222E6
		[Browsable(false)]
		[DefaultValue(-1)]
		public override int Index
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x000240EE File Offset: 0x000222EE
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x000240F6 File Offset: 0x000222F6
		[Description("Determines whether to apply the TimeLineFormatCondition in the items of the TimeLine.")]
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

		// Token: 0x060004E6 RID: 1254 RVA: 0x00024110 File Offset: 0x00022310
		public object Clone()
		{
			TimeLineFormatCondition timeLineFormatCondition = new TimeLineFormatCondition(this.Field, this.ConditionOperator, this.Value1, this.Value2);
			timeLineFormatCondition.b = this.b;
			timeLineFormatCondition.a = this.FormatStyle.a();
			timeLineFormatCondition.a.a = timeLineFormatCondition;
			timeLineFormatCondition.b = -1;
			timeLineFormatCondition.b = this.ItemsBarFormatStyle.a();
			timeLineFormatCondition.b.a = timeLineFormatCondition;
			timeLineFormatCondition.c = this.ItemsEstimatedBarFormatStyle.a();
			timeLineFormatCondition.c.a = timeLineFormatCondition;
			timeLineFormatCondition.b = this.b;
			timeLineFormatCondition.a = this.a;
			timeLineFormatCondition.a = this.a;
			return timeLineFormatCondition;
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x000241CA File Offset: 0x000223CA
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x000241D7 File Offset: 0x000223D7
		[DefaultValue(null)]
		[TypeConverter(typeof(FieldConverter))]
		[Description("The TimeLineField to compare the value(s).")]
		[Editor(typeof(FieldEditor), typeof(UITypeEditor))]
		public TimeLineField Field
		{
			get
			{
				return (TimeLineField)base.BaseField;
			}
			set
			{
				base.BaseField = value;
				this.b();
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x000241E6 File Offset: 0x000223E6
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x000241F3 File Offset: 0x000223F3
		[Description("Represents the operator used for comparison.")]
		[DefaultValue(ConditionOperator.Equal)]
		public ConditionOperator ConditionOperator
		{
			get
			{
				return JNSAI.a(base.BaseConditionOperator);
			}
			set
			{
				base.BaseConditionOperator = JNSAI.a(value);
				this.b();
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x00024207 File Offset: 0x00022407
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0002420F File Offset: 0x0002240F
		[DefaultValue(null)]
		[Description("Represents the object value to compare")]
		[TypeConverter(typeof(StringConverter))]
		public object Value1
		{
			get
			{
				return base.BaseValue1;
			}
			set
			{
				base.BaseValue1 = value;
				this.b();
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0002421E File Offset: 0x0002241E
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x00024226 File Offset: 0x00022426
		[TypeConverter(typeof(StringConverter))]
		[Description("The object value to compare when the condition operator requires two values.")]
		[DefaultValue(null)]
		public object Value2
		{
			get
			{
				return base.BaseValue2;
			}
			set
			{
				base.BaseValue2 = value;
				this.b();
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x00024235 File Offset: 0x00022435
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x00024252 File Offset: 0x00022452
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The TimeLineFormatStyle object that will be applied to the items that match the condition.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[DefaultValue(null)]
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
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0002426A File Offset: 0x0002246A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFormatStyle()
		{
			if (this.a != null)
			{
				this.a = null;
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0002427B File Offset: 0x0002247B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFormatStyle()
		{
			return this.a != null && !this.a.c();
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00024295 File Offset: 0x00022495
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeItemsBarFormatStyle()
		{
			return this.b != null && !this.b.c();
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000242AF File Offset: 0x000224AF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetItemsBarFormatStyle()
		{
			if (this.b != null)
			{
				this.b = null;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x000242C0 File Offset: 0x000224C0
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x000242DD File Offset: 0x000224DD
		[Description("The TimeLineFormatStyle object that will be applied to the duration bar of the items that match the condition.")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public TimeLineFormatStyle ItemsBarFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new TimeLineFormatStyle(this, PredefinedStyle.None);
				}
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

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x000242F5 File Offset: 0x000224F5
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x00024312 File Offset: 0x00022512
		[DefaultValue(null)]
		[Description("The TimeLineFormatStyle object that will be applied to the estimated duration bar of the items that match the condition.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public TimeLineFormatStyle ItemsEstimatedBarFormatStyle
		{
			get
			{
				if (this.c == null)
				{
					this.c = new TimeLineFormatStyle(this, PredefinedStyle.None);
				}
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.b();
				}
			}
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0002432A File Offset: 0x0002252A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeItemsEstimatedBarFormatStyle()
		{
			return this.c != null && !this.c.c();
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00024344 File Offset: 0x00022544
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetItemsEstimatedBarFormatStyle()
		{
			if (this.c != null)
			{
				this.c = null;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x00024355 File Offset: 0x00022555
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0002435D File Offset: 0x0002255D
		[Description("Represents the key used to identify an object in a colletion.")]
		[DefaultValue("")]
		public string Key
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

		// Token: 0x060004FD RID: 1277 RVA: 0x00024368 File Offset: 0x00022568
		public bool EvaluateItem(TimeLineItem item)
		{
			JanusRow janusRow = item.a;
			if (janusRow == null)
			{
				return false;
			}
			if (this.a != null)
			{
				return this.a.EvaluateItem(item);
			}
			return base.BaseEvaluateRow(janusRow);
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x0002439D File Offset: 0x0002259D
		[Browsable(false)]
		public TimeLine TimeLine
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

		// Token: 0x060004FF RID: 1279 RVA: 0x000243B4 File Offset: 0x000225B4
		internal bool a(TimeLine A_1)
		{
			return A_1 == null || this.Field != null || this.a != null;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x000243CE File Offset: 0x000225CE
		internal void b()
		{
			if (this.a != null)
			{
				this.a.a.Invalidate();
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x000243E8 File Offset: 0x000225E8
		IJanusTable IConditionOwner.Table
		{
			get
			{
				if (this.TimeLine != null)
				{
					return this.TimeLine.ai().RootTable;
				}
				return null;
			}
		}

		// Token: 0x040001FE RID: 510
		private bool a = true;

		// Token: 0x040001FF RID: 511
		private TimeLineFilterCondition a;

		// Token: 0x04000200 RID: 512
		private TimeLineFormatConditionCollection a;

		// Token: 0x04000201 RID: 513
		private int a = -1;

		// Token: 0x04000202 RID: 514
		private string a = global::a.a("");

		// Token: 0x04000203 RID: 515
		internal int b = -1;

		// Token: 0x04000204 RID: 516
		private bool b = true;

		// Token: 0x04000205 RID: 517
		private TimeLineFormatStyle a;

		// Token: 0x04000206 RID: 518
		private TimeLineFormatStyle b;

		// Token: 0x04000207 RID: 519
		private TimeLineFormatStyle c;

		// Token: 0x04000208 RID: 520
		private string b = global::a.a("");
	}
}
