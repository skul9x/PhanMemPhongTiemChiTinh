using System;

namespace Aspose.Words.NS014
{
	// Token: 0x020001D6 RID: 470
	internal struct c000191
	{
		// Token: 0x060011C3 RID: 4547 RVA: 0x00041F44 File Offset: 0x00040144
		internal int m00053b()
		{
			int num = 0;
			num |= (this.f0007d5 ? 8192 : 0);
			num |= (this.f0007df.f00075e ? 4096 : 0);
			num |= (this.f0007de.f00075e ? 2048 : 0);
			num |= (this.f0007e3.f00075e ? 1024 : 0);
			num |= (this.f0007e2.f00075e ? 512 : 0);
			num |= (this.f0007e1.f00075e ? 256 : 0);
			num |= (this.f0007e0.f00075e ? 128 : 0);
			num |= (this.f0007d6 ? 32 : 0);
			num |= (this.f0007d7 ? 16 : 0);
			num |= (this.f0007d8 ? 8 : 0);
			num |= (this.f0007d9 ? 4 : 0);
			num |= (this.f0007db ? 2 : 0);
			return num | (this.f0007da ? 1 : 0);
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x00042054 File Offset: 0x00040254
		internal void m00053c(int p0)
		{
			this.f0007d5 = ((p0 & 8192) != 0);
			this.f0007df.f00075e = ((p0 & 4096) != 0);
			this.f0007de.f00075e = ((p0 & 2048) != 0);
			this.f0007e3.f00075e = ((p0 & 1024) != 0);
			this.f0007e2.f00075e = ((p0 & 512) != 0);
			this.f0007e1.f00075e = ((p0 & 256) != 0);
			this.f0007e0.f00075e = ((p0 & 128) != 0);
			this.f0007d6 = ((p0 & 32) != 0);
			this.f0007d7 = ((p0 & 16) != 0);
			this.f0007d8 = ((p0 & 8) != 0);
			this.f0007d9 = ((p0 & 4) != 0);
			this.f0007db = ((p0 & 2) != 0);
			this.f0007da = ((p0 & 1) != 0);
		}

		// Token: 0x04000F76 RID: 3958
		internal bool f0007d5;

		// Token: 0x04000F77 RID: 3959
		internal bool f0007d6;

		// Token: 0x04000F78 RID: 3960
		internal bool f0007d7;

		// Token: 0x04000F79 RID: 3961
		internal bool f0007d8;

		// Token: 0x04000F7A RID: 3962
		internal bool f0007d9;

		// Token: 0x04000F7B RID: 3963
		internal bool f0007da;

		// Token: 0x04000F7C RID: 3964
		internal bool f0007db;

		// Token: 0x04000F7D RID: 3965
		internal c000182 f0007dc;

		// Token: 0x04000F7E RID: 3966
		internal c000182 f0007dd;

		// Token: 0x04000F7F RID: 3967
		internal c000182 f0007de;

		// Token: 0x04000F80 RID: 3968
		internal c000182 f0007df;

		// Token: 0x04000F81 RID: 3969
		internal c000182 f0007e0;

		// Token: 0x04000F82 RID: 3970
		internal c000182 f0007e1;

		// Token: 0x04000F83 RID: 3971
		internal c000182 f0007e2;

		// Token: 0x04000F84 RID: 3972
		internal c000182 f0007e3;
	}
}
