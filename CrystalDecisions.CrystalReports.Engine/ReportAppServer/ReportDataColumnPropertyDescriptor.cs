using System;
using System.ComponentModel;
using System.Data;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x02000089 RID: 137
	internal class ReportDataColumnPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x06000627 RID: 1575 RVA: 0x0001E6B2 File Offset: 0x0001D6B2
		internal ReportDataColumnPropertyDescriptor(DataColumn dataColumn) : base(dataColumn.ColumnName, null)
		{
			this.column = dataColumn;
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0001E6CC File Offset: 0x0001D6CC
		public DataColumn Column
		{
			get
			{
				return this.column;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0001E6E4 File Offset: 0x0001D6E4
		public override Type ComponentType
		{
			get
			{
				return typeof(CrystalReportDataRowView);
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0001E700 File Offset: 0x0001D700
		public override bool IsReadOnly
		{
			get
			{
				return this.column.ReadOnly;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0001E720 File Offset: 0x0001D720
		public override Type PropertyType
		{
			get
			{
				return this.column.DataType;
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001E740 File Offset: 0x0001D740
		public override bool Equals(object other)
		{
			bool result;
			if (other is ReportDataColumnPropertyDescriptor)
			{
				ReportDataColumnPropertyDescriptor reportDataColumnPropertyDescriptor = (ReportDataColumnPropertyDescriptor)other;
				result = (reportDataColumnPropertyDescriptor.Column == this.Column);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001E77C File Offset: 0x0001D77C
		public override int GetHashCode()
		{
			return this.Column.GetHashCode();
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001E79C File Offset: 0x0001D79C
		public override bool CanResetValue(object component)
		{
			CrystalReportDataRowView crystalReportDataRowView = (CrystalReportDataRowView)component;
			return crystalReportDataRowView.GetColumnValue(this.column) != DBNull.Value;
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001E7CC File Offset: 0x0001D7CC
		public override object GetValue(object component)
		{
			CrystalReportDataRowView crystalReportDataRowView = (CrystalReportDataRowView)component;
			return crystalReportDataRowView.GetColumnValue(this.column);
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001E7F4 File Offset: 0x0001D7F4
		public override void ResetValue(object component)
		{
			CrystalReportDataRowView crystalReportDataRowView = (CrystalReportDataRowView)component;
			crystalReportDataRowView.SetColumnValue(this.column, DBNull.Value);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001E81C File Offset: 0x0001D81C
		public override void SetValue(object component, object value)
		{
			CrystalReportDataRowView crystalReportDataRowView = (CrystalReportDataRowView)component;
			crystalReportDataRowView.SetColumnValue(this.column, value);
			this.OnValueChanged(component, EventArgs.Empty);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001E84C File Offset: 0x0001D84C
		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001E860 File Offset: 0x0001D860
		public override bool IsBrowsable
		{
			get
			{
				return this.column.ColumnMapping != MappingType.Hidden && base.IsBrowsable;
			}
		}

		// Token: 0x04000452 RID: 1106
		private DataColumn column;
	}
}
