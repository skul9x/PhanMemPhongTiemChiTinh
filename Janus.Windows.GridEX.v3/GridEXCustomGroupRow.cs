using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Design;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000AE RID: 174
	public class GridEXCustomGroupRow : JanusCustomGroupRowBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x0600136F RID: 4975 RVA: 0x0007B230 File Offset: 0x00079430
		public GridEXCustomGroupRow() : this(global::a.a(""), null)
		{
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x0007B243 File Offset: 0x00079443
		public GridEXCustomGroupRow(string groupCaption) : this(groupCaption, null)
		{
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x0007B24D File Offset: 0x0007944D
		public GridEXCustomGroupRow(string groupCaption, GridEXFilterCondition condition)
		{
			this.GroupCaption = groupCaption;
			this.Condition = condition;
			this.a();
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x0007B269 File Offset: 0x00079469
		public GridEXCustomGroupRow(GridEXColumn column, object value)
		{
			if (value != null)
			{
				this.GroupCaption = value.ToString();
			}
			this.Condition = new GridEXFilterCondition(column, ConditionOperator.Equal, value);
			this.a();
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x0007B294 File Offset: 0x00079494
		public GridEXCustomGroupRow(string groupCaption, GridEXColumn column, object value)
		{
			this.GroupCaption = groupCaption;
			this.Condition = new GridEXFilterCondition(column, ConditionOperator.Equal, value);
			this.a();
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x0007B2B7 File Offset: 0x000794B7
		private void a()
		{
			this.a = -1;
			this.a = global::a.a("");
			this.a = null;
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x0007B2D8 File Offset: 0x000794D8
		internal GridEXTable a()
		{
			if (this.a != null)
			{
				return this.a;
			}
			GridEXCustomGroup gridEXCustomGroup = base.CollectionOwner as GridEXCustomGroup;
			if (gridEXCustomGroup != null)
			{
				return gridEXCustomGroup.a();
			}
			return null;
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001376 RID: 4982 RVA: 0x0007B30B File Offset: 0x0007950B
		// (set) Token: 0x06001377 RID: 4983 RVA: 0x0007B313 File Offset: 0x00079513
		[DefaultValue("")]
		public string GroupCaption
		{
			get
			{
				return base.BaseGroupCaption;
			}
			set
			{
				base.BaseGroupCaption = value;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001378 RID: 4984 RVA: 0x0007B31C File Offset: 0x0007951C
		// (set) Token: 0x06001379 RID: 4985 RVA: 0x0007B324 File Offset: 0x00079524
		[DefaultValue(-1)]
		public int GroupImageIndex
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
					if (this.a != -1)
					{
						this.a = global::a.a("");
					}
				}
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x0600137A RID: 4986 RVA: 0x0007B34F File Offset: 0x0007954F
		// (set) Token: 0x0600137B RID: 4987 RVA: 0x0007B357 File Offset: 0x00079557
		[DefaultValue("")]
		public string GroupImageKey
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
					if (!string.IsNullOrEmpty(this.a))
					{
						this.a = -1;
					}
				}
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x0600137C RID: 4988 RVA: 0x0007B391 File Offset: 0x00079591
		// (set) Token: 0x0600137D RID: 4989 RVA: 0x0007B399 File Offset: 0x00079599
		[DefaultValue(null)]
		public Image GroupImage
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

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x0007B3A2 File Offset: 0x000795A2
		// (set) Token: 0x0600137F RID: 4991 RVA: 0x0007B3AA File Offset: 0x000795AA
		[DefaultValue(false)]
		public bool ShowRemainingRows
		{
			get
			{
				return base.BaseShowRemainingRows;
			}
			set
			{
				base.BaseShowRemainingRows = value;
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06001380 RID: 4992 RVA: 0x0007B3B3 File Offset: 0x000795B3
		// (set) Token: 0x06001381 RID: 4993 RVA: 0x0007B3C0 File Offset: 0x000795C0
		[DefaultValue(null)]
		[Description("The condition that rows need to meet to belong to the group row.")]
		[Editor(typeof(FilterConditionEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(FilterConditionConverter))]
		public GridEXFilterCondition Condition
		{
			get
			{
				return (GridEXFilterCondition)base.BaseCondition;
			}
			set
			{
				base.BaseCondition = value;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001382 RID: 4994 RVA: 0x0007B3C9 File Offset: 0x000795C9
		// (set) Token: 0x06001383 RID: 4995 RVA: 0x0007B3D1 File Offset: 0x000795D1
		[DefaultValue(false)]
		public bool ShowWhenEmpty
		{
			get
			{
				return base.BaseShowWhenEmpty;
			}
			set
			{
				base.BaseShowWhenEmpty = value;
			}
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x0007B3DC File Offset: 0x000795DC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader janusReader)
		{
			this.ShowWhenEmpty = (bool)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒼᓑᓘᓠᓀᓑᓎᓗᒮᓖᓙᓝᓢ"), typeof(bool), false);
			this.ShowRemainingRows = (bool)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒼᓑᓘᓠᒻᓎᓖᓊᓒᓗᓒᓗᓐᒻᓘᓠᓜ"), typeof(bool), false);
			this.GroupCaption = (string)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒰᓛᓘᓞᓙᒬᓊᓙᓝᓒᓘᓗ"), typeof(string), global::a.a(""));
			this.a = (Image)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (string)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (int)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			PropertyValue propertyValue = janusReader[global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				GridEXFilterCondition gridEXFilterCondition = new GridEXFilterCondition();
				gridEXFilterCondition.a = this.a();
				propertyValue.DeserializeObject(gridEXFilterCondition);
				gridEXFilterCondition.a = null;
				this.Condition = gridEXFilterCondition;
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001385 RID: 4997 RVA: 0x0007B529 File Offset: 0x00079729
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("ᒻᓘᓠ") + this.Index;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001386 RID: 4998 RVA: 0x0007B545 File Offset: 0x00079745
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x0007B548 File Offset: 0x00079748
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x0007B54C File Offset: 0x0007974C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter janusWriter)
		{
			if (this.ShowWhenEmpty)
			{
				janusWriter.AddValue(global::a.a("ᒼᓑᓘᓠᓀᓑᓎᓗᒮᓖᓙᓝᓢ"), this.ShowWhenEmpty);
			}
			if (!string.IsNullOrEmpty(this.GroupCaption))
			{
				janusWriter.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒬᓊᓙᓝᓒᓘᓗ"), this.GroupCaption);
			}
			if (this.a != null)
			{
				janusWriter.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎ"), this.a);
			}
			if (!string.IsNullOrEmpty(this.a))
			{
				janusWriter.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎᒴᓎᓢ"), this.a);
			}
			if (this.a != -1)
			{
				janusWriter.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.a);
			}
			if (this.Condition != null)
			{
				janusWriter.AddValue(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.Condition);
			}
			if (this.ShowRemainingRows)
			{
				janusWriter.AddValue(global::a.a("ᒼᓑᓘᓠᒻᓎᓖᓊᓒᓗᓒᓗᓐᒻᓘᓠᓜ"), this.ShowRemainingRows);
			}
		}

		// Token: 0x040006D6 RID: 1750
		private int a;

		// Token: 0x040006D7 RID: 1751
		private Image a;

		// Token: 0x040006D8 RID: 1752
		private string a;

		// Token: 0x040006D9 RID: 1753
		internal GridEXTable a;
	}
}
