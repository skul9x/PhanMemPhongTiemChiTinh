using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200002B RID: 43
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class FieldHeadingObject : TextObject
	{
		// Token: 0x06000136 RID: 310 RVA: 0x000058BE File Offset: 0x000048BE
		internal FieldHeadingObject()
		{
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000058CC File Offset: 0x000048CC
		private ISCRFieldHeadingObject RasFieldHeadingObject
		{
			get
			{
				return (ISCRFieldHeadingObject)base.RasObject;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000138 RID: 312 RVA: 0x000058EC File Offset: 0x000048EC
		public virtual string FieldObjectName
		{
			get
			{
				return this.RasFieldHeadingObject.FieldObjectName;
			}
		}
	}
}
