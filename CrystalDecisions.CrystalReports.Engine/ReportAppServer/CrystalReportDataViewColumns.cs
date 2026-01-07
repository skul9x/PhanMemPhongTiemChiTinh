using System;
using System.Collections;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x0200008E RID: 142
	public class CrystalReportDataViewColumns : CollectionBase, ICloneable
	{
		// Token: 0x1700023A RID: 570
		public virtual CrystalReportDataViewColumn this[int index]
		{
			get
			{
				return (CrystalReportDataViewColumn)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00020604 File Offset: 0x0001F604
		public virtual int Add(CrystalReportDataViewColumn value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00020624 File Offset: 0x0001F624
		public virtual int IndexOf(CrystalReportDataViewColumn value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00020642 File Offset: 0x0001F642
		public virtual void Insert(int index, CrystalReportDataViewColumn value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00020653 File Offset: 0x0001F653
		public virtual void Remove(CrystalReportDataViewColumn value)
		{
			base.List.Remove(value);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00020664 File Offset: 0x0001F664
		public virtual bool Contains(CrystalReportDataViewColumn value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00020684 File Offset: 0x0001F684
		public virtual object Clone()
		{
			CrystalReportDataViewColumns crystalReportDataViewColumns = new CrystalReportDataViewColumns();
			foreach (object obj in base.List)
			{
				CrystalReportDataViewColumn crystalReportDataViewColumn = (CrystalReportDataViewColumn)obj;
				CrystalReportDataViewColumn value = (CrystalReportDataViewColumn)crystalReportDataViewColumn.Clone();
				crystalReportDataViewColumns.Add(value);
			}
			return crystalReportDataViewColumns;
		}
	}
}
