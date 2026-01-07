using System;
using System.IO;

namespace RestSharp
{
	// Token: 0x02000031 RID: 49
	public class FileParameter
	{
		// Token: 0x060001A6 RID: 422 RVA: 0x00008A94 File Offset: 0x00006C94
		public static FileParameter Create(string name, byte[] data, string filename, string contentType)
		{
			long longLength = data.LongLength;
			return new FileParameter
			{
				Writer = delegate(Stream s)
				{
					s.Write(data, 0, data.Length);
				},
				FileName = filename,
				ContentType = contentType,
				ContentLength = longLength,
				Name = name
			};
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00008AEF File Offset: 0x00006CEF
		public static FileParameter Create(string name, byte[] data, string filename)
		{
			return FileParameter.Create(name, data, filename, null);
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00008AFA File Offset: 0x00006CFA
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00008B02 File Offset: 0x00006D02
		public long ContentLength { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00008B0B File Offset: 0x00006D0B
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00008B13 File Offset: 0x00006D13
		public Action<Stream> Writer { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00008B1C File Offset: 0x00006D1C
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00008B24 File Offset: 0x00006D24
		public string FileName { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00008B2D File Offset: 0x00006D2D
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00008B35 File Offset: 0x00006D35
		public string ContentType { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00008B3E File Offset: 0x00006D3E
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00008B46 File Offset: 0x00006D46
		public string Name { get; set; }
	}
}
