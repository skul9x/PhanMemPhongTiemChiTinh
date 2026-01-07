using System;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.UI.Design;
using CrystalDecisions.Web;
using CrystalDecisions.Windows.Forms;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x02000002 RID: 2
	[Guid("2EDA399D-450C-47F0-8587-4F45E075588F")]
	[ComVisible(true)]
	public class CRPackage : Package
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000020DB File Offset: 0x000010DB
		protected override void Initialize()
		{
			base.ToolboxInitialized += this.OnToolboxInitialized;
			base.ToolboxUpgraded += this.OnToolboxUpgraded;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002104 File Offset: 0x00001104
		private void OnToolboxInitialized(object source, EventArgs e)
		{
			this.ResetDefaults();
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000210E File Offset: 0x0000110E
		private void OnToolboxUpgraded(object source, EventArgs e)
		{
			this.ResetDefaults();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002118 File Offset: 0x00001118
		protected override void Dispose(bool bDisposing)
		{
			if (bDisposing)
			{
				base.ToolboxInitialized -= this.OnToolboxInitialized;
				base.ToolboxUpgraded -= this.OnToolboxUpgraded;
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002158 File Offset: 0x00001158
		private void ResetDefaults()
		{
			this.RemoveOldToolboxItems();
			try
			{
				IVsToolbox3 vsToolbox = (IVsToolbox3)base.GetService(typeof(IVsToolbox));
				IToolboxService toolboxService = (IToolboxService)base.GetService(typeof(IToolboxService));
				string category;
				vsToolbox.GetTabOfID("{f3a96850-e2ae-4e00-9278-8fe23f225a0d}-#221", ref category);
				toolboxService.AddToolboxItem(new WebControlToolboxItem(typeof(CrystalDecisions.Web.CrystalReportViewer)), category);
				toolboxService.AddToolboxItem(new WebControlToolboxItem(typeof(CrystalReportPartsViewer)), category);
				toolboxService.AddToolboxItem(new ToolboxItem(typeof(CrystalDecisions.Windows.Forms.CrystalReportViewer)), category);
				toolboxService.AddToolboxItem(new ReportToolboxItem(), category);
				toolboxService.AddToolboxItem(new WebControlToolboxItem(typeof(CrystalReportSource)), category);
			}
			catch (Exception ex)
			{
				if (ex == null)
				{
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000224C File Offset: 0x0000124C
		[ReflectionPermission(SecurityAction.Demand, Flags = ReflectionPermissionFlag.NoFlags)]
		public void RemoveOldToolboxItems()
		{
			try
			{
				IVsToolbox3 vsToolbox = (IVsToolbox3)base.GetService(typeof(IVsToolbox));
				IToolboxService toolboxService = (IToolboxService)base.GetService(typeof(IToolboxService));
				string category;
				vsToolbox.GetTabOfID("{f3a96850-e2ae-4e00-9278-8fe23f225a0d}-#221", ref category);
				Type type = Type.GetType("CrystalDecisions.Web.CrystalReportViewer, CrystalDecisions.Web, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304");
				if (type != null)
				{
					toolboxService.RemoveToolboxItem(new WebControlToolboxItem(type), category);
				}
				type = Type.GetType("CrystalDecisions.Web.CrystalReportPartsViewer, CrystalDecisions.Web, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304");
				if (type != null)
				{
					toolboxService.RemoveToolboxItem(new WebControlToolboxItem(type), category);
				}
				type = Type.GetType("CrystalDecisions.Web.CrystalReportSource, CrystalDecisions.Web, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304");
				if (type != null)
				{
					toolboxService.RemoveToolboxItem(new WebControlToolboxItem(type), category);
				}
				type = Type.GetType("CrystalDecisions.Windows.Forms.CrystalReportViewer, CrystalDecisions.Windows.Forms, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304");
				if (type != null)
				{
					toolboxService.RemoveToolboxItem(new ToolboxItem(type), category);
				}
				type = Type.GetType("CrystalDecisions.VSShell.ReportToolboxItem, CrystalDecisions.VSShell, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304");
				if (type != null)
				{
					object obj = Activator.CreateInstance(type);
					ToolboxItem toolboxItem = obj as ToolboxItem;
					if (toolboxItem != null)
					{
						toolboxService.RemoveToolboxItem(toolboxItem, category);
					}
				}
				type = Type.GetType("CrystalDecisions.VSShell.EromReportToolboxItem, CrystalDecisions.VSShell, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304");
				if (type != null)
				{
					object obj = Activator.CreateInstance(type);
					ToolboxItem toolboxItem = obj as ToolboxItem;
					if (toolboxItem != null)
					{
						toolboxService.RemoveToolboxItem(toolboxItem, category);
					}
				}
				toolboxService.RemoveToolboxItem(new WebControlToolboxItem(typeof(CrystalDecisions.Web.CrystalReportViewer)), category);
				toolboxService.RemoveToolboxItem(new WebControlToolboxItem(typeof(CrystalReportPartsViewer)), category);
				toolboxService.RemoveToolboxItem(new ToolboxItem(typeof(CrystalDecisions.Windows.Forms.CrystalReportViewer)), category);
				toolboxService.RemoveToolboxItem(new ReportToolboxItem(), category);
				toolboxService.RemoveToolboxItem(new EromReportToolboxItem(), category);
			}
			catch (Exception ex)
			{
				if (ex == null)
				{
				}
			}
			catch
			{
			}
		}

		// Token: 0x04000001 RID: 1
		protected const string sm_sReportCategoryID = "{f3a96850-e2ae-4e00-9278-8fe23f225a0d}-#221";

		// Token: 0x04000002 RID: 2
		protected static Guid sm_guidSApplicationObject = new Guid("0c539790-12e4-11cf-b661-00aa004cd6d8");

		// Token: 0x04000003 RID: 3
		public static string sm_sWebFormsToolboxCategory = VSShellSys.GetString("IDS_TOOLBOX_WEBFORMS");

		// Token: 0x04000004 RID: 4
		public static string sm_sMobileWebFormToolboxCategory = VSShellSys.GetString("IDS_TOOLBOX_MOBILE_WEBFORMS");

		// Token: 0x04000005 RID: 5
		public static string sm_sWinFormsToolboxCategory = VSShellSys.GetString("IDS_TOOLBOX_WINFORMS");

		// Token: 0x04000006 RID: 6
		public static string sm_sComponentsToolboxCategory = VSShellSys.GetString("IDS_TOOLBOX_COMPONENTS");

		// Token: 0x04000007 RID: 7
		public static string sm_sCrystalReportsCategory = VSShellSys.GetString("IDS_TOOLBOX_CRYSTALREPORTS");
	}
}
