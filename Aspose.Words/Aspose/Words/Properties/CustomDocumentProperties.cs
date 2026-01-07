using System;
using Aspose.Words.NS013;
using Aspose.Words.NS025;

namespace Aspose.Words.Properties
{
	// Token: 0x02000639 RID: 1593
	public class CustomDocumentProperties : DocumentPropertyCollection
	{
		// Token: 0x06003D67 RID: 15719 RVA: 0x00142F84 File Offset: 0x00141184
		internal CustomDocumentProperties()
		{
		}

		// Token: 0x06003D68 RID: 15720 RVA: 0x00142F8C File Offset: 0x0014118C
		public DocumentProperty Add(string name, string value)
		{
			c0001c3.m000651(name, "name");
			c0001c3.m000650(value, "value");
			return base.m000063(enum0000a5.f000348, this.m00139a(), name, value);
		}

		// Token: 0x06003D69 RID: 15721 RVA: 0x00142FB4 File Offset: 0x001411B4
		public DocumentProperty Add(string name, int value)
		{
			c0001c3.m000651(name, "name");
			return base.m000063(enum0000a5.f000348, this.m00139a(), name, value);
		}

		// Token: 0x06003D6A RID: 15722 RVA: 0x00142FD8 File Offset: 0x001411D8
		public DocumentProperty Add(string name, DateTime value)
		{
			c0001c3.m000651(name, "name");
			return base.m000063(enum0000a5.f000348, this.m00139a(), name, value);
		}

		// Token: 0x06003D6B RID: 15723 RVA: 0x00142FFC File Offset: 0x001411FC
		public DocumentProperty Add(string name, bool value)
		{
			c0001c3.m000651(name, "name");
			return base.m000063(enum0000a5.f000348, this.m00139a(), name, value);
		}

		// Token: 0x06003D6C RID: 15724 RVA: 0x00143020 File Offset: 0x00141220
		public DocumentProperty Add(string name, double value)
		{
			c0001c3.m000651(name, "name");
			return base.m000063(enum0000a5.f000348, this.m00139a(), name, value);
		}

		// Token: 0x06003D6D RID: 15725 RVA: 0x00143044 File Offset: 0x00141244
		private int m00139a()
		{
			int num = 2;
			foreach (object obj in this)
			{
				DocumentProperty documentProperty = (DocumentProperty)obj;
				num = Math.Max(num, documentProperty.p0000a6 + 1);
			}
			return num;
		}
	}
}
