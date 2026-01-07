using System;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200000E RID: 14
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class BoxObject : DrawingObject
	{
		// Token: 0x0600007D RID: 125 RVA: 0x000032F3 File Offset: 0x000022F3
		internal BoxObject()
		{
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00003300 File Offset: 0x00002300
		private ISCRBoxObject RasBoxObject
		{
			get
			{
				return (ISCRBoxObject)base.RasObject;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003320 File Offset: 0x00002320
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00003344 File Offset: 0x00002344
		public virtual Color FillColor
		{
			get
			{
				return ColorTranslator.FromOle((int)this.RasBoxObject.FillColor);
			}
			set
			{
				ISCRBoxObject iscrboxObject = (ISCRBoxObject)this.RasBoxObject.Clone(true);
				iscrboxObject.FillColor = (uint)ColorTranslator.ToOle(value);
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasBoxObject, iscrboxObject);
			}
		}
	}
}
