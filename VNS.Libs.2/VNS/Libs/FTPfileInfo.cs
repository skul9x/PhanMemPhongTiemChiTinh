using System;
using System.Text.RegularExpressions;

namespace VNS.Libs
{
	// Token: 0x0200009D RID: 157
	public class FTPfileInfo
	{
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x00023400 File Offset: 0x00021600
		public string FullName
		{
			get
			{
				return this.Path + this.Filename;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00023424 File Offset: 0x00021624
		public string Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x0002343C File Offset: 0x0002163C
		public string Path
		{
			get
			{
				return this._path + (this._path.EndsWith("/") ? "" : "/");
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x00023478 File Offset: 0x00021678
		public FTPfileInfo.DirectoryEntryTypes FileType
		{
			get
			{
				return this._fileType;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x00023490 File Offset: 0x00021690
		public long Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x000234A8 File Offset: 0x000216A8
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x000234C0 File Offset: 0x000216C0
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

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x000234CC File Offset: 0x000216CC
		public string Permission
		{
			get
			{
				return this._permission;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x000234E4 File Offset: 0x000216E4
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

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x00023540 File Offset: 0x00021740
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

		// Token: 0x060006B3 RID: 1715 RVA: 0x00023588 File Offset: 0x00021788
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

		// Token: 0x060006B4 RID: 1716 RVA: 0x000236B8 File Offset: 0x000218B8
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

		// Token: 0x0400037F RID: 895
		private string _filename;

		// Token: 0x04000380 RID: 896
		private string _path;

		// Token: 0x04000381 RID: 897
		private FTPfileInfo.DirectoryEntryTypes _fileType;

		// Token: 0x04000382 RID: 898
		private long _size;

		// Token: 0x04000383 RID: 899
		private DateTime _fileDateTime;

		// Token: 0x04000384 RID: 900
		private string _permission;

		// Token: 0x04000385 RID: 901
		private static string[] _ParseFormats = new string[]
		{
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})\\s+\\d+\\s+\\w+\\s+\\w+\\s+(?<size>\\d+)\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{4})\\s+(?<name>.+)",
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})\\s+\\d+\\s+\\d+\\s+(?<size>\\d+)\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{4})\\s+(?<name>.+)",
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})\\s+\\d+\\s+\\d+\\s+(?<size>\\d+)\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{1,2}:\\d{2})\\s+(?<name>.+)",
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})\\s+\\d+\\s+\\w+\\s+\\w+\\s+(?<size>\\d+)\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{1,2}:\\d{2})\\s+(?<name>.+)",
			"(?<dir>[\\-d])(?<permission>([\\-r][\\-w][\\-xs]){3})(\\s+)(?<size>(\\d+))(\\s+)(?<ctbit>(\\w+\\s\\w+))(\\s+)(?<size2>(\\d+))\\s+(?<timestamp>\\w+\\s+\\d+\\s+\\d{2}:\\d{2})\\s+(?<name>.+)",
			"(?<timestamp>\\d{2}\\-\\d{2}\\-\\d{2}\\s+\\d{2}:\\d{2}[Aa|Pp][mM])\\s+(?<dir>\\<\\w+\\>){0,1}(?<size>\\d+){0,1}\\s+(?<name>.+)"
		};

		// Token: 0x0200009E RID: 158
		public enum DirectoryEntryTypes
		{
			// Token: 0x04000387 RID: 903
			File,
			// Token: 0x04000388 RID: 904
			Directory
		}
	}
}
