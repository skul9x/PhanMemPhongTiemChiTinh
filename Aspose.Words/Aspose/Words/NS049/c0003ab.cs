using System;
using System.Text;

namespace Aspose.Words.NS049
{
	// Token: 0x02000413 RID: 1043
	internal class c0003ab
	{
		// Token: 0x06002571 RID: 9585 RVA: 0x000CCB94 File Offset: 0x000CAD94
		internal string m000ae5(string p0)
		{
			this.f00145f.Length = 0;
			this.f0004ff = p0;
			this.f001461 = 0;
			bool flag = false;
			this.f001460 = 0;
			while (this.f001460 < p0.Length)
			{
				if (p0[this.f001460] == ' ')
				{
					if (!flag)
					{
						flag = true;
						this.f001461 = this.f001460;
					}
				}
				else if (flag)
				{
					this.m000ae6();
					flag = false;
				}
				this.f001460++;
			}
			if (flag)
			{
				this.m000ae6();
			}
			if (this.f00145f.Length > 0)
			{
				return this.f00145f.ToString();
			}
			return p0;
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x000CCC34 File Offset: 0x000CAE34
		private void m000ae6()
		{
			int num = this.f001460 - this.f001461;
			if (num > 1)
			{
				if (this.f00145f.Length == 0)
				{
					this.f00145f.Append(this.f0004ff);
				}
				int num2 = num - 1;
				for (int i = 0; i < num2; i++)
				{
					this.f00145f[this.f001461 + i] = '\u00a0';
				}
			}
		}

		// Token: 0x04001F58 RID: 8024
		private readonly StringBuilder f00145f = new StringBuilder();

		// Token: 0x04001F59 RID: 8025
		private string f0004ff;

		// Token: 0x04001F5A RID: 8026
		private int f001460;

		// Token: 0x04001F5B RID: 8027
		private int f001461;
	}
}
