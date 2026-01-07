using System;

// Token: 0x0200003A RID: 58
internal class dw : cr
{
	// Token: 0x0600023C RID: 572 RVA: 0x0001261C File Offset: 0x0001161C
	public dw(bool A_0)
	{
		int i;
		int num = i = 0;
		while (i < 164)
		{
			if (num < dw.a.GetLength(0) && (int)dw.a[num, 0] == i)
			{
				if (A_0)
				{
					base.c(dw.a[num, 1]);
				}
				else
				{
					base.b(dw.a[num, 1]);
				}
				num++;
			}
			else
			{
				base.c("");
			}
			i++;
		}
	}

	// Token: 0x0600023D RID: 573 RVA: 0x000126A0 File Offset: 0x000116A0
	public void a(int A_0, string A_1)
	{
		if (A_0 < this.Count)
		{
			this[A_0] = A_1;
			return;
		}
		for (int i = this.Count; i < A_0; i++)
		{
			base.c("");
		}
		base.c(A_1);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x000126E4 File Offset: 0x000116E4
	// Note: this type is marked as 'beforefieldinit'.
	static dw()
	{
		object[,] array = new object[35, 2];
		array[0, 0] = 1;
		array[0, 1] = "0";
		array[1, 0] = 2;
		array[1, 1] = "0.00";
		array[2, 0] = 3;
		array[2, 1] = "#,##0";
		array[3, 0] = 4;
		array[3, 1] = "#,##0.00";
		array[4, 0] = 5;
		array[4, 1] = "$#,##0_);($#,##0)";
		array[5, 0] = 6;
		array[5, 1] = "$#,##0_);[Red]($#,##0)";
		array[6, 0] = 7;
		array[6, 1] = "$#,##0.00_);($#,##0.00)";
		array[7, 0] = 8;
		array[7, 1] = "$#,##0.00_);[Red]($#,##0.00)";
		array[8, 0] = 9;
		array[8, 1] = "0%";
		array[9, 0] = 10;
		array[9, 1] = "0.00%";
		array[10, 0] = 11;
		array[10, 1] = "0.00E+00";
		array[11, 0] = 12;
		array[11, 1] = "# ?/?";
		array[12, 0] = 13;
		array[12, 1] = "# ??/??";
		array[13, 0] = 14;
		array[13, 1] = "M/D/YY";
		array[14, 0] = 15;
		array[14, 1] = "D-MMM-YY";
		array[15, 0] = 16;
		array[15, 1] = "D-MMM";
		array[16, 0] = 17;
		array[16, 1] = "MMM-YY";
		array[17, 0] = 18;
		array[17, 1] = "h:mm AM/PM";
		array[18, 0] = 19;
		array[18, 1] = "h:mm:ss AM/PM";
		array[19, 0] = 20;
		array[19, 1] = "h:mm";
		array[20, 0] = 21;
		array[20, 1] = "h:mm:ss";
		array[21, 0] = 22;
		array[21, 1] = "M/D/YY h:mm";
		array[22, 0] = 37;
		array[22, 1] = "_(#,##0_);(#,##0)";
		array[23, 0] = 38;
		array[23, 1] = "_(#,##0_);[Red](#,##0)";
		array[24, 0] = 39;
		array[24, 1] = "_(#,##0.00_);(#,##0.00)";
		array[25, 0] = 40;
		array[25, 1] = "_(#,##0.00_);[Red](#,##0.00)";
		array[26, 0] = 41;
		array[26, 1] = "_($* #,##0_);_($* (#,##0);_($* \"-\"_);_(@_)";
		array[27, 0] = 42;
		array[27, 1] = "_(* #,##0_);_(* (#,##0);_(* \"-\"_);_(@_)";
		array[28, 0] = 43;
		array[28, 1] = "_($* #,##0.00_);_($* (#,##0.00);_($* \"-\"??_);_(@_)";
		array[29, 0] = 44;
		array[29, 1] = "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)";
		array[30, 0] = 45;
		array[30, 1] = "mm:ss";
		array[31, 0] = 46;
		array[31, 1] = "[h]:mm:ss";
		array[32, 0] = 47;
		array[32, 1] = "mm:ss.0";
		array[33, 0] = 48;
		array[33, 1] = "##0.0E+0";
		array[34, 0] = 49;
		array[34, 1] = "@";
		dw.a = array;
	}

	// Token: 0x040001A5 RID: 421
	private static object[,] a;
}
