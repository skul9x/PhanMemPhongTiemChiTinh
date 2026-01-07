using System;
using System.Collections;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000EE RID: 238
	public class GridEXGroupHeaderTotalCollection : JanusGroupTotalCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001707 RID: 5895 RVA: 0x0008CEB7 File Offset: 0x0008B0B7
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001708 RID: 5896 RVA: 0x0008CEBA File Offset: 0x0008B0BA
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001709 RID: 5897 RVA: 0x0008CEBD File Offset: 0x0008B0BD
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕ");
			}
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x0008CECC File Offset: 0x0008B0CC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕ") + num])
			{
				GridEXGroupHeaderTotal gridEXGroupHeaderTotal = new GridEXGroupHeaderTotal();
				this.Add(gridEXGroupHeaderTotal);
				propertyValue.DeserializeObject(gridEXGroupHeaderTotal);
				num++;
			}
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x0008CF30 File Offset: 0x0008B130
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXGroupHeaderTotal value = (GridEXGroupHeaderTotal)obj;
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕ") + num, value);
				num++;
			}
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x0008CFA0 File Offset: 0x0008B1A0
		internal GridEXGroupHeaderTotalCollection(GridEXTable table) : base(table)
		{
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x0600170D RID: 5901 RVA: 0x0008CFA9 File Offset: 0x0008B1A9
		public GridEXTable Table
		{
			get
			{
				return (GridEXTable)base.BaseTable;
			}
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x0008CFB6 File Offset: 0x0008B1B6
		public void Add(GridEXGroupHeaderTotal groupHeaderTotal)
		{
			base.BaseAdd(groupHeaderTotal);
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x0008CFC0 File Offset: 0x0008B1C0
		public void AddRange(GridEXGroupHeaderTotal[] groupHeaderTotals)
		{
			foreach (GridEXGroupHeaderTotal gridEXGroupHeaderTotal in groupHeaderTotals)
			{
				if (gridEXGroupHeaderTotal == null)
				{
					throw new ArgumentNullException();
				}
				base.BaseAdd(gridEXGroupHeaderTotal);
			}
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x0008CFF0 File Offset: 0x0008B1F0
		public void Remove(GridEXGroupHeaderTotal groupTotal)
		{
			base.BaseRemove(groupTotal);
		}

		// Token: 0x17000455 RID: 1109
		public GridEXGroupHeaderTotal this[int index]
		{
			get
			{
				return (GridEXGroupHeaderTotal)base.BaseGet(index);
			}
		}

		// Token: 0x17000456 RID: 1110
		public GridEXGroupHeaderTotal this[string key]
		{
			get
			{
				return (GridEXGroupHeaderTotal)base.BaseGet(key);
			}
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x0008D015 File Offset: 0x0008B215
		public int IndexOf(GridEXGroupHeaderTotal groupHeaderTotal)
		{
			return ((IList)this).IndexOf(groupHeaderTotal);
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x0008D01E File Offset: 0x0008B21E
		internal GridEX a()
		{
			if (this.Table != null)
			{
				return this.Table.GridEX;
			}
			return null;
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x0008D035 File Offset: 0x0008B235
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.a();
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x0008D043 File Offset: 0x0008B243
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			this.a();
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x0008D053 File Offset: 0x0008B253
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			this.a();
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x0008D064 File Offset: 0x0008B264
		internal void a()
		{
			if (this.Table != null && this.Table.Groups.Count > 0)
			{
				GridEX gridEX = this.Table.GridEX;
				if (gridEX != null)
				{
					gridEX.Refetch();
				}
			}
		}
	}
}
