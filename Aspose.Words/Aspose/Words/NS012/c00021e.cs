using System;
using System.Collections;
using System.Text;

namespace Aspose.Words.NS012
{
	// Token: 0x02000161 RID: 353
	internal class c00021e : c00021f
	{
		// Token: 0x06000DA0 RID: 3488 RVA: 0x00036E0C File Offset: 0x0003500C
		internal c00021e()
		{
			base.m000718(0);
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00036E1C File Offset: 0x0003501C
		// Note: this type is marked as 'beforefieldinit'.
		static c00021e()
		{
			string[,] array = new string[4, 9];
			array[0, 0] = "i";
			array[0, 1] = "ii";
			array[0, 2] = "iii";
			array[0, 3] = "iv";
			array[0, 4] = "v";
			array[0, 5] = "vi";
			array[0, 6] = "vii";
			array[0, 7] = "viii";
			array[0, 8] = "ix";
			array[1, 0] = "x";
			array[1, 1] = "xx";
			array[1, 2] = "xxx";
			array[1, 3] = "xl";
			array[1, 4] = "l";
			array[1, 5] = "lx";
			array[1, 6] = "lxx";
			array[1, 7] = "lxxx";
			array[1, 8] = "xc";
			array[2, 0] = "c";
			array[2, 1] = "cc";
			array[2, 2] = "ccc";
			array[2, 3] = "cd";
			array[2, 4] = "d";
			array[2, 5] = "dc";
			array[2, 6] = "dcc";
			array[2, 7] = "dccc";
			array[2, 8] = "cm";
			array[3, 0] = "m";
			array[3, 1] = "mm";
			array[3, 2] = "mmm";
			array[3, 3] = "mmmm";
			array[3, 4] = "mmmmm";
			array[3, 5] = "mmmmmm";
			array[3, 6] = "mmmmmmm";
			array[3, 7] = "mmmmmmmm";
			array[3, 8] = "mmmmmmmmm";
			c00021e.f001e77 = array;
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x00037034 File Offset: 0x00035234
		internal string m0012ec()
		{
			return this.f00075b.ToString();
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x00037044 File Offset: 0x00035244
		internal string m0012ed()
		{
			return this.f00075b.ToString("0#");
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x00037058 File Offset: 0x00035258
		internal string m0012ee()
		{
			return this.m0012f0('a');
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x00037064 File Offset: 0x00035264
		internal string m0012ef()
		{
			return this.m0012f0('A');
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00037070 File Offset: 0x00035270
		private string m0012f0(char p0)
		{
			if (this.f00075b < 1)
			{
				throw new ArgumentOutOfRangeException(string.Intern("Number must be not less than 1 in this format."));
			}
			int num = (this.f00075b - 1) / 26;
			int num2 = (this.f00075b - 1) % 26;
			return new string((char)((int)p0 + num2), num + 1);
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x000370BC File Offset: 0x000352BC
		internal string m0012f1()
		{
			if (this.f00075b > 9999)
			{
				throw new InvalidOperationException(string.Intern("List numbers > 9999 are not supported in this format."));
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = this.f000aef.Length - 1; i >= 0; i--)
			{
				if (this.f000aef[i] != 0)
				{
					stringBuilder.Append(c00021e.f001e77[i, this.f000aef[i] - 1]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00037130 File Offset: 0x00035330
		internal string m0012f2()
		{
			return this.m0012f1().ToUpper();
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00037140 File Offset: 0x00035340
		internal string m0012f3()
		{
			string arg;
			switch (this.f000aef[0])
			{
			case 1:
				arg = "st";
				break;
			case 2:
				arg = "nd";
				break;
			case 3:
				arg = "rd";
				break;
			default:
				arg = "th";
				break;
			}
			return string.Format("{0}{1}", this.f00075b, arg);
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x000371A0 File Offset: 0x000353A0
		internal string m0012f4()
		{
			return base.m000716();
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x000371A8 File Offset: 0x000353A8
		internal string m0012f5()
		{
			return base.m000717();
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x000371B0 File Offset: 0x000353B0
		internal override string ToString(bool isCardinal)
		{
			if (!isCardinal)
			{
				this.f001e75 = true;
			}
			StringBuilder stringBuilder = new StringBuilder(this.m0012f6(isCardinal));
			if (!isCardinal && this.f001e75)
			{
				stringBuilder.Append("th");
			}
			stringBuilder[0] = char.ToUpper(stringBuilder[0]);
			return stringBuilder.ToString();
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x00037204 File Offset: 0x00035404
		protected override void SplitToDigits()
		{
			int i = this.f00075b;
			int num = this.f00075b;
			ArrayList arrayList = new ArrayList();
			while (i >= 10)
			{
				i /= 10;
				int num2 = num - i * 10;
				arrayList.Add(num2);
				num = i;
			}
			arrayList.Add(i);
			this.f000aef = (int[])arrayList.ToArray(typeof(int));
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x00037270 File Offset: 0x00035470
		private string m0012f6(bool p0)
		{
			if (base.p000107)
			{
				return "Zero";
			}
			ArrayList arrayList = new ArrayList();
			c000220[] array = this.m0012f7();
			for (int i = array.Length - 1; i > 0; i--)
			{
				if (!array[i].p000107)
				{
					arrayList.Add(array[i].m000716());
					arrayList.Add(c00021e.f001e76[i]);
				}
			}
			if (!array[0].p000107)
			{
				arrayList.Add(array[0].ToString(p0));
				if (!p0)
				{
					this.f001e75 = false;
				}
			}
			return c00021f.m000719(arrayList);
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x000372FC File Offset: 0x000354FC
		private c000220[] m0012f7()
		{
			int i = this.f00075b;
			ArrayList arrayList = new ArrayList();
			while (i > 0)
			{
				arrayList.Add(new c000220(i % 1000));
				i /= 1000;
			}
			return (c000220[])arrayList.ToArray(typeof(c000220));
		}

		// Token: 0x04000B13 RID: 2835
		private const int f001e74 = 26;

		// Token: 0x04000B14 RID: 2836
		private bool f001e75;

		// Token: 0x04000B15 RID: 2837
		private static readonly string[] f001e76 = new string[]
		{
			"million",
			"thousand",
			""
		};

		// Token: 0x04000B16 RID: 2838
		private static readonly string[,] f001e77;
	}
}
