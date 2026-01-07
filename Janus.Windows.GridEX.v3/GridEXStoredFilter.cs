using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Design;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200000F RID: 15
	public class GridEXStoredFilter : JanusStoredFilterBase, IFilterCondition, IJanusXmlLayoutsSupport
	{
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0003099A File Offset: 0x0002EB9A
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.Key;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x000309A2 File Offset: 0x0002EBA2
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x000309A5 File Offset: 0x0002EBA5
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x000309A8 File Offset: 0x0002EBA8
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
				GridEXFilterCondition gridEXFilterCondition = new GridEXFilterCondition();
				gridEXFilterCondition.a = this.a();
				propertyValue.DeserializeObject(gridEXFilterCondition);
				gridEXFilterCondition.a = null;
				this.FilterCondition = gridEXFilterCondition;
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00030B00 File Offset: 0x0002ED00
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

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00030BFB File Offset: 0x0002EDFB
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x00030C03 File Offset: 0x0002EE03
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

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00030C0C File Offset: 0x0002EE0C
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x00030C14 File Offset: 0x0002EE14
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

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00030C1D File Offset: 0x0002EE1D
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x00030C25 File Offset: 0x0002EE25
		[TypeConverter("System.ComponentModel.StringConverter")]
		[Description("User defined data to associate with the stored filter.")]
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

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00030C2E File Offset: 0x0002EE2E
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x00030C3B File Offset: 0x0002EE3B
		[TypeConverter(typeof(FilterConditionConverter))]
		[Description("Represents the GridEXFilterCondition instance associated to this instance.")]
		[DefaultValue(null)]
		[Editor(typeof(FilterConditionEditor), typeof(UITypeEditor))]
		public GridEXFilterCondition FilterCondition
		{
			get
			{
				return (GridEXFilterCondition)base.BaseFilterCondition;
			}
			set
			{
				base.BaseFilterCondition = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00030C44 File Offset: 0x0002EE44
		[Browsable(false)]
		public GridEXTable Table
		{
			get
			{
				return (GridEXTable)base.BaseTable;
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00030C51 File Offset: 0x0002EE51
		internal bool a()
		{
			return base.BaseIsCurrent;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00030C59 File Offset: 0x0002EE59
		internal void a(bool A_1)
		{
			base.BaseIsCurrent = A_1;
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00030C62 File Offset: 0x0002EE62
		internal GridEXStoredFilterCollection a()
		{
			return (GridEXStoredFilterCollection)base.BaseParentCollection;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00030C6F File Offset: 0x0002EE6F
		internal GridEXTable a()
		{
			if (this.a != null)
			{
				return this.a;
			}
			return this.Table;
		}

		// Token: 0x04000209 RID: 521
		internal GridEXTable a;
	}
}
