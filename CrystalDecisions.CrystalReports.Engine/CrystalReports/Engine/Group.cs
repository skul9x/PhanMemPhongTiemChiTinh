using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000032 RID: 50
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class Group : EngineObjectBase
	{
		// Token: 0x06000179 RID: 377 RVA: 0x00006AF0 File Offset: 0x00005AF0
		internal Group()
		{
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00006AFC File Offset: 0x00005AFC
		private ISCRGroup RasGroup
		{
			get
			{
				return (ISCRGroup)base.RasObject;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00006B1C File Offset: 0x00005B1C
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00006B54 File Offset: 0x00005B54
		public virtual FieldDefinition ConditionField
		{
			get
			{
				ISCRField conditionField = this.RasGroup.ConditionField;
				return (FieldDefinition)base.EngineObjectFactory.GetEngineObject(TypeConverter.EROMFieldToDNETFieldDefinition(conditionField), conditionField);
			}
			set
			{
				Group group = this.RasGroup.Clone(true);
				group.ConditionField = (ISCRField)value.RasObject;
				base.RasDocument.DataDefController.GroupController.Modify(this.RasGroup, group);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00006BA0 File Offset: 0x00005BA0
		public virtual GroupOptions GroupOptions
		{
			get
			{
				ISCRGroupOptions options = this.RasGroup.Options;
				Type typeFromHandle;
				if (options is ISCRDateGroupOptions)
				{
					typeFromHandle = typeof(DateTimeGroupOptions);
				}
				else
				{
					typeFromHandle = typeof(GroupOptions);
				}
				GroupOptions groupOptions = (GroupOptions)base.EngineObjectFactory.GetEngineObject(typeFromHandle, options);
				groupOptions.RasGroup = this.RasGroup;
				return groupOptions;
			}
		}
	}
}
