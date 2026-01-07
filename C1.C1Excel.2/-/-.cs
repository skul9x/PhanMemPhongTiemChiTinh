using System;
using System.Globalization;
using System.Text;

namespace \u0080\u0083\u0002
{
	// Token: 0x020000B4 RID: 180
	internal class \u0084\u0083\u0002
	{
		// Token: 0x0600076C RID: 1900 RVA: 0x00039070 File Offset: 0x00035870
		private \u0084\u0083\u0002()
		{
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00039078 File Offset: 0x00035878
		internal static Encoding Encoding
		{
			get
			{
				if (\u0084\u0083\u0002.\u0001 == null)
				{
					\u0084\u0083\u0002.\u0001 = Encoding.Default;
					try
					{
						int oemcodePage = CultureInfo.CurrentCulture.TextInfo.OEMCodePage;
						\u0084\u0083\u0002.\u0001 = Encoding.GetEncoding(oemcodePage);
					}
					catch
					{
					}
				}
				return \u0084\u0083\u0002.\u0001;
			}
		}

		// Token: 0x04000687 RID: 1671
		private static Encoding \u0001;
	}
}
