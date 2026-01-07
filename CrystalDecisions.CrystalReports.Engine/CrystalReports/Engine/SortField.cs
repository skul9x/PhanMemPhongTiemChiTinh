using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000053 RID: 83
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class SortField : EngineObjectBase
	{
		// Token: 0x06000320 RID: 800 RVA: 0x0000EE19 File Offset: 0x0000DE19
		internal SortField()
		{
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000EE24 File Offset: 0x0000DE24
		// (set) Token: 0x06000322 RID: 802 RVA: 0x0000EE41 File Offset: 0x0000DE41
		private ISCRSort RasSort
		{
			get
			{
				return (ISCRSort)base.RasObject;
			}
			set
			{
				base.EngineObjectFactory.UpdateEngineObject(base.GetType(), base.RasObject, value);
				base.RasObject = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0000EE68 File Offset: 0x0000DE68
		// (set) Token: 0x06000324 RID: 804 RVA: 0x0000EEA0 File Offset: 0x0000DEA0
		public virtual FieldDefinition Field
		{
			get
			{
				ISCRField sortField = this.RasSort.SortField;
				return (FieldDefinition)base.EngineObjectFactory.GetEngineObject(TypeConverter.EROMFieldToDNETFieldDefinition(sortField), sortField);
			}
			set
			{
				int num = base.RasDocument.DataDefController.DataDefinition.Sorts.FindIndexOf(this.RasSort);
				int count = base.RasDocument.DataDefController.DataDefinition.Groups.Count;
				if (num < count && base.RasDocument.DataDefController.GroupController.CanGroupOn((ISCRField)value.RasObject))
				{
					Group group = base.RasDocument.DataDefController.DataDefinition.Groups[num];
					Group group2 = group.Clone(true);
					group2.ConditionField = (ISCRField)value.RasObject;
					base.RasDocument.DataDefController.GroupController.Modify(group, group2);
					this.RasSort.SortField = (ISCRField)value.RasObject;
				}
				else
				{
					ISCRSort iscrsort = this.RasSort.Clone(true);
					iscrsort.SortField = (ISCRField)value.RasObject;
					base.RasDocument.DataDefController.SortController.Remove(this.RasSort);
					base.RasDocument.DataDefController.SortController.Add(num, iscrsort);
					this.RasSort = iscrsort;
				}
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000EFE4 File Offset: 0x0000DFE4
		// (set) Token: 0x06000326 RID: 806 RVA: 0x0000F008 File Offset: 0x0000E008
		public virtual SortDirection SortDirection
		{
			get
			{
				return SortConverter.EROMSortDirectionToDNETSortDirection(this.RasSort.Direction);
			}
			set
			{
				ISCRSort iscrsort = this.RasSort.Clone(true);
				iscrsort.Direction = SortConverter.DNETSortDirectionToEROMSortDirection(value);
				base.RasDocument.DataDefController.SortController.Modify(this.RasSort, iscrsort);
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000F050 File Offset: 0x0000E050
		public virtual SortFieldType SortType
		{
			get
			{
				ISCRField sortField = this.RasSort.SortField;
				ISCRGroups groups = base.RasDocument.DataDefinition.Groups;
				for (int i = 0; i < groups.Count; i++)
				{
					if (sortField.Equals(groups[i].ConditionField))
					{
						return SortFieldType.GroupSortField;
					}
				}
				return SortFieldType.RecordSortField;
			}
		}
	}
}
