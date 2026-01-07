using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000055 RID: 85
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class SpecialVarFieldDefinition : FieldDefinition
	{
		// Token: 0x0600032D RID: 813 RVA: 0x0000F16D File Offset: 0x0000E16D
		internal SpecialVarFieldDefinition()
		{
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0000F178 File Offset: 0x0000E178
		private ISCRSpecialField RasSpecialField
		{
			get
			{
				return (ISCRSpecialField)base.RasObject;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000F198 File Offset: 0x0000E198
		public virtual SpecialVarType SpecialVarType
		{
			get
			{
				return FieldConverter.EROMSpecialFieldTypeToDNETSpecialVarType(this.RasSpecialField.SpecialType);
			}
		}
	}
}
