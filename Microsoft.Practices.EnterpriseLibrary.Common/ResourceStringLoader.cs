using System;
using System.Reflection;
using System.Resources;

namespace Microsoft.Practices.EnterpriseLibrary.Common
{
	// Token: 0x020000C7 RID: 199
	public static class ResourceStringLoader
	{
		// Token: 0x06000458 RID: 1112 RVA: 0x0000C371 File Offset: 0x0000B371
		public static string LoadString(string baseName, string resourceName)
		{
			return ResourceStringLoader.LoadString(baseName, resourceName, Assembly.GetCallingAssembly());
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0000C380 File Offset: 0x0000B380
		public static string LoadString(string baseName, string resourceName, Assembly asm)
		{
			if (string.IsNullOrEmpty(baseName))
			{
				throw new ArgumentNullException("baseName");
			}
			if (string.IsNullOrEmpty(resourceName))
			{
				throw new ArgumentNullException("resourceName");
			}
			string text = null;
			if (asm != null)
			{
				text = ResourceStringLoader.SearchForResource(asm, baseName, resourceName);
			}
			if (text == null)
			{
				text = ResourceStringLoader.LoadAssemblyString(Assembly.GetExecutingAssembly(), baseName, resourceName);
			}
			if (text == null)
			{
				return string.Empty;
			}
			return text;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0000C3DC File Offset: 0x0000B3DC
		private static string SearchForResource(Assembly asm, string baseName, string resourceName)
		{
			string[] manifestResourceNames = asm.GetManifestResourceNames();
			foreach (string text in manifestResourceNames)
			{
				string baseName2 = (string)text.Clone();
				if (text.EndsWith(".resources"))
				{
					baseName2 = text.Replace(".resources", string.Empty);
				}
				string text2 = ResourceStringLoader.LoadAssemblyString(asm, baseName2, resourceName);
				if (!string.IsNullOrEmpty(text2))
				{
					return text2;
				}
			}
			return null;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0000C450 File Offset: 0x0000B450
		private static string LoadAssemblyString(Assembly asm, string baseName, string resourceName)
		{
			try
			{
				ResourceManager resourceManager = new ResourceManager(baseName, asm);
				return resourceManager.GetString(resourceName);
			}
			catch (MissingManifestResourceException)
			{
			}
			return null;
		}
	}
}
