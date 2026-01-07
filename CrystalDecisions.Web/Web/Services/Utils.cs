using System;
using System.IO;
using System.Text;
using System.Web;

namespace CrystalDecisions.Web.Services
{
	// Token: 0x0200004F RID: 79
	public class Utils
	{
		// Token: 0x06000512 RID: 1298 RVA: 0x0001D64C File Offset: 0x0001C64C
		public static string MakeWebServiceUrl(string sAsmxFile)
		{
			HttpContext httpContext = HttpContext.Current;
			HttpRequest request = httpContext.Request;
			Uri url = request.Url;
			string text = url.AbsolutePath;
			int num = text.LastIndexOf('/');
			if (num >= 0)
			{
				text = text.Substring(0, num);
			}
			StringBuilder stringBuilder = new StringBuilder(text);
			stringBuilder.Append('/');
			stringBuilder.Append(sAsmxFile);
			text = stringBuilder.ToString();
			return new UriBuilder(url)
			{
				Path = text,
				Query = null
			}.ToString();
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0001D6E4 File Offset: 0x0001C6E4
		public static string MakeRelativeToRootDir(string sRootDir, string sPath)
		{
			string result;
			if (!sPath.StartsWith(sRootDir))
			{
				result = string.Empty;
			}
			else
			{
				sPath = sPath.Substring(sRootDir.Length);
				if (sPath[0] != '\\')
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append('\\');
					stringBuilder.Append(sPath);
					sPath = stringBuilder.ToString();
				}
				result = sPath;
			}
			return result;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0001D74C File Offset: 0x0001C74C
		public static string RelativePathToAbsolutePath(string sRootDir, string sRelativePath)
		{
			string text = sRelativePath;
			if (text.Length > 0 && text[0] == '\\')
			{
				text = text.Substring(1, text.Length - 1);
			}
			return Path.Combine(sRootDir, text);
		}
	}
}
