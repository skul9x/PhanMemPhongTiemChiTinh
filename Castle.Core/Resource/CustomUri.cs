using System;
using System.Text;

namespace Castle.Core.Resource
{
	// Token: 0x02000059 RID: 89
	[Serializable]
	public sealed class CustomUri
	{
		// Token: 0x06000245 RID: 581 RVA: 0x000047CC File Offset: 0x000037CC
		public CustomUri(string resourceIdentifier)
		{
			CustomUri.SanityCheck(resourceIdentifier);
			this.ParseIdentifier(resourceIdentifier);
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000246 RID: 582 RVA: 0x000047E1 File Offset: 0x000037E1
		public bool IsUnc
		{
			get
			{
				return this.isUnc;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000247 RID: 583 RVA: 0x000047E9 File Offset: 0x000037E9
		public bool IsFile
		{
			get
			{
				return this.isFile;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000248 RID: 584 RVA: 0x000047F1 File Offset: 0x000037F1
		public bool IsAssembly
		{
			get
			{
				return this.isAssembly;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000249 RID: 585 RVA: 0x000047F9 File Offset: 0x000037F9
		public string AbsolutePath
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600024A RID: 586 RVA: 0x00004800 File Offset: 0x00003800
		public string Scheme
		{
			get
			{
				return this.scheme;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00004808 File Offset: 0x00003808
		public string Host
		{
			get
			{
				return this.host;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00004810 File Offset: 0x00003810
		public string Path
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00004818 File Offset: 0x00003818
		private void ParseIdentifier(string identifier)
		{
			int num = identifier.IndexOf(':');
			if (num == -1 && (identifier[0] != '\\' || identifier[1] != '\\') && identifier[0] != '/')
			{
				throw new ArgumentException("Invalid Uri: no scheme delimiter found on " + identifier);
			}
			bool flag = true;
			if (identifier[0] == '\\' && identifier[1] == '\\')
			{
				this.isUnc = true;
				this.isFile = true;
				this.scheme = CustomUri.UriSchemeFile;
				flag = false;
			}
			else if (identifier[num + 1] == '/' && identifier[num + 2] == '/')
			{
				this.scheme = identifier.Substring(0, num);
				this.isFile = (this.scheme == CustomUri.UriSchemeFile);
				this.isAssembly = (this.scheme == CustomUri.UriSchemeAssembly);
				identifier = identifier.Substring(num + CustomUri.SchemeDelimiter.Length);
			}
			else
			{
				this.isFile = true;
				this.scheme = CustomUri.UriSchemeFile;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in identifier.ToCharArray())
			{
				if (flag && (c == '\\' || c == '/'))
				{
					if (this.host == null && !this.IsFile)
					{
						this.host = stringBuilder.ToString();
						stringBuilder.Length = 0;
					}
					stringBuilder.Append('/');
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			this.path = stringBuilder.ToString();
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000498B File Offset: 0x0000398B
		private static void SanityCheck(string resourceIdentifier)
		{
			if (resourceIdentifier == null)
			{
				throw new ArgumentNullException("resourceIdentifier");
			}
			if (resourceIdentifier == string.Empty)
			{
				throw new ArgumentException("Empty resource identifier is not allowed", "resourceIdentifier");
			}
		}

		// Token: 0x0400007A RID: 122
		public static readonly string SchemeDelimiter = "://";

		// Token: 0x0400007B RID: 123
		public static readonly string UriSchemeFile = "file";

		// Token: 0x0400007C RID: 124
		public static readonly string UriSchemeAssembly = "assembly";

		// Token: 0x0400007D RID: 125
		private string scheme;

		// Token: 0x0400007E RID: 126
		private string host;

		// Token: 0x0400007F RID: 127
		private string path;

		// Token: 0x04000080 RID: 128
		private bool isUnc;

		// Token: 0x04000081 RID: 129
		private bool isFile;

		// Token: 0x04000082 RID: 130
		private bool isAssembly;
	}
}
