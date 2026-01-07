using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.VSDesigner.TrackProjDocEvents;
using EnvDTE;

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x0200001A RID: 26
	[ToolboxItem(typeof(ReportToolboxItem))]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public class ReportToolboxItem : ToolboxItem
	{
		// Token: 0x060000CB RID: 203 RVA: 0x00006662 File Offset: 0x00005662
		public ReportToolboxItem() : base(typeof(ReportDocument))
		{
			base.Bitmap = new Icon(typeof(ReportToolboxItem), "report.ico").ToBitmap();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00006697 File Offset: 0x00005697
		public ReportToolboxItem(SerializationInfo info, StreamingContext context)
		{
			base.Deserialize(info, context);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000066AC File Offset: 0x000056AC
		public override void Initialize(Type type)
		{
			base.Initialize(type);
			StringBuilder stringBuilder = new StringBuilder("Crystal");
			stringBuilder.Append(base.DisplayName);
			base.DisplayName = stringBuilder.ToString();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000066E8 File Offset: 0x000056E8
		protected override IComponent[] CreateComponentsCore(IDesignerHost host)
		{
			ProjectItem projectItem = (ProjectItem)host.GetService(typeof(ProjectItem));
			RptFileManager.AddProjectReferencesForRpt(projectItem);
			ReportToolboxItemDialog reportToolboxItemDialog = new ReportToolboxItemDialog(projectItem.ContainingProject, host);
			DialogResult dialogResult = reportToolboxItemDialog.ShowDialog();
			IComponent[] result;
			if (dialogResult == DialogResult.OK)
			{
				IContainer container = host.Container;
				IComponent reportInstance = reportToolboxItemDialog.ReportInstance;
				string text = this.GetBaseComponentName(reportInstance.GetType());
				string text2 = string.Empty;
				IComponent component = null;
				if (reportToolboxItemDialog.IsCached)
				{
					component = (IComponent)reportToolboxItemDialog.CachedInstance;
					if (component != null)
					{
						text2 = this.GetBaseComponentName(component.GetType());
					}
				}
				int componentIndex = this.GetComponentIndex(container, text, text2);
				if (text2 == string.Empty)
				{
					text += componentIndex.ToString();
					container.Add(reportInstance, text);
					result = new IComponent[]
					{
						reportInstance
					};
				}
				else
				{
					text2 += componentIndex.ToString();
					container.Add(component, text2);
					result = new IComponent[]
					{
						component
					};
				}
			}
			else
			{
				result = new IComponent[0];
			}
			return result;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000682C File Offset: 0x0000582C
		internal string GetBaseComponentName(Type compClass)
		{
			string name = compClass.Name;
			StringBuilder stringBuilder = new StringBuilder(name.Length);
			for (int i = 0; i < name.Length; i++)
			{
				if (!char.IsUpper(name[i]) || (i != 0 && i != name.Length - 1 && !char.IsUpper(name[i + 1])))
				{
					stringBuilder.Append(name.Substring(i));
					break;
				}
				stringBuilder.Append(char.ToLower(name[i]));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000068D4 File Offset: 0x000058D4
		internal int GetComponentIndex(IContainer container, string baseName1, string baseName2)
		{
			int num = 1;
			string str = string.Empty;
			if (baseName2 == string.Empty)
			{
				baseName2 = ReportToolboxItem.CacheReportPrefix + baseName1;
				StringBuilder stringBuilder = new StringBuilder(ReportToolboxItem.CacheReportPrefix);
				stringBuilder.Append(char.IsUpper(baseName1[0]) ? char.ToLower(baseName1[0]) : char.ToUpper(baseName1[0]));
				stringBuilder.Append(baseName1.Substring(1));
				str = stringBuilder.ToString();
			}
			string name = baseName1 + num.ToString();
			string name2 = baseName2 + num.ToString();
			string name3 = str + num.ToString();
			while (container.Components[name] != null || container.Components[name2] != null || container.Components[name3] != null)
			{
				num++;
				name = baseName1 + num.ToString();
				name2 = baseName2 + num.ToString();
				name3 = str + num.ToString();
			}
			return num;
		}

		// Token: 0x04000134 RID: 308
		private const string DisplayNamePrefix = "Crystal";

		// Token: 0x04000135 RID: 309
		private const string baseClassTypeName = "CrystalDecisions.CrystalReports.Engine.ReportDocument";

		// Token: 0x04000136 RID: 310
		internal static string CacheReportPrefix = "cached";

		// Token: 0x04000137 RID: 311
		protected static Type[] types = new Type[]
		{
			typeof(ReportDocument)
		};
	}
}
