using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Threading;
using System.Web;

namespace CrystalDecisions.Web
{
	// Token: 0x0200003C RID: 60
	public class CrystalImageCleaner
	{
		// Token: 0x060003D0 RID: 976 RVA: 0x000188A4 File Offset: 0x000178A4
		private CrystalImageCleaner(int sleep, long age, string dir)
		{
			this.sleepLength = sleep;
			this.fileDirectory = dir;
			this.fileAge = age;
			this.thread = new Thread(new ThreadStart(this.Run));
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000188F8 File Offset: 0x000178F8
		~CrystalImageCleaner()
		{
			this.Interrupt();
			if (Directory.Exists(this.fileDirectory))
			{
				Directory.Delete(this.fileDirectory, true);
			}
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00018948 File Offset: 0x00017948
		private void Start()
		{
			if (this.thread != null)
			{
				this.thread.Start();
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00018974 File Offset: 0x00017974
		private void Interrupt()
		{
			if (this.thread != null)
			{
				this.thread.Interrupt();
				if (!this.thread.Join(300000))
				{
				}
				this.thread = null;
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x000189BC File Offset: 0x000179BC
		private void Remove()
		{
			string searchPattern = "*" + this.fileExtension;
			DateTime now = DateTime.Now;
			try
			{
				string path = this.fileDirectory;
				new FileIOPermission(FileIOPermissionAccess.AllAccess, path).Assert();
				string[] files = Directory.GetFiles(this.fileDirectory, searchPattern);
				foreach (string path2 in files)
				{
					try
					{
						if (ViewerGlobal.IsValidTempImageFileName(Path.GetFileName(path2)))
						{
							DateTime lastWriteTime = File.GetLastWriteTime(path2);
							if ((now - lastWriteTime).TotalMilliseconds > (double)this.fileAge)
							{
								File.Delete(path2);
							}
						}
					}
					catch (FormatException)
					{
					}
					catch (IOException)
					{
					}
					catch
					{
					}
				}
			}
			catch (IOException)
			{
			}
			catch
			{
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00018ADC File Offset: 0x00017ADC
		private void Run()
		{
			try
			{
				for (;;)
				{
					this.Remove();
					Thread.Sleep(this.sleepLength);
				}
			}
			catch (ThreadInterruptedException)
			{
			}
			catch
			{
			}
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00018B30 File Offset: 0x00017B30
		[RegistryPermission(SecurityAction.LinkDemand)]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Start(int sleep, long age, HttpApplicationState application)
		{
			CrystalImageCleaner crystalImageCleaner = (CrystalImageCleaner)application.Get(CrystalImageCleaner.ATTRIBUTE_NAME);
			if (crystalImageCleaner == null)
			{
				string imageDirectory = ViewerGlobal.GetImageDirectory();
				crystalImageCleaner = new CrystalImageCleaner(sleep, age, imageDirectory);
				application.Add(CrystalImageCleaner.ATTRIBUTE_NAME, crystalImageCleaner);
				crystalImageCleaner.Start();
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00018B80 File Offset: 0x00017B80
		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Stop(HttpApplicationState application)
		{
			CrystalImageCleaner crystalImageCleaner = (CrystalImageCleaner)application.Get(CrystalImageCleaner.ATTRIBUTE_NAME);
			if (crystalImageCleaner != null)
			{
				crystalImageCleaner.Interrupt();
				application.Remove(CrystalImageCleaner.ATTRIBUTE_NAME);
			}
		}

		// Token: 0x0400025D RID: 605
		private static string ATTRIBUTE_NAME = "CrystalImageCleaner";

		// Token: 0x0400025E RID: 606
		private int sleepLength;

		// Token: 0x0400025F RID: 607
		private string fileDirectory;

		// Token: 0x04000260 RID: 608
		private long fileAge;

		// Token: 0x04000261 RID: 609
		private string fileExtension = ".png";

		// Token: 0x04000262 RID: 610
		private Thread thread = null;
	}
}
