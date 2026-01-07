using System;

namespace Leadtools.Forms.Internal
{
	// Token: 0x0200001C RID: 28
	internal class FormProgressCallbackHelper
	{
		// Token: 0x060000FA RID: 250 RVA: 0x00007E44 File Offset: 0x00006044
		private FormProgressCallbackHelper()
		{
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00007E58 File Offset: 0x00006058
		public FormProgressCallbackHelper(FormProgressCallback callback, int totalPages)
		{
			this.a = callback;
			this.a = totalPages;
			this.b = 0;
			this.c = -1;
			this.d = 0;
			this.e = 100;
			this.a = false;
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00007EA0 File Offset: 0x000060A0
		public static FormProgressCallbackHelper Empty
		{
			get
			{
				return new FormProgressCallbackHelper
				{
					a = null,
					a = false
				};
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00007EC4 File Offset: 0x000060C4
		public bool HasCallback
		{
			get
			{
				return this.a != null;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00007EE0 File Offset: 0x000060E0
		public bool IsCanceled
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00007EF4 File Offset: 0x000060F4
		public void SetMinMax(int minimum, int maximum)
		{
			this.d = minimum;
			this.e = maximum;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00007F10 File Offset: 0x00006110
		public void BeginPage()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.b++;
					this.c = 0;
					this.a = !this.a(this.b, this.a, this.c);
					num = 1;
					continue;
				case 1:
					return;
				}
				if (true)
				{
				}
				if (this.a == null)
				{
					break;
				}
				num = 0;
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00007FA4 File Offset: 0x000061A4
		public void Advance(int value)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
				{
					int num2;
					if (num2 > this.c)
					{
						num = 3;
						continue;
					}
					return;
				}
				case 2:
					return;
				case 3:
				{
					int num2;
					this.c = num2;
					this.a = !this.a(this.b, this.a, this.c);
					num = 2;
					continue;
				}
				case 4:
				{
					int num2 = (int)((double)(value - this.d) * 100.0 / (double)(this.e - this.d));
					num = 1;
					continue;
				}
				}
				if (this.a == null)
				{
					break;
				}
				if (true)
				{
				}
				num = 4;
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00008084 File Offset: 0x00006284
		public void EndPage()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.a = !this.a(this.b, this.a, 100);
					num = 2;
					continue;
				case 2:
					goto IL_64;
				}
				if (this.a == null)
				{
					return;
				}
				num = 0;
			}
			IL_64:
			if (true)
			{
			}
		}

		// Token: 0x04000052 RID: 82
		private FormProgressCallback a;

		// Token: 0x04000053 RID: 83
		private int a;

		// Token: 0x04000054 RID: 84
		private int b;

		// Token: 0x04000055 RID: 85
		private int c;

		// Token: 0x04000056 RID: 86
		private int d;

		// Token: 0x04000057 RID: 87
		private int e;

		// Token: 0x04000058 RID: 88
		private bool a;
	}
}
