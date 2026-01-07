using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.Serialization;
using System.Security.Permissions;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.VSDesigner.TrackProjDocEvents;
using EnvDTE;

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x02000019 RID: 25
	[ToolboxItem(typeof(EromReportToolboxItem))]
	[Serializable]
	public class EromReportToolboxItem : ToolboxItem
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x000065E1 File Offset: 0x000055E1
		public EromReportToolboxItem() : base(typeof(EnterpriseReportDocument))
		{
			base.Bitmap = new Icon(typeof(EromReportToolboxItem), "report.ico").ToBitmap();
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00006616 File Offset: 0x00005616
		public EromReportToolboxItem(SerializationInfo info, StreamingContext context)
		{
			base.Deserialize(info, context);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000662C File Offset: 0x0000562C
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		protected override IComponent[] CreateComponentsCore(IDesignerHost host)
		{
			ProjectItem projItem = (ProjectItem)host.GetService(typeof(ProjectItem));
			RptFileManager.AddProjectReferencesForEromRpt(projItem);
			return base.CreateComponentsCore(host);
		}
	}
}
