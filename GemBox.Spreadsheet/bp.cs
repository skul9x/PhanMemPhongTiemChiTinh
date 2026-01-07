using System;
using System.Globalization;

// Token: 0x02000088 RID: 136
internal class bp
{
	// Token: 0x060004A0 RID: 1184 RVA: 0x00025BE2 File Offset: 0x00024BE2
	private bp()
	{
	}

	// Token: 0x060004A1 RID: 1185 RVA: 0x00025BEA File Offset: 0x00024BEA
	public static NumberFormatInfo a()
	{
		return bp.a;
	}

	// Token: 0x060004A2 RID: 1186 RVA: 0x00025BF1 File Offset: 0x00024BF1
	static bp()
	{
		bp.a.NumberDecimalSeparator = ".";
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x00025C0C File Offset: 0x00024C0C
	public static bool a(double A_0)
	{
		return A_0 < 65535.0 && Math.Ceiling(A_0) == A_0;
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x00025C28 File Offset: 0x00024C28
	public static float c(string A_0)
	{
		double num = 0.0;
		double.TryParse(A_0, NumberStyles.Float, bp.a, out num);
		return (float)num;
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x00025C54 File Offset: 0x00024C54
	public static int b(string A_0)
	{
		double num = 0.0;
		double.TryParse(A_0, NumberStyles.Integer, bp.a, out num);
		return (int)num;
	}

	// Token: 0x060004A6 RID: 1190 RVA: 0x00025C7C File Offset: 0x00024C7C
	public static double a(string A_0)
	{
		double result;
		double.TryParse(A_0, NumberStyles.Float, bp.a, out result);
		return result;
	}

	// Token: 0x0400038A RID: 906
	private static NumberFormatInfo a = new NumberFormatInfo();
}
