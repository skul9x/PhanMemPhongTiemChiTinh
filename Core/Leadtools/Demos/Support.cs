using System;
using System.IO;
using System.Reflection;
using VNS.Libs;

namespace Leadtools.Demos
{
	// Token: 0x0200000E RID: 14
	public static class Support
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00009E54 File Offset: 0x00008054
		public static bool SetLicense()
		{
			string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			string text = Path.Combine(directoryName, "lt19.lic");
			string path = Path.Combine(directoryName, "lt19.key");
			if (File.Exists(text) && File.Exists(path))
			{
				try
				{
					string developerKey = File.ReadAllText(path);
					RasterSupport.SetLicense(text, developerKey);
				}
				catch (Exception ex)
				{
					Utility.ShowMsg(ex.Message);
				}
			}
			bool result;
			if (RasterSupport.KernelExpired)
			{
				string arg = "Your license file is missing, invalid or expired. LEADTOOLS will not function. Please contact LEAD Sales for information on obtaining a valid license.";
				string text2 = string.Format("*** NOTE: {0} ***{1}", arg, Environment.NewLine);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x04000064 RID: 100
		public const string MedicalServerKey = "";
	}
}
