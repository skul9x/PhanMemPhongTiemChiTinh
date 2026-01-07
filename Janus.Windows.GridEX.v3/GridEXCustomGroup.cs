using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Data;
using Janus.Windows.GridEX.Design;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000A8 RID: 168
	public class GridEXCustomGroup : JanusCustomGroupBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x0600131C RID: 4892 RVA: 0x00079FCC File Offset: 0x000781CC
		public GridEXCustomGroup()
		{
			this.a = null;
			this.a = true;
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00079FE2 File Offset: 0x000781E2
		internal GridEXTable a()
		{
			if (this.a != null)
			{
				return this.a;
			}
			return base.CollectionOwner as GridEXTable;
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x00079FFE File Offset: 0x000781FE
		// (set) Token: 0x0600131F RID: 4895 RVA: 0x0007A00B File Offset: 0x0007820B
		public CustomGroupType CustomGroupType
		{
			get
			{
				return JNSDA.a(base.BaseCustomGroupType);
			}
			set
			{
				base.BaseCustomGroupType = JNSDA.a(value);
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x0007A01C File Offset: 0x0007821C
		// (set) Token: 0x06001321 RID: 4897 RVA: 0x0007A058 File Offset: 0x00078258
		[Editor(typeof(CompositeColumnsEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[TypeConverter(typeof(CompositeColumnConverter))]
		public GridEXColumn[] CompositeColumns
		{
			get
			{
				JanusFieldBase[] baseCompositeFields = base.BaseCompositeFields;
				if (baseCompositeFields == null)
				{
					return null;
				}
				GridEXColumn[] array = new GridEXColumn[baseCompositeFields.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = (GridEXColumn)baseCompositeFields[i];
				}
				return array;
			}
			set
			{
				base.BaseCompositeFields = value;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x0007A064 File Offset: 0x00078264
		// (set) Token: 0x06001323 RID: 4899 RVA: 0x0007A0DC File Offset: 0x000782DC
		public string HeaderCaption
		{
			get
			{
				if (this.a != null)
				{
					return this.a;
				}
				if (this.CustomGroupType == CustomGroupType.CompositeColumns)
				{
					GridEXColumn[] compositeColumns = this.CompositeColumns;
					string text = global::a.a("");
					if (compositeColumns != null)
					{
						for (int i = 0; i < compositeColumns.Length; i++)
						{
							if (i > 0)
							{
								text += global::a.a("ᒉᒖᒉ");
							}
							text += compositeColumns[i].Caption;
						}
					}
					return text;
				}
				return global::a.a("");
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x0007A0E5 File Offset: 0x000782E5
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void ResetHeaderCaption()
		{
			this.HeaderCaption = null;
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x0007A0EE File Offset: 0x000782EE
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public bool ShouldSerializeHeaderCaption()
		{
			return this.a != null;
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x0007A0FC File Offset: 0x000782FC
		// (set) Token: 0x06001327 RID: 4903 RVA: 0x0007A104 File Offset: 0x00078304
		public bool ShowInFieldChooser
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
					GridEX gridEX = this.a();
					if (gridEX != null)
					{
						gridEX.V();
					}
				}
			}
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x0007A134 File Offset: 0x00078334
		internal GridEX a()
		{
			GridEXTable gridEXTable = this.a();
			if (gridEXTable != null)
			{
				return gridEXTable.GridEX;
			}
			return null;
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x0007A153 File Offset: 0x00078353
		public GridEXCustomGroupRowCollection GroupRows
		{
			get
			{
				return (GridEXCustomGroupRowCollection)base.BaseGroupRows;
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x0007A160 File Offset: 0x00078360
		// (set) Token: 0x0600132B RID: 4907 RVA: 0x0007A168 File Offset: 0x00078368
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

		// Token: 0x0600132C RID: 4908 RVA: 0x0007A171 File Offset: 0x00078371
		protected override JanusCustomGroupRowCollectionBase CreateGroupRows()
		{
			return new GridEXCustomGroupRowCollection(this);
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x0007A17C File Offset: 0x0007837C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader janusReader)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒱᓎᓊᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗ"), typeof(string), null);
			this.Key = (string)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.CustomGroupType = (CustomGroupType)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙᒽᓢᓙᓎ"), typeof(CustomGroupType), CustomGroupType.ConditionalGroupRows);
			int num = (int)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒬᓘᓖᓙᓘᓜᓒᓝᓎᒬᓘᓕᓞᓖᓗᓜᒵᓎᓗᓐᓝᓑ"), typeof(int), -1);
			GridEXTable gridEXTable = this.a();
			if (num >= 0 && gridEXTable != null)
			{
				GridEXColumn[] array = new GridEXColumn[num];
				for (int i = 0; i < num; i++)
				{
					int num2 = (int)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒬᓘᓖᓙᓘᓜᓒᓝᓎᒬᓘᓕᓞᓖᓗ") + i, typeof(int), -1);
					if (num2 >= 0 && num2 < gridEXTable.Columns.Count)
					{
						array[i] = gridEXTable.Columns[num2];
					}
				}
				this.CompositeColumns = array;
			}
			janusReader.DeserializeObject(global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᓜ"), this.GroupRows);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒼᓑᓘᓠᒲᓗᒯᓒᓎᓕᓍᒬᓑᓘᓘᓜᓎᓛ"), typeof(bool), true);
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x0007A2EF File Offset: 0x000784EF
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙ") + this.Index;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x0007A30B File Offset: 0x0007850B
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x0007A30E File Offset: 0x0007850E
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x0007A314 File Offset: 0x00078514
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter janusWriter)
		{
			GridEXColumn[] compositeColumns = this.CompositeColumns;
			if (compositeColumns != null)
			{
				janusWriter.AddValue(global::a.a("ᒬᓘᓖᓙᓘᓜᓒᓝᓎᒬᓘᓕᓞᓖᓗᓜᒵᓎᓗᓐᓝᓑ"), compositeColumns.Length);
				for (int i = 0; i < compositeColumns.Length; i++)
				{
					janusWriter.AddValue(global::a.a("ᒬᓘᓖᓙᓘᓜᓒᓝᓎᒬᓘᓕᓞᓖᓗ") + i, compositeColumns[i].Index);
				}
			}
			if (this.CustomGroupType != CustomGroupType.ConditionalGroupRows)
			{
				janusWriter.AddValue(global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙᒽᓢᓙᓎ"), this.CustomGroupType);
			}
			if (!string.IsNullOrEmpty(this.Key))
			{
				janusWriter.AddValue(global::a.a("ᒴᓎᓢ"), this.Key);
			}
			if (this.GroupRows.Count > 0)
			{
				janusWriter.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᓜ"), this.GroupRows);
			}
			if (this.a != null)
			{
				janusWriter.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗ"), this.a);
			}
			if (!this.ShowInFieldChooser)
			{
				janusWriter.AddValue(global::a.a("ᒼᓑᓘᓠᒲᓗᒯᓒᓎᓕᓍᒬᓑᓘᓘᓜᓎᓛ"), this.ShowInFieldChooser);
			}
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x0007A424 File Offset: 0x00078624
		internal void a()
		{
			if (base.BaseCompositeFields != null)
			{
				bool flag = false;
				foreach (JanusFieldBase janusFieldBase in base.BaseCompositeFields)
				{
					GridEXColumn gridEXColumn = janusFieldBase as GridEXColumn;
					if (gridEXColumn != null && gridEXColumn.a() == null)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					List<JanusFieldBase> list = new List<JanusFieldBase>();
					foreach (JanusFieldBase janusFieldBase2 in base.BaseCompositeFields)
					{
						if (((IJanusField)janusFieldBase2).Table != null)
						{
							list.Add(janusFieldBase2);
						}
					}
					if (list.Count == 0)
					{
						base.BaseCompositeFields = null;
					}
					else
					{
						base.BaseCompositeFields = list.ToArray();
					}
				}
			}
			foreach (object obj in this.GroupRows)
			{
				GridEXCustomGroupRow gridEXCustomGroupRow = (GridEXCustomGroupRow)obj;
				if (gridEXCustomGroupRow.Condition != null)
				{
					gridEXCustomGroupRow.Condition.b();
				}
			}
		}

		// Token: 0x040006CA RID: 1738
		private string a;

		// Token: 0x040006CB RID: 1739
		private bool a;

		// Token: 0x040006CC RID: 1740
		internal GridEXTable a;
	}
}
