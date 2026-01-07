using System;
using System.Text.RegularExpressions;

namespace VNS.Libs
{
	// Token: 0x02000063 RID: 99
	public class FTPfileInfo
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00017574 File Offset: 0x00015774
		public string FullName
		{
			get
			{
				return this.Path + this.Filename;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00017598 File Offset: 0x00015798
		public string Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600029B RID: 667 RVA: 0x000175B0 File Offset: 0x000157B0
		public string Path
		{
			get
			{
				return this._path + (this._path.EndsWith("/") ? "" : "/");
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600029C RID: 668 RVA: 0x000175EC File Offset: 0x000157EC
		public FTPfileInfo.DirectoryEntryTypes FileType
		{
			get
			{
				return this._fileType;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600029D RID: 669 RVA: 0x00017604 File Offset: 0x00015804
		public long Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0001761C File Offset: 0x0001581C
		// (set) Token: 0x0600029F RID: 671 RVA: 0x00017634 File Offset: 0x00015834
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00017640 File Offset: 0x00015840
		public string Permission
		{
			get
			{
				return this._permission;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x00017658 File Offset: 0x00015858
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x000176B4 File Offset: 0x000158B4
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

		// Token: 0x060002A3 RID: 675 RVA: 0x000176FC File Offset: 0x000158FC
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

		// Token: 0x060002A4 RID: 676 RVA: 0x0001782C File Offset: 0x00015A2C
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

		// Token: 0x04000142 RID: 322
		private string _filename;

		// Token: 0x04000143 RID: 323
		private string _path;

		// Token: 0x04000144 RID: 324
		private FTPfileInfo.DirectoryEntryTypes _fileType;

		// Token: 0x04000145 RID: 325
		private long _size;

		// Token: 0x04000146 RID: 326
		private DateTime _fileDateTime;

		// Token: 0x04000147 RID: 327
		private string _permission;

		// Token: 0x04000148 RID: 328
		private static string[] _ParseFormats = new string[]
		{
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})\\s+\\d+\\s+\\w+\\s+\\w+\\s+(?<size>\\d+)\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{4})\\s+(?<name>.+)",
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})\\s+\\d+\\s+\\d+\\s+(?<size>\\d+)\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{4})\\s+(?<name>.+)",
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})\\s+\\d+\\s+\\d+\\s+(?<size>\\d+)\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{1,2}:\\d{2})\\s+(?<name>.+)",
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})\\s+\\d+\\s+\\w+\\s+\\w+\\s+(?<size>\\d+)\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{1,2}:\\d{2})\\s+(?<name>.+)",
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})(\\s+)(?<size>(\\d+))(\\s+)(?<ctbit>(\\w+\\s\\w+))(\\s+)(?<size2>(\\d+))\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{2}:\\d{2})\\s+(?<name>.+)",
			"(?<timestamp>\\d{2}\\-\\d{2}\\-\\d{2}\\s+\\d{2}:\\d{2}[Aa|Pp][mM])\\s+(?<dir>\\<\\w+\\>){0,1}(?<size>\\d+){0,1}\\s+(?<name>.+)"
		};

		// Token: 0x02000064 RID: 100
		public enum DirectoryEntryTypes
		{
			// Token: 0x0400014A RID: 330
			File,
			// Token: 0x0400014B RID: 331
			Directory
		}
	}
}
