using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200004E RID: 78
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class RunningTotalFieldDefinition : SummaryFieldDefinition
	{
		// Token: 0x060002E8 RID: 744 RVA: 0x0000E53D File Offset: 0x0000D53D
		internal RunningTotalFieldDefinition()
		{
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000E548 File Offset: 0x0000D548
		private ISCRRunningTotalField RasRunningTotalField
		{
			get
			{
				return (ISCRRunningTotalField)base.RasObject;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000E568 File Offset: 0x0000D568
		public virtual object EvaluationCondition
		{
			get
			{
				return this.ConvertCondition(this.RasRunningTotalField.EvaluateCondition);
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0000E58C File Offset: 0x0000D58C
		public virtual RunningTotalCondition EvaluationConditionType
		{
			get
			{
				return SummaryConverter.EROMRunningTotalConditionToDNETRunningTotalCondition(this.RasRunningTotalField.EvaluateConditionType);
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060002EC RID: 748 RVA: 0x0000E5B0 File Offset: 0x0000D5B0
		[Obsolete("RunningTotalFieldDefinition does not support Group property.")]
		public override Group Group
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0000E5C4 File Offset: 0x0000D5C4
		public override string Name
		{
			get
			{
				return this.RasRunningTotalField.Name;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060002EE RID: 750 RVA: 0x0000E5E4 File Offset: 0x0000D5E4
		public override SummaryOperation Operation
		{
			get
			{
				return SummaryConverter.EROMSummaryOperationToDNETSummaryOperation(this.RasRunningTotalField.Operation);
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060002EF RID: 751 RVA: 0x0000E608 File Offset: 0x0000D608
		public override int OperationParameter
		{
			get
			{
				return this.RasRunningTotalField.OperationParameter;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000E628 File Offset: 0x0000D628
		public virtual object ResetCondition
		{
			get
			{
				return this.ConvertCondition(this.RasRunningTotalField.ResetCondition);
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000E64C File Offset: 0x0000D64C
		public virtual RunningTotalCondition ResetConditionType
		{
			get
			{
				return SummaryConverter.EROMRunningTotalConditionToDNETRunningTotalCondition(this.RasRunningTotalField.ResetConditionType);
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000E670 File Offset: 0x0000D670
		public override FieldDefinition SecondarySummarizedField
		{
			get
			{
				ISCRField secondarySummarizedField = this.RasRunningTotalField.SecondarySummarizedField;
				FieldDefinition result;
				if (secondarySummarizedField == null)
				{
					result = null;
				}
				else
				{
					result = (FieldDefinition)base.EngineObjectFactory.GetEngineObject(TypeConverter.EROMFieldToDNETFieldDefinition(secondarySummarizedField), secondarySummarizedField);
				}
				return result;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000E6B8 File Offset: 0x0000D6B8
		public override FieldDefinition SummarizedField
		{
			get
			{
				ISCRField summarizedField = this.RasRunningTotalField.SummarizedField;
				return (FieldDefinition)base.EngineObjectFactory.GetEngineObject(TypeConverter.EROMFieldToDNETFieldDefinition(summarizedField), summarizedField);
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000E6F0 File Offset: 0x0000D6F0
		private object ConvertCondition(object condition)
		{
			object result;
			if (condition == null)
			{
				result = null;
			}
			else if (condition is ISCRField)
			{
				result = base.EngineObjectFactory.GetEngineObject(TypeConverter.EROMFieldToDNETFieldDefinition((ISCRField)condition), condition);
			}
			else if (condition is ISCRGroup)
			{
				result = base.EngineObjectFactory.GetEngineObject(typeof(Group), condition);
			}
			else
			{
				if (!(condition is string))
				{
					throw new NotSupportedException();
				}
				result = condition;
			}
			return result;
		}
	}
}
