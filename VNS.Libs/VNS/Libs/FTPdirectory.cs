using System;
using System.Collections.Generic;

namespace VNS.Libs
{
	// Token: 0x02000062 RID: 98
	public class FTPdirectory : List<FTPfileInfo>
	{
		// Token: 0x06000292 RID: 658 RVA: 0x00017336 File Offset: 0x00015536
		public FTPdirectory()
		{
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00017344 File Offset: 0x00015544
		public FTPdirectory(string dir, string path)
		{
			foreach (string text in dir.Replace("\n", "").Split(new char[]
			{
				Convert.ToChar('\r')
			}))
			{
				if (text != "")
				{
					base.Add(new FTPfileInfo(text, path));
				}
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x000173C4 File Offset: 0x000155C4
		public FTPdirectory GetFiles(string ext)
		{
			return this.GetFileOrDir(FTPfileInfo.DirectoryEntryTypes.File, ext);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x000173E0 File Offset: 0x000155E0
		public FTPdirectory GetDirectories()
		{
			return this.GetFileOrDir(FTPfileInfo.DirectoryEntryTypes.Directory, "");
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00017400 File Offset: 0x00015600
		private FTPdirectory GetFileOrDir(FTPfileInfo.DirectoryEntryTypes type, string ext)
		{
			FTPdirectory ftpdirectory = new FTPdirectory();
			foreach (FTPfileInfo ftpfileInfo in this)
			{
				if (ftpfileInfo.FileType == type)
				{
					if (ext == "")
					{
						ftpdirectory.Add(ftpfileInfo);
					}
					else if (ext == ftpfileInfo.Extension)
					{
						ftpdirectory.Add(ftpfileInfo);
					}
				}
			}
			return ftpdirectory;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x000174B0 File Offset: 0x000156B0
		public bool FileExists(string filename)
		{
			foreach (FTPfileInfo ftpfileInfo in this)
			{
				if (ftpfileInfo.Filename == filename)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00017520 File Offset: 0x00015720
		public static string GetParentDirectory(string dir)
		{
			string text = dir.TrimEnd(new char[]
			{
				'/'
			});
			int num = text.LastIndexOf('/');
			if (num > 0)
			{
				return text.Substring(0, num - 1);
			}
			throw new ApplicationException("No parent for root");
		}

		// Token: 0x04000141 RID: 321
		private const char slash = '/';
	}
}
