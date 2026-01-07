using System;
using System.Text.RegularExpressions;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000050 RID: 80
	public class FTPfileInfo
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0001A178 File Offset: 0x00018378
		public string FullName
		{
			get
			{
				return this.Path + this.Filename;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0001A19C File Offset: 0x0001839C
		public string Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0001A1B4 File Offset: 0x000183B4
		public string Path
		{
			get
			{
				return this._path + (this._path.EndsWith("/") ? "" : "/");
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0001A1F0 File Offset: 0x000183F0
		public FTPfileInfo.DirectoryEntryTypes FileType
		{
			get
			{
				return this._fileType;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0001A208 File Offset: 0x00018408
		public long Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0001A220 File Offset: 0x00018420
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0001A238 File Offset: 0x00018438
		public DateTime FileDateTime
		{
			get
			{
				return this._fileDateTime;
			}
			internal set
			{
				this._fileDateTime = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0001A244 File Offset: 0x00018444
		public string Permission
		{
			get
			{
				return this._permission;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600030C RID: 780 RVA: 0x0001A25C File Offset: 0x0001845C
		public string Extension
		{
			get
			{
				int num = this.Filename.LastIndexOf(".");
				string result;
				if (num >= 0 && num < this.Filename.Length - 1)
				{
					result = this.Filename.Substring(num + 1);
				}
				else
				{
					result = "";
				}
				return result;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0001A2B8 File Offset: 0x000184B8
		public string NameOnly
		{
			get
			{
				int num = this.Filename.LastIndexOf(".");
				string result;
				if (num > 0)
				{
					result = this.Filename.Substring(0, num);
				}
				else
				{
					result = this.Filename;
				}
				return result;
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0001A300 File Offset: 0x00018500
		public FTPfileInfo(string line, string path)
		{
			Match matchingRegex = this.GetMatchingRegex(line);
			if (matchingRegex == null)
			{
				throw new ApplicationException("Unable to parse line: " + line);
			}
			this._filename = matchingRegex.Groups["name"].Value;
			this._path = path;
			long.TryParse(matchingRegex.Groups["size"].Value, out this._size);
			this._permission = matchingRegex.Groups["permission"].Value;
			string value = matchingRegex.Groups["dir"].Value;
			if (value != "" && value != "-")
			{
				this._fileType = FTPfileInfo.DirectoryEntryTypes.Directory;
			}
			else
			{
				this._fileType = FTPfileInfo.DirectoryEntryTypes.File;
			}
			try
			{
				this._fileDateTime = DateTime.Parse(matchingRegex.Groups["timestamp"].Value);
			}
			catch (Exception)
			{
				this._fileDateTime = Convert.ToDateTime(null);
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0001A430 File Offset: 0x00018630
		private Match GetMatchingRegex(string line)
		{
			for (int i = 0; i <= FTPfileInfo._ParseFormats.Length - 1; i++)
			{
				Regex regex = new Regex(FTPfileInfo._ParseFormats[i]);
				Match match = regex.Match(line);
				if (match.Success)
				{
					return match;
				}
			}
			return null;
		}

		// Token: 0x04000152 RID: 338
		private string _filename;

		// Token: 0x04000153 RID: 339
		private string _path;

		// Token: 0x04000154 RID: 340
		private FTPfileInfo.DirectoryEntryTypes _fileType;

		// Token: 0x04000155 RID: 341
		private long _size;

		// Token: 0x04000156 RID: 342
		private DateTime _fileDateTime;

		// Token: 0x04000157 RID: 343
		private string _permission;

		// Token: 0x04000158 RID: 344
		private static string[] _ParseFormats = new string[]
		{
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})\\s+\\d+\\s+\\w+\\s+\\w+\\s+(?<size>\\d+)\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{4})\\s+(?<name>.+)",
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})\\s+\\d+\\s+\\d+\\s+(?<size>\\d+)\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{4})\\s+(?<name>.+)",
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})\\s+\\d+\\s+\\d+\\s+(?<size>\\d+)\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{1,2}:\\d{2})\\s+(?<name>.+)",
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})\\s+\\d+\\s+\\w+\\s+\\w+\\s+(?<size>\\d+)\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{1,2}:\\d{2})\\s+(?<name>.+)",
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})(\\s+)(?<size>(\\d+))(\\s+)(?<ctbit>(\\w+\\s\\w+))(\\s+)(?<size2>(\\d+))\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{2}:\\d{2})\\s+(?<name>.+)",
			"(?<timestamp>\\d{2}\\-\\d{2}\\-\\d{2}\\s+\\d{2}:\\d{2}[Aa|Pp][mM])\\s+(?<dir>\\<\\w+\\>){0,1}(?<size>\\d+){0,1}\\s+(?<name>.+)"
		};

		// Token: 0x02000051 RID: 81
		public enum DirectoryEntryTypes
		{
			// Token: 0x0400015A RID: 346
			File,
			// Token: 0x0400015B RID: 347
			Directory
		}
	}
}
