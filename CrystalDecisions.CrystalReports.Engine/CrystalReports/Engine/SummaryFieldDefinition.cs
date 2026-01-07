using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200004D RID: 77
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class SummaryFieldDefinition : FieldDefinition
	{
		// Token: 0x060002E0 RID: 736 RVA: 0x0000E3E9 File Offset: 0x0000D3E9
		internal SummaryFieldDefinition()
		{
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000E3F4 File Offset: 0x0000D3F4
		public override string Name
		{
			get
			{
				return this.FormulaName;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000E40C File Offset: 0x0000D40C
		private ISCRSummaryField RasSummaryField
		{
			get
			{
				return (ISCRSummaryField)base.RasObject;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000E42C File Offset: 0x0000D42C
		public virtual Group Group
		{
			get
			{
				ISCRGroup group = this.RasSummaryField.Group;
				Group result;
				if (group == null)
				{
					result = null;
				}
				else
				{
					result = (Group)base.EngineObjectFactory.GetEngineObject(typeof(Group), group);
				}
				return result;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x0000E478 File Offset: 0x0000D478
		public virtual SummaryOperation Operation
		{
			get
			{
				return SummaryConverter.EROMSummaryOperationToDNETSummaryOperation(this.RasSummaryField.Operation);
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000E49C File Offset: 0x0000D49C
		public virtual int OperationParameter
		{
			get
			{
				return this.RasSummaryField.OperationParameter;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x0000E4BC File Offset: 0x0000D4BC
		public virtual FieldDefinition SecondarySummarizedField
		{
			get
			{
				ISCRGroup secondGroup = this.RasSummaryField.SecondGroup;
				FieldDefinition result;
				if (secondGroup == null)
				{
					result = null;
				}
				else
				{
					ISCRField conditionField = secondGroup.ConditionField;
					result = (FieldDefinition)base.EngineObjectFactory.GetEngineObject(TypeConverter.EROMFieldToDNETFieldDefinition(conditionField), conditionField);
				}
				return result;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000E508 File Offset: 0x0000D508
		public virtual FieldDefinition SummarizedField
		{
			get
			{
				ISCRField summarizedField = this.RasSummaryField.SummarizedField;
				return (FieldDefinition)base.EngineObjectFactory.GetEngineObject(TypeConverter.EROMFieldToDNETFieldDefinition(summarizedField), summarizedField);
			}
		}
	}
}
