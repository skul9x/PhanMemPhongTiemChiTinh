using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x0200067D RID: 1661
	public class WriteProtection
	{
		// Token: 0x06004041 RID: 16449 RVA: 0x00148638 File Offset: 0x00146838
		internal WriteProtection m0000f3()
		{
			WriteProtection writeProtection = (WriteProtection)base.MemberwiseClone();
			writeProtection.f000a6d = this.f000a6d.m0000f3();
			return writeProtection;
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06004042 RID: 16450 RVA: 0x00148664 File Offset: 0x00146864
		// (set) Token: 0x06004043 RID: 16451 RVA: 0x0014866C File Offset: 0x0014686C
		public bool ReadOnlyRecommended
		{
			get
			{
				return this.f0016f4;
			}
			set
			{
				this.f0016f4 = value;
			}
		}

		// Token: 0x06004044 RID: 16452 RVA: 0x00148678 File Offset: 0x00146878
		public void SetPassword(string password)
		{
			c0001c3.m000650(password, "password");
			this.f0016f5 = password;
			this.f000a6d.f00019a = null;
		}

		// Token: 0x06004045 RID: 16453 RVA: 0x00148698 File Offset: 0x00146898
		internal string m000c7c()
		{
			return this.f0016f5;
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06004046 RID: 16454 RVA: 0x001486A0 File Offset: 0x001468A0
		internal c00007d p000157
		{
			get
			{
				return this.f000a6d;
			}
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x06004047 RID: 16455 RVA: 0x001486A8 File Offset: 0x001468A8
		public bool IsWriteProtected
		{
			get
			{
				return c0001c3.m00064e(this.f0016f5) || !this.f000a6d.p00003f;
			}
		}

		// Token: 0x06004048 RID: 16456 RVA: 0x001486C8 File Offset: 0x001468C8
		internal void m0006ae()
		{
			if (c0001c3.m00064e(this.f0016f5) && this.f000a6d.p00003f)
			{
				this.f000a6d.m000134(this.f0016f5);
			}
		}

		// Token: 0x04002EC3 RID: 11971
		private bool f0016f4;

		// Token: 0x04002EC4 RID: 11972
		private string f0016f5 = "";

		// Token: 0x04002EC5 RID: 11973
		private c00007d f000a6d = new c00007d();
	}
}
