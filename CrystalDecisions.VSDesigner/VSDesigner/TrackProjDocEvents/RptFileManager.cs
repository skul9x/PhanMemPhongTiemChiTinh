using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Enterprise;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.ReportAppServer.CommLayer;
using CrystalDecisions.ReportAppServer.CommonObjectModel;
using CrystalDecisions.ReportAppServer.Controllers;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.ReportAppServer.XmlSerialize;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;
using CrystalDecisions.VSDesigner.CodeGen;
using EnvDTE;
using VSLangProj;
using VsWebSite;

namespace CrystalDecisions.VSDesigner.TrackProjDocEvents
{
	// Token: 0x02000018 RID: 24
	public class RptFileManager
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00006150 File Offset: 0x00005150
		public static ProjectItem WriteRptInfoFile(ProjectItem projItem)
		{
			return projItem;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00006164 File Offset: 0x00005164
		public static ProjectItem WriteAsmxFile(ProjectItem projItem)
		{
			Project project = null;
			string empty = string.Empty;
			string text = string.Empty;
			RptFileManager.GetProjectAndReport(projItem, out project, out empty, out text);
			text = Path.GetFileName(text);
			string arg = (string)project.Properties.Item("RootNamespace").Value;
			string arg2 = ReportCodeGenerator.MakeClassName(text);
			string arg3 = string.Format("{0}.{1}", arg, arg2);
			string text2 = Path.ChangeExtension(text, ".asmx");
			text2 = Path.Combine(empty, text2);
			FileStream stream = new FileStream(text2, FileMode.Create);
			StreamWriter streamWriter = new StreamWriter(stream);
			string value = string.Format("<%@ WebService Language=\"{0}\" Class=\"{1}\" %>", "C#", arg3);
			streamWriter.Write('﻿');
			streamWriter.WriteLine(value);
			streamWriter.Close();
			ProjectItems projectItems = projItem.ProjectItems;
			return projectItems.AddFromFile(text2);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000623C File Offset: 0x0000523C
		public static ProjectItem WriteClassFile(ProjectItem projItem, ProjectItem parentItem)
		{
			Project project = null;
			string empty = string.Empty;
			string empty2 = string.Empty;
			RptFileManager.GetProjectAndReport(projItem, out project, out empty, out empty2);
			string kind = project.Kind;
			string sProjectName = (string)project.Properties.Item("RootNamespace").Value;
			GenerateReportCodeHandler.GenerateReportCode(empty2, sProjectName, empty, kind);
			string fileExtension = GenerateReportCodeHandler.GetFileExtension(kind);
			string text = Path.ChangeExtension(empty2, fileExtension);
			ProjectItems projectItems = parentItem.ProjectItems;
			return projectItems.AddFromFile(text);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000062BC File Offset: 0x000052BC
		public static void AddProjectReferencesForRpt(ProjectItem projItem)
		{
			RptFileManager.AddProjectReferences(projItem, RptFileManager.sm_ReferenceArrayForRpt);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000062CB File Offset: 0x000052CB
		public static void AddProjectReferencesForEromRpt(ProjectItem projItem)
		{
			RptFileManager.AddProjectReferences(projItem, RptFileManager.sm_ReferenceArrayForEromRpt);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000062DA File Offset: 0x000052DA
		public static void AddProjectReferencesForSdl(ProjectItem projItem)
		{
			RptFileManager.AddProjectReferences(projItem, RptFileManager.sm_ReferenceArrayForSdl);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000062EC File Offset: 0x000052EC
		protected static void AddProjectReferences(ProjectItem projItem, Type[] refArray)
		{
			Project containingProject = projItem.ContainingProject;
			VSProject vsproject = containingProject.Object as VSProject;
			if (vsproject != null)
			{
				RptFileManager.AddVSLangProjReferences(projItem, refArray);
			}
			else
			{
				RptFileManager.AddWebProjectReferences(projItem, refArray);
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00006328 File Offset: 0x00005328
		protected static void AddVSLangProjReferences(ProjectItem projItem, Type[] refArray)
		{
			try
			{
				Project containingProject = projItem.ContainingProject;
				VSProject vsproject = (VSProject)containingProject.Object;
				References references = vsproject.References;
				string text = string.Empty;
				for (int i = 0; i < refArray.Length; i++)
				{
					Module module = refArray[i].Module;
					text = module.FullyQualifiedName;
					try
					{
						references.Add(text);
					}
					catch (COMException ex)
					{
						if (ex.ErrorCode != RptFileManager.ERR_REF_ALREADY_EXISTS)
						{
							throw;
						}
					}
				}
			}
			catch (Exception ex2)
			{
				if (ex2 == null)
				{
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000063F8 File Offset: 0x000053F8
		protected static void AddWebProjectReferences(ProjectItem projItem, Type[] refArray)
		{
			try
			{
				Project containingProject = projItem.ContainingProject;
				VSWebSite vswebSite = containingProject.Object as VSWebSite;
				if (vswebSite != null)
				{
					AssemblyReferences references = vswebSite.References;
					if (references != null)
					{
						string text = string.Empty;
						for (int i = 0; i < refArray.Length; i++)
						{
							Module module = refArray[i].Module;
							text = module.FullyQualifiedName;
							references.AddFromFile(text);
						}
					}
				}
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

		// Token: 0x060000C5 RID: 197 RVA: 0x000064B4 File Offset: 0x000054B4
		protected static void GetProjectAndReport(ProjectItem projItem, out Project rProject, out string rsProjectDir, out string rsReportFile)
		{
			rProject = projItem.ContainingProject;
			rsProjectDir = Path.GetDirectoryName(rProject.FullName);
			rsReportFile = projItem.get_FileNames(1);
		}

		// Token: 0x04000130 RID: 304
		private static int ERR_REF_ALREADY_EXISTS = -2147166395;

		// Token: 0x04000131 RID: 305
		protected static Type[] sm_ReferenceArrayForRpt = new Type[]
		{
			typeof(WebService),
			typeof(RequestContext),
			typeof(ReportDocument),
			typeof(ICachedReport),
			typeof(EnterpriseSession),
			typeof(InfoObject)
		};

		// Token: 0x04000132 RID: 306
		protected static Type[] sm_ReferenceArrayForEromRpt = new Type[]
		{
			typeof(TCPIPCommunicationAdapter),
			typeof(XmlSerializer),
			typeof(ReportClientDocument),
			typeof(ResultInfo),
			typeof(ReportSource),
			typeof(ConnectionInfo),
			typeof(ReportDefinition)
		};

		// Token: 0x04000133 RID: 307
		protected static Type[] sm_ReferenceArrayForSdl = new Type[]
		{
			typeof(SoapHttpClientProtocol),
			typeof(XmlRootAttribute)
		};
	}
}
