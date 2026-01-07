using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.Shared;
using EnvDTE;
using EnvDTE80;

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x0200001F RID: 31
	public class DesignerUtils
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x000076FC File Offset: 0x000066FC
		internal static EnumProjLang ProjKindToEnum(string sLangGuid)
		{
			for (int i = 0; i < DesignerUtils.sm_LangList.Length; i++)
			{
				if (0 == string.Compare(DesignerUtils.sm_LangList[i].m_sLangGuid, sLangGuid, true, CultureInfo.InvariantCulture))
				{
					return DesignerUtils.sm_LangList[i].m_projLang;
				}
			}
			return EnumProjLang.Unknown;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000775C File Offset: 0x0000675C
		internal static EnumProjLang GetCurrentProjLang(IServiceProvider serviceProvider)
		{
			EnumProjLang result;
			if (serviceProvider == null)
			{
				result = EnumProjLang.Unknown;
			}
			else
			{
				ProjectItem projectItem = serviceProvider.GetService(typeof(ProjectItem)) as ProjectItem;
				if (projectItem == null)
				{
					result = EnumProjLang.Unknown;
				}
				else
				{
					Project containingProject = projectItem.ContainingProject;
					if (containingProject == null)
					{
						result = EnumProjLang.Unknown;
					}
					else
					{
						EnumProjLang enumProjLang = DesignerUtils.ProjKindToEnum(containingProject.Kind);
						result = enumProjLang;
					}
				}
			}
			return result;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000077D0 File Offset: 0x000067D0
		internal static bool CanCreateStronglyTypedReports(EnumProjLang projLang)
		{
			return projLang != EnumProjLang.Unknown;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000077EC File Offset: 0x000067EC
		public static string MakeStringForDatabinding(ProjectItem projItem, string sExpr)
		{
			sExpr = sExpr.TrimStart(new char[]
			{
				'"'
			});
			sExpr = sExpr.TrimEnd(new char[]
			{
				'"'
			});
			Project containingProject = projItem.ContainingProject;
			string kind = containingProject.Kind;
			switch (DesignerUtils.ProjKindToEnum(kind))
			{
			case EnumProjLang.Unknown:
			case EnumProjLang.CSharp:
			case EnumProjLang.JSharp:
			case EnumProjLang.Web:
				sExpr = sExpr.Replace("\\\\", "\\");
				break;
			}
			return sExpr;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000787C File Offset: 0x0000687C
		public static string AddSlashAndQuotesInDatabinding(ProjectItem projItem, string sExpr)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!sExpr.StartsWith("\""))
			{
				stringBuilder.Append("\"");
			}
			stringBuilder.Append(sExpr);
			if (!sExpr.EndsWith("\""))
			{
				stringBuilder.Append("\"");
			}
			Project containingProject = projItem.ContainingProject;
			string kind = containingProject.Kind;
			switch (DesignerUtils.ProjKindToEnum(kind))
			{
			case EnumProjLang.Unknown:
			case EnumProjLang.CSharp:
			case EnumProjLang.JSharp:
			case EnumProjLang.Web:
				if (sExpr.LastIndexOf("\\\\") <= 0)
				{
					return stringBuilder.ToString().Replace("\\", "\\\\");
				}
				break;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00007948 File Offset: 0x00006948
		private static string GetWebTemplatePath(Project proj)
		{
			string result;
			if (proj == null || DesignerUtils.ProjKindToEnum(proj.Kind) != EnumProjLang.Web)
			{
				result = null;
			}
			else
			{
				Property property = (proj.Properties != null) ? proj.Properties.Item("CurrentWebsiteLanguage") : null;
				if (property == null)
				{
					result = null;
				}
				else
				{
					string a = property.Value as string;
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("Web/");
					if (a == "Visual Basic")
					{
						stringBuilder.Append("VisualBasic");
					}
					else if (a == "Visual C#")
					{
						stringBuilder.Append("CSharp");
					}
					else if (a == "Visual J#")
					{
						stringBuilder.Append("JSharp");
					}
					result = stringBuilder.ToString();
				}
			}
			return result;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00007A34 File Offset: 0x00006A34
		internal static ProjectItem AddNewReportFromTemplate(Project proj, string newReportName)
		{
			ProjectItem result;
			if (proj == null)
			{
				result = null;
			}
			else
			{
				ProjectItem projectItem = null;
				string text = null;
				switch (DesignerUtils.ProjKindToEnum(proj.Kind))
				{
				case EnumProjLang.CSharp:
					text = "CSharp";
					break;
				case EnumProjLang.JSharp:
					text = "JSharp";
					break;
				case EnumProjLang.VB:
					text = "VisualBasic";
					break;
				case EnumProjLang.Web:
					text = DesignerUtils.GetWebTemplatePath(proj);
					break;
				}
				Solution solution = proj.DTE.Solution;
				Solution2 solution2 = (Solution2)solution;
				if (solution2 != null && !string.IsNullOrEmpty(text))
				{
					string projectItemTemplate = solution2.GetProjectItemTemplate("CrystalReport", text);
					projectItem = proj.ProjectItems.AddFromTemplate(projectItemTemplate, newReportName);
				}
				result = projectItem;
			}
			return result;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00007AFC File Offset: 0x00006AFC
		internal static ProjectItem FindProjectItem(ProjectItems projItems, string itemName, bool recursive)
		{
			ProjectItem result;
			if (projItems == null || itemName == null || itemName.Length == 0)
			{
				result = null;
			}
			else
			{
				foreach (object obj in projItems)
				{
					ProjectItem projectItem = (ProjectItem)obj;
					if (projectItem.Name == itemName)
					{
						return projectItem;
					}
					if (recursive)
					{
						ProjectItem projectItem2 = DesignerUtils.FindProjectItem(projectItem.ProjectItems, itemName, recursive);
						if (projectItem2 != null)
						{
							return projectItem2;
						}
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00007BC0 File Offset: 0x00006BC0
		internal static bool AddNewReportFromTemplateOrDisplayError(Project proj, string newReportName)
		{
			try
			{
				DesignerUtils.AddNewReportFromTemplate(proj, newReportName);
				return true;
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode != -2147221492)
				{
					MessageBox.Show(ex.Message, VSShellSys.GetString("ID_CRYSTAL_REPORTS_DIALOG_TITLE"));
				}
			}
			catch (Exception ex2)
			{
				MessageBox.Show(ex2.Message, VSShellSys.GetString("ID_CRYSTAL_REPORTS_DIALOG_TITLE"));
			}
			catch
			{
				MessageBox.Show("Non-CLS Exception", VSShellSys.GetString("ID_CRYSTAL_REPORTS_DIALOG_TITLE"));
			}
			return false;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00007C6C File Offset: 0x00006C6C
		internal static ProjectItem AddNewReportToProject(Project proj, string newReportName)
		{
			ProjectItem result;
			if (proj == null || string.IsNullOrEmpty(newReportName))
			{
				result = null;
			}
			else
			{
				bool flag = false;
				bool flag2 = false;
				ProjectItem projectItem = null;
				string sourceFileName = Path.Combine(SharedUtils.CrystalInstallPath, "New Report.rpt");
				string text = Path.Combine(Path.GetTempPath(), "cr_rpt_" + Guid.NewGuid().ToString());
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
					flag = true;
				}
				string text2 = Path.Combine(text, newReportName);
				if (!File.Exists(text2))
				{
					flag2 = true;
					File.Copy(sourceFileName, text2);
				}
				try
				{
					projectItem = proj.ProjectItems.AddFromFileCopy(text2);
				}
				finally
				{
					if (flag)
					{
						Directory.Delete(text, true);
					}
					else if (flag2)
					{
						File.Delete(text2);
					}
				}
				result = projectItem;
			}
			return result;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00007D6C File Offset: 0x00006D6C
		internal static string GetPhysicalReportPath(IServiceProvider provider, string rptPath)
		{
			string result;
			if (rptPath == null || rptPath.Length == 0)
			{
				result = string.Empty;
			}
			else if (File.Exists(rptPath))
			{
				result = rptPath;
			}
			else
			{
				if (provider != null)
				{
					string projectPath = DesignerUtils.GetProjectPath(provider);
					if (projectPath != null)
					{
						string text = Path.Combine(projectPath, rptPath);
						if (File.Exists(text))
						{
							return text;
						}
						return string.Empty;
					}
				}
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00007DF4 File Offset: 0x00006DF4
		internal static ArrayList GetReportFilesInProject(Project proj)
		{
			ArrayList arrayList = new ArrayList();
			DesignerUtils.AddReportInItems(arrayList, proj.ProjectItems, string.Empty);
			return arrayList;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00007E20 File Offset: 0x00006E20
		private static void AddReportInItems(ArrayList objList, ProjectItems projItems, string basePath)
		{
			foreach (object obj in projItems)
			{
				ProjectItem projectItem = (ProjectItem)obj;
				string text = Path.Combine(basePath, projectItem.Name);
				if (projectItem.Name.ToLower().EndsWith(".rpt"))
				{
					string text2 = projectItem.get_FileNames(1);
					if (!text2.EndsWith("\\") && !text2.EndsWith("/"))
					{
						objList.Add(text);
					}
				}
				else if (projectItem.ProjectItems != null && projectItem.ProjectItems.Count > 0)
				{
					DesignerUtils.AddReportInItems(objList, projectItem.ProjectItems, text);
				}
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00007F20 File Offset: 0x00006F20
		internal static string GetUniqueReportName(Project project)
		{
			return DesignerUtils.GetUniqueReportName(project, string.Empty);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00007F40 File Offset: 0x00006F40
		internal static string GetUniqueReportName(Project project, string basePath)
		{
			string result;
			if (project == null)
			{
				result = string.Empty;
			}
			else
			{
				string text;
				if (string.IsNullOrEmpty(basePath))
				{
					text = DesignerUtils.GetProjectPath(project);
				}
				else
				{
					text = basePath;
				}
				int num = 1;
				NameValueCollection nameValueCollection = new NameValueCollection();
				DesignerUtils.GetReportNameList(nameValueCollection, project.ProjectItems);
				StringBuilder stringBuilder = null;
				bool flag = false;
				while (!flag)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.Append("CrystalReport");
					stringBuilder.Append(num.ToString());
					stringBuilder.Append(".rpt");
					num++;
					flag = true;
					if (nameValueCollection[stringBuilder.ToString()] != null)
					{
						flag = false;
					}
					if (!string.IsNullOrEmpty(text) && !text.StartsWith("http"))
					{
						flag = !File.Exists(Path.Combine(text, stringBuilder.ToString()));
					}
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00008040 File Offset: 0x00007040
		private static string GetProjectPath(Project proj)
		{
			string result = string.Empty;
			if (proj != null)
			{
				string fullName = proj.FullName;
				int length = fullName.LastIndexOf('\\');
				result = fullName.Substring(0, length);
			}
			return result;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00008080 File Offset: 0x00007080
		internal static string GetProjectPath(IServiceProvider provider)
		{
			string text = string.Empty;
			string result;
			if (provider == null)
			{
				result = string.Empty;
			}
			else
			{
				ProjectItem projectItem = (ProjectItem)provider.GetService(typeof(ProjectItem));
				if (projectItem != null)
				{
					string text2 = projectItem.get_FileNames(1);
					int length = text2.LastIndexOf('\\');
					text = text2.Substring(0, length);
				}
				result = text;
			}
			return result;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000080F0 File Offset: 0x000070F0
		private static void GetReportNameList(NameValueCollection objList, ProjectItems projItems)
		{
			foreach (object obj in projItems)
			{
				ProjectItem projectItem = (ProjectItem)obj;
				string name = projectItem.Name;
				if (name.ToLower().EndsWith(".rpt"))
				{
					objList.Add(name, string.Empty);
				}
				if (projectItem.ProjectItems != null)
				{
					DesignerUtils.GetReportNameList(objList, projectItem.ProjectItems);
				}
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00008194 File Offset: 0x00007194
		internal static ProjectItem GetProjectItemByPath(Project proj, string relativePath)
		{
			ProjectItem result;
			if (proj == null || relativePath == null || relativePath.Equals(string.Empty))
			{
				result = null;
			}
			else
			{
				ProjectItems projectItems = proj.ProjectItems;
				ProjectItem projectItem;
				do
				{
					int num = relativePath.IndexOf(Path.DirectorySeparatorChar);
					string text;
					if (num >= 0)
					{
						text = relativePath.Substring(0, num);
						relativePath = relativePath.Substring(num + 1);
					}
					else
					{
						text = relativePath;
						relativePath = null;
					}
					projectItem = projectItems.Item(text);
					projectItems = projectItem.ProjectItems;
				}
				while (relativePath != null);
				result = projectItem;
			}
			return result;
		}

		// Token: 0x0400014D RID: 333
		private const string REPORT_FILE_EXT = ".rpt";

		// Token: 0x0400014E RID: 334
		internal static DesignerUtils.LangListItem[] sm_LangList = new DesignerUtils.LangListItem[]
		{
			new DesignerUtils.LangListItem(EnumProjLang.CSharp, "{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}"),
			new DesignerUtils.LangListItem(EnumProjLang.VB, "{F184B08F-C81C-45f6-A57F-5ABD9991F28F}"),
			new DesignerUtils.LangListItem(EnumProjLang.JSharp, "{E6FDF86B-F3D1-11D4-8576-0002A516ECE8}"),
			new DesignerUtils.LangListItem(EnumProjLang.Web, "{E24C65DC-7377-472B-9ABA-BC803B73C61A}")
		};

		// Token: 0x02000020 RID: 32
		internal class LangListItem
		{
			// Token: 0x060000FE RID: 254 RVA: 0x00008286 File Offset: 0x00007286
			public LangListItem(EnumProjLang projLang, string sLangGuid)
			{
				this.m_projLang = projLang;
				this.m_sLangGuid = sLangGuid;
			}

			// Token: 0x0400014F RID: 335
			public EnumProjLang m_projLang;

			// Token: 0x04000150 RID: 336
			public string m_sLangGuid;
		}
	}
}
