using System;
using System.ComponentModel;
using System.Threading;

namespace Leadtools.Demos
{
	// Token: 0x02000003 RID: 3
	public static class DemosGlobalization
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00001050
		static DemosGlobalization()
		{
			if (DemosGlobalization.GetCurrentThreadLanguage() == GlobalizationLanguage.Japanese)
			{
				DemosGlobalization._strAdminPrivilege = "This application needs to be run with administrator privileges";
				DemosGlobalization._strWarning = "Warning";
				DemosGlobalization._strSelectOpFolder = "Select Output Folder";
				return;
			}
			DemosGlobalization._strAdminPrivilege = "This application needs to be run with administrator privileges";
			DemosGlobalization._strWarning = "Warning";
			DemosGlobalization._strSelectOpFolder = "Select Output Folder";
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020A4 File Offset: 0x000010A4
		public static string GetResxString(Type type, string stringName)
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(type);
			return componentResourceManager.GetString(stringName);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020BF File Offset: 0x000010BF
		public static GlobalizationLanguage GetCurrentThreadLanguage()
		{
			if (Thread.CurrentThread.CurrentCulture.Name == "ja-JP")
			{
				return GlobalizationLanguage.Japanese;
			}
			return GlobalizationLanguage.English;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000020DF File Offset: 0x000010DF
		public static string AdminPrivilege
		{
			get
			{
				return DemosGlobalization._strAdminPrivilege;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020E6 File Offset: 0x000010E6
		public static string Warning
		{
			get
			{
				return DemosGlobalization._strWarning;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000020ED File Offset: 0x000010ED
		public static string SelectOutputFolder
		{
			get
			{
				return DemosGlobalization._strSelectOpFolder;
			}
		}

		// Token: 0x04000004 RID: 4
		private static string _strAdminPrivilege;

		// Token: 0x04000005 RID: 5
		private static string _strWarning;

		// Token: 0x04000006 RID: 6
		private static string _strSelectOpFolder;
	}
}
