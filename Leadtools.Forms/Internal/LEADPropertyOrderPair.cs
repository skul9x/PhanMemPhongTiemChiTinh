using System;
using System.Diagnostics.CodeAnalysis;

namespace Leadtools.Forms.Internal
{
	// Token: 0x0200001B RID: 27
	internal class LEADPropertyOrderPair : IComparable
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00007D70 File Offset: 0x00005F70
		public string Name
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00007D84 File Offset: 0x00005F84
		public LEADPropertyOrderPair(string name, int order)
		{
			this.a = order;
			this.a = name;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00007DA8 File Offset: 0x00005FA8
		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily")]
		public int CompareTo(object obj)
		{
			for (;;)
			{
				int num = ((LEADPropertyOrderPair)obj).a;
				if (true)
				{
				}
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num > this.a)
						{
							num2 = 3;
							continue;
						}
						return 1;
					case 1:
						if (num == this.a)
						{
							num2 = 2;
							continue;
						}
						num2 = 0;
						continue;
					case 2:
						goto IL_4E;
					case 3:
						return -1;
					}
					break;
				}
			}
			IL_4E:
			string strB = ((LEADPropertyOrderPair)obj).a;
			return string.Compare(this.a, strB, StringComparison.Ordinal);
		}

		// Token: 0x04000050 RID: 80
		private int a;

		// Token: 0x04000051 RID: 81
		private string a;
	}
}
