using System;
using System.ComponentModel;
using System.Data;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x0200008A RID: 138
	internal class ReportDataRelationPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0001E88C File Offset: 0x0001D88C
		public DataRelation Relation
		{
			get
			{
				return this.relation;
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001E8A4 File Offset: 0x0001D8A4
		internal ReportDataRelationPropertyDescriptor(DataRelation dataRelation) : base(dataRelation.RelationName, null)
		{
			this.relation = dataRelation;
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0001E8C0 File Offset: 0x0001D8C0
		public override Type ComponentType
		{
			get
			{
				return typeof(CrystalReportDataRowView);
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0001E8DC File Offset: 0x0001D8DC
		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0001E8F0 File Offset: 0x0001D8F0
		public override Type PropertyType
		{
			get
			{
				return typeof(IBindingList);
			}
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0001E90C File Offset: 0x0001D90C
		public override bool Equals(object other)
		{
			bool result;
			if (other is ReportDataRelationPropertyDescriptor)
			{
				ReportDataRelationPropertyDescriptor reportDataRelationPropertyDescriptor = (ReportDataRelationPropertyDescriptor)other;
				result = (reportDataRelationPropertyDescriptor.Relation == this.Relation);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0001E948 File Offset: 0x0001D948
		public override int GetHashCode()
		{
			return this.Relation.GetHashCode();
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001E968 File Offset: 0x0001D968
		public override bool CanResetValue(object component)
		{
			return false;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001E97C File Offset: 0x0001D97C
		public override object GetValue(object component)
		{
			CrystalReportDataRowView crystalReportDataRowView = (CrystalReportDataRowView)component;
			return crystalReportDataRowView.DataRowView.CreateChildView(this.relation);
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001E9A6 File Offset: 0x0001D9A6
		public override void ResetValue(object component)
		{
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001E9A9 File Offset: 0x0001D9A9
		public override void SetValue(object component, object value)
		{
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0001E9AC File Offset: 0x0001D9AC
		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}

		// Token: 0x04000453 RID: 1107
		private DataRelation relation;
	}
}
