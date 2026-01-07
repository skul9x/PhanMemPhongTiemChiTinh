using System;
using System.Collections;

namespace Aspose.Words.NS012
{
	// Token: 0x02000163 RID: 355
	internal class c000220 : c00021f
	{
		// Token: 0x06000DBB RID: 3515 RVA: 0x000373C8 File Offset: 0x000355C8
		internal c000220(int number)
		{
			base.m000718(number);
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x000373D8 File Offset: 0x000355D8
		// Note: this type is marked as 'beforefieldinit'.
		static c000220()
		{
			string[,] array = new string[2, 9];
			array[0, 0] = "one";
			array[0, 1] = "two";
			array[0, 2] = "three";
			array[0, 3] = "four";
			array[0, 4] = "five";
			array[0, 5] = "six";
			array[0, 6] = "seven";
			array[0, 7] = "eight";
			array[0, 8] = "nine";
			array[1, 0] = "eleven";
			array[1, 1] = "twelve";
			array[1, 2] = "thirteen";
			array[1, 3] = "fourteen";
			array[1, 4] = "fifteen";
			array[1, 5] = "sixteen";
			array[1, 6] = "seventeen";
			array[1, 7] = "eighteen";
			array[1, 8] = "nineteen";
			c000220.f000af0 = array;
			c000220.f000af1 = new string[]
			{
				"ten",
				"twenty",
				"thirty",
				"forty",
				"fifty",
				"sixty",
				"seventy",
				"eighty",
				"ninety"
			};
			string[,] array2 = new string[2, 9];
			array2[0, 0] = "first";
			array2[0, 1] = "second";
			array2[0, 2] = "third";
			array2[0, 3] = "fourth";
			array2[0, 4] = "fifth";
			array2[0, 5] = "sixth";
			array2[0, 6] = "seventh";
			array2[0, 7] = "eighth";
			array2[0, 8] = "ninth";
			array2[1, 0] = "eleventh";
			array2[1, 1] = "twelfth";
			array2[1, 2] = "thirteenth";
			array2[1, 3] = "fourteenth";
			array2[1, 4] = "fifteenth";
			array2[1, 5] = "sixteenth";
			array2[1, 6] = "seventeenth";
			array2[1, 7] = "eighteenth";
			array2[1, 8] = "nineteenth";
			c000220.f000af2 = array2;
			c000220.f000af3 = new string[]
			{
				"tenth",
				"twentieth",
				"thirtieth",
				"fortieth",
				"fiftieth",
				"sixtieth",
				"seventieth",
				"eightieth",
				"ninetieth"
			};
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x00037684 File Offset: 0x00035884
		internal override string ToString(bool isCardinal)
		{
			ArrayList arrayList = new ArrayList();
			if (this.f00075b == 0)
			{
				return string.Empty;
			}
			if (this.f00075b >= 100)
			{
				arrayList.Add(c000220.f000af0[0, this.f000aef[2] - 1]);
				if (!isCardinal && this.f000aef[0] == 0 && this.f000aef[1] == 0)
				{
					arrayList.Add("hundredth");
					return c00021f.m000719(arrayList);
				}
				arrayList.Add("hundred");
			}
			if (this.f00075b < 10)
			{
				arrayList.Add(c000220.m00071a(0, this.f000aef[0] - 1, isCardinal));
			}
			else if (this.f000aef[0] == 0)
			{
				arrayList.Add(c000220.m00071b(this.f000aef[1] - 1, isCardinal));
			}
			else if (this.f000aef[1] >= 2)
			{
				arrayList.Add(string.Format("{0}-{1}", c000220.m00071b(this.f000aef[1] - 1, true), c000220.m00071a(0, this.f000aef[0] - 1, isCardinal)));
			}
			else
			{
				arrayList.Add(c000220.m00071a(this.f000aef[1], this.f000aef[0] - 1, isCardinal));
			}
			return c00021f.m000719(arrayList);
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x000377B0 File Offset: 0x000359B0
		protected override void SplitToDigits()
		{
			this.f000aef = new int[3];
			this.f000aef[0] = this.f00075b % 10;
			this.f000aef[1] = this.f00075b / 10 % 10;
			this.f000aef[2] = this.f00075b / 100;
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00037800 File Offset: 0x00035A00
		private static string m00071a(int p0, int p1, bool p2)
		{
			if (!p2)
			{
				return c000220.f000af2[p0, p1];
			}
			return c000220.f000af0[p0, p1];
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x00037820 File Offset: 0x00035A20
		private static string m00071b(int p0, bool p1)
		{
			if (!p1)
			{
				return c000220.f000af3[p0];
			}
			return c000220.f000af1[p0];
		}

		// Token: 0x04000B19 RID: 2841
		private static string[,] f000af0;

		// Token: 0x04000B1A RID: 2842
		private static string[] f000af1;

		// Token: 0x04000B1B RID: 2843
		private static string[,] f000af2;

		// Token: 0x04000B1C RID: 2844
		private static string[] f000af3;
	}
}
