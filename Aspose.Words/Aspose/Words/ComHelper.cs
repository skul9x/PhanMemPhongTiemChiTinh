using System;
using System.IO;

namespace Aspose.Words
{
	// Token: 0x0200001B RID: 27
	public class ComHelper
	{
		// Token: 0x060000BE RID: 190 RVA: 0x00003B78 File Offset: 0x00001D78
		public Document Open(string fileName)
		{
			return new Document(fileName);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00003B80 File Offset: 0x00001D80
		public Document Open(Stream stream)
		{
			return new Document(stream);
		}
	}
}
