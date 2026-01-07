using System;
using System.Collections.Generic;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200004F RID: 79
	public class FTPdirectory : List<FTPfileInfo>
	{
		// Token: 0x060002FD RID: 765 RVA: 0x00019F3A File Offset: 0x0001813A
		public FTPdirectory()
		{
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00019F48 File Offset: 0x00018148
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

		// Token: 0x060002FF RID: 767 RVA: 0x00019FC8 File Offset: 0x000181C8
		public FTPdirectory GetFiles(string ext)
		{
			return this.GetFileOrDir(FTPfileInfo.DirectoryEntryTypes.File, ext);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00019FE4 File Offset: 0x000181E4
		public FTPdirectory GetDirectories()
		{
			return this.GetFileOrDir(FTPfileInfo.DirectoryEntryTypes.Directory, "");
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0001A004 File Offset: 0x00018204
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

		// Token: 0x06000302 RID: 770 RVA: 0x0001A0B4 File Offset: 0x000182B4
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

		// Token: 0x06000303 RID: 771 RVA: 0x0001A124 File Offset: 0x00018324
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

		// Token: 0x04000151 RID: 337
		private const char slash = '/';
	}
}
