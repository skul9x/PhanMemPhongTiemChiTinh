using System;
using System.Diagnostics;
using System.IO;
using System.ServiceProcess;

namespace VMS.FSW
{
	// Token: 0x0200000C RID: 12
	internal static class Program
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00003AB8 File Offset: 0x00001CB8
		public static void Main()
		{
			try
			{
				Process pc = Process.GetCurrentProcess();
				Directory.SetCurrentDirectory(pc.MainModule.FileName.Substring(0, pc.MainModule.FileName.LastIndexOf("\\")));
				ServiceBase[] servicesToRun = new ServiceBase[]
				{
					new FSWService()
				};
				ServiceBase.Run(servicesToRun);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}
}
