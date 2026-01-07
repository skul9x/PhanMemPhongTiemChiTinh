using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Text;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Data;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000010 RID: 16
	public class GridEXTable : JanusTableBase, IFormatStyleOwner, IJanusXmlLayoutsSupport
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00030C86 File Offset: 0x0002EE86
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				if (!this.a())
				{
					return this.Key;
				}
				return null;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x00030C98 File Offset: 0x0002EE98
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00030C9B File Offset: 0x0002EE9B
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00030CA0 File Offset: 0x0002EEA0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a();
			this.AllowAddNew = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒪᓍᓍᒷᓎᓠ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.AllowChildTableGroups = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒬᓑᓒᓕᓍᒽᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.DataMember = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), typeof(string), string.Empty);
			this.DynamicFiltering = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓢᓗᓊᓖᓒᓌᒯᓒᓕᓝᓎᓛᓒᓗᓐ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.FilterParentRows = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓒᓕᓝᓎᓛᒹᓊᓛᓎᓗᓝᒻᓘᓠᓜ"), typeof(bool), true);
			this.GroupTotals = (GroupTotals)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒽᓘᓝᓊᓕᓜ"), typeof(GroupTotals), GroupTotals.Default);
			this.Key = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.NewRowPosition = (NewRowPosition)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒷᓎᓠᒻᓘᓠᒹᓘᓜᓒᓝᓒᓘᓗ"), typeof(NewRowPosition), NewRowPosition.Default);
			this.Caption = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓊᓙᓝᓒᓘᓗ"), typeof(string), string.Empty);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			this.d = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), string.Empty);
			this.h = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓖᓘᓟᓎᒬᓘᓕᓞᓖᓗᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.e = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒭᓎᓕᓎᓝᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.d = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒮᓍᓒᓝ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.e = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒰᓛᓘᓞᓙ"), typeof(bool), true);
			this.a = (CellLayoutMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓎᓕᓕᒵᓊᓢᓘᓞᓝᒶᓘᓍᓎ"), typeof(CellLayoutMode), CellLayoutMode.UseColumns);
			this.a = (CellToolTip)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓎᓕᓕᒽᓘᓘᓕᒽᓒᓙ"), typeof(CellToolTip), CellToolTip.Default);
			this.e = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓎᓕᓕᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), typeof(string), null);
			info.DeserializeObject(global::a.a("ᒬᓑᓒᓕᓍᒽᓊᓋᓕᓎᓜ"), this.ChildTables);
			this.b = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			info.DeserializeObject(global::a.a("ᒬᓘᓕᓞᓖᓗᓜ"), this.Columns);
			info.DeserializeObject(global::a.a("ᒼᓘᓛᓝᒴᓎᓢᓜ"), this.SortKeys);
			this.e = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒱᓎᓊᓍᓎᓛᒵᓒᓗᓎᓜ"), typeof(int), 1);
			this.a = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒱᓎᓊᓍᓎᓛᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒻᓘᓠᒬᓘᓞᓗᓝ"), typeof(int), 2);
			info.DeserializeObject(global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᓜ"), this.a);
			info.DeserializeObject(global::a.a("ᒯᓘᓛᓖᓊᓝᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ"), this.a);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (GridLines)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᓜ"), typeof(GridLines), GridLines.Default);
			this.a = (GridLineStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒼᓝᓢᓕᓎ"), typeof(GridLineStyle), GridLineStyle.Default);
			info.DeserializeObject(global::a.a("ᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.a);
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗᒬᓘᓞᓗᓝᒽᓒᓝᓕᓎ"), typeof(string), global::a.a(""));
			this.GroupMode = (GroupMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒶᓘᓍᓎ"), typeof(GroupMode), GroupMode.Default);
			info.DeserializeObject(global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙᓜ"), this.CustomGroups);
			foreach (object obj in this.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				gridEXColumn.a();
			}
			info.DeserializeObject(global::a.a("ᒰᓛᓘᓞᓙᓜ"), this.Groups);
			info.DeserializeObject(global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕᓜ"), this.GroupHeaderTotals);
			info.DeserializeObject(global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛᓜ"), this.StoredFilters);
			this.d = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒵᓒᓗᓎᓜ"), typeof(int), 1);
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒷᓎᓠᒻᓘᓠᒲᓗᓏᓘᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠ"), typeof(bool), false);
			this.b = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒵᓎᓏᓝᒶᓊᓛᓐᓒᓗ"), typeof(int), 16);
			this.c = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒵᓒᓗᓎᓜ"), typeof(int), 3);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒶᓎᓖᓋᓎᓛ"), typeof(string), string.Empty);
			this.f = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓎᓙᓎᓊᓝᒱᓎᓊᓍᓎᓛᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.c = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.f = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᓀᓒᓍᓝᓑ"), typeof(int), -1);
			this.g = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓘᓠᒱᓎᓒᓐᓑᓝ"), typeof(int), -1);
			this.c = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓑᓘᓠᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗᒬᓘᓞᓗᓝ"), typeof(bool), false);
			this.j = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓋᓕᓎᒱᓎᓊᓍᓎᓛ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.h = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.TotalRow = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓝᓊᓕᒻᓘᓠ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒾᓜᓎᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), typeof(bool), false);
			this.HierarchicalMode = (HierarchicalMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒶᓘᓍᓎ"), typeof(HierarchicalMode), HierarchicalMode.UseChildTables);
			this.k = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒾᓜᓎᒰᓛᓘᓞᓙᒻᓘᓠᒼᓎᓕᓎᓌᓝᓘᓛ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.a = (RowHeaderContent)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒬᓘᓗᓝᓎᓗᓝ"), typeof(RowHeaderContent), RowHeaderContent.Default);
			PropertyValue propertyValue = info[global::a.a("ᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᒼᓎᓝᓝᓒᓗᓐᓜ")];
			if (propertyValue != null)
			{
				GridEXSelfReferencingSettings gridEXSelfReferencingSettings = new GridEXSelfReferencingSettings(null);
				gridEXSelfReferencingSettings.a = this;
				propertyValue.DeserializeObject(gridEXSelfReferencingSettings);
				gridEXSelfReferencingSettings.a = null;
				base.BaseSelfReferencingSettings = gridEXSelfReferencingSettings;
			}
			else
			{
				base.BaseSelfReferencingSettings = new GridEXSelfReferencingSettings(this);
			}
			PropertyValue propertyValue2 = info[global::a.a("ᒽᓊᓋᓕᓎᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.TableHeaderFormatStyle = this.a(info, global::a.a("ᒽᓊᓋᓕᓎᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.TableHeaderFormatStyle);
			}
			propertyValue2 = info[global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.AlternatingRowFormatStyle = this.a(info, global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.AlternatingRowFormatStyle);
			}
			propertyValue2 = info[global::a.a("ᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒲᓗᓏᓘᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.GroupByBoxInfoFormatStyle = this.a(info, global::a.a("ᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒲᓗᓏᓘᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.GroupByBoxInfoFormatStyle);
			}
			propertyValue2 = info[global::a.a("ᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.RowFormatStyle = this.a(info, global::a.a("ᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.RowFormatStyle);
			}
			propertyValue2 = info[global::a.a("ᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.HeaderFormatStyle = this.a(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.HeaderFormatStyle);
			}
			propertyValue2 = info[global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.RowHeaderFormatStyle = this.a(info, global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.RowHeaderFormatStyle);
			}
			propertyValue2 = info[global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.GroupRowFormatStyle = this.a(info, global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.GroupRowFormatStyle);
			}
			propertyValue2 = info[global::a.a("ᒽᓘᓝᓊᓕᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.TotalRowFormatStyle = this.a(info, global::a.a("ᒽᓘᓝᓊᓕᒻᓘᓠᓏᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.TotalRowFormatStyle);
			}
			propertyValue2 = info[global::a.a("ᒰᓛᓘᓞᓙᒽᓘᓝᓊᓕᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.GroupTotalRowFormatStyle = this.a(info, global::a.a("ᒰᓛᓘᓞᓙᒽᓘᓝᓊᓕᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.GroupTotalRowFormatStyle);
			}
			propertyValue2 = info[global::a.a("ᒷᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.NewRowFormatStyle = this.a(info, global::a.a("ᒷᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.NewRowFormatStyle);
			}
			propertyValue2 = info[global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.PreviewRowFormatStyle = this.a(info, global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.PreviewRowFormatStyle);
			}
			propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				GridEXFilterCondition gridEXFilterCondition = new GridEXFilterCondition();
				gridEXFilterCondition.a = this;
				propertyValue.DeserializeObject(gridEXFilterCondition);
				gridEXFilterCondition.a = null;
				this.FilterCondition = gridEXFilterCondition;
				return;
			}
			foreach (object obj2 in this.StoredFilters)
			{
				GridEXStoredFilter gridEXStoredFilter = (GridEXStoredFilter)obj2;
				if (gridEXStoredFilter.a())
				{
					this.FilterCondition = gridEXStoredFilter;
					break;
				}
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x000318CC File Offset: 0x0002FACC
		private GridEXFormatStyle a(JanusLayoutReader A_1, string A_2)
		{
			GridEX gridEX = this.GridEX;
			if (gridEX != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(A_1, A_2, typeof(int), -1);
				if (num >= 0 && num < gridEX.FormatStyles.Count)
				{
					return gridEX.FormatStyles[num];
				}
			}
			return null;
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00031920 File Offset: 0x0002FB20
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.AllowAddNew != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒪᓍᓍᒷᓎᓠ"), this.AllowAddNew);
			}
			if (this.AllowChildTableGroups != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒬᓑᓒᓕᓍᒽᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜ"), this.AllowChildTableGroups);
			}
			if (this.DataMember != string.Empty)
			{
				info.AddValue(global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), this.DataMember);
			}
			if (this.DynamicFiltering != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒭᓢᓗᓊᓖᓒᓌᒯᓒᓕᓝᓎᓛᓒᓗᓐ"), this.DynamicFiltering);
			}
			if (!this.FilterParentRows)
			{
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒹᓊᓛᓎᓗᓝᒻᓘᓠᓜ"), this.FilterParentRows);
			}
			if (this.GroupTotals != GroupTotals.Default)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒽᓘᓝᓊᓕᓜ"), this.GroupTotals);
			}
			if (this.Key != string.Empty)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.Key);
			}
			if (this.NewRowPosition != NewRowPosition.Default)
			{
				info.AddValue(global::a.a("ᒷᓎᓠᒻᓘᓠᒹᓘᓜᓒᓝᓒᓘᓗ"), this.NewRowPosition);
			}
			if (this.Caption != string.Empty)
			{
				info.AddValue(global::a.a("ᒬᓊᓙᓝᓒᓘᓗ"), this.Caption);
			}
			if (this.Columns != null && this.Columns.Count > 0)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᓜ"), this.Columns);
			}
			if (this.SortKeys != null && this.SortKeys.Count > 0)
			{
				info.AddValue(global::a.a("ᒼᓘᓛᓝᒴᓎᓢᓜ"), this.SortKeys);
			}
			if (this.e != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒭᓎᓕᓎᓝᓎ"), this.e);
			}
			if (this.d != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒮᓍᓒᓝ"), this.d);
			}
			if (!this.e)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒰᓛᓘᓞᓙ"), this.e);
			}
			if (this.h != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓖᓘᓟᓎᒬᓘᓕᓞᓖᓗᓜ"), this.h);
			}
			if (this.a != CellLayoutMode.UseColumns)
			{
				info.AddValue(global::a.a("ᒬᓎᓕᓕᒵᓊᓢᓘᓞᓝᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != CellToolTip.Default)
			{
				info.AddValue(global::a.a("ᒬᓎᓕᓕᒽᓘᓘᓕᒽᓒᓙ"), this.a);
			}
			if (this.e != null)
			{
				info.AddValue(global::a.a("ᒬᓎᓕᓕᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), this.e);
			}
			if (this.ChildTables != null && this.ChildTables.Count > 0)
			{
				info.AddValue(global::a.a("ᒬᓑᓒᓕᓍᒽᓊᓋᓕᓎᓜ"), this.ChildTables);
			}
			if (this.b != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜ"), this.b);
			}
			if (this.a != null && this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᓜ"), this.a);
			}
			if (this.e != 1)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒱᓎᓊᓍᓎᓛᒵᓒᓗᓎᓜ"), this.e);
			}
			if (this.a != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒱᓎᓊᓍᓎᓛᓜ"), this.a);
			}
			if (this.a != 2)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒻᓘᓠᒬᓘᓞᓗᓝ"), this.a);
			}
			if (this.a != null && this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ"), this.a);
			}
			if (!this.a.Equals(Color.Empty))
			{
				info.AddValue(global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.a != GridLines.Default)
			{
				info.AddValue(global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᓜ"), this.a);
			}
			if (this.a != GridLineStyle.Default)
			{
				info.AddValue(global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.a);
			}
			if (this.b != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗᒬᓘᓞᓗᓝᒽᓒᓝᓕᓎ"), this.b);
			}
			if (this.GroupMode != GroupMode.Default)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒶᓘᓍᓎ"), this.GroupMode);
			}
			if (this.Groups != null && this.Groups.Count > 0)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᓜ"), this.Groups);
			}
			if (this.GroupHeaderTotals != null && this.GroupHeaderTotals.Count > 0)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕᓜ"), this.GroupHeaderTotals);
			}
			if (this.d != 1)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒵᓒᓗᓎᓜ"), this.d);
			}
			if (this.c != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒷᓎᓠᒻᓘᓠᒲᓗᓏᓘᒽᓎᓡᓝ"), this.c);
			}
			if (this.a)
			{
				info.AddValue(global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠ"), this.a);
			}
			if (this.b != 16)
			{
				info.AddValue(global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒵᓎᓏᓝᒶᓊᓛᓐᓒᓗ"), this.b);
			}
			if (this.c != 3)
			{
				info.AddValue(global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒵᓒᓗᓎᓜ"), this.c);
			}
			if (this.a != string.Empty)
			{
				info.AddValue(global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒶᓎᓖᓋᓎᓛ"), this.a);
			}
			if (this.f != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒻᓎᓙᓎᓊᓝᒱᓎᓊᓍᓎᓛᓜ"), this.f);
			}
			if (this.c != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᓜ"), this.c);
			}
			if (this.a != RowHeaderContent.Default)
			{
				info.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒬᓘᓗᓝᓎᓗᓝ"), this.a);
			}
			if (this.ShouldSerializeRowHeaderWidth())
			{
				info.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᓀᓒᓍᓝᓑ"), this.f);
			}
			if (this.g != -1)
			{
				info.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓒᓐᓑᓝ"), this.g);
			}
			if (this.c)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗᒬᓘᓞᓗᓝ"), this.c);
			}
			if (this.TotalRow != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒻᓘᓠ"), this.TotalRow);
			}
			if (this.b)
			{
				info.AddValue(global::a.a("ᒾᓜᓎᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.b);
			}
			if (this.j != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒽᓊᓋᓕᓎᒱᓎᓊᓍᓎᓛ"), this.j);
			}
			if (this.h != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.h);
			}
			if (this.d.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.d);
			}
			if (this.HierarchicalMode != HierarchicalMode.UseChildTables)
			{
				info.AddValue(global::a.a("ᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒶᓘᓍᓎ"), this.HierarchicalMode);
			}
			if (this.k != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒾᓜᓎᒰᓛᓘᓞᓙᒻᓘᓠᒼᓎᓕᓎᓌᓝᓘᓛ"), this.k);
			}
			if (this.StoredFilters.Count > 0)
			{
				info.AddValue(global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛᓜ"), this.StoredFilters);
			}
			if (this.CustomGroups.Count > 0)
			{
				info.AddValue(global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙᓜ"), this.CustomGroups);
			}
			if (this.FilterCondition is GridEXFilterCondition)
			{
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.FilterCondition);
			}
			if (this.e != null)
			{
				if (this.e.a == this)
				{
					if (!this.e.b())
					{
						info.AddValue(global::a.a("ᒽᓊᓋᓕᓎᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.e);
					}
				}
				else if (this.GridEX != null)
				{
					int num = this.GridEX.FormatStyles.IndexOf(this.e);
					if (num != -1)
					{
						info.AddValue(global::a.a("ᒽᓊᓋᓕᓎᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num);
					}
				}
			}
			if (this.f != null)
			{
				if (this.f.a == this)
				{
					if (!this.f.b())
					{
						info.AddValue(global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.f);
					}
				}
				else if (this.GridEX != null)
				{
					int num2 = this.GridEX.FormatStyles.IndexOf(this.f);
					info.AddValue(global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num2);
				}
			}
			if (this.a != null)
			{
				if (this.a.a == this)
				{
					if (!this.a.b())
					{
						info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒲᓗᓏᓘᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
					}
				}
				else if (this.GridEX != null)
				{
					int num3 = this.GridEX.FormatStyles.IndexOf(this.a);
					info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒲᓗᓏᓘᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num3);
				}
			}
			if (this.b != null)
			{
				if (this.b.a == this)
				{
					if (!this.b.b())
					{
						info.AddValue(global::a.a("ᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
					}
				}
				else if (this.GridEX != null)
				{
					int num4 = this.GridEX.FormatStyles.IndexOf(this.b);
					info.AddValue(global::a.a("ᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num4);
				}
			}
			if (this.d != null)
			{
				if (this.d.a == this)
				{
					if (!this.d.b())
					{
						info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.d);
					}
				}
				else if (this.GridEX != null)
				{
					int num5 = this.GridEX.FormatStyles.IndexOf(this.d);
					info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num5);
				}
			}
			if (this.c != null)
			{
				if (this.c.a == this)
				{
					if (!this.c.b())
					{
						info.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
					}
				}
				else if (this.GridEX != null)
				{
					int num6 = this.GridEX.FormatStyles.IndexOf(this.c);
					info.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num6);
				}
			}
			if (this.g != null)
			{
				if (this.g.a == this)
				{
					if (!this.g.b())
					{
						info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.g);
					}
				}
				else if (this.GridEX != null)
				{
					int num7 = this.GridEX.FormatStyles.IndexOf(this.g);
					info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num7);
				}
			}
			if (this.i != null)
			{
				if (this.i.a == this)
				{
					if (!this.i.b())
					{
						info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.i);
					}
				}
				else if (this.GridEX != null)
				{
					int num8 = this.GridEX.FormatStyles.IndexOf(this.i);
					info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num8);
				}
			}
			if (this.h != null)
			{
				if (this.h.a == this)
				{
					if (!this.h.b())
					{
						info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒽᓘᓝᓊᓕᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.h);
					}
				}
				else if (this.GridEX != null)
				{
					int num9 = this.GridEX.FormatStyles.IndexOf(this.h);
					info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒽᓘᓝᓊᓕᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num9);
				}
			}
			if (this.j != null)
			{
				if (this.j.a == this)
				{
					if (!this.j.b())
					{
						info.AddValue(global::a.a("ᒷᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.j);
					}
				}
				else if (this.GridEX != null)
				{
					int num10 = this.GridEX.FormatStyles.IndexOf(this.j);
					info.AddValue(global::a.a("ᒷᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num10);
				}
			}
			if (this.k != null)
			{
				if (this.k.a == this)
				{
					if (!this.k.b())
					{
						info.AddValue(global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.k);
					}
				}
				else if (this.GridEX != null)
				{
					int num11 = this.GridEX.FormatStyles.IndexOf(this.k);
					info.AddValue(global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num11);
				}
			}
			if (this.SelfReferencingSettings.a())
			{
				info.AddValue(global::a.a("ᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᒼᓎᓝᓝᓒᓗᓐᓜ"), this.SelfReferencingSettings);
			}
			if (this.a is string)
			{
				info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x000326F6 File Offset: 0x000308F6
		protected override void SetDefaultFieldValues()
		{
			base.SetDefaultFieldValues();
			this.a();
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00032704 File Offset: 0x00030904
		internal string a()
		{
			if (this.a())
			{
				return this.DataMember;
			}
			return this.ParentTable.a() + global::a.a("ᒗ") + this.DataMember;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00032738 File Offset: 0x00030938
		private void a()
		{
			base.BaseResetCollections();
			if (this.a != null)
			{
				this.a.a = null;
				this.a.Clear();
			}
			this.a = new GridEXColumnSetCollection(this);
			if (this.a != null)
			{
				this.a.a = null;
				this.a.Clear();
			}
			this.a = new GridEXFormatConditionCollection(this);
			if (this.a != null)
			{
				this.a.a = null;
			}
			this.a = new GridEXFormatCondition();
			this.a.a = this;
			this.a.b = true;
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000327D8 File Offset: 0x000309D8
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x000327E0 File Offset: 0x000309E0
		[DefaultValue("")]
		[Description("The text displayed in the table header.")]
		public string Caption
		{
			get
			{
				return base.BaseTableCaption;
			}
			set
			{
				if (base.BaseTableCaption != value)
				{
					base.BaseTableCaption = value;
					this.d();
				}
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x000327FD File Offset: 0x000309FD
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x00032805 File Offset: 0x00030A05
		[Description("The name of a list in the data source for which the table displays its data.")]
		[DefaultValue("")]
		[Editor(typeof(DataMemberEditor), typeof(UITypeEditor))]
		public string DataMember
		{
			get
			{
				return base.BaseDataMember;
			}
			set
			{
				base.BaseDataMember = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0003280E File Offset: 0x00030A0E
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x0003281B File Offset: 0x00030A1B
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Determines whether FilterCondition is evaluated in rows only when it is set or every time a row is updated.")]
		public InheritableBoolean DynamicFiltering
		{
			get
			{
				return JNSDA.a(base.BaseDynamicFiltering);
			}
			set
			{
				base.BaseDynamicFiltering = JNSDA.a(value);
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x00032829 File Offset: 0x00030A29
		[Browsable(false)]
		public GridEXTable ParentTable
		{
			get
			{
				return (GridEXTable)base.BaseParentTable;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x00032836 File Offset: 0x00030A36
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Localizable(true)]
		[Browsable(false)]
		public GridEXColumnCollection Columns
		{
			get
			{
				return (GridEXColumnCollection)base.BaseFields;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x00032843 File Offset: 0x00030A43
		[Browsable(false)]
		public GridEXCustomGroupCollection CustomGroups
		{
			get
			{
				return (GridEXCustomGroupCollection)base.BaseCustomGroups;
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00032850 File Offset: 0x00030A50
		protected override JanusFieldCollectionBase CreateFieldCollection()
		{
			return new GridEXColumnCollection(this);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00032858 File Offset: 0x00030A58
		protected override JanusConditionBase CreateCondition()
		{
			return new GridEXFilterCondition();
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0003285F File Offset: 0x00030A5F
		protected override JanusSelfReferencingSettingsBase CreateSelfReferencingSettings()
		{
			return new GridEXSelfReferencingSettings(this);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00032867 File Offset: 0x00030A67
		protected override JanusSortFieldCollectionBase CreateSortFieldCollection()
		{
			return new GridEXSortKeyCollection(this);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0003286F File Offset: 0x00030A6F
		protected override JanusGroupCollectionBase CreateGroupsCollection()
		{
			return new GridEXGroupCollection(this);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00032877 File Offset: 0x00030A77
		protected override JanusGroupTotalCollectionBase CreateGroupTotalCollection()
		{
			return new GridEXGroupHeaderTotalCollection(this);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0003287F File Offset: 0x00030A7F
		protected override JanusChildTableCollectionBase CreateChildTableCollection()
		{
			return new GridEXChildTableCollection(this);
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00032887 File Offset: 0x00030A87
		protected override JanusCustomGroupCollectionBase CreateCustomGroupCollection()
		{
			return new GridEXCustomGroupCollection(this);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0003288F File Offset: 0x00030A8F
		protected override JanusStoredFilterCollectionBase CreateStoredFiltersCollection()
		{
			return new GridEXStoredFilterCollection(this);
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x00032898 File Offset: 0x00030A98
		[Browsable(false)]
		public GridEX GridEX
		{
			get
			{
				GridEXTable parentTable = this.ParentTable;
				if (parentTable != null)
				{
					return parentTable.GridEX;
				}
				if (this.a == null)
				{
					JNSDG jnsdg = ((IJanusTable)this).DataSourceManager as JNSDG;
					if (jnsdg != null)
					{
						return jnsdg.a();
					}
				}
				return this.a;
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x000328DA File Offset: 0x00030ADA
		internal GridEX a()
		{
			return this.GridEX;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x000328E2 File Offset: 0x00030AE2
		internal void a(GridEX A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x000328F4 File Offset: 0x00030AF4
		internal void b()
		{
			foreach (object obj in this.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				if (gridEXColumn.DropDown != null && gridEXColumn.DropDown.a == null)
				{
					gridEXColumn.DropDown = null;
				}
			}
			foreach (object obj2 in this.ChildTables)
			{
				GridEXTable gridEXTable = (GridEXTable)obj2;
				gridEXTable.b();
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000329B0 File Offset: 0x00030BB0
		internal void c()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.SortKeys)
			{
				GridEXSortKey gridEXSortKey = (GridEXSortKey)obj;
				if (gridEXSortKey.Column == null || gridEXSortKey.Column.a() == null)
				{
					arrayList.Add(gridEXSortKey);
				}
			}
			foreach (object obj2 in arrayList)
			{
				GridEXSortKey sortKey = (GridEXSortKey)obj2;
				this.SortKeys.Remove(sortKey);
			}
			arrayList.Clear();
			foreach (object obj3 in this.Groups)
			{
				GridEXGroup gridEXGroup = (GridEXGroup)obj3;
				if (gridEXGroup.CustomGroup == null && (gridEXGroup.Column == null || gridEXGroup.Column.a() == null))
				{
					arrayList.Add(gridEXGroup);
				}
			}
			foreach (object obj4 in arrayList)
			{
				GridEXGroup group = (GridEXGroup)obj4;
				this.Groups.Remove(group);
			}
			arrayList.Clear();
			foreach (object obj5 in this.a)
			{
				GridEXFormatCondition gridEXFormatCondition = (GridEXFormatCondition)obj5;
				if (gridEXFormatCondition.TargetColumn != null && gridEXFormatCondition.TargetColumn.a() == null)
				{
					gridEXFormatCondition.TargetColumn = null;
				}
				if ((gridEXFormatCondition.Column == null || gridEXFormatCondition.Column.a() == null) && (gridEXFormatCondition.FilterCondition == null || !gridEXFormatCondition.a(this)))
				{
					arrayList.Add(gridEXFormatCondition);
				}
			}
			foreach (object obj6 in arrayList)
			{
				GridEXFormatCondition condition = (GridEXFormatCondition)obj6;
				this.a.Remove(condition);
			}
			if (this.FilterApplied != null)
			{
				this.FilterApplied.b();
			}
			foreach (object obj7 in this.StoredFilters)
			{
				GridEXStoredFilter gridEXStoredFilter = (GridEXStoredFilter)obj7;
				if (gridEXStoredFilter.FilterCondition != null)
				{
					gridEXStoredFilter.FilterCondition.b();
				}
			}
			foreach (object obj8 in this.CustomGroups)
			{
				GridEXCustomGroup gridEXCustomGroup = (GridEXCustomGroup)obj8;
				gridEXCustomGroup.a();
			}
			foreach (object obj9 in this.ChildTables)
			{
				GridEXTable gridEXTable = (GridEXTable)obj9;
				gridEXTable.c();
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00032D44 File Offset: 0x00030F44
		internal bool a()
		{
			if (this.a != null)
			{
				return this.a.RootTable == this;
			}
			return this.ParentTable == null;
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00032D66 File Offset: 0x00030F66
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		[Localizable(true)]
		public GridEXChildTableCollection ChildTables
		{
			get
			{
				return (GridEXChildTableCollection)base.BaseChildTables;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x00032D73 File Offset: 0x00030F73
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXSortKeyCollection SortKeys
		{
			get
			{
				return (GridEXSortKeyCollection)base.BaseSortFields;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x00032D80 File Offset: 0x00030F80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		[Localizable(true)]
		public GridEXGroupCollection Groups
		{
			get
			{
				return (GridEXGroupCollection)base.BaseGroups;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x00032D8D File Offset: 0x00030F8D
		[Browsable(false)]
		[Localizable(true)]
		public GridEXColumnSetCollection ColumnSets
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00032D98 File Offset: 0x00030F98
		internal void d()
		{
			GridEX gridEX = this.GridEX;
			if (gridEX != null)
			{
				gridEX.n();
				gridEX.V();
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x00032DBB File Offset: 0x00030FBB
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x00032DC4 File Offset: 0x00030FC4
		[Description("Indicates how coluwns will be rendered.")]
		[DefaultValue(CellLayoutMode.UseColumns)]
		public CellLayoutMode CellLayoutMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CellLayoutMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.a == CellLayoutMode.UseColumnSets)
					{
						this.a.d();
						this.ColumnSets.b();
					}
					this.d = true;
					this.d();
				}
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x00032E2A File Offset: 0x0003102A
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x00032E32 File Offset: 0x00031032
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Indicates whether column set headers will be displayed.")]
		public InheritableBoolean ColumnSetHeaders
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.a == CellLayoutMode.UseColumnSets)
					{
						this.d();
					}
				}
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00032E70 File Offset: 0x00031070
		internal bool b()
		{
			if (this.a == InheritableBoolean.Default)
			{
				if (this.GridEX != null)
				{
					return this.GridEX.aY();
				}
			}
			else if (this.a == InheritableBoolean.False)
			{
				return false;
			}
			return true;
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00032E9A File Offset: 0x0003109A
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x00032EA4 File Offset: 0x000310A4
		[Description("Specifies how many row levels will the table have in a column set layout.")]
		[DefaultValue(2)]
		public int ColumnSetRowCount
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.a)
				{
					this.a = value;
					foreach (object obj in this.a)
					{
						GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
						gridEXColumnSet.e();
					}
					if (this.a == CellLayoutMode.UseColumnSets)
					{
						this.d();
					}
				}
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x00032F28 File Offset: 0x00031128
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x00032F30 File Offset: 0x00031130
		[Description("Indicates the distance to indent the text in the preview row.")]
		[DefaultValue(16)]
		public int PreviewRowLeftMargin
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
					this.d();
				}
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00032F48 File Offset: 0x00031148
		internal PropertyDescriptor a()
		{
			return this.a;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00032F50 File Offset: 0x00031150
		internal void a(PropertyDescriptor A_1)
		{
			this.a = A_1;
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x00032F59 File Offset: 0x00031159
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x00032F61 File Offset: 0x00031161
		[Description("Indicates whether preview rows should be displayed.")]
		[DefaultValue(false)]
		public bool PreviewRow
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
					this.d();
					this.e();
				}
			}
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00032F7F File Offset: 0x0003117F
		private void e()
		{
			if (this.GridEX != null)
			{
				this.GridEX.l(true);
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x00032F95 File Offset: 0x00031195
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x00032F9D File Offset: 0x0003119D
		[Editor(typeof(DataMemberEditor), typeof(UITypeEditor))]
		[Description("Specifies the property of the data source whose contents you want to display in the preview row.")]
		[DefaultValue("")]
		public string PreviewRowMember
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
					if (this.a)
					{
						this.d();
					}
					this.e();
				}
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x00032FC8 File Offset: 0x000311C8
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x00032FD0 File Offset: 0x000311D0
		[Description("Specifies the number of lines to be displayed in preview rows.")]
		[DefaultValue(3)]
		public int PreviewRowLines
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.c)
				{
					this.c = value;
					if (this.a)
					{
						this.d();
					}
				}
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00032FFA File Offset: 0x000311FA
		internal bool c()
		{
			return this.a && this.c > 0;
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0003300F File Offset: 0x0003120F
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x00033017 File Offset: 0x00031217
		[DefaultValue(1)]
		[Description("Indicates how many lines tall will be the column headers.")]
		public int HeaderLines
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.d)
				{
					this.d = value;
					this.d();
				}
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x00033039 File Offset: 0x00031239
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x00033041 File Offset: 0x00031241
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Indicates whether coluwn headers should be displayed.")]
		public InheritableBoolean ColumnHeaders
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.d();
				}
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00033076 File Offset: 0x00031276
		internal bool d()
		{
			if (this.b == InheritableBoolean.Default)
			{
				if (this.GridEX != null)
				{
					return this.GridEX.aX();
				}
			}
			else if (this.b == InheritableBoolean.False)
			{
				return false;
			}
			return true;
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x000330A0 File Offset: 0x000312A0
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x000330A8 File Offset: 0x000312A8
		[Description("Specifies how many lines tall will be the column set headers.")]
		[DefaultValue(1)]
		public int ColumnSetHeaderLines
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.e)
				{
					this.e = value;
					if (this.CellLayoutMode == CellLayoutMode.UseColumnSets)
					{
						this.d();
					}
				}
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x000330D3 File Offset: 0x000312D3
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x000330DC File Offset: 0x000312DC
		[Description("Indicates whether row headers should be shown in rows that belong to the table.")]
		[DefaultValue(InheritableBoolean.Default)]
		public InheritableBoolean RowHeaders
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.c)
				{
					this.c = value;
					if (this.GridEX != null && this.GridEX.ColumnAutoResize)
					{
						this.d = true;
					}
					this.d();
				}
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00033138 File Offset: 0x00031338
		internal bool e()
		{
			if (this.c == InheritableBoolean.Default)
			{
				if (this.GridEX != null)
				{
					return this.GridEX.aU();
				}
			}
			else if (this.c == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x00033162 File Offset: 0x00031362
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x00033182 File Offset: 0x00031382
		[Description("Specifies the width of the row headers that belongs to the table.")]
		public int RowHeaderWidth
		{
			get
			{
				if (this.f != -1)
				{
					return this.f;
				}
				if (this.a() == RowHeaderContent.RowHeaderText)
				{
					return 18;
				}
				return 50;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.f)
				{
					this.f = value;
					this.d();
				}
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x000331A4 File Offset: 0x000313A4
		public void ResetRowHeaderWidth()
		{
			this.RowHeaderWidth = -1;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x000331AD File Offset: 0x000313AD
		public bool ShouldSerializeRowHeaderWidth()
		{
			return this.f != -1;
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x000331BC File Offset: 0x000313BC
		internal int a()
		{
			int num = 0;
			if (this.a == CellLayoutMode.UseColumns)
			{
				using (IEnumerator enumerator = this.Columns.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						GridEXColumn gridEXColumn = (GridEXColumn)obj;
						if (gridEXColumn.Visible)
						{
							num += gridEXColumn.Width;
						}
					}
					return num;
				}
			}
			foreach (object obj2 in this.a)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj2;
				if (gridEXColumnSet.Visible)
				{
					num += gridEXColumnSet.Width;
				}
			}
			return num;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00033288 File Offset: 0x00031488
		internal int b()
		{
			int num = 0;
			if (this.e())
			{
				num += this.RowHeaderWidth;
			}
			num += this.b(true);
			return num + this.a();
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x000332BC File Offset: 0x000314BC
		internal int a(bool A_1)
		{
			int num = 0;
			if (this.e())
			{
				num += this.RowHeaderWidth;
			}
			num += this.a();
			if (!A_1)
			{
				num += this.b(true);
				if (this.g())
				{
					foreach (object obj in this.ChildTables)
					{
						GridEXTable gridEXTable = (GridEXTable)obj;
						int num2 = gridEXTable.a(false);
						if (num2 > num)
						{
							num = num2;
						}
					}
				}
				return num;
			}
			if (this.a())
			{
				return num + this.b(true);
			}
			return num;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00033368 File Offset: 0x00031568
		internal int c()
		{
			if (this.GridEX == null)
			{
				return 18;
			}
			int num = this.GridEX.Indent;
			if (num % 2 != 0)
			{
				num++;
			}
			return num;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00033396 File Offset: 0x00031596
		private int d()
		{
			if (this.GridEX == null)
			{
				return 16;
			}
			return this.GridEX.GroupIndent;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x000333B0 File Offset: 0x000315B0
		internal int b(bool A_1)
		{
			int num = 0;
			if (this.ParentTable != null)
			{
				num = this.ParentTable.b(A_1);
			}
			if ((this.g() && A_1 && !this.t()) || this.ParentTable != null)
			{
				num += this.c();
			}
			int num2 = this.Groups.Count;
			if (this.GridEX != null && this.GridEX.GroupRowVisualStyle == GroupRowVisualStyle.Outlook2003 && num2 > 0)
			{
				num2--;
			}
			num += num2 * this.d();
			if (this.Groups.Count > 0 && this.ParentTable != null && this.g() && A_1)
			{
				num += this.c();
			}
			return num;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00033458 File Offset: 0x00031658
		internal void a(JNSM A_1, JanusRow A_2)
		{
			this.a(A_1, A_2, true, true);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00033468 File Offset: 0x00031668
		internal int a(JNSM A_1, JanusRow A_2, bool A_3, bool A_4)
		{
			if (A_2 == null)
			{
				return -1;
			}
			ArrayList arrayList = JNSEE.a(A_2);
			JanusRow janusRow = JNSEE.a(A_2);
			RowType rowType = JNSEE.a(A_2);
			for (int i = 0; i < arrayList.Count; i++)
			{
				JanusRow janusRow2 = (JanusRow)arrayList[i];
				RowType rowType2 = JNSEE.a(janusRow2);
				GridEXTable gridEXTable = (GridEXTable)janusRow2.Table;
				if (rowType2 != RowType.Record || !gridEXTable.t() || janusRow2.Table != A_2.Table || (i != 0 && ((JanusRow)arrayList[i - 1]).Table != A_2.Table))
				{
					if (rowType2 == RowType.GroupHeader)
					{
						Rectangle rect;
						JNSN jnsn;
						if (janusRow2.Group.Index == 0 && !gridEXTable.a())
						{
							rect = new Rectangle(A_1.b, A_1.c, this.c(), A_1.a);
							jnsn = new JNSN(LayoutItemType.Connector, A_1, null, rect);
							if (gridEXTable.a() == GridLines.Both || gridEXTable.a() == GridLines.Vertical)
							{
								jnsn.a = BorderFlags.Right;
							}
							if (A_1.a != LayoutRowType.ColumnHeader && janusRow2 == A_2)
							{
								if (A_1.a != LayoutRowType.GroupTotalRow)
								{
									jnsn.a = (jnsn.a | BorderFlags.ConnectorTop | BorderFlags.ConnectorRight);
									if ((!JNSEE.d(janusRow2) && JNSEE.a(janusRow2) != null) || A_1.a == LayoutRowType.EmptyRow)
									{
										jnsn.a |= BorderFlags.ConnectorBottom;
									}
									else if (JNSEE.b(janusRow2) != null)
									{
										jnsn.a |= BorderFlags.ConnectorBottom;
									}
								}
								else if ((!JNSEE.d(janusRow2) && JNSEE.a(janusRow2) != null) || A_1.a == LayoutRowType.EmptyRow)
								{
									jnsn.a |= (BorderFlags.ConnectorTop | BorderFlags.ConnectorBottom);
								}
								else if (JNSEE.b(janusRow2) != null)
								{
									jnsn.a |= (BorderFlags.ConnectorTop | BorderFlags.ConnectorBottom);
								}
							}
							else if ((!JNSEE.d(janusRow2) && JNSEE.a(janusRow2) != null && JNSEE.a(JNSEE.a(janusRow2)) != RowType.GroupFooter) || A_1.a == LayoutRowType.EmptyRow)
							{
								jnsn.a |= (BorderFlags.ConnectorTop | BorderFlags.ConnectorBottom);
							}
							else if (A_1.a == LayoutRowType.ColumnHeader && janusRow2 == A_2)
							{
								jnsn.a |= (BorderFlags.ConnectorTop | BorderFlags.ConnectorBottom);
							}
							else if (JNSEE.b(janusRow2) != null)
							{
								jnsn.a |= (BorderFlags.ConnectorTop | BorderFlags.ConnectorBottom);
							}
							A_1.b += rect.Width;
							A_1.a.Add(jnsn);
						}
						rect = new Rectangle(A_1.b, A_1.c, this.d(), A_1.a);
						if (A_2 == janusRow2 && A_1.a == LayoutRowType.GroupHeaderRow)
						{
							if (!this.o())
							{
								goto IL_603;
							}
							rect.Width--;
							jnsn = new JNSN(LayoutItemType.GroupExpandBox, A_1, null, rect);
							jnsn.a = (GridEXGroup)janusRow2.Group;
							jnsn.a(janusRow2);
							if (!janusRow2.Expanded)
							{
								if (JNSEE.a(janusRow2) == null)
								{
									jnsn.a |= BorderFlags.Bottom;
								}
								else if (rowType2 != RowType.GroupFooter)
								{
									jnsn.a |= BorderFlags.Bottom;
								}
							}
						}
						else
						{
							if ((A_1.a == LayoutRowType.ColumnHeader && janusRow2 == A_2) || !this.a((GridEXGroup)janusRow2.Group))
							{
								goto IL_603;
							}
							jnsn = new JNSN(LayoutItemType.GroupIndent, A_1, null, rect);
							jnsn.a = (GridEXGroup)janusRow2.Group;
							jnsn.a(janusRow2);
							jnsn.a = BorderFlags.Right;
							LayoutRowType layoutRowType = A_1.a;
							if (layoutRowType != LayoutRowType.ColumnHeader)
							{
								if (layoutRowType == LayoutRowType.GroupTotalRow)
								{
									if (A_2 == janusRow2)
									{
										jnsn.a |= BorderFlags.Bottom;
									}
								}
								else if (janusRow == null)
								{
									jnsn.a |= BorderFlags.Bottom;
								}
								else if (!janusRow.IsDescendentOf(janusRow2) && (janusRow.Table == A_2.Table || this.GridEX.TableSpacing <= 0))
								{
									jnsn.a |= BorderFlags.Bottom;
								}
							}
						}
						A_1.b += rect.Width;
						A_1.a.Add(jnsn);
					}
					else if ((gridEXTable.g() && rowType2 != RowType.TotalRow) || gridEXTable.ParentTable != null)
					{
						Rectangle rect = new Rectangle(A_1.b, A_1.c, this.c(), A_1.a);
						JNSN jnsn;
						if (A_2 == janusRow2 && !gridEXTable.t() && JNSEE.a(A_2) && A_1.a != LayoutRowType.ColumnHeader && A_1.a != LayoutRowType.GroupTotalRow && (rowType != RowType.NewRecord || (A_2.CanHaveChildren() && this.GridEX.Hierarchical && ((GridEXTable)A_2.Table).a() == NewRowPosition.BottomRow)) && A_1.a != LayoutRowType.TotalRow && JNSEE.e(A_2))
						{
							if (!A_4)
							{
								goto IL_603;
							}
							jnsn = new JNSN(LayoutItemType.ExpandBox, A_1, null, rect);
							if (janusRow != null)
							{
								RowType rowType3 = JNSEE.a(janusRow);
								if (janusRow.Table == A_2.Table && (rowType3 == RowType.GroupHeader || rowType3 == RowType.GroupFooter))
								{
									jnsn.a = BorderFlags.Bottom;
								}
							}
						}
						else
						{
							if (!A_4)
							{
								goto IL_603;
							}
							jnsn = new JNSN(LayoutItemType.Connector, A_1, null, rect);
						}
						if (janusRow2 == A_2 && rowType != RowType.TotalRow)
						{
							if (A_1.a != LayoutRowType.ColumnHeader && A_1.a != LayoutRowType.GroupTotalRow)
							{
								jnsn.a |= (BorderFlags.ConnectorTop | BorderFlags.ConnectorRight);
								if (!JNSEE.d(janusRow2) || A_1.a == LayoutRowType.EmptyRow)
								{
									jnsn.a |= BorderFlags.ConnectorBottom;
								}
								else if (JNSEE.b(janusRow2) != null)
								{
									jnsn.a |= BorderFlags.ConnectorBottom;
								}
							}
							else
							{
								jnsn.a |= (BorderFlags.ConnectorTop | BorderFlags.ConnectorBottom);
							}
						}
						else if (!JNSEE.d(janusRow2))
						{
							jnsn.a = (BorderFlags.ConnectorTop | BorderFlags.ConnectorBottom);
						}
						else if (JNSEE.b(janusRow2) != null)
						{
							jnsn.a = (BorderFlags.ConnectorTop | BorderFlags.ConnectorBottom);
						}
						A_1.b += rect.Width;
						if (janusRow2 == A_2 && (gridEXTable.a() == GridLines.Both || gridEXTable.a() == GridLines.Vertical) && !this.e())
						{
							jnsn.a |= BorderFlags.Right;
						}
						A_1.a.Add(jnsn);
					}
				}
				IL_603:;
			}
			if (A_1.a != LayoutRowType.GroupTotalRow && A_1.a != LayoutRowType.GroupHeaderRow && this.e() && A_3)
			{
				JNSN jnsn = new JNSN(LayoutItemType.RowHeader, A_1, null, new Rectangle(A_1.b, A_1.c, this.RowHeaderWidth, A_1.a));
				jnsn.b = (BorderFlags.Right | BorderFlags.Bottom | BorderFlags.ConnectorTop);
				A_1.b += jnsn.a.Width;
				A_1.a.Add(jnsn);
			}
			int num = 0;
			if (A_2 != null)
			{
				GridEXTable gridEXTable2 = (GridEXTable)A_2.Table;
				if (A_1.a == LayoutRowType.ColumnHeader)
				{
					int num2;
					if (rowType == RowType.GroupHeader || rowType == RowType.GroupFooter)
					{
						num2 = A_2.Group.Index;
						for (int j = this.Groups.Count - 1; j >= num2; j--)
						{
							if (this.a(this.Groups[j]))
							{
								num += this.d();
							}
						}
						goto IL_822;
					}
					if (this.g() && rowType != RowType.NewRecord && rowType != RowType.TotalRow)
					{
						goto IL_822;
					}
					num2 = gridEXTable2.Groups.Count;
					using (IEnumerator enumerator = this.Groups.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							GridEXGroup a_ = (GridEXGroup)obj;
							if (this.a(a_))
							{
								num += this.d();
							}
						}
						goto IL_822;
					}
				}
				if (rowType == RowType.TotalRow || rowType == RowType.Record || rowType == RowType.NewRecord)
				{
					using (IEnumerator enumerator2 = this.Groups.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							GridEXGroup a_2 = (GridEXGroup)obj2;
							if (this.a(a_2))
							{
								num += this.d();
							}
						}
						goto IL_822;
					}
				}
				if (A_2.Group != null)
				{
					int num2 = A_2.Group.Index;
					for (int k = num2; k >= 0; k--)
					{
						if (this.a(this.Groups[k]))
						{
							num += this.d();
						}
					}
				}
				IL_822:
				if (gridEXTable2.Groups.Count > 0 && gridEXTable2.g())
				{
					if ((rowType == RowType.GroupHeader || rowType == RowType.GroupFooter || rowType == RowType.NewRecord || rowType == RowType.TotalRow) && !gridEXTable2.t())
					{
						num += this.c();
					}
				}
				else if (gridEXTable2.a() && gridEXTable2.g() && rowType == RowType.TotalRow && !gridEXTable2.t())
				{
					num += this.c();
				}
			}
			arrayList.Clear();
			arrayList = null;
			for (int l = A_1.a.Count - 1; l >= 0; l--)
			{
				JNSN jnsn = (JNSN)A_1.a[l];
				if (jnsn.a == LayoutItemType.ExpandBox)
				{
					break;
				}
				if (jnsn.a == LayoutItemType.Connector)
				{
					jnsn.d = 0;
					break;
				}
			}
			return num;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00033D78 File Offset: 0x00031F78
		private bool a(GridEXGroup A_1)
		{
			return this.GridEX == null || this.GridEX.GroupRowVisualStyle != GroupRowVisualStyle.Outlook2003 || A_1.Index != A_1.Table.Groups.Count - 1;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00033DAD File Offset: 0x00031FAD
		internal bool f()
		{
			return this.d() || this.p() || (this.b() && this.a == CellLayoutMode.UseColumnSets);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00033DD8 File Offset: 0x00031FD8
		internal JNSM a(Graphics A_1, JanusRow A_2, JanusRow A_3, GridEXFormatStyle A_4, int A_5, bool A_6)
		{
			JNSM jnsm = null;
			if (this.a == CellLayoutMode.UseColumnSets)
			{
				jnsm = this.a(A_1, A_2, A_3, A_4, A_5);
			}
			else
			{
				bool flag = this.d() || A_6;
				Font font = this.GridEX.Font;
				int num = 0;
				int num2 = 0;
				jnsm = new JNSM(LayoutRowType.ColumnHeader, this);
				int num3 = this.a(A_1, A_4, false);
				int num4 = this.a(A_1);
				if (flag)
				{
					jnsm.a = num3;
				}
				if ((A_3 == null || A_2 == null) && this.a())
				{
					jnsm.c = num4;
					num2 = this.b(true);
					if (this.e() && flag)
					{
						num2 += this.RowHeaderWidth;
						JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num2, jnsm.a));
						if (this.p())
						{
							jnsn.b |= BorderFlags.ConnectorTop;
						}
						jnsm.a.Add(jnsn);
						jnsn.e = (A_5 == 0);
						jnsm.b += num2;
						num2 = 0;
					}
				}
				else
				{
					jnsm.a += num4;
					num2 = this.a(jnsm, A_2, false, true);
					foreach (object obj in jnsm.a)
					{
						JNSN jnsn2 = (JNSN)obj;
						jnsn2.e = (A_5 == 0);
					}
					num = jnsm.b;
					jnsm.c += num4;
					jnsm.a = num3;
					if (this.e() && flag)
					{
						num2 += this.RowHeaderWidth;
						JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num2, jnsm.a));
						jnsn.e = (A_5 == 0);
						if (this.p())
						{
							jnsn.b |= BorderFlags.ConnectorTop;
						}
						jnsm.a.Add(jnsn);
						jnsm.b += num2;
						num2 = 0;
					}
				}
				int num5 = 0;
				JNSN[] array = new JNSN[this.Columns.Count];
				for (int i = 0; i < this.Columns.Count; i++)
				{
					GridEXColumn gridEXColumn = this.Columns[i];
					int num6 = gridEXColumn.b;
					array[num6] = new JNSN(LayoutItemType.ColumnHeader, jnsm, gridEXColumn);
				}
				int num7 = -1;
				int num8 = -1;
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].a.Visible)
					{
						if (num7 == -1)
						{
							num7 = j;
						}
						num8 = j;
					}
				}
				bool flag2 = !this.p();
				if (flag)
				{
					for (int k = 0; k < array.Length; k++)
					{
						if (array[k].a.Visible)
						{
							int width = array[k].a.Width + num2;
							Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, jnsm.a);
							JNSN jnsn = new JNSN(LayoutItemType.ColumnHeader, jnsm, array[k].a, rect);
							if (k != num7 || this.e())
							{
								jnsn.b |= BorderFlags.ConnectorLeft;
							}
							if (!flag2)
							{
								jnsn.b |= BorderFlags.ConnectorTop;
							}
							if (k == num8)
							{
								jnsn.b |= BorderFlags.Right;
							}
							else
							{
								jnsn.b |= BorderFlags.ConnectorRight;
							}
							jnsn.b |= BorderFlags.Bottom;
							if (array[k].a.ActAsSelector && jnsn.a.UseHeaderSelector)
							{
								jnsn.a(A_2);
							}
							if (jnsn.a.b < A_5)
							{
								jnsn.e = false;
							}
							jnsm.b += jnsn.a.Width;
							jnsn.b = 1;
							jnsn.d = 1;
							jnsn.c = 1;
							if (num2 != 0)
							{
								jnsn.b += num2;
								num2 = 0;
							}
							if (num5 < rect.Right)
							{
								num5 = rect.Right;
							}
							jnsm.a.Add(jnsn);
						}
					}
				}
				if (this.p())
				{
					int num9 = this.a(true);
					if (this.a())
					{
						num9 -= num;
					}
					Rectangle rect2 = new Rectangle(num, 0, num9, num4);
					JNSN jnsn = new JNSN(LayoutItemType.TableHeader, jnsm, null, rect2);
					jnsn.e = (A_5 == 0);
					jnsn.b = (BorderFlags.Right | BorderFlags.Bottom);
					jnsm.a.Add(jnsn);
				}
				jnsm.d = 0;
				jnsm.b = num;
				if (flag)
				{
					jnsm.a = jnsm.c + jnsm.a;
				}
				else
				{
					jnsm.a = num4;
				}
				jnsm.a(new Point(0, 0));
			}
			return jnsm;
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x000342AC File Offset: 0x000324AC
		internal JNSM a(Graphics A_1, GridEXFormatStyle A_2)
		{
			InheritableBoolean inheritableBoolean = this.a;
			this.a = InheritableBoolean.True;
			JNSM result = this.a(A_1, null, null, A_2, 0);
			this.a = inheritableBoolean;
			return result;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x000342DC File Offset: 0x000324DC
		internal JNSM a(Graphics A_1, JanusRow A_2, JanusRow A_3, GridEXFormatStyle A_4, int A_5)
		{
			int x = 0;
			int num = 0;
			int num2 = 0;
			int num3 = this.a(A_1);
			int[] array = new int[this.a];
			Font font = this.GridEX.Font;
			JNSM jnsm = new JNSM(LayoutRowType.ColumnHeader, this);
			if (this.d())
			{
				for (int i = 0; i < this.a; i++)
				{
					int num4 = A_4.a(font).Height * this.d;
					if (num4 < this.GridEX.ah().Height + 2)
					{
						num4 = this.GridEX.ah().Height + 2;
					}
					foreach (object obj in this.a)
					{
						GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
						for (int j = 0; j < gridEXColumnSet.ColumnCount; j++)
						{
							GridEXColumn gridEXColumn = gridEXColumnSet[i, j];
							if (gridEXColumn != null)
							{
								if (gridEXColumn.HeaderStyle != null)
								{
									GridEXFormatStyle gridEXFormatStyle = A_4.a(gridEXColumn.HeaderStyle);
									int num5 = gridEXFormatStyle.a(font).Height * this.d;
									if (num5 > num4)
									{
										num4 = num5;
									}
									if (gridEXFormatStyle != A_4)
									{
										gridEXFormatStyle.d();
									}
								}
								j += gridEXColumn.l - 1;
							}
						}
					}
					array[i] = num4 + 4;
					jnsm.a += array[i];
				}
			}
			if (this.b())
			{
				num2 = A_4.a(font).Height * this.e;
				if (num2 < this.GridEX.ah().Height + 2)
				{
					num2 = this.GridEX.ah().Height + 2;
				}
				foreach (object obj2 in this.a)
				{
					GridEXColumnSet gridEXColumnSet2 = (GridEXColumnSet)obj2;
					if (gridEXColumnSet2.HeaderStyle != null)
					{
						GridEXFormatStyle gridEXFormatStyle2 = A_4.a(gridEXColumnSet2.HeaderStyle);
						int num6 = gridEXFormatStyle2.a(font).Height * this.e;
						if (num6 > num2)
						{
							num2 = num6;
						}
						if (gridEXFormatStyle2 != A_4)
						{
							gridEXFormatStyle2.d();
						}
					}
				}
				num2 += 4;
				jnsm.a += num2;
			}
			if ((A_3 == null || A_2 == null) && this.a())
			{
				jnsm.c = num3;
				num = this.b(true);
				if (this.e())
				{
					num += this.RowHeaderWidth;
					JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num, jnsm.a));
					if (this.p())
					{
						jnsn.b |= BorderFlags.ConnectorTop;
					}
					jnsm.a.Add(jnsn);
					jnsn.e = (A_5 == 0);
					jnsm.b += num;
					num = 0;
				}
			}
			else
			{
				jnsm.a += num3;
				num = this.a(jnsm, A_2, false, true);
				foreach (object obj3 in jnsm.a)
				{
					JNSN jnsn2 = (JNSN)obj3;
					jnsn2.e = (A_5 == 0);
				}
				x = jnsm.b;
				jnsm.c += num3;
				jnsm.a -= num3;
				if (this.e())
				{
					num += this.RowHeaderWidth;
					JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num, jnsm.a));
					if (this.p())
					{
						jnsn.b |= BorderFlags.ConnectorTop;
					}
					jnsm.a.Add(jnsn);
					jnsn.e = (A_5 == 0);
					jnsm.b += num;
					num = 0;
				}
			}
			int num7 = 0;
			int num8 = jnsm.b;
			int num9 = num;
			GridEXColumnSet[] array2 = new GridEXColumnSet[this.a.Count];
			int num10 = -1;
			int num11 = -1;
			for (int k = 0; k < this.a.Count; k++)
			{
				GridEXColumnSet gridEXColumnSet3 = this.a[k];
				int num12 = gridEXColumnSet3.d;
				array2[num12] = gridEXColumnSet3;
			}
			for (int l = 0; l < array2.Length; l++)
			{
				if (array2[l].Visible)
				{
					if (num10 == -1)
					{
						num10 = l;
					}
					num11 = l;
				}
			}
			bool flag = !this.p();
			if (this.b())
			{
				jnsm.a = num2;
				int num13 = num8 + num9;
				jnsm.b = num8;
				for (int m = 0; m < this.a.Count; m++)
				{
					GridEXColumnSet gridEXColumnSet4 = array2[m];
					if (gridEXColumnSet4.Visible)
					{
						int num14 = gridEXColumnSet4.Width + num9;
						Rectangle rect = new Rectangle(jnsm.b, jnsm.c, num14, jnsm.a);
						JNSN jnsn = new JNSN(LayoutItemType.ColumnSetHeader, jnsm, null, rect);
						if (m == num10)
						{
							if (this.e())
							{
								jnsn.b |= BorderFlags.ConnectorLeft;
							}
						}
						else
						{
							jnsn.b |= BorderFlags.ConnectorLeft;
						}
						if (flag)
						{
							jnsn.b |= BorderFlags.ConnectorTop;
						}
						if (m == num11)
						{
							jnsn.b |= BorderFlags.Right;
						}
						else
						{
							jnsn.b |= BorderFlags.ConnectorRight;
						}
						jnsm.b += num14;
						if (num9 != 0)
						{
							jnsn.b = num9;
							num9 = 0;
						}
						jnsn.a = gridEXColumnSet4;
						jnsn.e = (gridEXColumnSet4.Position >= A_5);
						jnsm.a.Add(jnsn);
					}
				}
				jnsm.c += jnsm.a;
				flag = false;
			}
			if (this.d())
			{
				for (int n = 0; n < this.a; n++)
				{
					jnsm.a = array[n];
					num9 = num;
					int num13 = num8 + num9;
					jnsm.b = num8;
					for (int num15 = 0; num15 < this.a.Count; num15++)
					{
						GridEXColumnSet gridEXColumnSet5 = array2[num15];
						if (gridEXColumnSet5.Visible)
						{
							int columnCount = gridEXColumnSet5.ColumnCount;
							for (int num16 = 0; num16 < columnCount; num16++)
							{
								GridEXColumn gridEXColumn2 = gridEXColumnSet5[n, num16];
								if (gridEXColumn2 != null && gridEXColumn2.Visible && gridEXColumn2.j == n && gridEXColumn2.k == num16)
								{
									int width = gridEXColumn2.Width + num9;
									int num17 = 0;
									if (gridEXColumn2.m > 1)
									{
										for (int num18 = gridEXColumn2.j; num18 < gridEXColumn2.j + gridEXColumn2.m; num18++)
										{
											num17 += array[num18];
										}
									}
									else
									{
										num17 = jnsm.a;
									}
									Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width, num17);
									JNSN jnsn = new JNSN(LayoutItemType.ColumnHeader, jnsm, gridEXColumn2, rect2);
									if (num15 != num10 || num16 != 0)
									{
										jnsn.b = BorderFlags.ConnectorLeft;
									}
									if (flag && n == 0 && (this.b() || this.p()))
									{
										jnsn.b |= BorderFlags.Top;
									}
									else
									{
										jnsn.b |= BorderFlags.ConnectorTop;
									}
									if (num15 == num11 && num16 + gridEXColumn2.l == columnCount)
									{
										jnsn.b |= BorderFlags.Right;
									}
									else
									{
										jnsn.b |= BorderFlags.ConnectorRight;
									}
									jnsn.b |= BorderFlags.Bottom;
									if (gridEXColumn2.ActAsSelector && gridEXColumn2.UseHeaderSelector)
									{
										jnsn.a(A_2);
									}
									jnsn.a = gridEXColumnSet5;
									jnsm.b += jnsn.a.Width;
									if (num9 != 0)
									{
										jnsn.b = num9;
										num9 = 0;
									}
									if (num7 < rect2.Right)
									{
										num7 = rect2.Right;
									}
									jnsm.a.Add(jnsn);
									jnsn.e = (gridEXColumnSet5.Position >= A_5);
								}
								else if (gridEXColumn2 == null || !gridEXColumn2.Visible)
								{
									int width2 = gridEXColumnSet5.GetColumnWidth(num16) + num9;
									int height = jnsm.a;
									Rectangle rect3 = new Rectangle(jnsm.b, jnsm.c, width2, height);
									JNSN jnsn = new JNSN(LayoutItemType.EmptyHeader, jnsm, null, rect3);
									jnsn.b = num16;
									jnsn.c = n;
									jnsn.a = gridEXColumnSet5;
									jnsm.b += jnsn.a.Width;
									if (num9 != 0)
									{
										num9 = 0;
									}
									if (num7 < rect3.Right)
									{
										num7 = rect3.Right;
									}
									jnsm.a.Add(jnsn);
									jnsn.e = (gridEXColumnSet5.Position >= A_5);
								}
								else
								{
									if (gridEXColumn2.j != n)
									{
										jnsm.b += gridEXColumnSet5.GetColumnWidth(num16) + num9;
									}
									num9 = 0;
								}
							}
							jnsm.b = num13 + gridEXColumnSet5.Width;
							num13 = jnsm.b;
						}
					}
					jnsm.c += jnsm.a;
				}
			}
			if (this.p())
			{
				Rectangle rect4 = new Rectangle(x, 0, this.a(true), num3);
				JNSN jnsn = new JNSN(LayoutItemType.TableHeader, jnsm, null, rect4);
				jnsm.a.Add(jnsn);
				jnsn.e = (A_5 == 0);
			}
			jnsm.d = 0;
			jnsm.b = x;
			jnsm.a = jnsm.c;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00034D10 File Offset: 0x00032F10
		internal JNSM a(Graphics A_1, GridEXRow A_2, JanusRow A_3, GridEXFormatStyle A_4, int A_5)
		{
			if (this.a == CellLayoutMode.UseColumnSets)
			{
				return this.b(A_1, A_2, A_3, A_4, A_5);
			}
			int num = 0;
			Font font = this.GridEX.Font;
			int num2 = 0;
			num2 = this.GridEX.ah().Height;
			JNSM jnsm = new JNSM(LayoutRowType.NewRow, this);
			if (this.g == -1)
			{
				GridEXFormatStyle gridEXFormatStyle = A_4.a(A_2.RowStyle);
				Font font2 = gridEXFormatStyle.a(font);
				int num3 = JNSDI.a(font2.GetHeight(A_1)) + 2;
				jnsm.a = 0;
				foreach (object obj in this.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (gridEXColumn.Visible)
					{
						int num4 = num3;
						if (gridEXColumn.ColumnType == ColumnType.BoundImage)
						{
							if (A_2.Cells[gridEXColumn.Index].ImageSize.IsEmpty)
							{
								if (gridEXColumn.BoundImageSize != Size.Empty)
								{
									num4 = gridEXColumn.BoundImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
								}
								else
								{
									Image image = A_2.Cells[gridEXColumn.Index].Value as Image;
									if (image != null)
									{
										num4 = image.Size.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									}
								}
							}
							else
							{
								num4 = A_2.Cells[gridEXColumn.Index].ImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
							}
						}
						else if (gridEXColumn.ColumnType == ColumnType.Link || gridEXColumn.ColumnType == ColumnType.Text || gridEXColumn.ColumnType == ColumnType.ImageAndText)
						{
							GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(gridEXColumn.CellStyle);
							GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_2.Cells[gridEXColumn.Index].FormatStyle);
							Font font3 = gridEXFormatStyle3.a(font);
							if (font3 != font2 || gridEXColumn.WordWrap)
							{
								JNSCC jnscc = gridEXColumn.a(gridEXFormatStyle3, !this.GridEX.UseCompatibleTextRendering);
								num4 = JNSDI.a(A_1, font3, A_2.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines);
								jnscc.c();
							}
							if (gridEXColumn.ColumnType == ColumnType.ImageAndText && num4 < num2)
							{
								num4 = num2;
							}
							num4 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
							if (gridEXFormatStyle3 != gridEXFormatStyle2)
							{
								gridEXFormatStyle3.d();
							}
							if (gridEXFormatStyle2 != gridEXFormatStyle)
							{
								gridEXFormatStyle2.d();
							}
						}
						else if (gridEXColumn.ColumnType == ColumnType.ImageAndText)
						{
							num4 = num2 + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
						}
						else if (gridEXColumn.ColumnType == ColumnType.CheckBox)
						{
							num4 = 14 + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
						}
						if (jnsm.a < num4)
						{
							jnsm.a = num4;
						}
					}
				}
				if (jnsm.a < num2 + 2)
				{
					jnsm.a = num2 + 2;
				}
				jnsm.a += 2;
				if (gridEXFormatStyle != A_4)
				{
					gridEXFormatStyle.d();
				}
			}
			else
			{
				jnsm.a = this.g;
			}
			int num5;
			if (A_3 == null && this.a())
			{
				num = this.b(true);
				if (A_5 != 0)
				{
					foreach (object obj2 in jnsm.a)
					{
						JNSN jnsn = (JNSN)obj2;
						jnsn.e = false;
					}
				}
				num5 = jnsm.b;
				if (this.e())
				{
					num += this.RowHeaderWidth;
					JNSN jnsn2 = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num, jnsm.a));
					jnsn2.b |= BorderFlags.ConnectorTop;
					jnsn2.e = (A_5 == 0);
					jnsm.a.Add(jnsn2);
					jnsm.b += num;
					num = 0;
				}
			}
			else
			{
				if (this.a() == NewRowPosition.TopRow)
				{
					jnsm.a += 4;
				}
				num = this.a(jnsm, A_2.a(), false, true);
				if (A_5 != 0)
				{
					foreach (object obj3 in jnsm.a)
					{
						JNSN jnsn3 = (JNSN)obj3;
						jnsn3.e = false;
					}
				}
				num5 = jnsm.b;
				if (this.a() == NewRowPosition.TopRow)
				{
					jnsm.a -= 4;
				}
				if (this.e())
				{
					num += this.RowHeaderWidth;
					JNSN jnsn2 = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num, jnsm.a));
					jnsn2.b |= BorderFlags.ConnectorTop;
					jnsn2.e = (A_5 == 0);
					jnsm.a.Add(jnsn2);
					jnsm.b += num;
					num = 0;
				}
			}
			JNSN[] array = new JNSN[this.Columns.Count];
			for (int i = 0; i < this.Columns.Count; i++)
			{
				GridEXColumn gridEXColumn2 = this.Columns[i];
				int num6 = gridEXColumn2.b;
				array[num6] = new JNSN(LayoutItemType.Cell, jnsm, gridEXColumn2);
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].a.Visible)
				{
					int width = array[j].a.Width + num;
					Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, jnsm.a);
					JNSN jnsn2 = new JNSN(LayoutItemType.Cell, jnsm, array[j].a, rect);
					if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
					{
						jnsn2.a = BorderFlags.Bottom;
					}
					if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
					{
						jnsn2.a |= BorderFlags.Right;
					}
					if (jnsn2.a.b < A_5)
					{
						jnsn2.e = false;
					}
					jnsn2.a(array[j].a);
					jnsm.b += jnsn2.a.Width;
					if (num != 0)
					{
						jnsn2.b += num;
						num = 0;
					}
					jnsm.a.Add(jnsn2);
				}
			}
			jnsm.c += jnsm.a;
			if (this.a() == NewRowPosition.TopRow)
			{
				int width2 = jnsm.b - num5;
				jnsm.a = 4;
				jnsm.b = num5;
				Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width2, jnsm.a);
				JNSN jnsn2 = new JNSN(LayoutItemType.NewRowSeparator, jnsm, null, rect2);
				jnsm.b += jnsn2.a.Width;
				jnsm.a.Add(jnsn2);
			}
			jnsm.a = (jnsm.c += jnsm.a);
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x000354EC File Offset: 0x000336EC
		internal JNSM a(Graphics A_1, GridEXFormatStyle A_2, int A_3)
		{
			if (this.a == CellLayoutMode.UseColumnSets)
			{
				return this.b(A_1, A_2, A_3);
			}
			int num = 0;
			Font font = this.GridEX.Font;
			int num2 = 0;
			num2 = this.GridEX.ah().Height;
			if (num2 < 16)
			{
				num2 = 17;
			}
			JNSM jnsm = new JNSM(LayoutRowType.FilterRow, this);
			if (this.g == -1)
			{
				Font font2 = A_2.a(font);
				int num3 = JNSDI.a(font2.GetHeight(A_1)) + 2;
				jnsm.a = 0;
				foreach (object obj in this.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (gridEXColumn.Visible)
					{
						int num4 = num3;
						if (gridEXColumn.ColumnType == ColumnType.Text || gridEXColumn.ColumnType == ColumnType.ImageAndText)
						{
							GridEXFormatStyle gridEXFormatStyle = A_2.a(gridEXColumn.CellStyle);
							Font font3 = gridEXFormatStyle.a(font);
							if (font3 != font2)
							{
								num4 = JNSDI.a(font3.GetHeight(A_1));
							}
							if (gridEXColumn.ColumnType == ColumnType.ImageAndText && num4 < num2)
							{
								num4 = num2;
							}
							num4 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
							if (gridEXFormatStyle != A_2)
							{
								gridEXFormatStyle.d();
							}
						}
						else if (gridEXColumn.ColumnType == ColumnType.CheckBox)
						{
							num4 = 14 + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
						}
						if (jnsm.a < num4)
						{
							jnsm.a = num4;
						}
					}
				}
				if (jnsm.a < num2 + 2)
				{
					jnsm.a = num2 + 2;
				}
				jnsm.a += 2;
			}
			else
			{
				jnsm.a = this.g;
			}
			num = this.b(true);
			if (A_3 != 0)
			{
				foreach (object obj2 in jnsm.a)
				{
					JNSN jnsn = (JNSN)obj2;
					jnsn.e = false;
				}
			}
			int num5 = jnsm.b;
			JNSN jnsn2;
			if (this.e())
			{
				num += this.RowHeaderWidth;
				jnsn2 = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num, jnsm.a));
				jnsn2.b = (BorderFlags.Right | BorderFlags.Bottom);
				if (this.d() || this.p())
				{
					jnsn2.b |= BorderFlags.ConnectorTop;
				}
				jnsn2.e = (A_3 == 0);
				jnsm.a.Add(jnsn2);
				jnsm.b += num;
				num = 0;
			}
			JNSN[] array = new JNSN[this.Columns.Count];
			for (int i = 0; i < this.Columns.Count; i++)
			{
				GridEXColumn gridEXColumn2 = this.Columns[i];
				int num6 = gridEXColumn2.b;
				array[num6] = new JNSN(LayoutItemType.FilterRowCell, jnsm, gridEXColumn2);
			}
			Rectangle rect;
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].a.Visible)
				{
					int width = array[j].a.Width + num;
					rect = new Rectangle(jnsm.b, jnsm.c, width, jnsm.a);
					jnsn2 = new JNSN(LayoutItemType.FilterRowCell, jnsm, array[j].a, rect);
					if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
					{
						jnsn2.a = BorderFlags.Right;
					}
					if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
					{
						jnsn2.a |= BorderFlags.Bottom;
					}
					if (jnsn2.a.b < A_3)
					{
						jnsn2.e = false;
					}
					jnsn2.a(array[j].a);
					jnsm.b += jnsn2.a.Width;
					if (num != 0)
					{
						jnsn2.b += num;
						num = 0;
					}
					jnsm.a.Add(jnsn2);
				}
			}
			jnsm.c += jnsm.a;
			int width2 = jnsm.b - num5;
			jnsm.a = 4;
			jnsm.b = num5;
			rect = new Rectangle(jnsm.b, jnsm.c, width2, jnsm.a);
			jnsn2 = new JNSN(LayoutItemType.NewRowSeparator, jnsm, null, rect);
			jnsm.b += jnsn2.a.Width;
			jnsm.a.Add(jnsn2);
			jnsm.a = (jnsm.c += jnsm.a);
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x000359D0 File Offset: 0x00033BD0
		internal JNSM b(Graphics A_1, GridEXFormatStyle A_2, int A_3)
		{
			int num = 0;
			int[] array = new int[this.a];
			Font font = this.GridEX.Font;
			int num2 = 0;
			num2 = this.GridEX.ah().Height;
			LayoutItemType type = LayoutItemType.FilterRowCell;
			JNSM jnsm = new JNSM(LayoutRowType.FilterRow, this);
			if (this.g == -1)
			{
				Font font2 = A_2.a(font);
				int num3 = JNSDI.a(font2.GetHeight(A_1)) + 2;
				for (int i = 0; i < this.a; i++)
				{
					array[i] = num3;
					foreach (object obj in this.a)
					{
						GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
						if (gridEXColumnSet.Visible)
						{
							for (int j = 0; j < gridEXColumnSet.ColumnCount; j++)
							{
								GridEXColumn gridEXColumn = gridEXColumnSet[i, j];
								if (gridEXColumn != null && gridEXColumn.Visible && gridEXColumn.b() == i && gridEXColumn.k == j)
								{
									int num4 = num3;
									if (gridEXColumn.ColumnType == ColumnType.Text || gridEXColumn.ColumnType == ColumnType.ImageAndText)
									{
										GridEXFormatStyle gridEXFormatStyle = A_2.a(gridEXColumn.CellStyle);
										Font font3 = gridEXFormatStyle.a(font);
										if (font3 != font2)
										{
											num4 = JNSDI.a(font3.GetHeight(A_1));
										}
										if (gridEXColumn.ColumnType == ColumnType.ImageAndText && num4 < num2)
										{
											num4 = num2;
										}
										num4 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
										if (gridEXFormatStyle != A_2)
										{
											gridEXFormatStyle.d();
										}
									}
									else if (gridEXColumn.ColumnType == ColumnType.CheckBox)
									{
										num4 = 14 + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									}
									if (gridEXColumn.m > 1)
									{
										int num5 = 0;
										for (int k = gridEXColumn.j; k < gridEXColumn.j + gridEXColumn.m - 1; k++)
										{
											num5 += array[k];
										}
										num4 -= num5;
									}
									if (num4 > array[i])
									{
										array[i] = num4;
									}
								}
							}
						}
					}
					if (array[i] < num2 + 2)
					{
						array[i] = num2 + 2;
					}
					array[i] += 2;
					jnsm.a += array[i];
				}
			}
			else
			{
				for (int l = 0; l < this.a; l++)
				{
					array[l] = this.g;
				}
				jnsm.a = this.a * this.g;
			}
			num = this.b(true);
			if (A_3 != 0)
			{
				foreach (object obj2 in jnsm.a)
				{
					JNSN jnsn = (JNSN)obj2;
					jnsn.e = false;
				}
			}
			JNSN jnsn2;
			if (this.e())
			{
				num += this.RowHeaderWidth;
				jnsn2 = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num, jnsm.a));
				jnsn2.b = (BorderFlags.Right | BorderFlags.Bottom);
				if (this.d() || this.p() || this.b())
				{
					jnsn2.b |= BorderFlags.ConnectorTop;
				}
				jnsn2.e = (A_3 == 0);
				jnsm.a.Add(jnsn2);
				jnsm.b += num;
				num = 0;
			}
			int count = jnsm.a.Count;
			int num6 = jnsm.b;
			int num7 = jnsm.b;
			GridEXColumnSet[] array2 = new GridEXColumnSet[this.a.Count];
			for (int m = 0; m < this.a.Count; m++)
			{
				GridEXColumnSet gridEXColumnSet2 = this.a[m];
				int num8 = gridEXColumnSet2.d;
				array2[num8] = gridEXColumnSet2;
			}
			for (int n = 0; n < this.a; n++)
			{
				int num9 = num;
				jnsm.a = array[n];
				jnsm.b = num7;
				for (int num10 = 0; num10 < this.a.Count; num10++)
				{
					GridEXColumnSet gridEXColumnSet3 = array2[num10];
					if (gridEXColumnSet3.Visible)
					{
						for (int num11 = 0; num11 < gridEXColumnSet3.ColumnCount; num11++)
						{
							GridEXColumn gridEXColumn2 = gridEXColumnSet3[n, num11];
							if (gridEXColumn2 != null && gridEXColumn2.Visible && gridEXColumn2.j == n && gridEXColumn2.k == num11)
							{
								int width = gridEXColumn2.Width + num9;
								int num12 = 0;
								if (gridEXColumn2.m > 1)
								{
									for (int num13 = gridEXColumn2.j; num13 < gridEXColumn2.j + gridEXColumn2.m; num13++)
									{
										num12 += array[num13];
									}
								}
								else
								{
									num12 = array[n];
								}
								Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, num12);
								jnsn2 = new JNSN(type, jnsm, gridEXColumn2, rect);
								jnsn2.a(gridEXColumn2);
								if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
								{
									jnsn2.a = BorderFlags.Right;
								}
								if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
								{
									jnsn2.a |= BorderFlags.Bottom;
								}
								jnsm.b += jnsn2.a.Width;
								if (num9 != 0)
								{
									jnsn2.b += num;
									num9 = 0;
								}
								jnsn2.e = (gridEXColumnSet3.d >= A_3);
								jnsm.a.Add(jnsn2);
							}
							else if (gridEXColumn2 == null || !gridEXColumn2.Visible)
							{
								int width2 = gridEXColumnSet3.GetColumnWidth(num11) + num9;
								int height = jnsm.a;
								Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width2, height);
								jnsn2 = new JNSN(LayoutItemType.EmptyCell, jnsm, gridEXColumn2, rect2);
								if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
								{
									jnsn2.a = BorderFlags.Right;
								}
								if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
								{
									jnsn2.a |= BorderFlags.Bottom;
								}
								jnsm.b += jnsn2.a.Width;
								if (num9 != 0)
								{
									jnsn2.b += num;
									num9 = 0;
								}
								jnsn2.e = (gridEXColumnSet3.d >= A_3);
								jnsm.a.Add(jnsn2);
							}
							else
							{
								if (gridEXColumn2.j != n)
								{
									jnsm.b += gridEXColumnSet3.GetColumnWidth(num11) + num9;
								}
								num9 = 0;
							}
						}
					}
				}
				jnsm.c += jnsm.a;
			}
			jnsm.d = jnsm.b;
			jnsm.a = 4;
			Rectangle rect3 = new Rectangle(0, jnsm.c, jnsm.d, jnsm.a);
			jnsn2 = new JNSN(LayoutItemType.NewRowSeparator, jnsm, null, rect3);
			jnsm.a.Add(jnsn2);
			jnsm.a = jnsm.c + jnsm.a;
			jnsm.b = num6;
			jnsm.c = -1;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00036164 File Offset: 0x00034364
		internal JNSM b(Graphics A_1, GridEXRow A_2, JanusRow A_3, GridEXFormatStyle A_4, int A_5)
		{
			int num = 0;
			int num2 = 0;
			int[] array = new int[this.a];
			Font font = this.GridEX.Font;
			JNSM jnsm = new JNSM(LayoutRowType.NewRow, this);
			if (this.g == -1)
			{
				for (int i = 0; i < this.a; i++)
				{
					array[i] = (int)A_4.a(font).GetHeight(A_1);
					foreach (object obj in this.a)
					{
						GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
						if (gridEXColumnSet.Visible)
						{
							for (int j = 0; j < gridEXColumnSet.ColumnCount; j++)
							{
								GridEXColumn gridEXColumn = gridEXColumnSet[i, j];
								if (gridEXColumn != null && gridEXColumn.Visible && gridEXColumn.b() == i && gridEXColumn.k == j)
								{
									int num3 = array[i] + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									if (gridEXColumn.ColumnType == ColumnType.BoundImage)
									{
										if (gridEXColumn.BoundImageSize != Size.Empty)
										{
											num3 = gridEXColumn.BoundImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
										}
										else
										{
											Image image = A_2.Cells[gridEXColumn.Index].Value as Image;
											if (image != null)
											{
												num3 = image.Size.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
											}
										}
									}
									else if (gridEXColumn.ColumnType == ColumnType.Link || gridEXColumn.ColumnType == ColumnType.Text)
									{
										GridEXFormatStyle gridEXFormatStyle = A_4.a(gridEXColumn.CellStyle);
										JNSCC jnscc = gridEXColumn.a(A_4, !this.GridEX.UseCompatibleTextRendering);
										num3 = JNSDI.a(A_1, gridEXFormatStyle.a(font), A_2.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines);
										jnscc.c();
										num3 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									}
									if (gridEXColumn.m > 1)
									{
										int num4 = 0;
										for (int k = gridEXColumn.j; k < gridEXColumn.j + gridEXColumn.m - 1; k++)
										{
											num4 += array[k];
										}
										num3 -= num4;
									}
									if (num3 > array[i])
									{
										array[i] = num3;
									}
								}
							}
						}
					}
					array[i] += 2;
					jnsm.a += array[i];
				}
			}
			else
			{
				for (int l = 0; l < this.a; l++)
				{
					array[l] = this.g;
				}
				jnsm.a = this.a * this.g;
			}
			if (A_3 == null && this.a())
			{
				num = this.b(true);
				num2 = jnsm.b;
				if (this.e())
				{
					num += this.RowHeaderWidth;
					JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num, jnsm.a));
					jnsm.a.Add(jnsn);
					jnsn.e = (A_5 == 0);
					jnsm.b += num;
					num = 0;
				}
			}
			else
			{
				if (this.a() == NewRowPosition.TopRow)
				{
					jnsm.a += 4;
				}
				num = this.a(jnsm, A_2.a(), false, true);
				num2 = jnsm.b;
				if (this.a() == NewRowPosition.TopRow)
				{
					jnsm.a -= 4;
				}
				if (this.e())
				{
					num += this.RowHeaderWidth;
					JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num, jnsm.a));
					jnsm.a.Add(jnsn);
					jnsm.b += num;
					num = 0;
				}
				if (A_5 == 0)
				{
					foreach (object obj2 in jnsm.a)
					{
						JNSN jnsn2 = (JNSN)obj2;
						jnsn2.e = false;
					}
				}
			}
			int count = jnsm.a.Count;
			int num5 = jnsm.b;
			int num6 = jnsm.b;
			GridEXColumnSet[] array2 = new GridEXColumnSet[this.a.Count];
			for (int m = 0; m < this.a.Count; m++)
			{
				GridEXColumnSet gridEXColumnSet2 = this.a[m];
				int num7 = gridEXColumnSet2.d;
				array2[num7] = gridEXColumnSet2;
			}
			for (int n = 0; n < this.a; n++)
			{
				int num8 = num;
				jnsm.a = array[n];
				jnsm.b = num6;
				for (int num9 = 0; num9 < this.a.Count; num9++)
				{
					GridEXColumnSet gridEXColumnSet3 = array2[num9];
					if (gridEXColumnSet3.Visible)
					{
						for (int num10 = 0; num10 < gridEXColumnSet3.ColumnCount; num10++)
						{
							GridEXColumn gridEXColumn2 = gridEXColumnSet3[n, num10];
							if (gridEXColumn2 != null && gridEXColumn2.Visible && gridEXColumn2.j == n && gridEXColumn2.k == num10)
							{
								int width = gridEXColumn2.Width + num8;
								int num11 = 0;
								if (gridEXColumn2.m > 1)
								{
									for (int num12 = gridEXColumn2.j; num12 < gridEXColumn2.j + gridEXColumn2.m; num12++)
									{
										num11 += array[num12];
									}
								}
								else
								{
									num11 = array[n];
								}
								Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, num11);
								JNSN jnsn = new JNSN(LayoutItemType.Cell, jnsm, gridEXColumn2, rect);
								jnsn.a(gridEXColumn2);
								jnsm.b += jnsn.a.Width;
								if (num8 != 0)
								{
									jnsn.b += num;
									num8 = 0;
								}
								jnsm.a.Add(jnsn);
								if (gridEXColumnSet3.Position < A_5)
								{
									jnsn.e = false;
								}
							}
							else if (gridEXColumn2 == null || !gridEXColumn2.Visible)
							{
								int width2 = gridEXColumnSet3.GetColumnWidth(num10) + num8;
								int height = jnsm.a;
								Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width2, height);
								JNSN jnsn = new JNSN(LayoutItemType.EmptyCell, jnsm, gridEXColumn2, rect2);
								if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
								{
									jnsn.a = BorderFlags.Right;
								}
								if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
								{
									jnsn.a |= BorderFlags.Bottom;
								}
								jnsm.b += jnsn.a.Width;
								if (num8 != 0)
								{
									jnsn.b += num;
									num8 = 0;
								}
								jnsm.a.Add(jnsn);
								if (gridEXColumnSet3.Position < A_5)
								{
									jnsn.e = false;
								}
							}
							else
							{
								if (gridEXColumn2.ColumnSetRow != n)
								{
									jnsm.b += gridEXColumnSet3.GetColumnWidth(num10) + num8;
								}
								num8 = 0;
							}
						}
					}
				}
				jnsm.c += jnsm.a;
			}
			if (this.a() == NewRowPosition.TopRow)
			{
				int width3 = jnsm.b - num2;
				jnsm.a = 4;
				jnsm.b = num2;
				Rectangle rect3 = new Rectangle(jnsm.b, jnsm.c, width3, jnsm.a);
				JNSN jnsn = new JNSN(LayoutItemType.NewRowSeparator, jnsm, null, rect3);
				jnsm.b += jnsn.a.Width;
				jnsm.a.Add(jnsn);
			}
			jnsm.a = jnsm.c + jnsm.a;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x000369D8 File Offset: 0x00034BD8
		internal JNSM c(Graphics A_1, GridEXRow A_2, JanusRow A_3, GridEXFormatStyle A_4, int A_5)
		{
			int num = 0;
			int[] array = new int[this.a];
			Font font = this.GridEX.Font;
			int num2 = 0;
			num2 = this.GridEX.ah().Height;
			int num3 = 0;
			JNSM jnsm = new JNSM(LayoutRowType.TotalRow, this);
			if (this.g == -1)
			{
				GridEXFormatStyle gridEXFormatStyle = A_4.a(A_2.RowStyle);
				Font font2 = gridEXFormatStyle.a(font);
				int num4 = JNSDI.a(font2.GetHeight(A_1)) + 2;
				jnsm.a = 0;
				for (int i = 0; i < this.a; i++)
				{
					array[i] = num4;
					foreach (object obj in this.a)
					{
						GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
						if (gridEXColumnSet.Visible)
						{
							for (int j = 0; j < gridEXColumnSet.ColumnCount; j++)
							{
								GridEXColumn gridEXColumn = gridEXColumnSet[i, j];
								if (gridEXColumn != null && gridEXColumn.Visible && gridEXColumn.b() == i && gridEXColumn.k == j)
								{
									int num5 = num4;
									GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.Cells[gridEXColumn.Index].FormatStyle);
									Font font3 = gridEXFormatStyle2.a(font);
									if (font3 != font2 || gridEXColumn.WordWrap)
									{
										JNSCC jnscc = gridEXColumn.a(gridEXFormatStyle2, !this.GridEX.UseCompatibleTextRendering);
										num5 = JNSDI.a(A_1, font3, A_2.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines);
										jnscc.c();
									}
									if (A_2.Cells[gridEXColumn.Index].c() && num5 < num2)
									{
										num2 = (num5 = gridEXColumn.TopMargin + gridEXColumn.BottomMargin);
									}
									num5 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									if (gridEXFormatStyle2 != gridEXFormatStyle)
									{
										gridEXFormatStyle2.d();
									}
									if (gridEXColumn.m > 1)
									{
										int num6 = 0;
										for (int k = gridEXColumn.j; k < gridEXColumn.j + gridEXColumn.m - 1; k++)
										{
											num6 += array[k];
										}
										num5 -= num6;
									}
									if (num5 > array[i])
									{
										array[i] = num5;
									}
								}
							}
						}
					}
					jnsm.a += array[i];
					if (gridEXFormatStyle != A_4)
					{
						gridEXFormatStyle.d();
					}
				}
			}
			else
			{
				for (int l = 0; l < this.a; l++)
				{
					array[l] = this.g;
				}
				jnsm.a = this.a * this.g;
			}
			jnsm.a += 4;
			num3 = this.a(jnsm, A_2.a(), false, true);
			num = jnsm.b;
			jnsm.a -= 4;
			jnsm.c += 4;
			JNSN jnsn;
			if (this.e())
			{
				num3 += this.RowHeaderWidth;
				jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num3, jnsm.a));
				jnsn.b |= BorderFlags.ConnectorTop;
				jnsm.a.Add(jnsn);
				jnsm.b += num3;
				num3 = 0;
			}
			if (A_5 != 0)
			{
				foreach (object obj2 in jnsm.a)
				{
					JNSN jnsn2 = (JNSN)obj2;
					jnsn2.e = false;
				}
			}
			int num7 = jnsm.b;
			int num8 = jnsm.b;
			int num9 = jnsm.b;
			GridEXColumnSet[] array2 = new GridEXColumnSet[this.a.Count];
			for (int m = 0; m < this.a.Count; m++)
			{
				GridEXColumnSet gridEXColumnSet2 = this.a[m];
				int num10 = gridEXColumnSet2.d;
				array2[num10] = gridEXColumnSet2;
			}
			for (int n = 0; n < this.a; n++)
			{
				int num11 = num3;
				jnsm.a = array[n];
				jnsm.b = num9;
				for (int num12 = 0; num12 < this.a.Count; num12++)
				{
					GridEXColumnSet gridEXColumnSet3 = array2[num12];
					if (gridEXColumnSet3.Visible)
					{
						for (int num13 = 0; num13 < gridEXColumnSet3.ColumnCount; num13++)
						{
							GridEXColumn gridEXColumn2 = gridEXColumnSet3[n, num13];
							if (gridEXColumn2 != null && gridEXColumn2.Visible && gridEXColumn2.j == n && gridEXColumn2.k == num13)
							{
								int width = gridEXColumn2.Width + num11;
								int num14 = 0;
								if (gridEXColumn2.m > 1)
								{
									for (int num15 = gridEXColumn2.j; num15 < gridEXColumn2.j + gridEXColumn2.m; num15++)
									{
										num14 += array[num15];
									}
								}
								else
								{
									num14 = array[n];
								}
								Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, num14);
								jnsn = new JNSN(LayoutItemType.TotalRowCell, jnsm, gridEXColumn2, rect);
								jnsn.a(gridEXColumn2);
								if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
								{
									jnsn.a = BorderFlags.Right;
								}
								if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
								{
									jnsn.a |= BorderFlags.Bottom;
								}
								jnsm.b += jnsn.a.Width;
								if (num11 != 0)
								{
									jnsn.b += num11;
									num11 = 0;
								}
								jnsn.e = (gridEXColumnSet3.d >= A_5);
								jnsm.a.Add(jnsn);
							}
							else if (gridEXColumn2 == null || !gridEXColumn2.Visible)
							{
								int width2 = gridEXColumnSet3.GetColumnWidth(num13) + num11;
								int height = jnsm.a;
								Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width2, height);
								jnsn = new JNSN(LayoutItemType.EmptyCell, jnsm, gridEXColumn2, rect2);
								if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
								{
									jnsn.a = BorderFlags.Right;
								}
								if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
								{
									jnsn.a |= BorderFlags.Bottom;
								}
								jnsm.b += jnsn.a.Width;
								if (num11 != 0)
								{
									jnsn.b += num11;
									num11 = 0;
								}
								jnsn.e = (gridEXColumnSet3.d >= A_5);
								jnsm.a.Add(jnsn);
							}
							else
							{
								if (gridEXColumn2.ColumnSetRow != n)
								{
									jnsm.b += gridEXColumnSet3.GetColumnWidth(num13) + num11;
								}
								num11 = 0;
							}
						}
					}
				}
				jnsm.c += jnsm.a;
			}
			int width3 = jnsm.b - num;
			jnsm.b = num;
			Rectangle rect3 = new Rectangle(jnsm.b, 0, width3, 4);
			jnsn = new JNSN(LayoutItemType.TotalRowSeparator, jnsm, null, rect3);
			jnsm.b += jnsn.a.Width;
			jnsm.a.Add(jnsn);
			jnsm.a = jnsm.c;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x000371C8 File Offset: 0x000353C8
		internal JNSM d(Graphics A_1, GridEXRow A_2, JanusRow A_3, GridEXFormatStyle A_4, int A_5)
		{
			if (this.a == CellLayoutMode.UseColumnSets)
			{
				return this.c(A_1, A_2, A_3, A_4, A_5);
			}
			Font font = this.GridEX.Font;
			int num = 0;
			num = this.GridEX.ah().Height;
			num += 2;
			int num2 = 0;
			JNSM jnsm = new JNSM(LayoutRowType.TotalRow, this);
			if (this.g == -1)
			{
				GridEXFormatStyle gridEXFormatStyle = A_4.a(A_2.RowStyle);
				Font font2 = gridEXFormatStyle.a(font);
				int num3 = JNSDI.a(font2.GetHeight(A_1)) + 2;
				jnsm.a = num;
				foreach (object obj in this.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (gridEXColumn.Visible)
					{
						int num4 = num3;
						GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.Cells[gridEXColumn.Index].FormatStyle);
						Font font3 = gridEXFormatStyle2.a(font);
						if (font3 != font2)
						{
							JNSCC jnscc = gridEXColumn.a(gridEXFormatStyle2, !this.GridEX.UseCompatibleTextRendering);
							num4 = JNSDI.a(A_1, font3, A_2.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines);
							jnscc.c();
						}
						if (A_2.Cells[gridEXColumn.Index].c() && num4 < num)
						{
							num4 = num;
						}
						num4 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
						if (gridEXFormatStyle2 != gridEXFormatStyle)
						{
							gridEXFormatStyle2.d();
						}
						if (jnsm.a < num4)
						{
							jnsm.a = num4;
						}
					}
				}
				if (jnsm.a < num + 2)
				{
					jnsm.a = num + 2;
				}
				jnsm.a += 2;
				if (gridEXFormatStyle != A_4)
				{
					gridEXFormatStyle.d();
				}
			}
			else
			{
				jnsm.a = this.g;
			}
			jnsm.a += 4;
			num2 = this.a(jnsm, A_2.a(), false, true);
			if (A_5 != 0)
			{
				foreach (object obj2 in jnsm.a)
				{
					JNSN jnsn = (JNSN)obj2;
					jnsn.e = false;
				}
			}
			int num5 = jnsm.b;
			jnsm.a -= 4;
			jnsm.c += 4;
			JNSN jnsn2;
			if (this.e())
			{
				num2 += this.RowHeaderWidth;
				jnsn2 = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num2, jnsm.a));
				jnsn2.b |= BorderFlags.ConnectorTop;
				jnsn2.e = (A_5 == 0);
				jnsm.a.Add(jnsn2);
				jnsm.b += num2;
				num2 = 0;
			}
			JNSN[] array = new JNSN[this.Columns.Count];
			for (int i = 0; i < this.Columns.Count; i++)
			{
				GridEXColumn gridEXColumn2 = this.Columns[i];
				int num6 = gridEXColumn2.b;
				array[num6] = new JNSN(LayoutItemType.TotalRowCell, jnsm, gridEXColumn2);
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].a.Visible)
				{
					int width = array[j].a.Width + num2;
					Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, jnsm.a);
					jnsn2 = new JNSN(LayoutItemType.TotalRowCell, jnsm, array[j].a, rect);
					if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
					{
						jnsn2.a = BorderFlags.Right;
					}
					if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
					{
						jnsn2.a |= BorderFlags.Bottom;
					}
					if (jnsn2.a.b < A_5)
					{
						jnsn2.e = false;
					}
					jnsn2.a(array[j].a);
					jnsm.b += jnsn2.a.Width;
					if (num2 != 0)
					{
						jnsn2.b += num2;
						num2 = 0;
					}
					jnsm.a.Add(jnsn2);
				}
			}
			jnsm.c += jnsm.a;
			int width2 = jnsm.b - num5;
			jnsm.c -= jnsm.a + 4;
			jnsm.b = num5;
			Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width2, 4);
			jnsn2 = new JNSN(LayoutItemType.TotalRowSeparator, jnsm, null, rect2);
			jnsm.b += jnsn2.a.Width;
			jnsm.a.Add(jnsn2);
			jnsm.a += 4;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00037730 File Offset: 0x00035930
		internal JNSM a(Graphics A_1, GridEXRow A_2, JanusRow A_3, GridEXFormatStyle A_4, int A_5, int A_6)
		{
			if (this.a == CellLayoutMode.UseColumnSets)
			{
				return this.b(A_1, A_2, A_3, A_4, A_5, A_6);
			}
			Font font = this.GridEX.Font;
			int num = 0;
			num = this.GridEX.ah().Height;
			int num2 = 0;
			int num3 = 0;
			LayoutItemType type = LayoutItemType.Cell;
			JNSM jnsm = new JNSM(LayoutRowType.DataRow, this);
			if (A_2.a() != null && A_2.a() is JNSCZ)
			{
				jnsm.a = LayoutRowType.EmptyRow;
			}
			if (this.g == -1)
			{
				GridEXFormatStyle gridEXFormatStyle = A_4.a(A_2.RowStyle);
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.a());
				Font font2 = gridEXFormatStyle2.a(font);
				int num4 = JNSDI.a(font2.GetHeight(A_1)) + 3;
				jnsm.a = 0;
				foreach (object obj in this.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (gridEXColumn.Visible)
					{
						int num5 = num4;
						if (gridEXColumn.ColumnType == ColumnType.BoundImage)
						{
							if (A_2.Cells[gridEXColumn.Index].ImageSize.IsEmpty)
							{
								if (gridEXColumn.BoundImageSize != Size.Empty)
								{
									num5 = gridEXColumn.BoundImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
								}
								else
								{
									Image image = A_2.Cells[gridEXColumn.Index].Value as Image;
									if (image != null)
									{
										num5 = image.Size.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									}
								}
							}
							else
							{
								num5 = A_2.Cells[gridEXColumn.Index].ImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
							}
						}
						else if (gridEXColumn.ColumnType == ColumnType.Link || gridEXColumn.ColumnType == ColumnType.Text || gridEXColumn.ColumnType == ColumnType.ImageAndText)
						{
							GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(gridEXColumn.CellStyle);
							GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(A_2.Cells[gridEXColumn.Index].a());
							GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle4.a(A_2.Cells[gridEXColumn.Index].FormatStyle);
							Font font3 = gridEXFormatStyle5.a(font);
							if (font3 != font2 || gridEXColumn.WordWrap)
							{
								JNSCC jnscc = gridEXColumn.a(gridEXFormatStyle5, !this.GridEX.UseCompatibleTextRendering);
								num5 = JNSDI.a(A_1, font3, A_2.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines);
								if (gridEXColumn.WordWrap && gridEXColumn.MaxLines > 1)
								{
									num5 = JNSDI.a(A_1, font3, A_2.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines) + 2;
									jnscc.b(false);
								}
								jnscc.c();
							}
							if (gridEXColumn.ColumnType == ColumnType.ImageAndText && num5 < num)
							{
								num5 = num;
							}
							Image image2 = A_2.Cells[gridEXColumn.Index].Image;
							if (image2 != null && num5 < image2.Height)
							{
								num5 = image2.Height;
							}
							num5 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
							if (gridEXFormatStyle5.ImageVerticalAlignment == ImageVerticalAlignment.TopOfText || gridEXFormatStyle5.ImageVerticalAlignment == ImageVerticalAlignment.BottomOfText)
							{
								Image image3 = A_2.Cells[gridEXColumn.Index].a(this.GridEX.ag());
								if (image3 != null)
								{
									num5 += image3.Height + 4;
								}
							}
							if (gridEXFormatStyle5 != gridEXFormatStyle4)
							{
								gridEXFormatStyle5.d();
							}
							if (gridEXFormatStyle4 != gridEXFormatStyle3)
							{
								gridEXFormatStyle4.d();
							}
							if (gridEXFormatStyle3 != gridEXFormatStyle2)
							{
								gridEXFormatStyle3.d();
							}
						}
						else if (gridEXColumn.ColumnType == ColumnType.Image)
						{
							if (num + gridEXColumn.TopMargin + gridEXColumn.BottomMargin > num4)
							{
								num5 = num + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
							}
							else
							{
								num5 = num4;
							}
						}
						else if (gridEXColumn.ColumnType == ColumnType.CheckBox)
						{
							num5 = 14 + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
						}
						else if (gridEXColumn.ColumnType == ColumnType.Link)
						{
							num5 += gridEXColumn.TopMargin + gridEXColumn.TopMargin + 2;
						}
						if (gridEXColumn.ButtonStyle != ButtonStyle.NoButton && num5 < 18)
						{
							num5 = 18;
						}
						if (jnsm.a < num5)
						{
							jnsm.a = num5;
						}
					}
				}
				if (jnsm.a < num + 3)
				{
					jnsm.a = num + 3;
				}
				if (gridEXFormatStyle2 != gridEXFormatStyle)
				{
					gridEXFormatStyle2.d();
				}
				if (gridEXFormatStyle != A_4)
				{
					gridEXFormatStyle.d();
				}
			}
			else
			{
				jnsm.a = this.g;
			}
			int num6 = 0;
			if (jnsm.a == LayoutRowType.EmptyRow)
			{
				num6 = this.b(true);
				if (this.e())
				{
					num6 += this.RowHeaderWidth;
					JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num6, jnsm.a));
					jnsn.b = (BorderFlags.Right | BorderFlags.Bottom | BorderFlags.ConnectorTop);
					jnsn.e = (A_6 == 0);
					jnsm.a.Add(jnsn);
					jnsm.b += num6;
					num6 = 0;
				}
			}
			else
			{
				this.a(jnsm, A_2.a());
			}
			if (A_6 != 0)
			{
				foreach (object obj2 in jnsm.a)
				{
					JNSN jnsn2 = (JNSN)obj2;
					jnsn2.e = false;
				}
			}
			num3 = jnsm.a.Count;
			num2 = jnsm.b;
			JNSN[] array = new JNSN[this.Columns.Count];
			for (int i = 0; i < this.Columns.Count; i++)
			{
				GridEXColumn gridEXColumn2 = this.Columns[i];
				int num7 = gridEXColumn2.b;
				array[num7] = new JNSN(LayoutItemType.ColumnHeader, jnsm, gridEXColumn2);
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].a.Visible)
				{
					int width = array[j].a.Width + num6;
					num6 = 0;
					Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, jnsm.a);
					JNSN jnsn = new JNSN(type, jnsm, array[j].a, rect);
					if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
					{
						jnsn.a = BorderFlags.Right;
					}
					if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
					{
						jnsn.a |= BorderFlags.Bottom;
					}
					if (jnsn.a.b < A_6)
					{
						jnsn.e = false;
					}
					jnsn.a(array[j].a);
					jnsm.b += jnsn.a.Width;
					jnsm.a.Add(jnsn);
				}
			}
			jnsm.d = jnsm.b - 1;
			if (A_2.PreviewRowVisible)
			{
				string text = A_2.PreviewRowText;
				if (!JNSDI.b(text))
				{
					text = JNSDI.a(text);
				}
				if (text.Length > 0)
				{
					GridEXFormatStyle gridEXFormatStyle6 = A_4.a(A_2.RowStyle);
					GridEXFormatStyle gridEXFormatStyle7 = gridEXFormatStyle6.a(A_2.a());
					GridEXFormatStyle gridEXFormatStyle8 = gridEXFormatStyle7.a(this.GridEX.PreviewRowFormatStyle);
					if (this.k != null)
					{
						GridEXFormatStyle gridEXFormatStyle9 = gridEXFormatStyle8.a(this.k);
						gridEXFormatStyle8.d();
						gridEXFormatStyle8 = gridEXFormatStyle9;
					}
					jnsm.c += jnsm.a;
					int num8 = this.a();
					if (num8 > A_5)
					{
						num8 = A_5;
					}
					int num9 = this.b + 2;
					if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
					{
						num9++;
					}
					num8 -= num9;
					SizeF sizeF = new SizeF(0f, 0f);
					JNSN jnsn = new JNSN(LayoutItemType.PreviewRow, jnsm, null);
					JNSCC jnscc2 = jnsn.a(A_4, !this.GridEX.UseCompatibleTextRendering);
					jnscc2.b(true);
					sizeF = jnscc2.a(A_1, text, gridEXFormatStyle8.a(font), num8);
					num8 += num9;
					string text2 = global::a.a("ᓁ");
					for (int k = 1; k < this.c; k++)
					{
						text2 += global::a.a("ᑳᑶᓁ");
					}
					jnsm.a = (int)sizeF.Height;
					int num10 = (int)jnscc2.a(A_1, text2, gridEXFormatStyle8.a(font), num8).Height;
					if (jnsm.a > num10)
					{
						jnsm.a = num10;
					}
					jnsm.a += 6;
					Rectangle rect2 = new Rectangle(num2, jnsm.c, num8, jnsm.a);
					if (this.a() == GridLines.Horizontal)
					{
						foreach (object obj3 in jnsm.a)
						{
							JNSN jnsn3 = (JNSN)obj3;
							if (jnsn3.a == LayoutItemType.Cell)
							{
								jnsn3.k = false;
							}
						}
					}
					jnsn = new JNSN(LayoutItemType.PreviewRow, jnsm, null, rect2);
					if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
					{
						jnsn.a = BorderFlags.Right;
					}
					if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
					{
						jnsn.a |= BorderFlags.Bottom;
					}
					jnsn.e = (A_6 == 0);
					jnsm.b += jnsn.a.Width;
					jnsn.b = this.b;
					jnsn.c = 2;
					jnsn.d = 2;
					jnsn.e = 2;
					jnsm.a.Add(jnsn);
					for (int l = 0; l < num3; l++)
					{
						JNSN jnsn4 = (JNSN)jnsm.a[l];
						jnsn4.a.Height = jnsn4.a.Height + jnsm.a;
					}
					foreach (object obj4 in jnsm.a)
					{
						JNSN jnsn5 = (JNSN)obj4;
						if (jnsn5.a == LayoutItemType.Cell && jnsn5.a.Bottom == jnsm.c && this.a == CellLayoutMode.UseColumns && (jnsn5.a & BorderFlags.Bottom) != BorderFlags.None)
						{
							jnsn5.a ^= BorderFlags.Bottom;
						}
					}
					if (gridEXFormatStyle8 != gridEXFormatStyle7)
					{
						gridEXFormatStyle8.d();
					}
					if (gridEXFormatStyle7 != gridEXFormatStyle6)
					{
						gridEXFormatStyle7.d();
					}
					if (gridEXFormatStyle6 != A_4)
					{
						gridEXFormatStyle6.d();
					}
				}
			}
			jnsm.a = jnsm.c + jnsm.a;
			jnsm.b = num2 - 1;
			jnsm.c = -1;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x000382EC File Offset: 0x000364EC
		internal JNSM a(Graphics A_1, JanusRow A_2, JanusRow A_3, int A_4, bool A_5)
		{
			JNSM jnsm = new JNSM(LayoutRowType.Space, this);
			jnsm.a = this;
			jnsm.a = A_4;
			if (((GridEXTable)A_2.Table).HierarchyLevel > ((GridEXTable)A_3.Table).HierarchyLevel)
			{
				ArrayList arrayList = JNSEE.a(A_2);
				for (int i = 0; i < arrayList.Count; i++)
				{
					JanusRow janusRow = (JanusRow)arrayList[i];
					GridEXTable gridEXTable = (GridEXTable)janusRow.Table;
					if (janusRow is JanusGroupRow)
					{
						if (janusRow.Group.Index == 0 && !gridEXTable.a())
						{
							Rectangle rect = new Rectangle(jnsm.b, jnsm.c, this.c(), jnsm.a);
							JNSN jnsn = new JNSN(LayoutItemType.Connector, jnsm, null, rect);
							if ((gridEXTable.a() == GridLines.Both || gridEXTable.a() == GridLines.Vertical) && janusRow.Table != A_2.Table)
							{
								jnsn.a = BorderFlags.Right;
							}
							if (!JNSEE.d(janusRow) || janusRow == A_2 || JNSEE.b(janusRow) != null)
							{
								jnsn.a |= (BorderFlags.ConnectorTop | BorderFlags.ConnectorBottom);
							}
							jnsm.b += rect.Width;
							jnsm.a.Add(jnsn);
						}
						if (janusRow.Table != A_2.Table)
						{
							Rectangle rect = new Rectangle(jnsm.b, jnsm.c, this.d(), jnsm.a);
							if (this.a((GridEXGroup)janusRow.Group))
							{
								JNSN jnsn = new JNSN(LayoutItemType.GroupIndent, jnsm, null, rect);
								jnsn.a = (GridEXGroup)janusRow.Group;
								jnsn.a(janusRow);
								jnsn.a = BorderFlags.Right;
								if (!janusRow.Expanded && !A_5)
								{
									jnsn.a |= BorderFlags.Bottom;
								}
								jnsm.b += rect.Width;
								jnsm.a.Add(jnsn);
							}
						}
					}
					else if (gridEXTable.g() || gridEXTable.ParentTable != null)
					{
						Rectangle rect = new Rectangle(jnsm.b, jnsm.c, this.c(), jnsm.a);
						JNSN jnsn = new JNSN(LayoutItemType.Connector, jnsm, null, rect);
						if (!JNSEE.d(janusRow) || janusRow == A_2 || JNSEE.b(janusRow) != null)
						{
							jnsn.a = (BorderFlags.ConnectorTop | BorderFlags.ConnectorBottom);
						}
						jnsm.b += rect.Width;
						jnsm.a.Add(jnsn);
					}
				}
			}
			else
			{
				ArrayList arrayList = JNSEE.a(A_3);
				for (int j = 0; j < arrayList.Count; j++)
				{
					JanusRow janusRow2 = (JanusRow)arrayList[j];
					GridEXTable gridEXTable2 = (GridEXTable)janusRow2.Table;
					if (janusRow2 is JanusGroupRow)
					{
						if (janusRow2.Group.Index == 0 && !gridEXTable2.a())
						{
							Rectangle rect = new Rectangle(jnsm.b, jnsm.c, this.c(), jnsm.a);
							JNSN jnsn = new JNSN(LayoutItemType.Connector, jnsm, null, rect);
							if (gridEXTable2.HierarchyLevel <= ((GridEXTable)A_2.Table).HierarchyLevel)
							{
								jnsn.a = BorderFlags.Right;
							}
							if (!JNSEE.d(janusRow2) || janusRow2 == A_2 || JNSEE.b(janusRow2) != null)
							{
								jnsn.a |= (BorderFlags.ConnectorTop | BorderFlags.ConnectorBottom);
							}
							jnsm.b += rect.Width;
							jnsm.a.Add(jnsn);
						}
						if (gridEXTable2.HierarchyLevel <= ((GridEXTable)A_2.Table).HierarchyLevel)
						{
							Rectangle rect = new Rectangle(jnsm.b, jnsm.c, this.d(), jnsm.a);
							if (this.a((GridEXGroup)janusRow2.Group))
							{
								JNSN jnsn = new JNSN(LayoutItemType.GroupIndent, jnsm, null, rect);
								jnsn.a = (GridEXGroup)janusRow2.Group;
								jnsn.a(janusRow2);
								jnsn.a = BorderFlags.Right;
								if (!janusRow2.Expanded && !A_5)
								{
									jnsn.a |= BorderFlags.Bottom;
								}
								jnsm.b += rect.Width;
								jnsm.a.Add(jnsn);
							}
						}
					}
					else if (gridEXTable2.g() || gridEXTable2.ParentTable != null)
					{
						Rectangle rect = new Rectangle(jnsm.b, jnsm.c, this.c(), jnsm.a);
						JNSN jnsn = new JNSN(LayoutItemType.Connector, jnsm, null, rect);
						if (!JNSEE.d(janusRow2) || janusRow2 == A_2 || JNSEE.b(janusRow2) != null)
						{
							jnsn.a = (BorderFlags.ConnectorTop | BorderFlags.ConnectorBottom);
						}
						jnsm.b += rect.Width;
						jnsm.a.Add(jnsn);
					}
				}
			}
			return jnsm;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x000387AC File Offset: 0x000369AC
		internal JNSM b(Graphics A_1, GridEXRow A_2, JanusRow A_3, GridEXFormatStyle A_4, int A_5, int A_6)
		{
			int x = 0;
			int[] array = new int[this.a];
			Font font = this.GridEX.Font;
			int num = 0;
			num = this.GridEX.ah().Height;
			LayoutItemType type = LayoutItemType.Cell;
			JNSM jnsm = new JNSM(LayoutRowType.DataRow, this);
			if (A_2 != null && A_2.a() != null && A_2.a() is JNSCZ)
			{
				jnsm.a = LayoutRowType.EmptyRow;
			}
			if (this.g == -1)
			{
				GridEXFormatStyle gridEXFormatStyle = A_4.a(A_2.RowStyle);
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.a());
				Font font2 = gridEXFormatStyle2.a(font);
				int num2 = JNSDI.a(font2.GetHeight(A_1)) + 2;
				for (int i = 0; i < this.a; i++)
				{
					array[i] = num2;
					foreach (object obj in this.a)
					{
						GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
						if (gridEXColumnSet.Visible)
						{
							for (int j = 0; j < gridEXColumnSet.ColumnCount; j++)
							{
								GridEXColumn gridEXColumn = gridEXColumnSet[i, j];
								if (gridEXColumn != null && gridEXColumn.Visible && gridEXColumn.b() == i && gridEXColumn.k == j)
								{
									int num3 = num2;
									if (gridEXColumn.ColumnType == ColumnType.BoundImage)
									{
										if (A_2.Cells[gridEXColumn.Index].ImageSize.IsEmpty)
										{
											if (gridEXColumn.BoundImageSize != Size.Empty)
											{
												num3 = gridEXColumn.BoundImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
											}
											else
											{
												Image image = A_2.Cells[gridEXColumn.Index].Value as Image;
												if (image != null)
												{
													num3 = image.Size.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
												}
											}
										}
										else
										{
											num3 = A_2.Cells[gridEXColumn.Index].ImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
										}
									}
									else if (gridEXColumn.ColumnType == ColumnType.Link || gridEXColumn.ColumnType == ColumnType.Text || gridEXColumn.ColumnType == ColumnType.ImageAndText)
									{
										GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(gridEXColumn.CellStyle);
										GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(A_2.Cells[gridEXColumn.Index].a());
										GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle4.a(A_2.Cells[gridEXColumn.Index].FormatStyle);
										Font font3 = gridEXFormatStyle5.a(font);
										if (font3 != font2 || gridEXColumn.WordWrap)
										{
											JNSCC jnscc = gridEXColumn.a(gridEXFormatStyle5, !this.GridEX.UseCompatibleTextRendering);
											num3 = JNSDI.a(A_1, font3, A_2.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines);
											jnscc.c();
										}
										if (gridEXColumn.ColumnType == ColumnType.ImageAndText && num3 < num)
										{
											num3 = num;
										}
										num3 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
										if (gridEXFormatStyle5.ImageVerticalAlignment == ImageVerticalAlignment.TopOfText || gridEXFormatStyle5.ImageVerticalAlignment == ImageVerticalAlignment.BottomOfText)
										{
											Image image2 = A_2.Cells[gridEXColumn.Index].a(this.GridEX.ag());
											if (image2 != null)
											{
												num3 += image2.Height + 4;
											}
										}
										if (gridEXFormatStyle5 != gridEXFormatStyle4)
										{
											gridEXFormatStyle5.d();
										}
										if (gridEXFormatStyle4 != gridEXFormatStyle3)
										{
											gridEXFormatStyle4.d();
										}
										if (gridEXFormatStyle3 != gridEXFormatStyle2)
										{
											gridEXFormatStyle3.d();
										}
									}
									else if (gridEXColumn.ColumnType == ColumnType.ImageAndText)
									{
										num3 = num + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									}
									else if (gridEXColumn.ColumnType == ColumnType.CheckBox)
									{
										num3 = 14 + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									}
									if (gridEXColumn.m > 1)
									{
										int num4 = 0;
										for (int k = gridEXColumn.j; k < gridEXColumn.j + gridEXColumn.m - 1; k++)
										{
											num4 += array[k];
										}
										num3 -= num4;
									}
									if (num3 > array[i])
									{
										array[i] = num3;
									}
								}
							}
						}
					}
					if (array[i] < num + 2)
					{
						array[i] = num + 2;
					}
					array[i] += 2;
					if (this.a() == GridLines.Horizontal || this.a() == GridLines.Both)
					{
						array[i]++;
					}
					jnsm.a += array[i];
					if (gridEXFormatStyle2 != gridEXFormatStyle)
					{
						gridEXFormatStyle2.d();
					}
					if (gridEXFormatStyle != A_4)
					{
						gridEXFormatStyle.d();
					}
				}
			}
			else
			{
				for (int l = 0; l < this.a; l++)
				{
					array[l] = this.g;
				}
				jnsm.a = this.a * this.g;
			}
			int num5 = 0;
			if (jnsm.a == LayoutRowType.EmptyRow)
			{
				num5 = this.b(true);
				if (this.e())
				{
					num5 += this.RowHeaderWidth;
					JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num5, jnsm.a));
					jnsn.b = (BorderFlags.Left | BorderFlags.Right | BorderFlags.Bottom | BorderFlags.ConnectorTop);
					jnsn.e = true;
					jnsn.e = (A_6 == 0);
					jnsm.a.Add(jnsn);
					jnsm.b += num5;
					num5 = 0;
				}
			}
			else
			{
				this.a(jnsm, A_2.a());
				if (A_6 != 0)
				{
					foreach (object obj2 in jnsm.a)
					{
						JNSN jnsn2 = (JNSN)obj2;
						jnsn2.e = false;
					}
				}
			}
			int count = jnsm.a.Count;
			x = jnsm.b;
			int num6 = jnsm.b;
			GridEXColumnSet[] array2 = new GridEXColumnSet[this.a.Count];
			for (int m = 0; m < this.a.Count; m++)
			{
				GridEXColumnSet gridEXColumnSet2 = this.a[m];
				int num7 = gridEXColumnSet2.d;
				array2[num7] = gridEXColumnSet2;
			}
			for (int n = 0; n < this.a; n++)
			{
				int num8 = num5;
				jnsm.a = array[n];
				jnsm.b = num6;
				for (int num9 = 0; num9 < this.a.Count; num9++)
				{
					GridEXColumnSet gridEXColumnSet3 = array2[num9];
					if (gridEXColumnSet3.Visible)
					{
						for (int num10 = 0; num10 < gridEXColumnSet3.ColumnCount; num10++)
						{
							GridEXColumn gridEXColumn2 = gridEXColumnSet3[n, num10];
							if (gridEXColumn2 != null && gridEXColumn2.Visible && gridEXColumn2.j == n && gridEXColumn2.k == num10)
							{
								int width = gridEXColumn2.Width + num8;
								int num11 = 0;
								if (gridEXColumn2.m > 1)
								{
									for (int num12 = gridEXColumn2.j; num12 < gridEXColumn2.j + gridEXColumn2.m; num12++)
									{
										num11 += array[num12];
									}
								}
								else
								{
									num11 = array[n];
								}
								Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, num11);
								JNSN jnsn = new JNSN(type, jnsm, gridEXColumn2, rect);
								jnsn.a(gridEXColumn2);
								if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
								{
									jnsn.a = BorderFlags.Right;
								}
								if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
								{
									jnsn.a |= BorderFlags.Bottom;
								}
								jnsm.b += jnsn.a.Width;
								if (num8 != 0)
								{
									jnsn.b += num8;
									num8 = 0;
								}
								jnsm.a.Add(jnsn);
								jnsn.e = (gridEXColumnSet3.d >= A_6);
							}
							else if (gridEXColumn2 == null || !gridEXColumn2.Visible)
							{
								int width2 = gridEXColumnSet3.GetColumnWidth(num10) + num8;
								int height = jnsm.a;
								Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width2, height);
								JNSN jnsn = new JNSN(LayoutItemType.EmptyCell, jnsm, gridEXColumn2, rect2);
								if (this.a() == GridLines.Both || this.a() == GridLines.Vertical || this.a() == GridLines.RowOutline)
								{
									jnsn.a = BorderFlags.Right;
								}
								if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal || this.a() == GridLines.RowOutline)
								{
									jnsn.a |= BorderFlags.Bottom;
								}
								jnsm.b += jnsn.a.Width;
								if (num8 != 0)
								{
									jnsn.b += num8;
									num8 = 0;
								}
								jnsm.a.Add(jnsn);
								jnsn.e = (gridEXColumnSet3.d >= A_6);
							}
							else if (gridEXColumn2.j != n)
							{
								jnsm.b += gridEXColumnSet3.GetColumnWidth(num10) + num8;
								num8 = 0;
							}
						}
					}
				}
				jnsm.c += jnsm.a;
			}
			jnsm.c -= jnsm.a;
			jnsm.d = jnsm.b - 1;
			if (A_2.PreviewRowVisible)
			{
				string text = A_2.PreviewRowText;
				if (!JNSDI.b(text))
				{
					text = JNSDI.a(text);
				}
				if (text.Length > 0)
				{
					GridEXFormatStyle gridEXFormatStyle6 = A_4.a(A_2.RowStyle);
					GridEXFormatStyle gridEXFormatStyle7 = gridEXFormatStyle6.a(A_2.a());
					GridEXFormatStyle gridEXFormatStyle8 = gridEXFormatStyle7.a(this.GridEX.PreviewRowFormatStyle);
					if (this.k != null)
					{
						GridEXFormatStyle gridEXFormatStyle9 = gridEXFormatStyle8.a(this.k);
						gridEXFormatStyle8.d();
						gridEXFormatStyle8 = gridEXFormatStyle9;
					}
					jnsm.c += jnsm.a;
					int num13 = this.a();
					if (num13 > A_5)
					{
						num13 = A_5;
					}
					int num14 = this.b + 2;
					if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
					{
						num14++;
					}
					num13 -= num14;
					SizeF sizeF = new SizeF(0f, 0f);
					JNSN jnsn = new JNSN(LayoutItemType.PreviewRow, jnsm, null);
					JNSCC jnscc2 = jnsn.a(A_4, !this.GridEX.UseCompatibleTextRendering);
					jnscc2.b(true);
					sizeF = jnscc2.a(A_1, text, gridEXFormatStyle8.a(font), num13);
					num13 += num14;
					int num15 = (int)gridEXFormatStyle8.a(font).GetHeight(A_1);
					jnsm.a = (int)sizeF.Height;
					if (jnsm.a > num15 * this.c)
					{
						jnsm.a = num15 * this.c;
					}
					jnsm.a += 6;
					Rectangle rect3 = new Rectangle(x, jnsm.c, num13, jnsm.a);
					jnsn = new JNSN(LayoutItemType.PreviewRow, jnsm, null, rect3);
					if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
					{
						jnsn.a = BorderFlags.Right;
					}
					if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
					{
						jnsn.a |= BorderFlags.Bottom;
					}
					jnsm.b += jnsn.a.Width;
					jnsn.b = this.b;
					jnsn.c = 2;
					jnsn.d = 2;
					jnsn.e = 2;
					jnsn.e = (A_6 == 0);
					jnsm.a.Add(jnsn);
					for (int num16 = 0; num16 < count; num16++)
					{
						JNSN jnsn3 = (JNSN)jnsm.a[num16];
						jnsn3.a.Height = jnsn3.a.Height + jnsm.a;
					}
					foreach (object obj3 in jnsm.a)
					{
						JNSN jnsn4 = (JNSN)obj3;
						if (jnsn4.a == LayoutItemType.Cell && jnsn4.a.Bottom == jnsm.c && this.a == CellLayoutMode.UseColumns && (jnsn4.a & BorderFlags.Bottom) != BorderFlags.None)
						{
							jnsn4.a ^= BorderFlags.Bottom;
						}
					}
					if (gridEXFormatStyle8 != gridEXFormatStyle7)
					{
						gridEXFormatStyle8.d();
					}
					if (gridEXFormatStyle7 != gridEXFormatStyle6)
					{
						gridEXFormatStyle7.d();
					}
					if (gridEXFormatStyle6 != A_4)
					{
						gridEXFormatStyle6.d();
					}
				}
			}
			jnsm.a = jnsm.c + jnsm.a;
			jnsm.b = x;
			jnsm.c = -1;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0003950C File Offset: 0x0003770C
		internal JNSM e(Graphics A_1, GridEXRow A_2, JanusRow A_3, GridEXFormatStyle A_4, int A_5)
		{
			int[] array = new int[this.a];
			Font font = this.GridEX.Font;
			int num = 0;
			num = this.GridEX.ah().Height;
			JNSM jnsm = new JNSM(LayoutRowType.GroupTotalRow, this);
			if (this.g == -1)
			{
				GridEXFormatStyle gridEXFormatStyle = A_4.a(A_2.Group.a());
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.RowStyle);
				Font font2 = gridEXFormatStyle2.a(font);
				int num2 = JNSDI.a(font2.GetHeight(A_1)) + 2;
				jnsm.a = 0;
				for (int i = 0; i < this.a; i++)
				{
					array[i] = num2;
					foreach (object obj in this.a)
					{
						GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
						if (gridEXColumnSet.Visible)
						{
							for (int j = 0; j < gridEXColumnSet.ColumnCount; j++)
							{
								GridEXColumn gridEXColumn = gridEXColumnSet[i, j];
								if (gridEXColumn != null && gridEXColumn.Visible && gridEXColumn.b() == i && gridEXColumn.k == j)
								{
									int num3 = num2;
									GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_2.Cells[gridEXColumn.Index].FormatStyle);
									Font font3 = gridEXFormatStyle3.a(font);
									if (font3 != font2)
									{
										num3 = (int)font3.GetHeight(A_1) + 2;
									}
									if (A_2.Cells[gridEXColumn.Index].c() && num3 < num)
									{
										num = (num3 = gridEXColumn.TopMargin + gridEXColumn.BottomMargin);
									}
									num3 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									if (gridEXFormatStyle3 != gridEXFormatStyle2)
									{
										gridEXFormatStyle3.d();
									}
									if (gridEXColumn.m > 1)
									{
										int num4 = 0;
										for (int k = gridEXColumn.j; k < gridEXColumn.j + gridEXColumn.m - 1; k++)
										{
											num4 += array[k];
										}
										num3 -= num4;
									}
									if (num3 > array[i])
									{
										array[i] = num3;
									}
								}
							}
						}
					}
					jnsm.a += array[i];
					if (gridEXFormatStyle2 != gridEXFormatStyle)
					{
						gridEXFormatStyle2.d();
					}
					if (gridEXFormatStyle != A_4)
					{
						gridEXFormatStyle.d();
					}
				}
			}
			else
			{
				for (int l = 0; l < this.a; l++)
				{
					array[l] = this.g;
				}
				jnsm.a = this.a * this.g;
			}
			this.a(jnsm, A_2.a().ParentRow, false, true);
			if (A_5 != 0)
			{
				foreach (object obj2 in jnsm.a)
				{
					JNSN jnsn = (JNSN)obj2;
					jnsn.e = false;
				}
			}
			int index = A_2.a().ParentRow.Group.Index;
			int num5 = this.Groups.Count - (index + 1);
			if (!this.a(this.Groups[this.Groups.Count - 1]) && num5 > 0)
			{
				num5--;
			}
			int num6 = num5 * this.d();
			if (this.e())
			{
				num6 += this.RowHeaderWidth;
			}
			if (this.g())
			{
				num6 += this.c();
			}
			int num7 = jnsm.b;
			int count = jnsm.a.Count;
			num7 = jnsm.b;
			int num8 = jnsm.b;
			GridEXColumnSet[] array2 = new GridEXColumnSet[this.a.Count];
			GridEXColumnSet gridEXColumnSet2 = null;
			for (int m = 0; m < this.a.Count; m++)
			{
				GridEXColumnSet gridEXColumnSet3 = this.a[m];
				int num9 = gridEXColumnSet3.d;
				array2[num9] = gridEXColumnSet3;
				if (gridEXColumnSet2 == null || gridEXColumnSet2.d < num9)
				{
					gridEXColumnSet2 = gridEXColumnSet3;
				}
			}
			for (int n = 0; n < this.a; n++)
			{
				int num10 = num6;
				jnsm.a = array[n];
				jnsm.b = num8;
				for (int num11 = 0; num11 < this.a.Count; num11++)
				{
					GridEXColumnSet gridEXColumnSet4 = array2[num11];
					if (gridEXColumnSet4.Visible)
					{
						for (int num12 = 0; num12 < gridEXColumnSet4.ColumnCount; num12++)
						{
							GridEXColumn gridEXColumn2 = gridEXColumnSet4[n, num12];
							if (gridEXColumn2 != null && gridEXColumn2.Visible && gridEXColumn2.j == n && gridEXColumn2.k == num12)
							{
								int width = gridEXColumn2.Width + num10;
								int num13 = 0;
								if (gridEXColumn2.m > 1)
								{
									for (int num14 = gridEXColumn2.j; num14 < gridEXColumn2.j + gridEXColumn2.m; num14++)
									{
										num13 += array[num14];
									}
								}
								else
								{
									num13 = array[n];
								}
								Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, num13);
								JNSN jnsn2 = new JNSN(LayoutItemType.GroupTotalCell, jnsm, gridEXColumn2, rect);
								jnsn2.a(gridEXColumn2);
								if ((gridEXColumnSet4 == gridEXColumnSet2 && gridEXColumn2.k + gridEXColumn2.l == gridEXColumnSet4.ColumnCount && this.a() == GridLines.Both) || this.a() == GridLines.Vertical)
								{
									jnsn2.a = BorderFlags.Right;
								}
								if (gridEXColumn2.ColumnSetRow + gridEXColumn2.m == this.a && (this.a() == GridLines.Both || this.a() == GridLines.Horizontal))
								{
									jnsn2.a |= BorderFlags.Bottom;
								}
								jnsm.b += jnsn2.a.Width;
								if (num10 != 0)
								{
									jnsn2.b += num10;
									num10 = 0;
								}
								jnsn2.e = (gridEXColumnSet4.Position >= A_5);
								jnsm.a.Add(jnsn2);
							}
							else if (gridEXColumn2 == null || !gridEXColumn2.Visible)
							{
								int width2 = gridEXColumnSet4.GetColumnWidth(num12) + num10;
								int height = jnsm.a;
								Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width2, height);
								JNSN jnsn2 = new JNSN(LayoutItemType.EmptyCell, jnsm, gridEXColumn2, rect2);
								jnsm.b += jnsn2.a.Width;
								if (num10 != 0)
								{
									jnsn2.b += num10;
									num10 = 0;
								}
								jnsn2.e = (gridEXColumnSet4.Position >= A_5);
								jnsm.a.Add(jnsn2);
							}
							else
							{
								if (gridEXColumn2.ColumnSetRow != n)
								{
									jnsm.b += gridEXColumnSet4.GetColumnWidth(num12) + num10;
								}
								num10 = 0;
							}
						}
					}
				}
				jnsm.c += jnsm.a;
			}
			jnsm.a = jnsm.c;
			jnsm.b = num7;
			jnsm.d = 0;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00039C6C File Offset: 0x00037E6C
		internal JNSM f(Graphics A_1, GridEXRow A_2, JanusRow A_3, GridEXFormatStyle A_4, int A_5)
		{
			if (this.a == CellLayoutMode.UseColumnSets)
			{
				return this.e(A_1, A_2, A_3, A_4, A_5);
			}
			Font font = this.GridEX.Font;
			int num = 0;
			num = this.GridEX.ah().Height;
			LayoutItemType type = LayoutItemType.GroupTotalCell;
			JNSM jnsm = new JNSM(LayoutRowType.GroupTotalRow, this);
			if (this.g == -1)
			{
				GridEXFormatStyle gridEXFormatStyle = A_4.a(A_2.RowStyle);
				Font font2 = gridEXFormatStyle.a(font);
				int num2 = (int)font2.GetHeight(A_1) + 2;
				jnsm.a = 0;
				foreach (object obj in this.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (gridEXColumn.Visible)
					{
						int num3 = num2;
						GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.Cells[gridEXColumn.Index].FormatStyle);
						Font font3 = gridEXFormatStyle2.a(font);
						if (font3 != font2)
						{
							num3 = (int)font3.GetHeight(A_1) + 2;
						}
						if (A_2.Cells[gridEXColumn.Index].c() && num3 < num)
						{
							num = (num3 = gridEXColumn.TopMargin + gridEXColumn.BottomMargin);
						}
						num3 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
						if (gridEXFormatStyle2 != gridEXFormatStyle)
						{
							gridEXFormatStyle2.d();
						}
						if (jnsm.a < num3)
						{
							jnsm.a = num3;
						}
					}
				}
				if (jnsm.a < num + 2)
				{
					jnsm.a = num + 2;
				}
				jnsm.a += 2;
				if (gridEXFormatStyle != A_4)
				{
					gridEXFormatStyle.d();
				}
			}
			else
			{
				jnsm.a = this.g;
			}
			this.a(jnsm, A_2.a().ParentRow, false, true);
			if (A_5 != 0)
			{
				foreach (object obj2 in jnsm.a)
				{
					JNSN jnsn = (JNSN)obj2;
					jnsn.e = false;
				}
			}
			int index = A_2.a().ParentRow.Group.Index;
			int num4 = this.Groups.Count - (index + 1);
			if (!this.a(this.Groups[this.Groups.Count - 1]) && num4 > 0)
			{
				num4--;
			}
			int num5 = num4 * this.d();
			if (this.e())
			{
				num5 += this.RowHeaderWidth;
			}
			if (this.g() && this.HierarchicalMode == HierarchicalMode.UseChildTables)
			{
				num5 += this.c();
			}
			int num6 = jnsm.b;
			int count = jnsm.a.Count;
			num6 = jnsm.b;
			JNSN[] array = new JNSN[this.Columns.Count];
			for (int i = 0; i < this.Columns.Count; i++)
			{
				GridEXColumn gridEXColumn2 = this.Columns[i];
				int num7 = gridEXColumn2.b;
				array[num7] = new JNSN(LayoutItemType.ColumnHeader, jnsm, gridEXColumn2);
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].a.Visible)
				{
					int width = array[j].a.Width + num5;
					Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, jnsm.a);
					JNSN jnsn2 = new JNSN(type, jnsm, array[j].a, rect);
					if (jnsn2.a.b < A_5)
					{
						jnsn2.e = false;
					}
					if ((j == array.Length - 1 && this.a() == GridLines.Both) || this.a() == GridLines.Vertical)
					{
						jnsn2.a = BorderFlags.Right;
					}
					jnsn2.a |= BorderFlags.Bottom;
					jnsn2.a(array[j].a);
					if (num5 != 0)
					{
						jnsn2.b += num5;
						num5 = 0;
					}
					jnsm.b += jnsn2.a.Width;
					jnsm.a.Add(jnsn2);
				}
			}
			jnsm.d = jnsm.b - 1;
			jnsm.a = jnsm.c + jnsm.a;
			jnsm.b = num6;
			jnsm.c = -1;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0003A0FC File Offset: 0x000382FC
		internal void a(Graphics A_1, GridEXRow A_2, JanusRow A_3, GridEXFormatStyle A_4, int A_5, JNSM A_6, JNSN A_7)
		{
			if (this.a == CellLayoutMode.UseColumnSets)
			{
				return;
			}
			Font font = this.GridEX.Font;
			int height = this.GridEX.ah().Height;
			LayoutItemType type = LayoutItemType.GroupHeaderCell;
			if (this.g == -1)
			{
				GridEXFormatStyle gridEXFormatStyle = A_4.a(A_2.RowStyle);
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.a());
				Font font2 = gridEXFormatStyle2.a(font);
				int num = JNSDI.a(font2.GetHeight(A_1)) + 2;
				foreach (object obj in this.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (gridEXColumn.Visible)
					{
						int num2 = num;
						GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2;
						GridEXGroupHeaderTotal gridEXGroupHeaderTotal = A_2.Cells[gridEXColumn.Index].c as GridEXGroupHeaderTotal;
						if (gridEXGroupHeaderTotal != null)
						{
							gridEXFormatStyle3 = gridEXFormatStyle2.a(gridEXGroupHeaderTotal.FormatStyle);
						}
						GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(A_2.Cells[gridEXColumn.Index].FormatStyle);
						Font font3 = gridEXFormatStyle4.a(font);
						if (font3 != font2)
						{
							JNSCC jnscc = gridEXColumn.a(gridEXFormatStyle4, !this.GridEX.UseCompatibleTextRendering);
							if (gridEXColumn.WordWrap)
							{
								num2 = JNSDI.a(A_1, font3, A_2.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines);
								jnscc.b(false);
								num2 = JNSDI.a(A_1, font3, A_2.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines);
							}
							else
							{
								num2 = JNSDI.a(A_1, font3, A_2.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, 1, 1);
							}
							num2++;
						}
						num2 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
						if (gridEXFormatStyle4 != gridEXFormatStyle3)
						{
							gridEXFormatStyle4.d();
						}
						if (gridEXFormatStyle3 != gridEXFormatStyle2)
						{
							gridEXFormatStyle3.d();
						}
						if (A_6.a < num2)
						{
							A_6.a = num2;
						}
						if (A_6.a < num2)
						{
							A_6.a = num2;
						}
					}
				}
				if (gridEXFormatStyle2 != gridEXFormatStyle)
				{
					gridEXFormatStyle2.d();
				}
				if (gridEXFormatStyle != A_4)
				{
					gridEXFormatStyle.d();
				}
			}
			if (A_7.a.Height < A_6.a)
			{
				foreach (object obj2 in A_6.a)
				{
					JNSN jnsn = (JNSN)obj2;
					jnsn.a.Height = A_6.a;
				}
				if (A_7.a != null)
				{
					foreach (JNSN jnsn2 in A_7.a)
					{
						jnsn2.a.Height = A_6.a;
					}
				}
			}
			int count = A_6.a.Count;
			int num3 = A_6.b;
			JNSN[] array2 = new JNSN[this.Columns.Count];
			for (int j = 0; j < this.Columns.Count; j++)
			{
				GridEXColumn gridEXColumn2 = this.Columns[j];
				int num4 = gridEXColumn2.b;
				array2[num4] = new JNSN(LayoutItemType.ColumnHeader, A_6, gridEXColumn2);
			}
			A_6.b = this.b(true);
			if (this.e())
			{
				A_6.b += this.RowHeaderWidth;
			}
			bool flag = true;
			for (int k = 0; k < array2.Length; k++)
			{
				if (array2[k].a.Visible)
				{
					int width = array2[k].a.Width;
					Rectangle rect = new Rectangle(A_6.b, A_6.c, width, A_6.a);
					JNSN jnsn3 = new JNSN(type, A_6, array2[k].a, rect);
					if (jnsn3.a.b < A_5)
					{
						jnsn3.e = false;
					}
					jnsn3.a(array2[k].a);
					A_6.b += jnsn3.a.Width;
					A_6.a.Add(jnsn3);
					if (flag)
					{
						flag = false;
						jnsn3.f = false;
					}
				}
			}
			A_6.d = A_6.b - 1;
			A_6.a = A_6.c + A_6.a;
			A_6.a(new Point(0, 0));
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0003A61C File Offset: 0x0003881C
		internal JNSM g(Graphics A_1, GridEXRow A_2, JanusRow A_3, GridEXFormatStyle A_4, int A_5)
		{
			bool flag = false;
			foreach (object obj in ((IEnumerable)A_2.Cells))
			{
				GridEXCell gridEXCell = (GridEXCell)obj;
				if (gridEXCell.Text.Length != 0)
				{
					flag = true;
					break;
				}
			}
			JNSM jnsm = new JNSM(LayoutRowType.GroupHeaderRow, this);
			if (this.g == -1)
			{
				int height = this.GridEX.ah().Height;
				if (A_2.GroupImage != null)
				{
					height = A_2.GroupImage.Size.Height;
				}
				GridEXFormatStyle gridEXFormatStyle = A_4.a(A_2.Group.a());
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.RowStyle);
				GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_2.a());
				jnsm.a = (int)gridEXFormatStyle3.a(this.GridEX.Font).GetHeight(A_1) + 6;
				if (jnsm.a < height + 4)
				{
					jnsm.a = height + 4;
				}
				if (jnsm.a < 14)
				{
					jnsm.a = 14;
				}
				if (gridEXFormatStyle3 != gridEXFormatStyle2)
				{
					gridEXFormatStyle3.d();
				}
				if (gridEXFormatStyle2 != gridEXFormatStyle)
				{
					gridEXFormatStyle2.d();
				}
				if (gridEXFormatStyle != A_4)
				{
					gridEXFormatStyle.d();
				}
			}
			else
			{
				jnsm.a = this.g;
			}
			if (this.GridEX != null && this.GridEX.GroupRowVisualStyle == GroupRowVisualStyle.Outlook2003)
			{
				jnsm.a = (int)((float)jnsm.a * 1.618f) + 1;
			}
			this.a(jnsm, A_2.a());
			foreach (object obj2 in jnsm.a)
			{
				JNSN jnsn = (JNSN)obj2;
				jnsn.e = (A_5 == 0);
			}
			int num = this.b(true) + this.a();
			if (this.e())
			{
				num += this.RowHeaderWidth;
			}
			num -= jnsm.b;
			Rectangle rect = new Rectangle(jnsm.b, jnsm.c, num, jnsm.a);
			JNSN jnsn2 = new JNSN(LayoutItemType.GroupHeaderRow, jnsm, A_2.Group.Column, rect);
			jnsn2.e = (A_5 == 0);
			if (this.u())
			{
				JNSN jnsn3 = new JNSN(LayoutItemType.RowSelector, jnsm, null);
				jnsn3.a = new Rectangle(jnsm.b + 2, jnsm.c, 16, jnsm.a);
				jnsn2.a = new JNSN[]
				{
					jnsn3
				};
				jnsn2.b += 18;
				jnsn3.e = (A_5 == 0);
			}
			if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
			{
				jnsn2.a = BorderFlags.Right;
			}
			if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
			{
				jnsn2.a |= BorderFlags.Bottom;
			}
			int num2;
			if (jnsm.a.Count == 0)
			{
				num2 = 0;
			}
			else
			{
				num2 = ((JNSN)jnsm.a[jnsm.a.Count - 1]).a.Left - 1;
			}
			jnsm.b += this.b(true);
			jnsm.a.Add(jnsn2);
			if (flag)
			{
				this.a(A_1, A_2, A_3, A_4, A_5, jnsm, jnsn2);
			}
			jnsm.a = jnsm.c + jnsm.a;
			jnsm.d = jnsm.b - 1;
			jnsm.c = -1;
			jnsm.b = num2;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0003A9D0 File Offset: 0x00038BD0
		internal bool g()
		{
			return this.ChildTables != null && this.GridEX != null && (this.HierarchicalMode == HierarchicalMode.SelfReferencing || (this.ChildTables.Count != 0 && this.GridEX.Hierarchical));
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0003AA09 File Offset: 0x00038C09
		internal bool h()
		{
			return this.ChildTables != null && this.ChildTables.Count != 0;
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x0003AA26 File Offset: 0x00038C26
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x0003AA2E File Offset: 0x00038C2E
		[Description("Indicates the color used to draw grid lines in the cells that belongs to the table.")]
		public Color GridLineColor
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
					this.d();
				}
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0003AA4B File Offset: 0x00038C4B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGridLineColor()
		{
			this.GridLineColor = Color.Empty;
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0003AA58 File Offset: 0x00038C58
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGridLineColor()
		{
			return !this.a.Equals(Color.Empty);
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0003AA78 File Offset: 0x00038C78
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x0003AA80 File Offset: 0x00038C80
		[DefaultValue(GridLines.Default)]
		[Description("Indicates how lines between cells will be drawn.")]
		public GridLines GridLines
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
					this.d();
				}
			}
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0003AA98 File Offset: 0x00038C98
		internal GridLines a()
		{
			if (this.a != GridLines.Default)
			{
				return this.a;
			}
			GridEX gridEX = this.GridEX;
			if (gridEX != null)
			{
				return gridEX.ba();
			}
			return GridLines.Both;
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0003AAC6 File Offset: 0x00038CC6
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x0003AACE File Offset: 0x00038CCE
		[DefaultValue(GridLineStyle.Default)]
		[Description("Specifies the style of the grid lines.")]
		public GridLineStyle GridLineStyle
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
					this.d();
				}
			}
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0003AAE6 File Offset: 0x00038CE6
		private Color a()
		{
			if (!this.a.Equals(Color.Empty))
			{
				return this.a;
			}
			if (this.GridEX != null)
			{
				return this.GridEX.aZ();
			}
			return SystemColors.ControlDark;
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0003AB28 File Offset: 0x00038D28
		internal Pen a()
		{
			if (this.a == null)
			{
				GridLineStyle gridLineStyle = this.a;
				if (gridLineStyle == GridLineStyle.Default && this.GridEX != null)
				{
					gridLineStyle = this.GridEX.GridLineStyle;
				}
				if (gridLineStyle == GridLineStyle.Solid)
				{
					this.a = new Pen(this.a(), 1f);
				}
				else if (this.GridEX != null)
				{
					GridEXFormatStyle gridEXFormatStyle = this.GridEX.e(this);
					this.a = JNSDI.a(this.a(), gridEXFormatStyle.i());
				}
				else
				{
					this.a = JNSDI.a(this.a(), SystemColors.Window);
				}
			}
			return this.a;
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0003ABC4 File Offset: 0x00038DC4
		internal void f()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.ChildTables != null)
			{
				foreach (object obj in this.ChildTables)
				{
					GridEXTable gridEXTable = (GridEXTable)obj;
					gridEXTable.f();
				}
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x0003AC40 File Offset: 0x00038E40
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x0003AC48 File Offset: 0x00038E48
		[Description("The key used to identify an object in a collection.")]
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

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0003AC51 File Offset: 0x00038E51
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x0003AC5E File Offset: 0x00038E5E
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Indicates whether the user can add rows.")]
		public InheritableBoolean AllowAddNew
		{
			get
			{
				return JNSDA.a(base.BaseAllowAddNew);
			}
			set
			{
				base.BaseAllowAddNew = JNSDA.a(value);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0003AC6C File Offset: 0x00038E6C
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x0003AC79 File Offset: 0x00038E79
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Determines whether the user can group rows in the table using columns from its child tables.")]
		public InheritableBoolean AllowChildTableGroups
		{
			get
			{
				return JNSDA.a(base.BaseAllowChildTableGroups);
			}
			set
			{
				base.BaseAllowChildTableGroups = JNSDA.a(value);
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0003AC88 File Offset: 0x00038E88
		internal bool i()
		{
			switch (this.AllowAddNew)
			{
			case InheritableBoolean.True:
				return true;
			case InheritableBoolean.False:
				return false;
			default:
				return this.GridEX != null && this.GridEX.aT();
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x0003ACC7 File Offset: 0x00038EC7
		// (set) Token: 0x0600067B RID: 1659 RVA: 0x0003ACD0 File Offset: 0x00038ED0
		[Description("Indicates whether the user can edit rows.")]
		[DefaultValue(InheritableBoolean.Default)]
		public InheritableBoolean AllowEdit
		{
			get
			{
				return this.d;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.d != value)
				{
					if (this.GridEX != null)
					{
						bool flag = false;
						if (value == InheritableBoolean.False)
						{
							flag = true;
						}
						else if (value == InheritableBoolean.Default && this.GridEX.aW())
						{
							flag = true;
						}
						if (flag && !this.GridEX.UpdateData())
						{
							throw new InvalidOperationException();
						}
					}
					this.d = value;
				}
			}
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0003AD44 File Offset: 0x00038F44
		internal bool j()
		{
			switch (this.d)
			{
			case InheritableBoolean.True:
				return true;
			case InheritableBoolean.False:
				return false;
			default:
				return this.GridEX == null || this.GridEX.aW();
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0003AD83 File Offset: 0x00038F83
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x0003AD8B File Offset: 0x00038F8B
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Indicates whether the user can delete rows.")]
		public InheritableBoolean AllowDelete
		{
			get
			{
				return this.e;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.e = value;
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0003ADB4 File Offset: 0x00038FB4
		internal bool k()
		{
			switch (this.e)
			{
			case InheritableBoolean.True:
				return true;
			case InheritableBoolean.False:
				return false;
			default:
				return this.GridEX != null && this.GridEX.aV();
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0003ADF3 File Offset: 0x00038FF3
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x0003AE00 File Offset: 0x00039000
		[DefaultValue(NewRowPosition.Default)]
		[Description("Indicates whether the new row should appear as the last row or in top rows.")]
		public NewRowPosition NewRowPosition
		{
			get
			{
				return JNSDA.a(base.BaseNewRowPosition);
			}
			set
			{
				base.BaseNewRowPosition = JNSDA.a(value);
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0003AE0E File Offset: 0x0003900E
		internal NewRowPosition a()
		{
			if (this.NewRowPosition != NewRowPosition.Default)
			{
				return this.NewRowPosition;
			}
			if (this.GridEX != null)
			{
				return this.GridEX.bb();
			}
			return NewRowPosition.TopRow;
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0003AE34 File Offset: 0x00039034
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x0003AE3C File Offset: 0x0003903C
		[Description("Indicates whether column headers should be drawn again when the previous record is from another table.")]
		[DefaultValue(InheritableBoolean.Default)]
		public InheritableBoolean RepeatHeaders
		{
			get
			{
				return this.f;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.f)
				{
					this.f = value;
					this.d();
				}
			}
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0003AE71 File Offset: 0x00039071
		internal bool l()
		{
			if (this.f == InheritableBoolean.Default)
			{
				if (this.GridEX != null)
				{
					return this.GridEX.bc();
				}
			}
			else if (this.f == InheritableBoolean.False)
			{
				return false;
			}
			return true;
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0003AE9B File Offset: 0x0003909B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXFormatConditionCollection FormatConditions
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0003AEA3 File Offset: 0x000390A3
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x0003AEB0 File Offset: 0x000390B0
		[Description("Determines when group total rows should be shown.")]
		[DefaultValue(GroupTotals.Default)]
		public GroupTotals GroupTotals
		{
			get
			{
				return JNSDA.a(base.BaseGroupTotalRows);
			}
			set
			{
				base.BaseGroupTotalRows = JNSDA.a(value);
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0003AEC0 File Offset: 0x000390C0
		internal void g()
		{
			GridEX gridEX = this.GridEX;
			if (gridEX != null)
			{
				gridEX.l(this);
			}
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0003AEE0 File Offset: 0x000390E0
		internal void h()
		{
			GridEX gridEX = this.GridEX;
			if (gridEX != null)
			{
				gridEX.m(this);
			}
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0003AF00 File Offset: 0x00039100
		protected override void OnFieldRemoved(JanusFieldBase field)
		{
			GridEXColumn gridEXColumn = field as GridEXColumn;
			if (gridEXColumn != null && gridEXColumn.ColumnSet != null)
			{
				gridEXColumn.ColumnSet.Remove(gridEXColumn);
			}
			base.OnFieldRemoved(field);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0003AF34 File Offset: 0x00039134
		internal bool a(GridEXTable A_1)
		{
			GridEXTable gridEXTable = A_1;
			while (gridEXTable != null && gridEXTable != this)
			{
				gridEXTable = gridEXTable.ParentTable;
			}
			return gridEXTable == this;
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0003AF5A File Offset: 0x0003915A
		internal GridEXTable a(GridEXTable A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			if (A_1 == this)
			{
				return this;
			}
			while (A_1.ParentTable != null && A_1.ParentTable != this)
			{
				A_1 = A_1.ParentTable;
			}
			return A_1;
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x0003AF81 File Offset: 0x00039181
		[Browsable(false)]
		public int HierarchyLevel
		{
			get
			{
				if (this.a() || this.ParentTable == null)
				{
					return 0;
				}
				return this.ParentTable.HierarchyLevel + 1;
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0003AFA4 File Offset: 0x000391A4
		private void i()
		{
			GridEX gridEX = this.GridEX;
			if (gridEX != null)
			{
				gridEX.@as();
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x0003AFC1 File Offset: 0x000391C1
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x0003AFCE File Offset: 0x000391CE
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Indicates whether total rows should be displayed for the table.")]
		public InheritableBoolean TotalRow
		{
			get
			{
				return JNSDA.a(base.BaseTotalRow);
			}
			set
			{
				base.BaseTotalRow = JNSDA.a(value);
			}
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0003AFDC File Offset: 0x000391DC
		internal int e()
		{
			int num = 0;
			foreach (object obj in this.ChildTables)
			{
				GridEXTable gridEXTable = (GridEXTable)obj;
				num += gridEXTable.e();
			}
			num += this.ChildTables.Count;
			return num;
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0003B048 File Offset: 0x00039248
		internal int a(Graphics A_1, GridEXFormatStyle A_2, bool A_3)
		{
			if (this.a == CellLayoutMode.UseColumns)
			{
				if (!A_3 && !this.d() && !this.p())
				{
					return 0;
				}
				int num = JNSDI.a(A_2.a(this.GridEX.Font).GetHeight(A_1)) * this.d + 2;
				if (num < this.GridEX.ah().Height + 2)
				{
					num = this.GridEX.ah().Height + 2;
				}
				if (this.d())
				{
					foreach (object obj in this.Columns)
					{
						GridEXColumn gridEXColumn = (GridEXColumn)obj;
						if (gridEXColumn.HeaderStyle != null)
						{
							GridEXFormatStyle gridEXFormatStyle = A_2.a(gridEXColumn.HeaderStyle);
							int num2 = JNSDI.a(gridEXFormatStyle.a(this.GridEX.Font).GetHeight(A_1)) * this.d + 5;
							if (num2 > num)
							{
								num = num2;
							}
							gridEXFormatStyle.d();
						}
					}
				}
				num += 2;
				return num;
			}
			else
			{
				if (!this.d() && !this.b() && !this.p())
				{
					return 0;
				}
				JNSM jnsm = this.a(A_1, null, null, A_2, 0);
				return jnsm.a;
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0003B1A0 File Offset: 0x000393A0
		internal int a(Graphics A_1, GridEXFormatStyle A_2)
		{
			int num = JNSDI.a(A_2.a(this.GridEX.Font).GetHeight(A_1)) * this.d + 2;
			if (num < this.GridEX.ah().Height + 2)
			{
				num = this.GridEX.ah().Height + 2;
			}
			foreach (object obj in this.ColumnSets)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
				if (gridEXColumnSet.HeaderStyle != null)
				{
					GridEXFormatStyle gridEXFormatStyle = A_2.a(gridEXColumnSet.HeaderStyle);
					int num2 = JNSDI.a(gridEXFormatStyle.a(this.GridEX.Font).GetHeight(A_1)) * this.d + 5;
					if (num2 > num)
					{
						num = num2;
					}
					gridEXFormatStyle.d();
				}
			}
			num += 2;
			return num;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0003B29C File Offset: 0x0003949C
		internal int a(Graphics A_1)
		{
			if (!this.p())
			{
				return 0;
			}
			GridEXFormatStyle gridEXFormatStyle = this.GridEX.c(this);
			int num = JNSDI.a(gridEXFormatStyle.a(this.GridEX.Font).GetHeight(A_1)) + 5;
			if (num < this.GridEX.ah().Height + 2)
			{
				num = this.GridEX.ah().Height + 2;
			}
			return num + 2;
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0003B314 File Offset: 0x00039514
		internal void j()
		{
			foreach (object obj in this.ChildTables)
			{
				GridEXTable gridEXTable = (GridEXTable)obj;
				gridEXTable.j();
			}
			foreach (object obj2 in this.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj2;
				gridEXColumn.a(SortOrder.Unsorted);
			}
			foreach (object obj3 in this.SortKeys)
			{
				GridEXSortKey gridEXSortKey = (GridEXSortKey)obj3;
				gridEXSortKey.Column.a(gridEXSortKey.SortOrder);
			}
			foreach (object obj4 in this.Groups)
			{
				GridEXGroup gridEXGroup = (GridEXGroup)obj4;
				gridEXGroup.Column.a(gridEXGroup.SortOrder);
			}
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0003B474 File Offset: 0x00039674
		internal GridEXGroup a(GridEXColumn A_1)
		{
			foreach (object obj in this.Groups)
			{
				GridEXGroup gridEXGroup = (GridEXGroup)obj;
				if (gridEXGroup.Column == A_1)
				{
					return gridEXGroup;
				}
			}
			return null;
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x0003B4D8 File Offset: 0x000396D8
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x0003B4E0 File Offset: 0x000396E0
		[Description("Indicates the height of the rows that belong to the table.")]
		[DefaultValue(-1)]
		public int RowHeight
		{
			get
			{
				return this.g;
			}
			set
			{
				if (value <= 0 && value != -1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.g)
				{
					this.g = value;
					this.d();
				}
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0003B506 File Offset: 0x00039706
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the format condition that is applied in the group rows that belongs to the table.")]
		public GridEXFormatCondition GroupCondition
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x0003B50E File Offset: 0x0003970E
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x0003B525 File Offset: 0x00039725
		[DefaultValue(false)]
		[Description("Indicates whether the group condition should be used or not to format group rows.")]
		public bool UseGroupCondition
		{
			get
			{
				return this.b && this.a.Enabled;
			}
			set
			{
				if (value != this.b)
				{
					this.b = value;
					this.d();
				}
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x0003B53D File Offset: 0x0003973D
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x0003B545 File Offset: 0x00039745
		[Description("Specifies whether the count of rows that meet the criteria in the GroupCondition settings, will be displayed in group rows.")]
		[DefaultValue(false)]
		public bool ShowGroupConditionCount
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value != this.c)
				{
					this.c = value;
					this.d();
				}
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x0003B55D File Offset: 0x0003975D
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x0003B565 File Offset: 0x00039765
		[DefaultValue("")]
		[Localizable(true)]
		[Description("The text displayed in a group row when one or more rows in the group meet the criteria specified in the GroupCondition object's properties.")]
		public string GroupConditionCountTitle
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
					this.d();
				}
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0003B582 File Offset: 0x00039782
		// (set) Token: 0x060006A2 RID: 1698 RVA: 0x0003B590 File Offset: 0x00039790
		[TypeConverter(typeof(TableFilterConverter))]
		[Description("Represents the GridEXFilterCondition or GridEXStoredFilter applied to the rows that belongs to the table.")]
		[Editor(typeof(TableFilterConditionEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		public IFilterCondition FilterCondition
		{
			get
			{
				return (IFilterCondition)base.BaseFilterCondition;
			}
			set
			{
				IFilterCondition filterCondition = (IFilterCondition)value;
				if (filterCondition != base.BaseFilterCondition)
				{
					if (this.GridEX != null)
					{
						this.GridEX.FirstRow = 0;
					}
					base.BaseFilterCondition = filterCondition;
				}
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0003B5C8 File Offset: 0x000397C8
		[Browsable(false)]
		public GridEXFilterCondition FilterApplied
		{
			get
			{
				if (this.FilterCondition != null)
				{
					return this.FilterCondition.FilterCondition;
				}
				return null;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0003B5DF File Offset: 0x000397DF
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x0003B5E7 File Offset: 0x000397E7
		[DefaultValue(true)]
		[Description("Indicates whether parent rows should be filtered when applying a filter condition to the table.")]
		public bool FilterParentRows
		{
			get
			{
				return base.BaseFilterParentRows;
			}
			set
			{
				base.BaseFilterParentRows = value;
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0003B5F0 File Offset: 0x000397F0
		public void ApplyFilter(GridEXFilterCondition condition)
		{
			this.FilterCondition = condition;
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0003B5F9 File Offset: 0x000397F9
		public void RemoveFilter()
		{
			this.FilterCondition = null;
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0003B604 File Offset: 0x00039804
		internal void k()
		{
			this.FilterCondition = null;
			foreach (object obj in this.ChildTables)
			{
				GridEXTable gridEXTable = (GridEXTable)obj;
				gridEXTable.k();
			}
			foreach (object obj2 in this.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj2;
				gridEXColumn.ResetFilterRowComparison();
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0003B6B4 File Offset: 0x000398B4
		internal void a(int A_1)
		{
			if (this.a == CellLayoutMode.UseColumns)
			{
				this.b(A_1);
				return;
			}
			this.c(A_1);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0003B6D0 File Offset: 0x000398D0
		internal void a(GridEXColumn A_1, int A_2)
		{
			if (this.GridEX == null || this.a != CellLayoutMode.UseColumns)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			GridEXColumn[] array = new GridEXColumn[this.Columns.Count];
			GridEXColumn gridEXColumn = null;
			foreach (object obj in this.Columns)
			{
				GridEXColumn gridEXColumn2 = (GridEXColumn)obj;
				array[gridEXColumn2.b] = gridEXColumn2;
				if (gridEXColumn2.Visible)
				{
					if (gridEXColumn == null || gridEXColumn.b < gridEXColumn2.b)
					{
						gridEXColumn = gridEXColumn2;
					}
					num3 += gridEXColumn2.i;
				}
			}
			if (num3 == 0)
			{
				return;
			}
			int num4 = A_1.Position + 1;
			if (A_1 == gridEXColumn)
			{
				return;
			}
			for (int i = num4; i < array.Length; i++)
			{
				GridEXColumn gridEXColumn3 = array[i];
				if (gridEXColumn3.Visible && gridEXColumn3 != A_1)
				{
					num2 += array[i].i;
					if (gridEXColumn3.AllowSize)
					{
						num += 8;
					}
					else
					{
						num += gridEXColumn3.i;
					}
				}
			}
			if (A_2 > num2 + A_1.i - num)
			{
				A_2 = num2 + A_1.i - num;
			}
			int num5 = A_1.i - A_2;
			int num6 = 0;
			for (int j = num4; j < array.Length; j++)
			{
				GridEXColumn gridEXColumn4 = array[j];
				if (gridEXColumn4.Visible && gridEXColumn4.AllowSize && gridEXColumn4 != A_1)
				{
					int num7 = (int)((float)num5 * ((float)gridEXColumn4.i / (float)num2));
					if (gridEXColumn4.i + num7 >= 8)
					{
						gridEXColumn4.i += num7;
						num6 += num7;
					}
					else
					{
						num6 += 8 - gridEXColumn4.i;
						gridEXColumn4.i = 8;
					}
				}
			}
			while (num6 != num5)
			{
				int num8 = 0;
				for (int k = num4; k < array.Length; k++)
				{
					GridEXColumn gridEXColumn5 = array[k];
					if (num6 != num5 && gridEXColumn5.Visible && gridEXColumn5.AllowSize && gridEXColumn5 != A_1)
					{
						int num9 = 1;
						if (num5 < 0)
						{
							num9 = -1;
						}
						if (gridEXColumn5.i + num9 >= 8)
						{
							num8++;
							gridEXColumn5.i += num9;
							num6 += num9;
						}
					}
				}
				if (num8 == 0)
				{
					break;
				}
			}
			A_1.i = A_2;
			this.d();
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0003B918 File Offset: 0x00039B18
		private void b(int A_1)
		{
			this.d = false;
			int num = this.b(true);
			if (this.e())
			{
				num += this.RowHeaderWidth;
			}
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			foreach (object obj in this.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				if (gridEXColumn.Visible)
				{
					num5++;
					num4 += gridEXColumn.i;
					if (gridEXColumn.AllowSize)
					{
						num2 += 8;
						num3 += gridEXColumn.i;
					}
					else
					{
						num2 += gridEXColumn.i;
					}
				}
			}
			if (num4 == 0 || num4 + num == A_1)
			{
				return;
			}
			if (num5 == 1 && this.t() && this.a().Visible)
			{
				GridEXColumn a_ = this.a();
				if (this.SelfReferencingSettings.AutoSizeColumnOnExpand)
				{
					this.GridEX.a(a_, false);
					this.d = false;
					return;
				}
			}
			num2 += num;
			if (num2 >= A_1)
			{
				using (IEnumerator enumerator2 = this.Columns.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						GridEXColumn gridEXColumn2 = (GridEXColumn)obj2;
						if (gridEXColumn2.Visible && gridEXColumn2.AllowSize)
						{
							gridEXColumn2.i = 8;
						}
					}
					goto IL_2EF;
				}
			}
			num4 += num;
			int num6 = A_1 - num4;
			int num7 = 0;
			foreach (object obj3 in this.Columns)
			{
				GridEXColumn gridEXColumn3 = (GridEXColumn)obj3;
				if (gridEXColumn3.Visible && gridEXColumn3.AllowSize)
				{
					int num8 = (int)((float)num6 * ((float)gridEXColumn3.i / (float)num3));
					if (gridEXColumn3.i + num8 >= 8)
					{
						gridEXColumn3.i += num8;
						num7 += num8;
					}
					else
					{
						num7 += 8 - gridEXColumn3.i;
						gridEXColumn3.i = 8;
					}
				}
			}
			GridEXColumn[] array = new GridEXColumn[this.Columns.Count];
			using (IEnumerator enumerator4 = this.Columns.GetEnumerator())
			{
				while (enumerator4.MoveNext())
				{
					object obj4 = enumerator4.Current;
					GridEXColumn gridEXColumn4 = (GridEXColumn)obj4;
					if (gridEXColumn4.b == -1)
					{
						array[gridEXColumn4.Index] = gridEXColumn4;
					}
					else
					{
						array[gridEXColumn4.b] = gridEXColumn4;
					}
				}
				goto IL_2E9;
			}
			IL_272:
			int num9 = 0;
			for (int i = this.Columns.Count - 1; i >= 0; i--)
			{
				GridEXColumn gridEXColumn5 = array[i];
				if (num7 != num6 && gridEXColumn5.Visible && gridEXColumn5.AllowSize)
				{
					int num10 = 1;
					if (num6 < 0)
					{
						num10 = -1;
					}
					if (gridEXColumn5.i + num10 >= 8)
					{
						num9++;
						gridEXColumn5.i += num10;
						num7 += num10;
					}
				}
			}
			if (num9 == 0)
			{
				goto IL_2EF;
			}
			IL_2E9:
			if (num7 != num6)
			{
				goto IL_272;
			}
			IL_2EF:
			this.d();
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x0003BC50 File Offset: 0x00039E50
		private void c(int A_1)
		{
			this.d = false;
			int num = this.b(true);
			if (this.e())
			{
				num += this.RowHeaderWidth;
			}
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			foreach (object obj in this.a)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
				if (gridEXColumnSet.Visible)
				{
					if (gridEXColumnSet.AllowSize)
					{
						num4 += gridEXColumnSet.Width;
						num2 += gridEXColumnSet.ColumnCount * 8;
						num3 += gridEXColumnSet.Width;
					}
					else
					{
						num4 += gridEXColumnSet.Width;
						num2 += gridEXColumnSet.Width;
					}
				}
			}
			if (num4 == 0 || num4 == A_1)
			{
				return;
			}
			num2 += num;
			if (num2 >= A_1)
			{
				using (IEnumerator enumerator2 = this.a.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						GridEXColumnSet gridEXColumnSet2 = (GridEXColumnSet)obj2;
						if (gridEXColumnSet2.Visible && gridEXColumnSet2.AllowSize)
						{
							gridEXColumnSet2.Width = gridEXColumnSet2.ColumnCount * 8;
						}
					}
					goto IL_2BF;
				}
			}
			num4 += num;
			int num5 = A_1 - num4;
			int num6 = 0;
			foreach (object obj3 in this.a)
			{
				GridEXColumnSet gridEXColumnSet3 = (GridEXColumnSet)obj3;
				if (gridEXColumnSet3.Visible && gridEXColumnSet3.AllowSize)
				{
					int num7 = (int)((float)num5 * ((float)gridEXColumnSet3.Width / (float)num3));
					if (gridEXColumnSet3.Width + num7 >= gridEXColumnSet3.ColumnCount * 8)
					{
						gridEXColumnSet3.Width += num7;
						num6 += num7;
					}
					else
					{
						num6 += gridEXColumnSet3.ColumnCount * 8 - gridEXColumnSet3.Width;
						gridEXColumnSet3.Width = 8;
					}
				}
			}
			GridEXColumnSet[] array = new GridEXColumnSet[this.a.Count];
			using (IEnumerator enumerator4 = this.a.GetEnumerator())
			{
				while (enumerator4.MoveNext())
				{
					object obj4 = enumerator4.Current;
					GridEXColumnSet gridEXColumnSet4 = (GridEXColumnSet)obj4;
					array[gridEXColumnSet4.d] = gridEXColumnSet4;
				}
				goto IL_2B6;
			}
			IL_237:
			int num8 = 0;
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				GridEXColumnSet gridEXColumnSet5 = array[i];
				if (num6 != num5 && gridEXColumnSet5.Visible && gridEXColumnSet5.AllowSize)
				{
					int num9 = 1;
					if (num5 < 0)
					{
						num9 = -1;
					}
					if (gridEXColumnSet5.Width + num9 >= gridEXColumnSet5.ColumnCount * 8)
					{
						num8++;
						gridEXColumnSet5.Width += num9;
						num6 += num9;
					}
				}
			}
			if (num8 == 0)
			{
				goto IL_2BF;
			}
			IL_2B6:
			if (num6 != num5)
			{
				goto IL_237;
			}
			IL_2BF:
			this.d();
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0003BF58 File Offset: 0x0003A158
		internal int f()
		{
			if (this.a != null)
			{
				return this.a.c;
			}
			return 0;
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x0003BF70 File Offset: 0x0003A170
		internal void a(GridEXPrintDocument A_1, Rectangle A_2)
		{
			if (this.a == null)
			{
				this.a = new JNSEA(this);
				int num = this.b(A_1.PrintHierarchical);
				if (this.e())
				{
					num += this.RowHeaderWidth;
				}
				if (A_1.FitColumns == FitColumnsMode.NoFit)
				{
					this.a.a(num, A_2.Width, A_1.ExpandFarColumn);
					return;
				}
				this.a.a(num, A_1.ExpandFarColumn);
				if (A_1.FitColumns == FitColumnsMode.SizingColumns)
				{
					this.a.a[0].a(A_2.Width);
				}
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0003C008 File Offset: 0x0003A208
		internal JNSM a(Graphics A_1, GridEXPrintDocument A_2, JanusRow A_3, JanusRow A_4, GridEXFormatStyle A_5)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5;
			if (this.a == CellLayoutMode.UseColumns)
			{
				num5 = 1;
			}
			else if (this.d())
			{
				num5 = this.a;
			}
			else
			{
				num5 = 0;
			}
			Font font = this.GridEX.Font;
			int num6 = (int)A_5.a(font).GetHeight(A_1) * this.d + 4;
			int num7 = 0;
			JNSM jnsm = new JNSM(LayoutRowType.ColumnHeader, this);
			if (this.p())
			{
				GridEXFormatStyle gridEXFormatStyle = this.GridEX.c(this);
				gridEXFormatStyle.a(A_5.a());
				num7 = JNSDI.a(gridEXFormatStyle.a(this.GridEX.Font).GetHeight(A_1)) + 2;
				if (num7 < this.GridEX.ah().Height + 2)
				{
					num7 = this.GridEX.ah().Height + 2;
				}
				num7 += 2;
				jnsm.a += num7;
			}
			int[] array = new int[num5];
			for (int i = 0; i < num5; i++)
			{
				array[i] = num6;
				for (int j = 0; j < this.a.c; j++)
				{
					JNSEA jnsea = this.a.a[j];
					for (int k = 0; k < jnsea.a(); k++)
					{
						JNSDZ jnsdz = jnsea.a(i, k);
						if (jnsdz != null && jnsdz.b + jnsdz.d - 1 == i && jnsdz.a == k)
						{
							int num8;
							if (jnsdz.a.HeaderStyle != null)
							{
								GridEXFormatStyle gridEXFormatStyle2 = A_5.a(jnsdz.a.HeaderStyle);
								num8 = (int)gridEXFormatStyle2.a(font).GetHeight(A_1) * this.d + 4;
								if (gridEXFormatStyle2 != A_5)
								{
									gridEXFormatStyle2.d();
								}
							}
							else
							{
								num8 = num6;
							}
							if (jnsdz.d > 1)
							{
								int num9 = 0;
								for (int l = jnsdz.b; l < jnsdz.b + jnsdz.d - 1; l++)
								{
									num9 += array[l];
								}
								num8 -= num9;
							}
							if (num8 > array[i])
							{
								array[i] = num8 + 4;
							}
							k += jnsdz.c - 1;
						}
					}
				}
				jnsm.a += array[i];
			}
			if (this.b() && this.a == CellLayoutMode.UseColumnSets)
			{
				num4 = (int)A_5.a(font).GetHeight(A_1) * this.e;
				foreach (object obj in this.a)
				{
					GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
					if (gridEXColumnSet.Visible && gridEXColumnSet.HeaderStyle != null)
					{
						GridEXFormatStyle gridEXFormatStyle3 = A_5.a(gridEXColumnSet.HeaderStyle);
						int num10 = (int)gridEXFormatStyle3.a(font).GetHeight(A_1) * this.e;
						if (num10 > num4)
						{
							num4 = num10;
						}
						if (gridEXFormatStyle3 != A_5)
						{
							gridEXFormatStyle3.d();
						}
					}
				}
				num4 += 4;
				jnsm.a += num4;
			}
			if (A_4 == null || A_3 == null)
			{
				jnsm.c = num7;
				num3 = this.b(A_2.PrintHierarchical);
				num2 = jnsm.b;
				if (this.e())
				{
					num3 += this.RowHeaderWidth;
					JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num3, jnsm.a - num7));
					jnsn.b = (BorderFlags.Right | BorderFlags.Bottom | BorderFlags.ConnectorTop);
					jnsm.a.Add(jnsn);
					jnsm.b += num3;
					num3 = 0;
				}
			}
			else if (A_3 is JanusGroupRow)
			{
				num3 = this.a(jnsm, A_3, false, A_2.PrintHierarchical);
				num = jnsm.b;
				num2 = jnsm.b;
				if (this.e())
				{
					num3 += this.RowHeaderWidth;
					JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c + num7, num3, jnsm.a - num7));
					jnsn.b = (BorderFlags.Right | BorderFlags.Bottom | BorderFlags.ConnectorTop);
					jnsm.a.Add(jnsn);
					jnsm.b += num3;
					num3 = 0;
				}
			}
			else
			{
				num3 = this.a(jnsm, A_3, false, A_2.PrintHierarchical);
				num = jnsm.b;
				num2 = jnsm.b;
				if (this.e())
				{
					num3 += this.RowHeaderWidth;
					JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c + num7, num3, jnsm.a - num7));
					jnsn.b = (BorderFlags.Right | BorderFlags.Bottom | BorderFlags.ConnectorTop);
					jnsm.a.Add(jnsn);
					jnsm.b += num3;
					num3 = 0;
				}
			}
			jnsm.c = num7;
			foreach (object obj2 in jnsm.a)
			{
				JNSN jnsn2 = (JNSN)obj2;
				jnsn2.a = 0;
			}
			int num11 = jnsm.b;
			int num12 = num3;
			int num13 = jnsm.c;
			for (int m = 0; m < this.a.c; m++)
			{
				jnsm.c = num13;
				JNSEA jnsea2 = this.a.a[m];
				if (this.b() && this.a == CellLayoutMode.UseColumnSets)
				{
					jnsm.a = num4;
					jnsm.b = num11;
					GridEXColumnSet gridEXColumnSet2 = null;
					for (int n = 0; n < jnsea2.a(); n++)
					{
						GridEXColumnSet gridEXColumnSet3 = jnsea2.a(n);
						if (gridEXColumnSet3 != gridEXColumnSet2)
						{
							gridEXColumnSet2 = gridEXColumnSet3;
							int num14 = jnsea2.a(gridEXColumnSet3) + num12;
							Rectangle rect = new Rectangle(jnsm.b, jnsm.c, num14, jnsm.a);
							JNSN jnsn = new JNSN(LayoutItemType.ColumnSetHeader, jnsm, null, rect);
							jnsn.a = m;
							jnsm.b += num14;
							if (num12 != 0)
							{
								jnsn.b = num12;
								num12 = 0;
							}
							jnsn.a = gridEXColumnSet3;
							jnsm.a.Add(jnsn);
						}
					}
					jnsm.c += jnsm.a;
				}
				for (int num15 = 0; num15 < num5; num15++)
				{
					jnsm.a = array[num15];
					if (m == 0)
					{
						num12 = num3;
					}
					else
					{
						num12 = 0;
					}
					jnsm.b = num11;
					for (int num16 = 0; num16 < jnsea2.a(); num16++)
					{
						JNSDZ jnsdz2 = jnsea2.a(num15, num16);
						if (jnsdz2 != null && jnsdz2.b == num15 && jnsdz2.a == num16)
						{
							int width = jnsea2.a(jnsdz2.a, jnsdz2.a + jnsdz2.c - 1) + num12;
							int num17 = 0;
							if (jnsdz2.d > 1)
							{
								for (int num18 = jnsdz2.b; num18 < jnsdz2.b + jnsdz2.d; num18++)
								{
									num17 += array[num18];
								}
							}
							else
							{
								num17 = jnsm.a;
							}
							Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width, num17);
							JNSN jnsn = new JNSN(LayoutItemType.ColumnHeader, jnsm, jnsdz2.a, rect2);
							jnsn.a = m;
							jnsm.b += jnsn.a.Width;
							if (num12 != 0)
							{
								jnsn.b = num12;
								num12 = 0;
							}
							jnsm.a.Add(jnsn);
						}
						else if (jnsdz2 == null)
						{
							int width2 = jnsea2.a(num16, num16) + num12;
							int height = jnsm.a;
							Rectangle rect3 = new Rectangle(jnsm.b, jnsm.c, width2, height);
							JNSN jnsn = new JNSN(LayoutItemType.EmptyHeader, jnsm, null, rect3);
							jnsn.a = m;
							jnsm.b += jnsn.a.Width;
							if (num12 != 0)
							{
								jnsn.b = num12;
								num12 = 0;
							}
							jnsm.a.Add(jnsn);
						}
						else
						{
							if (jnsdz2.b != num15)
							{
								jnsm.b += jnsea2.a(num16, num16) + num12;
							}
							num12 = 0;
						}
					}
					jnsm.c += jnsm.a;
				}
				if (this.p())
				{
					int num19 = 0;
					if (m == 0)
					{
						num19 = num2;
					}
					Rectangle rect4 = new Rectangle(num19, 0, jnsm.b - num19, num7);
					JNSN jnsn = new JNSN(LayoutItemType.TableHeader, jnsm, null, rect4);
					jnsn.a = m;
					jnsm.a.Add(jnsn);
				}
				num11 = 0;
			}
			jnsm.d = 0;
			jnsm.b = num;
			jnsm.a = jnsm.c;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0003C950 File Offset: 0x0003AB50
		internal JNSM a(Graphics A_1, GridEXPrintDocument A_2, GridEXRow A_3, JanusRow A_4, GridEXFormatStyle A_5)
		{
			int num = 0;
			int num2;
			if (this.a == CellLayoutMode.UseColumns)
			{
				num2 = 1;
			}
			else
			{
				num2 = this.a;
			}
			Font font = this.GridEX.Font;
			int height = this.GridEX.ah().Height;
			int[] array = new int[num2];
			JNSM jnsm = new JNSM(LayoutRowType.DataRow, this);
			if (this.g == -1)
			{
				GridEXFormatStyle gridEXFormatStyle = A_5.a(A_3.RowStyle);
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_3.a());
				Font font2 = gridEXFormatStyle2.a(font);
				int num3 = JNSDI.a(font2.GetHeight(A_1)) + 2;
				for (int i = 0; i < num2; i++)
				{
					array[i] = num3;
					for (int j = 0; j < this.a.c; j++)
					{
						JNSEA jnsea = this.a.a[j];
						for (int k = 0; k < jnsea.a(); k++)
						{
							JNSDZ jnsdz = jnsea.a(i, k);
							if (jnsdz != null && jnsdz.b + jnsdz.d - 1 == i && jnsdz.a == k)
							{
								GridEXColumn gridEXColumn = jnsdz.a;
								int num4 = num3;
								if (gridEXColumn.ColumnType == ColumnType.BoundImage)
								{
									if (A_3.Cells[jnsdz.a.Index].ImageSize.IsEmpty)
									{
										if (gridEXColumn.BoundImageSize != Size.Empty)
										{
											num4 = gridEXColumn.BoundImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
										}
										else
										{
											Image image = A_3.Cells[gridEXColumn.Index].Value as Image;
											if (image != null)
											{
												num4 = image.Size.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
											}
										}
									}
									else
									{
										num4 = A_3.Cells[gridEXColumn.Index].ImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									}
								}
								else if (gridEXColumn.ColumnType == ColumnType.Link || gridEXColumn.ColumnType == ColumnType.Text || gridEXColumn.ColumnType == ColumnType.ImageAndText)
								{
									GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(gridEXColumn.CellStyle);
									GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(A_3.Cells[gridEXColumn.Index].a());
									GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle4.a(A_3.Cells[gridEXColumn.Index].FormatStyle);
									Font font3 = gridEXFormatStyle5.a(font);
									if (font3 != font2 || gridEXColumn.WordWrap)
									{
										JNSCC jnscc = gridEXColumn.a(gridEXFormatStyle5, false);
										num4 = JNSDI.a(A_1, font3, A_3.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines);
										jnscc.c();
									}
									if (gridEXColumn.ColumnType == ColumnType.ImageAndText && num4 < height)
									{
										num4 = height;
									}
									num4 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									if (gridEXFormatStyle5 != gridEXFormatStyle4)
									{
										gridEXFormatStyle5.d();
									}
									if (gridEXFormatStyle4 != gridEXFormatStyle3)
									{
										gridEXFormatStyle4.d();
									}
									if (gridEXFormatStyle3 != gridEXFormatStyle2)
									{
										gridEXFormatStyle3.d();
									}
								}
								else if (gridEXColumn.ColumnType == ColumnType.Image)
								{
									num4 = height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
								}
								else if (gridEXColumn.ColumnType == ColumnType.CheckBox)
								{
									num4 = 14 + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
								}
								if (gridEXColumn.m > 1 && num2 > 1)
								{
									int num5 = 0;
									for (int l = gridEXColumn.j; l < gridEXColumn.j + gridEXColumn.m - 1; l++)
									{
										num5 += array[l];
									}
									num4 -= num5;
								}
								if (num4 > array[i])
								{
									array[i] = num4;
								}
							}
						}
					}
					if (array[i] < height + 2)
					{
						array[i] = height + 2;
					}
					array[i] += 2;
					jnsm.a += array[i];
				}
				if (gridEXFormatStyle2 != gridEXFormatStyle)
				{
					gridEXFormatStyle2.d();
				}
				if (gridEXFormatStyle != A_5)
				{
					gridEXFormatStyle.d();
				}
			}
			else
			{
				for (int m = 0; m < num2; m++)
				{
					array[m] = this.g;
				}
				jnsm.a = num2 * this.g;
			}
			this.a(jnsm, A_3.a(), true, A_2.PrintHierarchical);
			foreach (object obj in jnsm.a)
			{
				JNSN jnsn = (JNSN)obj;
				jnsn.a = 0;
			}
			int count = jnsm.a.Count;
			int num6 = jnsm.b;
			int num7 = jnsm.c;
			int num8 = 0;
			for (int n = 0; n < this.a.c; n++)
			{
				jnsm.c = num7;
				JNSEA jnsea2 = this.a.a[n];
				for (int num9 = 0; num9 < num2; num9++)
				{
					jnsm.a = array[num9];
					jnsm.b = num6;
					for (int num10 = 0; num10 < jnsea2.a(); num10++)
					{
						JNSDZ jnsdz2 = jnsea2.a(num9, num10);
						if (jnsdz2 != null && jnsdz2.b == num9 && jnsdz2.a == num10)
						{
							int width = jnsea2.a(jnsdz2.a, jnsdz2.a + jnsdz2.c - 1);
							int num11 = 0;
							if (jnsdz2.d > 1)
							{
								for (int num12 = jnsdz2.b; num12 < jnsdz2.b + jnsdz2.d; num12++)
								{
									num11 += array[num12];
								}
							}
							else
							{
								num11 = array[num9];
							}
							Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, num11);
							JNSN jnsn2 = new JNSN(LayoutItemType.Cell, jnsm, jnsdz2.a, rect);
							jnsn2.a = n;
							jnsn2.a(jnsdz2.a);
							if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
							{
								jnsn2.a = BorderFlags.Right;
								if (jnsm.b == 0)
								{
									jnsn2.a |= BorderFlags.Left;
								}
							}
							if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
							{
								jnsn2.a |= BorderFlags.Bottom;
							}
							jnsm.b += jnsn2.a.Width;
							jnsm.a.Add(jnsn2);
						}
						else if (jnsdz2 == null)
						{
							int width2 = jnsea2.a(num10, num10);
							int height2 = jnsm.a;
							Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width2, height2);
							JNSN jnsn2 = new JNSN(LayoutItemType.EmptyCell, jnsm, null, rect2);
							jnsn2.a = n;
							if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
							{
								jnsn2.a = BorderFlags.Right;
								if (jnsm.b == 0)
								{
									jnsn2.a = BorderFlags.Left;
								}
							}
							if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
							{
								jnsn2.a |= BorderFlags.Bottom;
							}
							jnsm.b += jnsn2.a.Width;
							jnsm.a.Add(jnsn2);
						}
						else if (jnsdz2.b != num9)
						{
							jnsm.b += jnsea2.a(num10, num10);
						}
					}
					jnsm.c += jnsm.a;
				}
				jnsm.d = jnsm.b - 1;
				if (A_3.PreviewRowVisible)
				{
					string previewRowText = A_3.PreviewRowText;
					if (previewRowText.Length > 0)
					{
						GridEXFormatStyle gridEXFormatStyle6 = A_5.a(A_3.RowStyle);
						GridEXFormatStyle gridEXFormatStyle7 = gridEXFormatStyle6.a(A_3.a());
						GridEXFormatStyle gridEXFormatStyle8 = gridEXFormatStyle7.a(this.GridEX.PreviewRowFormatStyle);
						if (this.k != null)
						{
							GridEXFormatStyle gridEXFormatStyle9 = gridEXFormatStyle8.a(this.k);
							gridEXFormatStyle8.d();
							gridEXFormatStyle8 = gridEXFormatStyle9;
						}
						int num13 = jnsm.d - num6;
						int num14 = this.b + 2;
						if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
						{
							num14++;
						}
						num13 -= num14;
						SizeF sizeF = new SizeF(0f, 0f);
						JNSCC jnscc2 = new JNSN(LayoutItemType.PreviewRow, jnsm, null)
						{
							a = n
						}.a(A_5, false);
						jnscc2.b(true);
						sizeF = jnscc2.a(A_1, previewRowText, gridEXFormatStyle8.a(font), num13);
						num13 += num14 + 1;
						if (n == 0)
						{
							string text = global::a.a("ᓁ");
							for (int num15 = 1; num15 < this.c; num15++)
							{
								text += global::a.a("ᑳᑶᓁ");
							}
							jnsm.a = (int)sizeF.Height;
							int num16 = (int)jnscc2.a(A_1, text, gridEXFormatStyle8.a(font), num13).Height;
							if (jnsm.a > num16)
							{
								jnsm.a = num16;
							}
							jnsm.a += 6;
							num8 = jnsm.a;
						}
						else
						{
							jnsm.a = num8;
						}
						Rectangle rect3 = new Rectangle(num6, jnsm.c, num13, jnsm.a);
						JNSN jnsn2 = new JNSN(LayoutItemType.PreviewRow, jnsm, null, rect3);
						jnsn2.a = n;
						if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
						{
							jnsn2.a = BorderFlags.Right;
							if (count == 0 || n != 0)
							{
								jnsn2.a |= BorderFlags.Left;
							}
						}
						if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
						{
							jnsn2.a |= BorderFlags.Bottom;
						}
						jnsm.b += jnsn2.a.Width;
						jnsn2.b = this.b;
						jnsn2.c = 2;
						jnsn2.d = 2;
						jnsn2.e = 2;
						jnsm.a.Add(jnsn2);
						if (n == 0)
						{
							for (int num17 = 0; num17 < count; num17++)
							{
								JNSN jnsn3 = (JNSN)jnsm.a[num17];
								jnsn3.a.Height = jnsn3.a.Height + jnsm.a;
							}
						}
						foreach (object obj2 in jnsm.a)
						{
							JNSN jnsn4 = (JNSN)obj2;
							if (jnsn4.a == LayoutItemType.Cell && jnsn4.a.Bottom == jnsm.c && this.a == CellLayoutMode.UseColumns)
							{
								jnsn4.k = false;
							}
						}
						if (gridEXFormatStyle8 != gridEXFormatStyle7)
						{
							gridEXFormatStyle8.d();
						}
						if (gridEXFormatStyle7 != gridEXFormatStyle6)
						{
							gridEXFormatStyle7.d();
						}
						if (gridEXFormatStyle6 != A_5)
						{
							gridEXFormatStyle6.d();
						}
						jnsm.c += jnsm.a;
					}
				}
				num6 = 0;
			}
			jnsm.d = 0;
			jnsm.b = num;
			jnsm.a = jnsm.c;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0003D4EC File Offset: 0x0003B6EC
		internal JNSM b(Graphics A_1, GridEXPrintDocument A_2, GridEXRow A_3, JanusRow A_4, GridEXFormatStyle A_5)
		{
			int num = 0;
			int num2;
			if (this.a == CellLayoutMode.UseColumns)
			{
				num2 = 1;
			}
			else
			{
				num2 = this.a;
			}
			Font font = this.GridEX.Font;
			int height = this.GridEX.ah().Height;
			int[] array = new int[num2];
			JNSM jnsm = new JNSM(LayoutRowType.DataRow, this);
			if (this.g == -1)
			{
				for (int i = 0; i < num2; i++)
				{
					array[i] = -1;
					for (int j = 0; j < this.a.c; j++)
					{
						JNSEA jnsea = this.a.a[j];
						for (int k = 0; k < jnsea.a(); k++)
						{
							JNSDZ jnsdz = jnsea.a(i, k);
							if (jnsdz != null && jnsdz.b + jnsdz.d - 1 == i && jnsdz.a == k)
							{
								GridEXColumn gridEXColumn = jnsdz.a;
								int num3 = -1;
								if (gridEXColumn.ColumnType == ColumnType.BoundImage)
								{
									if (A_3.Cells[jnsdz.a.Index].ImageSize.IsEmpty)
									{
										if (gridEXColumn.BoundImageSize != Size.Empty)
										{
											num3 = gridEXColumn.BoundImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
										}
										else
										{
											Image image = A_3.Cells[gridEXColumn.Index].Value as Image;
											if (image != null)
											{
												num3 = image.Size.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
											}
										}
									}
									else
									{
										num3 = A_3.Cells[gridEXColumn.Index].ImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									}
								}
								else if (gridEXColumn.ColumnType == ColumnType.Link || gridEXColumn.ColumnType == ColumnType.Text || gridEXColumn.ColumnType == ColumnType.ImageAndText)
								{
									GridEXFormatStyle cellFormatStyle = this.GridEX.GetCellFormatStyle(A_3.Cells[jnsdz.a]);
									Font a_ = cellFormatStyle.a(font);
									JNSCC jnscc = gridEXColumn.a(cellFormatStyle, false);
									num3 = JNSDI.a(A_1, a_, A_3.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines);
									jnscc.c();
									if (gridEXColumn.ColumnType == ColumnType.ImageAndText && num3 < height)
									{
										num3 = height;
									}
									num3 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
								}
								else if (gridEXColumn.ColumnType == ColumnType.Image)
								{
									num3 = height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
								}
								else if (gridEXColumn.ColumnType == ColumnType.CheckBox)
								{
									num3 = 14 + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
								}
								if (gridEXColumn.m > 1 && num2 > 1)
								{
									int num4 = 0;
									for (int l = gridEXColumn.j; l < gridEXColumn.j + gridEXColumn.m - 1; l++)
									{
										num4 += array[l];
									}
									num3 -= num4;
								}
								if (num3 > array[i])
								{
									array[i] = num3;
								}
							}
						}
					}
					if (array[i] < height + 2)
					{
						array[i] = height + 2;
					}
					array[i] += 2;
					jnsm.a += array[i];
				}
			}
			else
			{
				for (int m = 0; m < num2; m++)
				{
					array[m] = this.g;
				}
				jnsm.a = num2 * this.g;
			}
			this.a(jnsm, A_3.a(), true, A_2.PrintHierarchical);
			foreach (object obj in jnsm.a)
			{
				JNSN jnsn = (JNSN)obj;
				jnsn.a = 0;
			}
			int count = jnsm.a.Count;
			int num5 = jnsm.b;
			int num6 = jnsm.c;
			int num7 = 0;
			for (int n = 0; n < this.a.c; n++)
			{
				jnsm.c = num6;
				JNSEA jnsea2 = this.a.a[n];
				for (int num8 = 0; num8 < num2; num8++)
				{
					jnsm.a = array[num8];
					jnsm.b = num5;
					for (int num9 = 0; num9 < jnsea2.a(); num9++)
					{
						JNSDZ jnsdz2 = jnsea2.a(num8, num9);
						if (jnsdz2 != null && jnsdz2.b == num8 && jnsdz2.a == num9)
						{
							int width = jnsea2.a(jnsdz2.a, jnsdz2.a + jnsdz2.c - 1);
							int num10 = 0;
							if (jnsdz2.d > 1)
							{
								for (int num11 = jnsdz2.b; num11 < jnsdz2.b + jnsdz2.d; num11++)
								{
									num10 += array[num11];
								}
							}
							else
							{
								num10 = array[num8];
							}
							Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, num10);
							JNSN jnsn2 = new JNSN(LayoutItemType.Cell, jnsm, jnsdz2.a, rect);
							jnsn2.a = n;
							jnsn2.a(jnsdz2.a);
							if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
							{
								jnsn2.a = BorderFlags.Right;
								if (jnsm.b == 0)
								{
									jnsn2.a |= BorderFlags.Left;
								}
							}
							if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
							{
								jnsn2.a |= BorderFlags.Bottom;
							}
							jnsm.b += jnsn2.a.Width;
							jnsm.a.Add(jnsn2);
						}
						else if (jnsdz2 == null)
						{
							int width2 = jnsea2.a(num9, num9);
							int height2 = jnsm.a;
							Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width2, height2);
							JNSN jnsn2 = new JNSN(LayoutItemType.EmptyCell, jnsm, null, rect2);
							jnsn2.a = n;
							if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
							{
								jnsn2.a = BorderFlags.Right;
								if (jnsm.b == 0)
								{
									jnsn2.a = BorderFlags.Left;
								}
							}
							if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
							{
								jnsn2.a |= BorderFlags.Bottom;
							}
							jnsm.b += jnsn2.a.Width;
							jnsm.a.Add(jnsn2);
						}
						else if (jnsdz2.b != num8)
						{
							jnsm.b += jnsea2.a(num9, num9);
						}
					}
					jnsm.c += jnsm.a;
				}
				jnsm.d = jnsm.b - 1;
				if (A_3.RowType == RowType.Record && A_3.PreviewRowVisible)
				{
					string previewRowText = A_3.PreviewRowText;
					if (previewRowText.Length > 0)
					{
						GridEXFormatStyle gridEXFormatStyle = A_5.a(A_3.RowStyle);
						GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_3.a());
						GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(this.GridEX.PreviewRowFormatStyle);
						if (this.k != null)
						{
							GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(this.k);
							gridEXFormatStyle3.d();
							gridEXFormatStyle3 = gridEXFormatStyle4;
						}
						int num12 = jnsm.d - num5;
						int num13 = this.b + 2;
						if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
						{
							num13++;
						}
						num12 -= num13;
						SizeF sizeF = new SizeF(0f, 0f);
						JNSCC jnscc2 = new JNSN(LayoutItemType.PreviewRow, jnsm, null)
						{
							a = n
						}.a(A_5, false);
						jnscc2.b(true);
						sizeF = jnscc2.a(A_1, previewRowText, gridEXFormatStyle3.a(font), num12);
						num12 += num13 + 1;
						if (n == 0)
						{
							string text = global::a.a("ᓁ");
							for (int num14 = 1; num14 < this.c; num14++)
							{
								text += global::a.a("ᑳᑶᓁ");
							}
							jnsm.a = (int)sizeF.Height;
							int num15 = (int)jnscc2.a(A_1, text, gridEXFormatStyle3.a(font), num12).Height;
							if (jnsm.a > num15)
							{
								jnsm.a = num15;
							}
							jnsm.a += 6;
							num7 = jnsm.a;
						}
						else
						{
							jnsm.a = num7;
						}
						Rectangle rect3 = new Rectangle(num5, jnsm.c, num12, jnsm.a);
						JNSN jnsn2 = new JNSN(LayoutItemType.PreviewRow, jnsm, null, rect3);
						jnsn2.a = n;
						if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
						{
							jnsn2.a = BorderFlags.Right;
							if (count == 0 || n != 0)
							{
								jnsn2.a |= BorderFlags.Left;
							}
						}
						if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
						{
							jnsn2.a |= BorderFlags.Bottom;
						}
						jnsm.b += jnsn2.a.Width;
						jnsn2.b = this.b;
						jnsn2.c = 2;
						jnsn2.d = 2;
						jnsn2.e = 2;
						jnsm.a.Add(jnsn2);
						if (n == 0)
						{
							for (int num16 = 0; num16 < count; num16++)
							{
								JNSN jnsn3 = (JNSN)jnsm.a[num16];
								jnsn3.a.Height = jnsn3.a.Height + jnsm.a;
							}
						}
						foreach (object obj2 in jnsm.a)
						{
							JNSN jnsn4 = (JNSN)obj2;
							if (jnsn4.a == LayoutItemType.Cell && jnsn4.a.Bottom == jnsm.c && this.a == CellLayoutMode.UseColumns)
							{
								jnsn4.k = false;
							}
						}
						if (gridEXFormatStyle3 != gridEXFormatStyle2)
						{
							gridEXFormatStyle3.d();
						}
						if (gridEXFormatStyle2 != gridEXFormatStyle)
						{
							gridEXFormatStyle2.d();
						}
						if (gridEXFormatStyle != A_5)
						{
							gridEXFormatStyle.d();
						}
						jnsm.c += jnsm.a;
					}
				}
				num5 = 0;
			}
			jnsm.d = 0;
			jnsm.b = num;
			jnsm.a = jnsm.c;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0003DFD8 File Offset: 0x0003C1D8
		internal JNSM c(Graphics A_1, GridEXPrintDocument A_2, GridEXRow A_3, JanusRow A_4, GridEXFormatStyle A_5)
		{
			int num = 0;
			int num2;
			if (this.a == CellLayoutMode.UseColumns)
			{
				num2 = 1;
			}
			else
			{
				num2 = this.a;
			}
			Font font = this.GridEX.Font;
			int height = this.GridEX.ah().Height;
			int[] array = new int[num2];
			JNSM jnsm = new JNSM(LayoutRowType.TotalRow, this);
			if (this.g == -1)
			{
				GridEXFormatStyle gridEXFormatStyle = A_5.a(A_3.RowStyle);
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_3.a());
				Font font2 = gridEXFormatStyle2.a(font);
				int num3 = JNSDI.a(font2.GetHeight(A_1)) + 2;
				for (int i = 0; i < num2; i++)
				{
					array[i] = num3;
					for (int j = 0; j < this.a.c; j++)
					{
						JNSEA jnsea = this.a.a[j];
						for (int k = 0; k < jnsea.a(); k++)
						{
							JNSDZ jnsdz = jnsea.a(i, k);
							if (jnsdz != null && jnsdz.b + jnsdz.d - 1 == i && jnsdz.a == k)
							{
								GridEXColumn gridEXColumn = jnsdz.a;
								int num4 = num3;
								if (gridEXColumn.ColumnType == ColumnType.BoundImage)
								{
									if (A_3.Cells[jnsdz.a.Index].ImageSize.IsEmpty)
									{
										if (gridEXColumn.BoundImageSize != Size.Empty)
										{
											num4 = gridEXColumn.BoundImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
										}
										else
										{
											Image image = A_3.Cells[gridEXColumn.Index].Value as Image;
											if (image != null)
											{
												num4 = image.Size.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
											}
										}
									}
									else
									{
										num4 = A_3.Cells[gridEXColumn.Index].ImageSize.Height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									}
								}
								else if (gridEXColumn.ColumnType == ColumnType.Link || gridEXColumn.ColumnType == ColumnType.Text || gridEXColumn.ColumnType == ColumnType.ImageAndText)
								{
									GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(gridEXColumn.CellStyle);
									GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(A_3.Cells[gridEXColumn.Index].a());
									GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle4.a(A_3.Cells[gridEXColumn.Index].FormatStyle);
									Font font3 = gridEXFormatStyle5.a(font);
									if (font3 != font2 || gridEXColumn.WordWrap)
									{
										JNSCC jnscc = gridEXColumn.a(gridEXFormatStyle5, false);
										num4 = JNSDI.a(A_1, font3, A_3.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines);
										jnscc.c();
									}
									if (gridEXColumn.ColumnType == ColumnType.ImageAndText && num4 < height)
									{
										num4 = height;
									}
									num4 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
									if (gridEXFormatStyle5 != gridEXFormatStyle4)
									{
										gridEXFormatStyle5.d();
									}
									if (gridEXFormatStyle4 != gridEXFormatStyle3)
									{
										gridEXFormatStyle4.d();
									}
									if (gridEXFormatStyle3 != gridEXFormatStyle2)
									{
										gridEXFormatStyle3.d();
									}
								}
								else if (gridEXColumn.ColumnType == ColumnType.Image)
								{
									num4 = height + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
								}
								else if (gridEXColumn.ColumnType == ColumnType.CheckBox)
								{
									num4 = 14 + gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
								}
								if (gridEXColumn.m > 1)
								{
									int num5 = 0;
									for (int l = gridEXColumn.j; l < gridEXColumn.j + gridEXColumn.m - 1; l++)
									{
										num5 += array[l];
									}
									num4 -= num5;
								}
								if (num4 > array[i])
								{
									array[i] = num4;
								}
							}
						}
					}
					if (array[i] < height + 2)
					{
						array[i] = height + 2;
					}
					array[i] += 2;
					jnsm.a += array[i];
				}
				if (gridEXFormatStyle2 != gridEXFormatStyle)
				{
					gridEXFormatStyle2.d();
				}
				if (gridEXFormatStyle != A_5)
				{
					gridEXFormatStyle.d();
				}
			}
			else
			{
				for (int m = 0; m < num2; m++)
				{
					array[m] = this.g;
				}
				jnsm.a = num2 * this.g;
			}
			int num6 = 0;
			int num7 = 0;
			if (A_4 == null)
			{
				jnsm.a += 4;
				num7 = this.b(A_2.PrintHierarchical);
				num6 = jnsm.b;
				jnsm.a -= 4;
				jnsm.c += 4;
				if (this.e())
				{
					num7 += this.RowHeaderWidth;
					JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num7, jnsm.a));
					jnsn.b = (BorderFlags.Right | BorderFlags.Bottom | BorderFlags.ConnectorTop);
					jnsm.a.Add(jnsn);
					jnsm.b += num7;
					num7 = 0;
				}
			}
			else
			{
				jnsm.a += 4;
				num7 = this.a(jnsm, A_3.a(), false, true);
				num6 = jnsm.b;
				jnsm.a -= 4;
				jnsm.c += 4;
				if (this.e())
				{
					num7 += this.RowHeaderWidth;
					JNSN jnsn = new JNSN(LayoutItemType.RowHeader, jnsm, null, new Rectangle(jnsm.b, jnsm.c, num7, jnsm.a));
					jnsn.b = (BorderFlags.Right | BorderFlags.Bottom | BorderFlags.ConnectorTop);
					jnsm.a.Add(jnsn);
					jnsm.b += num7;
					num7 = 0;
				}
			}
			foreach (object obj in jnsm.a)
			{
				JNSN jnsn2 = (JNSN)obj;
				jnsn2.a = 0;
			}
			int num8 = jnsm.b;
			int num9 = jnsm.c;
			for (int n = 0; n < this.a.c; n++)
			{
				jnsm.c = num9;
				JNSEA jnsea2 = this.a.a[n];
				Rectangle rect = new Rectangle(num6, jnsm.c - 4, jnsea2.b() - num6, 4);
				num6 = 0;
				JNSN jnsn = new JNSN(LayoutItemType.TotalRowSeparator, jnsm, null, rect);
				jnsn.b = (BorderFlags.Right | BorderFlags.Bottom | BorderFlags.ConnectorTop);
				jnsn.a = n;
				jnsm.a.Add(jnsn);
				for (int num10 = 0; num10 < num2; num10++)
				{
					jnsm.a = array[num10];
					int num11;
					if (n == 0)
					{
						num11 = num7;
					}
					else
					{
						num11 = 0;
					}
					jnsm.b = num8;
					for (int num12 = 0; num12 < jnsea2.a(); num12++)
					{
						JNSDZ jnsdz2 = jnsea2.a(num10, num12);
						if (jnsdz2.b == num10 && jnsdz2.a == num12)
						{
							int width = jnsea2.a(jnsdz2.a, jnsdz2.a + jnsdz2.c - 1) + num11;
							int num13 = 0;
							if (jnsdz2.d > 1)
							{
								for (int num14 = jnsdz2.b; num14 < jnsdz2.b + jnsdz2.d; num14++)
								{
									num13 += array[num14];
								}
							}
							else
							{
								num13 = array[num10];
							}
							Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width, num13);
							jnsn = new JNSN(LayoutItemType.TotalRowCell, jnsm, jnsdz2.a, rect2);
							jnsn.a = n;
							jnsn.a(jnsdz2.a);
							if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
							{
								jnsn.a = BorderFlags.Right;
								if (jnsm.b == 0)
								{
									jnsn.a |= BorderFlags.Left;
								}
							}
							if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
							{
								jnsn.a |= BorderFlags.Bottom;
							}
							jnsm.b += jnsn.a.Width;
							if (num11 != 0)
							{
								jnsn.b = num11;
								num11 = 0;
							}
							jnsm.a.Add(jnsn);
						}
						else if (jnsdz2 == null)
						{
							int width2 = jnsea2.a(num12, num12);
							int height2 = jnsm.a;
							Rectangle rect3 = new Rectangle(jnsm.b, jnsm.c, width2, height2);
							jnsn = new JNSN(LayoutItemType.EmptyCell, jnsm, null, rect3);
							jnsn.a = n;
							if (this.a() == GridLines.Both || this.a() == GridLines.Vertical)
							{
								jnsn.a = BorderFlags.Right;
								if (jnsm.b == 0)
								{
									jnsn.a |= BorderFlags.Left;
								}
							}
							if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
							{
								jnsn.a |= BorderFlags.Bottom;
							}
							jnsm.b += jnsn.a.Width;
							if (num11 != 0)
							{
								jnsn.b = num11;
								num11 = 0;
							}
							jnsm.a.Add(jnsn);
						}
						else
						{
							if (jnsdz2.b != num10)
							{
								jnsm.b += jnsea2.a(num12, num12);
							}
							num11 = 0;
						}
					}
					jnsm.c += jnsm.a;
				}
				num8 = 0;
			}
			jnsm.d = 0;
			jnsm.b = num;
			jnsm.a = jnsm.c;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0003E9C0 File Offset: 0x0003CBC0
		internal JNSM d(Graphics A_1, GridEXPrintDocument A_2, GridEXRow A_3, JanusRow A_4, GridEXFormatStyle A_5)
		{
			int num = 0;
			int num2;
			if (this.a == CellLayoutMode.UseColumns)
			{
				num2 = 1;
			}
			else
			{
				num2 = this.a;
			}
			Font font = this.GridEX.Font;
			int height = this.GridEX.ah().Height;
			int[] array = new int[num2];
			JNSM jnsm = new JNSM(LayoutRowType.GroupTotalRow, this);
			if (this.g == -1)
			{
				GridEXFormatStyle gridEXFormatStyle = A_5.a(A_3.Group.a());
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_3.RowStyle);
				Font font2 = gridEXFormatStyle2.a(font);
				int num3 = JNSDI.a(font2.GetHeight(A_1)) + 2;
				for (int i = 0; i < num2; i++)
				{
					array[i] = num3;
					for (int j = 0; j < this.a.c; j++)
					{
						JNSEA jnsea = this.a.a[j];
						for (int k = 0; k < jnsea.a(); k++)
						{
							JNSDZ jnsdz = jnsea.a(i, k);
							if (jnsdz != null && jnsdz.b + jnsdz.d - 1 == i && jnsdz.a == k)
							{
								GridEXColumn gridEXColumn = jnsdz.a;
								int num4 = num3;
								GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_3.Cells[gridEXColumn.Index].FormatStyle);
								Font font3 = gridEXFormatStyle3.a(font);
								if (font3 != font2 || gridEXColumn.WordWrap)
								{
									JNSCC jnscc = gridEXColumn.a(gridEXFormatStyle3, false);
									num4 = JNSDI.a(A_1, font3, A_3.Cells[gridEXColumn.Index].Text, jnscc, gridEXColumn.i - gridEXColumn.LeftMargin - gridEXColumn.RightMargin - 2, gridEXColumn.MinLines, gridEXColumn.MaxLines);
									jnscc.c();
								}
								num4 += gridEXColumn.TopMargin + gridEXColumn.BottomMargin;
								if (gridEXFormatStyle3 != gridEXFormatStyle2)
								{
									gridEXFormatStyle3.d();
								}
								if (gridEXColumn.m > 1)
								{
									int num5 = 0;
									for (int l = gridEXColumn.j; l < gridEXColumn.j + gridEXColumn.m - 1; l++)
									{
										num5 += array[l];
									}
									num4 -= num5;
								}
								if (num4 > array[i])
								{
									array[i] = num4;
								}
							}
						}
					}
					if (array[i] < height + 2)
					{
						array[i] = height + 2;
					}
					array[i] += 2;
					jnsm.a += array[i];
				}
				if (gridEXFormatStyle2 != gridEXFormatStyle)
				{
					gridEXFormatStyle2.d();
				}
				if (gridEXFormatStyle != A_5)
				{
					gridEXFormatStyle.d();
				}
			}
			else
			{
				for (int m = 0; m < num2; m++)
				{
					array[m] = this.g;
				}
				jnsm.a = num2 * this.g;
			}
			this.a(jnsm, A_3.a(), false, A_2.PrintHierarchical);
			foreach (object obj in jnsm.a)
			{
				JNSN jnsn = (JNSN)obj;
				jnsn.a = 0;
			}
			int num6 = A_3.a().ParentRow.Group.Index;
			if (!this.a(this.Groups[this.Groups.Count - 1]))
			{
				num6--;
			}
			int num7 = (this.Groups.Count - (num6 + 1)) * this.d();
			if (this.e())
			{
				num7 += this.RowHeaderWidth;
			}
			if (this.g() && A_2.PrintHierarchical)
			{
				num7 += this.c();
			}
			int num8 = jnsm.b;
			int num9 = jnsm.c;
			for (int n = 0; n < this.a.c; n++)
			{
				jnsm.c = num9;
				JNSEA jnsea2 = this.a.a[n];
				for (int num10 = 0; num10 < num2; num10++)
				{
					jnsm.a = array[num10];
					int num11;
					if (n == 0)
					{
						num11 = num7;
					}
					else
					{
						num11 = 0;
					}
					jnsm.b = num8;
					for (int num12 = 0; num12 < jnsea2.a(); num12++)
					{
						JNSDZ jnsdz2 = jnsea2.a(num10, num12);
						if (jnsdz2.b == num10 && jnsdz2.a == num12)
						{
							int width = jnsea2.a(jnsdz2.a, jnsdz2.a + jnsdz2.c - 1) + num11;
							int num13 = 0;
							if (jnsdz2.d > 1)
							{
								for (int num14 = jnsdz2.b; num14 < jnsdz2.b + jnsdz2.d; num14++)
								{
									num13 += array[num14];
								}
							}
							else
							{
								num13 = array[num10];
							}
							Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, num13);
							JNSN jnsn2 = new JNSN(LayoutItemType.GroupTotalCell, jnsm, jnsdz2.a, rect);
							jnsn2.a = n;
							jnsn2.a(jnsdz2.a);
							if ((num12 == jnsea2.a() - 1 && this.a() == GridLines.Both) || this.a() == GridLines.Vertical)
							{
								jnsn2.a = BorderFlags.Right;
							}
							if (jnsm.b == 0 && (this.a() == GridLines.Both || this.a() == GridLines.Vertical))
							{
								jnsn2.a |= BorderFlags.Left;
							}
							if (jnsdz2.b + jnsdz2.d == this.a && (this.a() == GridLines.Both || this.a() == GridLines.Horizontal))
							{
								jnsn2.a |= BorderFlags.Bottom;
							}
							if (num11 != 0)
							{
								jnsn2.b += num11;
								num11 = 0;
							}
							jnsm.b += jnsn2.a.Width;
							jnsm.a.Add(jnsn2);
						}
						else if (jnsdz2 == null)
						{
							int width2 = jnsea2.a(num12, num12);
							int height2 = jnsm.a;
							Rectangle rect2 = new Rectangle(jnsm.b, jnsm.c, width2, height2);
							JNSN jnsn2 = new JNSN(LayoutItemType.EmptyCell, jnsm, null, rect2);
							jnsn2.a = n;
							jnsn2.a(jnsdz2.a);
							if ((num12 == jnsea2.a() - 1 && this.a() == GridLines.Both) || this.a() == GridLines.Vertical)
							{
								jnsn2.a = BorderFlags.Right;
							}
							if (jnsm.b == 0 && (this.a() == GridLines.Both || this.a() == GridLines.Vertical))
							{
								jnsn2.a |= BorderFlags.Left;
							}
							if (num10 == this.a - 1 && (this.a() == GridLines.Both || this.a() == GridLines.Horizontal))
							{
								jnsn2.a |= BorderFlags.Bottom;
							}
							if (num11 != 0)
							{
								jnsn2.b += num11;
								num11 = 0;
							}
							jnsm.b += jnsn2.a.Width;
							jnsm.a.Add(jnsn2);
						}
						else
						{
							if (jnsdz2.b != num10)
							{
								jnsm.b += jnsea2.a(num12, num12);
							}
							num11 = 0;
						}
					}
					jnsm.c += jnsm.a;
				}
				num8 = 0;
			}
			jnsm.d = 0;
			jnsm.b = num;
			jnsm.a = jnsm.c;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0003F15C File Offset: 0x0003D35C
		internal JNSM e(Graphics A_1, GridEXPrintDocument A_2, GridEXRow A_3, JanusRow A_4, GridEXFormatStyle A_5)
		{
			bool flag = false;
			foreach (object obj in ((IEnumerable)A_3.Cells))
			{
				GridEXCell gridEXCell = (GridEXCell)obj;
				if (gridEXCell.Text.Length != 0)
				{
					flag = true;
				}
			}
			if (this.a == CellLayoutMode.UseColumnSets)
			{
				flag = false;
			}
			int num = 0;
			JNSM jnsm = new JNSM(LayoutRowType.GroupHeaderRow, this);
			int height = this.GridEX.ah().Height;
			GridEXFormatStyle gridEXFormatStyle = A_5.a(A_3.Group.a());
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_3.RowStyle);
			GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_3.a());
			jnsm.a = (int)gridEXFormatStyle3.a(this.GridEX.Font).GetHeight(A_1) + 4;
			if (jnsm.a < height + 2)
			{
				jnsm.a = height + 2;
			}
			if (jnsm.a < 12)
			{
				jnsm.a = 12;
			}
			if (gridEXFormatStyle3 != gridEXFormatStyle2)
			{
				gridEXFormatStyle3.d();
			}
			if (gridEXFormatStyle2 != gridEXFormatStyle)
			{
				gridEXFormatStyle2.d();
			}
			if (gridEXFormatStyle != A_5)
			{
				gridEXFormatStyle.d();
			}
			this.a(jnsm, A_3.a(), false, A_2.PrintHierarchical);
			foreach (object obj2 in jnsm.a)
			{
				JNSN jnsn = (JNSN)obj2;
				jnsn.a = 0;
			}
			int num2 = this.a.a[0].b();
			int width = num2 - jnsm.b;
			Rectangle rect = new Rectangle(jnsm.b, jnsm.c, width, jnsm.a);
			JNSN jnsn2 = new JNSN(LayoutItemType.GroupHeaderRow, jnsm, A_3.Group.Column, rect);
			jnsn2.a = 0;
			if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
			{
				jnsn2.a = BorderFlags.Right;
			}
			if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
			{
				jnsn2.a |= BorderFlags.Bottom;
			}
			if (jnsm.a.Count > 0)
			{
				num = ((JNSN)jnsm.a[jnsm.a.Count - 1]).a.Left - 1;
			}
			else
			{
				num = 0;
			}
			jnsm.b += jnsn2.a.Width;
			jnsm.a.Add(jnsn2);
			for (int i = 1; i < this.a.c; i++)
			{
				jnsm.b = 0;
				width = this.a.a[i].b();
				rect = new Rectangle(jnsm.b, jnsm.c, width, jnsm.a);
				jnsn2 = new JNSN(LayoutItemType.GroupHeaderRow, jnsm, A_3.Group.Column, rect);
				jnsn2.a = i;
				if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
				{
					jnsn2.a = (BorderFlags.Left | BorderFlags.Right);
				}
				if (this.a() == GridLines.Both || this.a() == GridLines.Horizontal)
				{
					jnsn2.a |= BorderFlags.Bottom;
				}
				jnsm.a.Add(jnsn2);
			}
			if (flag)
			{
				int num3 = 0;
				JNSM jnsm2 = this.b(A_1, A_2, A_3, A_4, A_5);
				int num4 = this.b(true);
				int num5 = int.MaxValue;
				foreach (object obj3 in jnsm2.a)
				{
					JNSN jnsn3 = (JNSN)obj3;
					if (jnsn3.a == 0 && jnsn3.a == LayoutItemType.Cell && jnsn3.a.Left < num5)
					{
						num5 = jnsn3.a.Left;
					}
				}
				num4 -= num5;
				foreach (object obj4 in jnsm2.a)
				{
					JNSN jnsn4 = (JNSN)obj4;
					if (jnsn4.a == LayoutItemType.Cell)
					{
						if (num3 != jnsn4.a)
						{
							jnsn4.a = LayoutItemType.GroupHeaderCell;
							if (jnsn4.a == 0)
							{
								JNSN jnsn5 = jnsn4;
								jnsn5.a.X = jnsn5.a.X + num4;
							}
							jnsn4.a = jnsm;
							jnsm.a.Add(jnsn4);
						}
						else
						{
							num3++;
						}
					}
				}
				if (jnsm.a != jnsm2.a)
				{
					foreach (object obj5 in jnsm.a)
					{
						JNSN jnsn6 = (JNSN)obj5;
						jnsn6.a.Height = jnsm2.a;
					}
					jnsm.a = jnsm2.a;
				}
			}
			jnsm.a = jnsm.c + jnsm.a;
			jnsm.d = jnsm.b - 1;
			jnsm.c = -1;
			jnsm.b = num;
			jnsm.a(new Point(0, 0));
			return jnsm;
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0003F6B4 File Offset: 0x0003D8B4
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x0003F6BC File Offset: 0x0003D8BC
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Indicates whether columns that belongs to the table should be hidden when groupping by them.")]
		public InheritableBoolean HideColumnsWhenGrouped
		{
			get
			{
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
					this.d();
				}
			}
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0003F6D4 File Offset: 0x0003D8D4
		internal bool m()
		{
			if (this.g == InheritableBoolean.Default)
			{
				if (this.GridEX != null)
				{
					return this.GridEX.aR();
				}
			}
			else if (this.g == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0003F6FE File Offset: 0x0003D8FE
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x0003F706 File Offset: 0x0003D906
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Indicates whether columns should be hidden when the user drops them out of the control.")]
		public InheritableBoolean AllowRemoveColumns
		{
			get
			{
				return this.h;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.h = value;
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0003F72C File Offset: 0x0003D92C
		internal bool n()
		{
			switch (this.h)
			{
			case InheritableBoolean.True:
				return true;
			case InheritableBoolean.False:
				return false;
			default:
				return this.GridEX != null && this.GridEX.aS();
			}
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0003F76C File Offset: 0x0003D96C
		internal GroupTotals a()
		{
			GroupTotals groupTotals = this.GroupTotals;
			if (groupTotals != GroupTotals.Default)
			{
				return this.GroupTotals;
			}
			if (this.GridEX != null)
			{
				return this.GridEX.GroupTotals;
			}
			return GroupTotals.Never;
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x0003F7A0 File Offset: 0x0003D9A0
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x0003F7AD File Offset: 0x0003D9AD
		[DefaultValue(GroupMode.Default)]
		[Description("Indicates whether groups should be collapsed or expanded when groups are calculated.")]
		public GroupMode GroupMode
		{
			get
			{
				return JNSDA.a(base.BaseGroupMode);
			}
			set
			{
				base.BaseGroupMode = JNSDA.a(value);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x0003F7BB File Offset: 0x0003D9BB
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x0003F7C3 File Offset: 0x0003D9C3
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Indicates whether groups can be expanded and collapsed.")]
		public InheritableBoolean ExpandableGroups
		{
			get
			{
				return this.i;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.i != value)
				{
					this.i = value;
					this.d();
				}
			}
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0003F7F8 File Offset: 0x0003D9F8
		internal bool o()
		{
			if (this.i == InheritableBoolean.Default)
			{
				if (this.ParentTable != null)
				{
					return this.ParentTable.o();
				}
				if (this.GridEX != null)
				{
					return this.GridEX.bg();
				}
			}
			else if (this.i == InheritableBoolean.False)
			{
				return false;
			}
			return true;
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0003F836 File Offset: 0x0003DA36
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x0003F83E File Offset: 0x0003DA3E
		[Description("The text displayed in an empty new row.")]
		[DefaultValue("")]
		[Localizable(true)]
		public string NewRowInfoText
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
					this.d();
				}
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0003F85B File Offset: 0x0003DA5B
		internal PropertyDescriptor[] a(bool A_1, bool A_2)
		{
			return base.BaseGetProperties(A_1, A_2);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0003F865 File Offset: 0x0003DA65
		internal void l()
		{
			base.BaseRetrieveFields();
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0003F86D File Offset: 0x0003DA6D
		internal void m()
		{
			base.BaseRetrieveChildTables();
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0003F875 File Offset: 0x0003DA75
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x0003F87D File Offset: 0x0003DA7D
		[Description("Indicates whether a table header should be displayed.")]
		[DefaultValue(InheritableBoolean.Default)]
		public InheritableBoolean TableHeader
		{
			get
			{
				return this.j;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.j)
				{
					this.j = value;
					this.d();
				}
			}
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0003F8B2 File Offset: 0x0003DAB2
		internal bool p()
		{
			if (this.j == InheritableBoolean.Default)
			{
				if (this.ParentTable != null)
				{
					return this.ParentTable.p();
				}
				if (this.GridEX != null)
				{
					return this.GridEX.bk();
				}
			}
			else if (this.j == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0003F8F0 File Offset: 0x0003DAF0
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x0003F8F8 File Offset: 0x0003DAF8
		[TypeConverter(typeof(ImageIndexConverter))]
		[DefaultValue(-1)]
		[Description("The image list index value of the image displayed on the table header.")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		public int ImageIndex
		{
			get
			{
				return this.h;
			}
			set
			{
				if (value != this.h)
				{
					if (this.h != -1)
					{
						this.d = global::a.a("");
					}
					this.h = value;
					this.d();
				}
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0003F929 File Offset: 0x0003DB29
		internal bool q()
		{
			return this.h != -1 || this.d.Length > 0;
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0003F947 File Offset: 0x0003DB47
		// (set) Token: 0x060006CD RID: 1741 RVA: 0x0003F94F File Offset: 0x0003DB4F
		[Description("The key of the image displayed on the table header.")]
		[TypeConverter(typeof(ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		public string ImageKey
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
					if (value.Length > 0)
					{
						this.h = -1;
					}
					this.d = value;
					this.d();
				}
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x0003F98B File Offset: 0x0003DB8B
		// (set) Token: 0x060006CF RID: 1743 RVA: 0x0003F993 File Offset: 0x0003DB93
		[DefaultValue(true)]
		[Description("Indicates whether the user can group records in the table.")]
		public bool AllowGroup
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

		// Token: 0x060006D0 RID: 1744 RVA: 0x0003F99C File Offset: 0x0003DB9C
		internal bool r()
		{
			return this.Groups.Count > 0;
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0003F9B0 File Offset: 0x0003DBB0
		internal bool s()
		{
			foreach (object obj in this.ChildTables)
			{
				GridEXTable gridEXTable = (GridEXTable)obj;
				if (gridEXTable.r() || gridEXTable.s())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0003FA1C File Offset: 0x0003DC1C
		internal GridEXTable a()
		{
			if (this.Groups.Count > 0)
			{
				return this;
			}
			if (this.ParentTable != null)
			{
				return this.ParentTable.a();
			}
			return null;
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0003FA43 File Offset: 0x0003DC43
		internal bool a(StringBuilder A_1, char A_2, char A_3)
		{
			if (this.a == CellLayoutMode.UseColumns)
			{
				return this.b(A_1, A_2, A_3);
			}
			return this.c(A_1, A_2, A_3);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0003FA60 File Offset: 0x0003DC60
		private bool b(StringBuilder A_1, char A_2, char A_3)
		{
			if (!this.d() && !this.p())
			{
				return false;
			}
			if (this.p())
			{
				A_1.Append(this.Caption);
				A_1.Append(A_3);
			}
			if (this.d())
			{
				GridEXColumn[] array = new GridEXColumn[this.Columns.Count];
				foreach (object obj in this.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					array[gridEXColumn.Position] = gridEXColumn;
				}
				bool flag = true;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Visible)
					{
						if (!flag)
						{
							A_1.Append(A_2);
						}
						else
						{
							flag = false;
						}
						A_1.Append('"');
						A_1.Append(array[i].Caption);
						A_1.Append('"');
					}
				}
			}
			return true;
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0003FB58 File Offset: 0x0003DD58
		private bool c(StringBuilder A_1, char A_2, char A_3)
		{
			if (!this.p() && !this.d() && !this.b())
			{
				return false;
			}
			bool flag = true;
			if (this.p())
			{
				A_1.Append(this.Caption);
				flag = false;
			}
			GridEXColumnSet[] array = new GridEXColumnSet[this.a.Count];
			foreach (object obj in this.a)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
				array[gridEXColumnSet.d] = gridEXColumnSet;
			}
			if (this.b())
			{
				if (!flag)
				{
					A_1.Append(A_3);
				}
				flag = false;
				int num = 0;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Visible)
					{
						for (int j = 0; j < num; j++)
						{
							A_1.Append(A_2);
						}
						A_1.Append(array[i].Caption);
						num = array[i].ColumnCount;
					}
				}
			}
			if (this.d())
			{
				for (int k = 0; k < this.ColumnSetRowCount; k++)
				{
					if (!flag)
					{
						A_1.Append(A_3);
					}
					else
					{
						flag = false;
					}
					bool flag2 = true;
					for (int l = 0; l < array.Length; l++)
					{
						if (array[l].Visible)
						{
							for (int m = 0; m < array[l].ColumnCount; m++)
							{
								if (!flag2)
								{
									A_1.Append(A_2);
								}
								else
								{
									flag2 = false;
								}
								GridEXColumn gridEXColumn = array[l][k, m];
								if (gridEXColumn != null && gridEXColumn.Visible && gridEXColumn.ColumnSetRow == k && gridEXColumn.ColumnSetColumn == m)
								{
									A_1.Append(gridEXColumn.Caption);
								}
							}
						}
					}
				}
			}
			return true;
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0003FD28 File Offset: 0x0003DF28
		internal void n()
		{
			if (!JNSDI.a(this.f))
			{
				this.f = null;
			}
			if (!JNSDI.a(this.a))
			{
				this.a = null;
			}
			if (!JNSDI.a(this.b))
			{
				this.b = null;
			}
			if (!JNSDI.a(this.d))
			{
				this.d = null;
			}
			if (!JNSDI.a(this.c))
			{
				this.c = null;
			}
			if (!JNSDI.a(this.g))
			{
				this.g = null;
			}
			if (!JNSDI.a(this.i))
			{
				this.i = null;
			}
			if (!JNSDI.a(this.h))
			{
				this.h = null;
			}
			foreach (object obj in this.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				gridEXColumn.i();
			}
			foreach (object obj2 in this.a)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj2;
				gridEXColumnSet.h();
			}
			foreach (object obj3 in this.a)
			{
				GridEXFormatCondition gridEXFormatCondition = (GridEXFormatCondition)obj3;
				gridEXFormatCondition.d();
			}
			foreach (object obj4 in this.ChildTables)
			{
				GridEXTable gridEXTable = (GridEXTable)obj4;
				gridEXTable.n();
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x0003FF14 File Offset: 0x0003E114
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x0003FF1C File Offset: 0x0003E11C
		[DefaultValue(null)]
		[Description("User defined data to associate with the column.")]
		[TypeConverter("System.ComponentModel.StringConverter")]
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

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x0003FF25 File Offset: 0x0003E125
		[Browsable(false)]
		public GridEXGroupHeaderTotalCollection GroupHeaderTotals
		{
			get
			{
				return (GridEXGroupHeaderTotalCollection)base.BaseGroupTotals;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x0003FF32 File Offset: 0x0003E132
		[Browsable(false)]
		public GridEXStoredFilterCollection StoredFilters
		{
			get
			{
				return (GridEXStoredFilterCollection)base.BaseStoredFilters;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x0003FF3F File Offset: 0x0003E13F
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x0003FF47 File Offset: 0x0003E147
		[Description("The text to display in tool tips for cells that belong to the table.")]
		[DefaultValue(null)]
		public string CellToolTipText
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

		// Token: 0x060006DD RID: 1757 RVA: 0x0003FF50 File Offset: 0x0003E150
		internal string b()
		{
			if (this.e != null)
			{
				return this.e;
			}
			if (this.GridEX != null)
			{
				return this.GridEX.CellToolTipText;
			}
			return global::a.a("");
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x0003FF7F File Offset: 0x0003E17F
		// (set) Token: 0x060006DF RID: 1759 RVA: 0x0003FF87 File Offset: 0x0003E187
		[DefaultValue(CellToolTip.Default)]
		[Description("Indicates which tool tip to use in cells that belong to this table.")]
		public CellToolTip CellToolTip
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

		// Token: 0x060006E0 RID: 1760 RVA: 0x0003FF90 File Offset: 0x0003E190
		internal CellToolTip a()
		{
			if (this.a != CellToolTip.Default)
			{
				return this.a;
			}
			if (this.GridEX != null)
			{
				return this.GridEX.CellToolTip;
			}
			return CellToolTip.UseCellToolTipText;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0003FFB6 File Offset: 0x0003E1B6
		internal bool a(string A_1)
		{
			return this.DataMember == A_1 || (this.ParentTable != null && this.ParentTable.a(A_1));
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0003FFE0 File Offset: 0x0003E1E0
		internal GridEXFormatStyle a(bool A_1)
		{
			if (A_1)
			{
				GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle(null, PredefinedStyle.GroupRowFormatStyle);
				if (this.a != null)
				{
					gridEXFormatStyle = gridEXFormatStyle.a(this.a.DefaultAlphaLevel, this.a.bq(), this.a.br(), this.a.BlendColor);
					gridEXFormatStyle = gridEXFormatStyle.a(this.a.GroupRowFormatStyle, false, false);
				}
				if (this.g != null)
				{
					gridEXFormatStyle = gridEXFormatStyle.a(this.g);
				}
				return gridEXFormatStyle;
			}
			if (this.a != null)
			{
				return this.a.g(this);
			}
			return this.g;
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x00040079 File Offset: 0x0003E279
		[Browsable(false)]
		public GridEXSelfReferencingSettings SelfReferencingSettings
		{
			get
			{
				return (GridEXSelfReferencingSettings)base.BaseSelfReferencingSettings;
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00040086 File Offset: 0x0003E286
		internal bool t()
		{
			return base.BaseIsSelfReferencingTable;
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00040090 File Offset: 0x0003E290
		internal GridEXColumn a()
		{
			if (this.t() && base.BaseActAsSelfReferencingTable)
			{
				if (this.SelfReferencingSettings.ExpandColumn != null)
				{
					return this.SelfReferencingSettings.ExpandColumn;
				}
				for (int i = 0; i < this.Columns.Count; i++)
				{
					GridEXColumn columnInPosition = this.Columns.GetColumnInPosition(i);
					if (columnInPosition.Visible)
					{
						return columnInPosition;
					}
				}
			}
			return null;
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x000400F6 File Offset: 0x0003E2F6
		// (set) Token: 0x060006E7 RID: 1767 RVA: 0x00040103 File Offset: 0x0003E303
		[Description("Determines the kind of hierarchy to use in child rows of the table.")]
		[DefaultValue(HierarchicalMode.UseChildTables)]
		public HierarchicalMode HierarchicalMode
		{
			get
			{
				return JNSDA.a(base.BaseHierarchicalMode);
			}
			set
			{
				base.BaseHierarchicalMode = JNSDA.a(value);
			}
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00040111 File Offset: 0x0003E311
		public bool CanGroupBy(GridEXColumn column)
		{
			return base.CanGroupByField(column);
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x0004011A File Offset: 0x0003E31A
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x00040122 File Offset: 0x0003E322
		[Description("Determines what is rendered in row headers.")]
		[DefaultValue(RowHeaderContent.Default)]
		public RowHeaderContent RowHeaderContent
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(RowHeaderContent), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.d();
				}
			}
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00040157 File Offset: 0x0003E357
		internal RowHeaderContent a()
		{
			if (this.a != RowHeaderContent.Default)
			{
				return this.a;
			}
			if (this.GridEX != null)
			{
				return this.GridEX.RowHeaderContent;
			}
			return RowHeaderContent.RowHeaderText;
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0004017D File Offset: 0x0003E37D
		internal bool u()
		{
			if (this.k == InheritableBoolean.Default)
			{
				if (this.GridEX != null)
				{
					return this.GridEX.UseGroupRowSelector;
				}
			}
			else if (this.k == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x000401A7 File Offset: 0x0003E3A7
		// (set) Token: 0x060006EE RID: 1774 RVA: 0x000401B0 File Offset: 0x0003E3B0
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Determines whether check box selectors are shown in group rows too.")]
		public InheritableBoolean UseGroupRowSelector
		{
			get
			{
				return this.k;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.k != value)
				{
					this.k = value;
					if (this.GridEX != null)
					{
						this.a.n();
					}
				}
			}
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x000401FD File Offset: 0x0003E3FD
		internal void o()
		{
			base.BaseSuspendSort();
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00040205 File Offset: 0x0003E405
		internal void p()
		{
			base.BaseResumeSort();
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0004020D File Offset: 0x0003E40D
		protected override CollectionChangingAction OnSortSettingsChanging(CollectionChangeType change, JanusSortFieldBase sortField)
		{
			if (this.GridEX != null && !this.GridEX.UpdateData())
			{
				return CollectionChangingAction.CancelNoError;
			}
			return CollectionChangingAction.Continue;
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x00040227 File Offset: 0x0003E427
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x00040244 File Offset: 0x0003E444
		[Category("Format Styles")]
		[Description("Format settings used to draw the caption of the table in the 'Group By Box'.")]
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		public GridEXFormatStyle GroupByBoxInfoFormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.a;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (value != this.a)
				{
					if (value.a())
					{
						if (this.GridEX == null || this.GridEX != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.a != null && this.a.a == this)
					{
						this.a.a = null;
					}
					this.a = value;
					this.d();
				}
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x000402CC File Offset: 0x0003E4CC
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x000402EC File Offset: 0x0003E4EC
		[Description("Format settings used to draw cells in rows that belong to the table. ")]
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		[Category("Format Styles")]
		public GridEXFormatStyle RowFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.b;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (value != this.b)
				{
					if (value.a())
					{
						if (this.GridEX == null || this.GridEX != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.b != null && this.b.a == this)
					{
						this.b.a = null;
					}
					this.b = value;
					this.d();
				}
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x00040374 File Offset: 0x0003E574
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x00040394 File Offset: 0x0003E594
		[Description("Format settings used to draw row headers that belongs to the table.")]
		[Category("Format Styles")]
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		public GridEXFormatStyle RowHeaderFormatStyle
		{
			get
			{
				if (this.c == null)
				{
					this.c = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.c;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (value != this.c)
				{
					if (value.a())
					{
						if (this.GridEX == null || value.GridEX != this.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.c != null && this.c.a == this)
					{
						this.c.a = null;
					}
					this.c = value;
					this.d();
				}
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0004041C File Offset: 0x0003E61C
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x0004043C File Offset: 0x0003E63C
		[Description("Format settings used to draw column and row headers that belongs to the table.")]
		[Category("Format Styles")]
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		public GridEXFormatStyle HeaderFormatStyle
		{
			get
			{
				if (this.d == null)
				{
					this.d = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.d;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (value != this.d)
				{
					if (value.a())
					{
						if (this.GridEX == null || value.GridEX != this.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.d != null && this.d.a == this)
					{
						this.d.a = null;
					}
					this.d = value;
					this.d();
				}
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x000404C4 File Offset: 0x0003E6C4
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x000404E4 File Offset: 0x0003E6E4
		[Category("Format Styles")]
		[Description("Format settings used to draw table headers.")]
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		public GridEXFormatStyle TableHeaderFormatStyle
		{
			get
			{
				if (this.e == null)
				{
					this.e = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.e;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (value != this.e)
				{
					if (value.a())
					{
						if (this.GridEX == null || value.GridEX != this.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.e != null && this.e.a == this)
					{
						this.e.a = null;
					}
					this.e = value;
					this.d();
				}
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x0004056C File Offset: 0x0003E76C
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x0004058C File Offset: 0x0003E78C
		[Description("Format settings used to draw alternating rows in the table.")]
		[Category("Format Styles")]
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		public GridEXFormatStyle AlternatingRowFormatStyle
		{
			get
			{
				if (this.f == null)
				{
					this.f = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.f;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (this.f != value)
				{
					if (value.a())
					{
						if (this.GridEX == null || this.GridEX != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.f != null && this.f.a == this)
					{
						this.f.a = null;
					}
					this.f = value;
					this.d();
				}
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x00040614 File Offset: 0x0003E814
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x00040634 File Offset: 0x0003E834
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		[Description("Format settings used to draw group header rows that belong to the table.")]
		[Category("Format Styles")]
		public GridEXFormatStyle GroupRowFormatStyle
		{
			get
			{
				if (this.g == null)
				{
					this.g = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.g;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (this.g != value)
				{
					if (value.a())
					{
						if (this.GridEX == null || this.GridEX != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.g != null && this.g.a == this)
					{
						this.g.a = null;
					}
					this.g = value;
					this.d();
				}
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x000406BC File Offset: 0x0003E8BC
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x000406DC File Offset: 0x0003E8DC
		[Category("Format Styles")]
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		[Description("Format settings used to draw group total rows that belongs to the table.")]
		public GridEXFormatStyle GroupTotalRowFormatStyle
		{
			get
			{
				if (this.h == null)
				{
					this.h = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.h;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (this.h != value)
				{
					if (value.a())
					{
						if (this.GridEX == null || this.GridEX != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.h != null && this.h.a == this)
					{
						this.h.a = null;
					}
					this.h = value;
					this.d();
				}
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x00040764 File Offset: 0x0003E964
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x00040784 File Offset: 0x0003E984
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		[Category("Format Styles")]
		[Description("Format settings used to draw cells in the total row for the table.")]
		public GridEXFormatStyle TotalRowFormatStyle
		{
			get
			{
				if (this.i == null)
				{
					this.i = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.i;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (this.i != value)
				{
					if (value.a())
					{
						if (this.GridEX == null || this.GridEX != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.i != null && this.i.a == this)
					{
						this.i.a = null;
					}
					this.i = value;
					this.d();
				}
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x0004080C File Offset: 0x0003EA0C
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x0004082C File Offset: 0x0003EA2C
		[Description("Format settings used to draw cells in the new row(s) that belong to the table.")]
		[Category("Format Styles")]
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		public GridEXFormatStyle NewRowFormatStyle
		{
			get
			{
				if (this.j == null)
				{
					this.j = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.j;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (this.j != value)
				{
					if (value.a())
					{
						if (this.GridEX == null || this.GridEX != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.j != null && this.j.a == this)
					{
						this.j.a = null;
					}
					this.j = value;
					this.d();
				}
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x000408B4 File Offset: 0x0003EAB4
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x000408D4 File Offset: 0x0003EAD4
		[Description("Format settings used to draw previews rows under the rows that belongs to the table.")]
		[Category("Format Styles")]
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		public GridEXFormatStyle PreviewRowFormatStyle
		{
			get
			{
				if (this.k == null)
				{
					this.k = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.k;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (this.k != value)
				{
					if (value.a())
					{
						if (this.GridEX == null || this.GridEX != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.k != null && this.k.a == this)
					{
						this.k.a = null;
					}
					this.k = value;
					this.d();
				}
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x0004095C File Offset: 0x0003EB5C
		GridEX IFormatStyleOwner.GridEX
		{
			get
			{
				return this.GridEX;
			}
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00040964 File Offset: 0x0003EB64
		void IFormatStyleOwner.InvalidateFormatStyleLayout()
		{
			this.d();
		}

		// Token: 0x0400020A RID: 522
		private const string _Deleted;

		// Token: 0x0400020B RID: 523
		private GridEX a;

		// Token: 0x0400020C RID: 524
		private GridEXColumnSetCollection a;

		// Token: 0x0400020D RID: 525
		private CellLayoutMode a;

		// Token: 0x0400020E RID: 526
		private InheritableBoolean a;

		// Token: 0x0400020F RID: 527
		private int a = 2;

		// Token: 0x04000210 RID: 528
		private int b = 16;

		// Token: 0x04000211 RID: 529
		private PropertyDescriptor a;

		// Token: 0x04000212 RID: 530
		private bool a;

		// Token: 0x04000213 RID: 531
		private string a = global::a.a("");

		// Token: 0x04000214 RID: 532
		private int c = 3;

		// Token: 0x04000215 RID: 533
		private int d = 1;

		// Token: 0x04000216 RID: 534
		private InheritableBoolean b;

		// Token: 0x04000217 RID: 535
		private int e = 1;

		// Token: 0x04000218 RID: 536
		private InheritableBoolean c;

		// Token: 0x04000219 RID: 537
		private int f = -1;

		// Token: 0x0400021A RID: 538
		private Color a = Color.Empty;

		// Token: 0x0400021B RID: 539
		private GridLines a;

		// Token: 0x0400021C RID: 540
		private GridLineStyle a;

		// Token: 0x0400021D RID: 541
		private Pen a;

		// Token: 0x0400021E RID: 542
		private InheritableBoolean d;

		// Token: 0x0400021F RID: 543
		private InheritableBoolean e;

		// Token: 0x04000220 RID: 544
		private InheritableBoolean f;

		// Token: 0x04000221 RID: 545
		private GridEXFormatConditionCollection a;

		// Token: 0x04000222 RID: 546
		private int g = -1;

		// Token: 0x04000223 RID: 547
		private GridEXFormatCondition a;

		// Token: 0x04000224 RID: 548
		private bool b;

		// Token: 0x04000225 RID: 549
		private bool c;

		// Token: 0x04000226 RID: 550
		private string b = global::a.a("");

		// Token: 0x04000227 RID: 551
		internal bool d;

		// Token: 0x04000228 RID: 552
		internal JNSEA a;

		// Token: 0x04000229 RID: 553
		private InheritableBoolean g;

		// Token: 0x0400022A RID: 554
		private InheritableBoolean h;

		// Token: 0x0400022B RID: 555
		private InheritableBoolean i;

		// Token: 0x0400022C RID: 556
		private string c = global::a.a("");

		// Token: 0x0400022D RID: 557
		private InheritableBoolean j;

		// Token: 0x0400022E RID: 558
		private int h = -1;

		// Token: 0x0400022F RID: 559
		private string d = global::a.a("");

		// Token: 0x04000230 RID: 560
		private bool e = true;

		// Token: 0x04000231 RID: 561
		private object a;

		// Token: 0x04000232 RID: 562
		private string e;

		// Token: 0x04000233 RID: 563
		private CellToolTip a;

		// Token: 0x04000234 RID: 564
		private RowHeaderContent a;

		// Token: 0x04000235 RID: 565
		private InheritableBoolean k;

		// Token: 0x04000236 RID: 566
		private GridEXFormatStyle a;

		// Token: 0x04000237 RID: 567
		private GridEXFormatStyle b;

		// Token: 0x04000238 RID: 568
		private GridEXFormatStyle c;

		// Token: 0x04000239 RID: 569
		private GridEXFormatStyle d;

		// Token: 0x0400023A RID: 570
		private GridEXFormatStyle e;

		// Token: 0x0400023B RID: 571
		private GridEXFormatStyle f;

		// Token: 0x0400023C RID: 572
		private GridEXFormatStyle g;

		// Token: 0x0400023D RID: 573
		private GridEXFormatStyle h;

		// Token: 0x0400023E RID: 574
		private GridEXFormatStyle i;

		// Token: 0x0400023F RID: 575
		private GridEXFormatStyle j;

		// Token: 0x04000240 RID: 576
		private GridEXFormatStyle k;
	}
}
