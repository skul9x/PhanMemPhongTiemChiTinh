using System;
using System.Collections.Generic;

namespace VNS.Libs
{
	// Token: 0x0200009C RID: 156
	public class FTPdirectory : List<FTPfileInfo>
	{
		// Token: 0x060006A2 RID: 1698 RVA: 0x000231C2 File Offset: 0x000213C2
		public FTPdirectory()
		{
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x000231D0 File Offset: 0x000213D0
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

		// Token: 0x060006A4 RID: 1700 RVA: 0x00023250 File Offset: 0x00021450
		public FTPdirectory GetFiles(string ext)
		{
			return this.GetFileOrDir(FTPfileInfo.DirectoryEntryTypes.File, ext);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0002326C File Offset: 0x0002146C
		public FTPdirectory GetDirectories()
		{
			return this.GetFileOrDir(FTPfileInfo.DirectoryEntryTypes.Directory, "");
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0002328C File Offset: 0x0002148C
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

		// Token: 0x060006A7 RID: 1703 RVA: 0x0002333C File Offset: 0x0002153C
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

		// Token: 0x060006A8 RID: 1704 RVA: 0x000233AC File Offset: 0x000215AC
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

		// Token: 0x0400037E RID: 894
		private const char slash = '/';
	}
}
