using System;
using System.IO;

namespace RestSharp.Authenticators.OAuth
{
	// Token: 0x02000010 RID: 16
	internal class HttpPostParameter : WebParameter
	{
		// Token: 0x06000071 RID: 113 RVA: 0x000032C4 File Offset: 0x000014C4
		public HttpPostParameter(string name, string value) : base(name, value)
		{
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000032CE File Offset: 0x000014CE
		// (set) Token: 0x06000073 RID: 115 RVA: 0x000032D6 File Offset: 0x000014D6
		public virtual HttpPostParameterType Type { get; private set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000074 RID: 116 RVA: 0x000032DF File Offset: 0x000014DF
		// (set) Token: 0x06000075 RID: 117 RVA: 0x000032E7 File Offset: 0x000014E7
		public virtual string FileName { get; private set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000076 RID: 118 RVA: 0x000032F0 File Offset: 0x000014F0
		// (set) Token: 0x06000077 RID: 119 RVA: 0x000032F8 File Offset: 0x000014F8
		public virtual string FilePath { get; private set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00003301 File Offset: 0x00001501
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00003309 File Offset: 0x00001509
		public virtual Stream FileStream { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00003312 File Offset: 0x00001512
		// (set) Token: 0x0600007B RID: 123 RVA: 0x0000331A File Offset: 0x0000151A
		public virtual string ContentType { get; private set; }

		// Token: 0x0600007C RID: 124 RVA: 0x00003324 File Offset: 0x00001524
		public static HttpPostParameter CreateFile(string name, string fileName, string filePath, string contentType)
		{
			return new HttpPostParameter(name, string.Empty)
			{
				Type = HttpPostParameterType.File,
				FileName = fileName,
				FilePath = filePath,
				ContentType = contentType
			};
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000335C File Offset: 0x0000155C
		public static HttpPostParameter CreateFile(string name, string fileName, Stream fileStream, string contentType)
		{
			return new HttpPostParameter(name, string.Empty)
			{
				Type = HttpPostParameterType.File,
				FileName = fileName,
				FileStream = fileStream,
				ContentType = contentType
			};
		}
	}
}
