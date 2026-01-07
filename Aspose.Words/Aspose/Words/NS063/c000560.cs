using System;

namespace Aspose.Words.NS063
{
	// Token: 0x020004E9 RID: 1257
	internal class c000560 : c00055f
	{
		// Token: 0x06002D80 RID: 11648 RVA: 0x00107DA8 File Offset: 0x00105FA8
		internal c000560(string documentBaseName, Document srcDoc) : base("META-INF/container.xml", documentBaseName, srcDoc)
		{
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x00107DB8 File Offset: 0x00105FB8
		internal void m000e97()
		{
			base.p000185.WriteStartDocument();
			base.m000708("container");
			base.m000710("xmlns", "urn:oasis:names:tc:opendocument:xmlns:container");
			base.m000710("version", "1.0");
			base.m000708("rootfiles");
			base.m000708("rootfile");
			base.m000710("full-path", base.p0003db);
			base.m000710("media-type", "application/oebps-package+xml");
			base.m000709();
			base.m00070a();
			base.m000707();
		}
	}
}
