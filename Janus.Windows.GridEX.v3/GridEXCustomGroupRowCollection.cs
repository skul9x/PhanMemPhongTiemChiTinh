using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Design;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000AD RID: 173
	[Editor(typeof(CustomGroupRowsEditor), typeof(UITypeEditor))]
	public class GridEXCustomGroupRowCollection : JanusCustomGroupRowCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x06001363 RID: 4963 RVA: 0x0007B0D4 File Offset: 0x000792D4
		internal GridEXCustomGroupRowCollection(GridEXCustomGroup owner) : base(owner)
		{
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x0007B0DD File Offset: 0x000792DD
		public int Add(GridEXCustomGroupRow customGroupRow)
		{
			return base.BaseAdd(customGroupRow);
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x0007B0E6 File Offset: 0x000792E6
		public void Insert(int index, GridEXCustomGroupRow customGroupRow)
		{
			base.BaseInsert(index, customGroupRow);
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x0007B0F0 File Offset: 0x000792F0
		public void Remove(GridEXCustomGroupRow customGroupRow)
		{
			base.BaseRemove(customGroupRow);
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x0007B0F9 File Offset: 0x000792F9
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x170003EA RID: 1002
		public GridEXCustomGroupRow this[int index]
		{
			get
			{
				return (GridEXCustomGroupRow)base.BaseGet(index);
			}
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x0007B110 File Offset: 0x00079310
		internal GridEXTable a()
		{
			GridEXCustomGroup gridEXCustomGroup = this.owner as GridEXCustomGroup;
			if (gridEXCustomGroup != null)
			{
				return gridEXCustomGroup.a();
			}
			return null;
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x0007B134 File Offset: 0x00079334
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader janusReader)
		{
			int num = 0;
			for (PropertyValue propertyValue = janusReader[global::a.a("ᒻᓘᓠ") + num]; propertyValue != null; propertyValue = janusReader[global::a.a("ᒻᓘᓠ") + num])
			{
				GridEXCustomGroupRow gridEXCustomGroupRow = new GridEXCustomGroupRow();
				gridEXCustomGroupRow.a = this.a();
				propertyValue.DeserializeObject(gridEXCustomGroupRow);
				gridEXCustomGroupRow.a = null;
				base.BaseAdd(gridEXCustomGroupRow);
				num++;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x0600136B RID: 4971 RVA: 0x0007B1AC File Offset: 0x000793AC
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x0600136C RID: 4972 RVA: 0x0007B1AF File Offset: 0x000793AF
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x0600136D RID: 4973 RVA: 0x0007B1B2 File Offset: 0x000793B2
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒻᓘᓠ");
			}
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x0007B1C0 File Offset: 0x000793C0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter janusWriter)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXCustomGroupRow value = (GridEXCustomGroupRow)obj;
				janusWriter.AddValue(global::a.a("ᒻᓘᓠ") + num, value);
				num++;
			}
		}
	}
}
