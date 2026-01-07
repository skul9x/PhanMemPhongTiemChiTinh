using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel.Design;
using System.IO;
using System.Runtime.InteropServices;
using CrystalDecisions.VSDesigner.CodeGen;
using CrystalDecisions.VSDesigner.TrackProjDocEvents;
using EnvDTE;
using Microsoft.CSharp;
using Microsoft.VisualBasic;
using Microsoft.VSDesigner.ServerExplorer;

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x0200000A RID: 10
	public class GenerateReportCodeHandler
	{
		// Token: 0x0600004D RID: 77 RVA: 0x00003870 File Offset: 0x00002870
		public GenerateReportCodeHandler(IDesignerHost host, INodeSite nodesite)
		{
			this.m_host = host;
			this.m_nodeSite = nodesite;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003898 File Offset: 0x00002898
		protected void GenerateCodeForRptFiles(Project project)
		{
			ProjectItems projectItems = project.ProjectItems;
			object obj = 0;
			ArrayList arrayList = new ArrayList();
			for (int i = 1; i <= projectItems.Count; i++)
			{
				obj = i;
				ProjectItem projectItem = projectItems.Item(obj);
				string path = projectItem.get_FileNames(1);
				string extension = Path.GetExtension(path);
				if (extension != null && 0 == string.Compare(extension, ReportCodeGenerator.REPORT_EXTENSION, true))
				{
					arrayList.Add(projectItem);
				}
			}
			for (int i = 0; i < arrayList.Count; i++)
			{
				ProjectItem projectItem = (ProjectItem)arrayList[i];
				RptFileManager.WriteRptInfoFile(projectItem);
				RptFileManager.WriteAsmxFile(projectItem);
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000395C File Offset: 0x0000295C
		public static string GenerateReportCode(string sReportFile, string sProjectName, string sProjectDir, string sLanguage)
		{
			ReportCodeGenerator reportCodeGenerator = new ReportCodeGenerator();
			reportCodeGenerator.CodeProvider = GenerateReportCodeHandler.CreateCodeProvider(sLanguage);
			IntPtr intPtr = (IntPtr)0;
			int num = 0;
			reportCodeGenerator.Generate(sReportFile, string.Empty, sProjectName, out intPtr, out num, null);
			byte[] array = new byte[num];
			Marshal.Copy(intPtr, array, 0, array.Length);
			Marshal.FreeCoTaskMem(intPtr);
			string text = Path.ChangeExtension(sReportFile, reportCodeGenerator.GetDefaultExtension());
			string fullPath = Path.GetFullPath(sProjectDir);
			Directory.CreateDirectory(fullPath);
			FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None);
			fileStream.Write(array, 0, array.Length);
			fileStream.Close();
			return text;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003A00 File Offset: 0x00002A00
		public static void GenerateReportCodeSimple(string sReportFile, string sClassFile, string sCodeNamespace, CodeDomProvider codeDomProvider)
		{
			ReportCodeGenerator reportCodeGenerator = new ReportCodeGenerator();
			byte[] array = reportCodeGenerator.GenerateCodeInternal(sReportFile, sCodeNamespace, codeDomProvider.CreateGenerator());
			FileStream fileStream = new FileStream(sClassFile, FileMode.Create, FileAccess.Write, FileShare.None);
			fileStream.Write(array, 0, array.Length);
			fileStream.Close();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003A40 File Offset: 0x00002A40
		protected static CodeDomProvider CreateCodeProvider(string sLanguage)
		{
			CodeDomProvider result;
			if (0 == string.Compare(sLanguage, GenerateReportCodeHandler.LANGUAGE_CSHARP, true))
			{
				result = new CSharpCodeProvider();
			}
			else if (0 == string.Compare(sLanguage, GenerateReportCodeHandler.LANGUAGE_VB, true))
			{
				result = new VBCodeProvider();
			}
			else
			{
				result = new CSharpCodeProvider();
			}
			return result;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003AA0 File Offset: 0x00002AA0
		public static string GetFileExtension(string sLanguage)
		{
			CodeDomProvider codeDomProvider = GenerateReportCodeHandler.CreateCodeProvider(sLanguage);
			return codeDomProvider.FileExtension;
		}

		// Token: 0x040000E4 RID: 228
		public static string LANGUAGE_CSHARP = "{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}";

		// Token: 0x040000E5 RID: 229
		public static string LANGUAGE_VB = "{F184B08F-C81C-45f6-A57F-5ABD9991F28F}";

		// Token: 0x040000E6 RID: 230
		private IDesignerHost m_host = null;

		// Token: 0x040000E7 RID: 231
		private INodeSite m_nodeSite = null;
	}
}
