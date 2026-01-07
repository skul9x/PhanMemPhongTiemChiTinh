using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000020 RID: 32
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class DateTimeGroupOptions : GroupOptions
	{
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00004344 File Offset: 0x00003344
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x0000435C File Offset: 0x0000335C
		public override int Condition
		{
			get
			{
				return (int)this.DateTimeCondition;
			}
			set
			{
				this.DateTimeCondition = (DateTimeCondition)value;
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00004367 File Offset: 0x00003367
		internal DateTimeGroupOptions()
		{
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00004374 File Offset: 0x00003374
		private ISCRDateGroupOptions RasDateGroupOptions
		{
			get
			{
				return (ISCRDateGroupOptions)base.RasObject;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00004394 File Offset: 0x00003394
		// (set) Token: 0x060000DD RID: 221 RVA: 0x000043B8 File Offset: 0x000033B8
		public virtual DateTimeCondition DateTimeCondition
		{
			get
			{
				return GroupOptionsConverter.EROMDateConditionToDNETDateTimeCondition(this.RasDateGroupOptions.DateCondition);
			}
			set
			{
				Group group = base.RasGroup.Clone(true);
				ISCRDateGroupOptions iscrdateGroupOptions = (ISCRDateGroupOptions)group.Options;
				iscrdateGroupOptions.DateCondition = GroupOptionsConverter.DNETDateTimeConditionToEROMDateCondition(value);
				object rasObject = base.RasObject;
				base.RasDocument.DataDefController.GroupController.Modify(base.RasGroup, group);
				base.RasObject = base.RasGroup.Options;
				base.EngineObjectFactory.UpdateEngineObject(base.GetType(), rasObject, base.RasObject);
			}
		}
	}
}
