using System;
using System.Globalization;
using GemBox.Spreadsheet;

// Token: 0x020000CB RID: 203
internal class e2
{
	// Token: 0x06000772 RID: 1906 RVA: 0x00037F68 File Offset: 0x00036F68
	public e2()
	{
	}

	// Token: 0x06000773 RID: 1907 RVA: 0x00037F70 File Offset: 0x00036F70
	public e2(string A_0)
	{
		this.b = e2.a(e2.b(A_0), e2.a(A_0));
	}

	// Token: 0x06000774 RID: 1908 RVA: 0x00037F8F File Offset: 0x00036F8F
	public e2(double A_0, int A_1)
	{
		this.b = e2.a(A_0, A_1);
	}

	// Token: 0x06000775 RID: 1909 RVA: 0x00037FA4 File Offset: 0x00036FA4
	private static double b(string A_0)
	{
		return Convert.ToDouble(A_0.Substring(0, A_0.Length - 2), CultureInfo.InvariantCulture);
	}

	// Token: 0x06000776 RID: 1910 RVA: 0x00037FC0 File Offset: 0x00036FC0
	private static int a(string A_0)
	{
		string text = A_0.Substring(A_0.Length - 2, 2);
		string key;
		switch (key = text)
		{
		case "in":
			return 0;
		case "mm":
			return 1;
		case "cm":
			return 2;
		case "px":
			return 3;
		case "pt":
			return 4;
		case "pc":
			return 5;
		}
		throw new SpreadsheetException("The measurement unit isn't supported here! (" + A_0 + ").");
	}

	// Token: 0x06000777 RID: 1911 RVA: 0x00038095 File Offset: 0x00037095
	private static double a(double A_0, int A_1)
	{
		return A_0 * e2.a[A_1];
	}

	// Token: 0x06000778 RID: 1912 RVA: 0x000380A0 File Offset: 0x000370A0
	public double a(int A_0)
	{
		double num = this.b / e2.a[A_0];
		if (A_0 == 6 || A_0 == 7)
		{
			num = Math.Round(num);
		}
		if (A_0 == 7 && num > 15.0)
		{
			num = 15.0;
		}
		return num;
	}

	// Token: 0x06000779 RID: 1913 RVA: 0x000380E8 File Offset: 0x000370E8
	public string b(int A_0)
	{
		string str;
		switch (A_0)
		{
		case 0:
			str = "in";
			break;
		case 1:
			str = "mm";
			break;
		case 2:
			str = "cm";
			break;
		case 3:
			str = "px";
			break;
		case 4:
			str = "pt";
			break;
		case 5:
			str = "pc";
			break;
		default:
			throw new SpreadsheetException("Internal: Unrecognized unit");
		}
		return this.a(A_0).ToString("F4", CultureInfo.InvariantCulture) + str;
	}

	// Token: 0x0600077A RID: 1914 RVA: 0x00038173 File Offset: 0x00037173
	public virtual int a()
	{
		return (int)this.b;
	}

	// Token: 0x0600077B RID: 1915 RVA: 0x0003817C File Offset: 0x0003717C
	public virtual bool a(object A_0)
	{
		e2 e = A_0 as e2;
		return e != null && this.b == e.b;
	}

	// Token: 0x040004A6 RID: 1190
	private static double[] a = new double[]
	{
		96.0,
		3.77952756,
		37.7952756,
		1.0,
		1.33333333,
		16.0,
		0.0666667,
		13.3344,
		0.028125,
		0.00011015642211940956
	};

	// Token: 0x040004A7 RID: 1191
	private double b;

	// Token: 0x020000CC RID: 204
	public class a
	{
		// Token: 0x040004A8 RID: 1192
		public const int a = 0;

		// Token: 0x040004A9 RID: 1193
		public const int b = 1;

		// Token: 0x040004AA RID: 1194
		public const int c = 2;

		// Token: 0x040004AB RID: 1195
		public const int d = 3;

		// Token: 0x040004AC RID: 1196
		public const int e = 4;

		// Token: 0x040004AD RID: 1197
		public const int f = 5;
	}

	// Token: 0x020000CD RID: 205
	internal class b : e2.a
	{
		// Token: 0x0600077E RID: 1918 RVA: 0x000381C4 File Offset: 0x000371C4
		private b()
		{
		}

		// Token: 0x040004AE RID: 1198
		public new const int a = 6;

		// Token: 0x040004AF RID: 1199
		public new const int b = 7;

		// Token: 0x040004B0 RID: 1200
		public new const int c = 8;

		// Token: 0x040004B1 RID: 1201
		public new const int d = 9;
	}
}
