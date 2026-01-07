using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using GemBox.Spreadsheet;

// Token: 0x02000090 RID: 144
internal static class cj
{
	// Token: 0x060004EF RID: 1263 RVA: 0x00026623 File Offset: 0x00025623
	public static string b(string A_0, string A_1)
	{
		return Directory.CreateDirectory(Path.IsPathRooted(A_0) ? A_0 : Path.Combine(string.IsNullOrEmpty(A_1) ? Directory.GetCurrentDirectory() : A_1, A_0)).FullName;
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x00026650 File Offset: 0x00025650
	public static byte[] a(d3 A_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter a_ = new BinaryWriter(memoryStream);
		A_0.b(a_);
		byte[] result = memoryStream.ToArray();
		memoryStream.Close();
		return result;
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x0002667F File Offset: 0x0002567F
	public static uint a(uint A_0, byte A_1)
	{
		return A_0 << (int)A_1 | A_0 >> (int)(32 - A_1);
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x00026694 File Offset: 0x00025694
	public static int a(int A_0, byte A_1)
	{
		return cj.a((uint)A_0, A_1).GetHashCode();
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x000266B0 File Offset: 0x000256B0
	public static ushort b(bool A_0)
	{
		return A_0 ? 1 : 0;
	}

	// Token: 0x060004F4 RID: 1268 RVA: 0x000266BA File Offset: 0x000256BA
	public static string a(bool A_0)
	{
		if (!A_0)
		{
			return "0";
		}
		return "1";
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x000266CC File Offset: 0x000256CC
	public static object a(double A_0)
	{
		double num = A_0 - Math.Floor(A_0);
		if (num > 0.0 || A_0 > 2147483647.0 || A_0 < -2147483648.0)
		{
			return A_0;
		}
		return (int)A_0;
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x00026714 File Offset: 0x00025714
	public static string a(XmlReader A_0, string A_1, string A_2)
	{
		string attribute = A_0.GetAttribute(A_1);
		if (attribute == null)
		{
			return A_2;
		}
		return attribute;
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x00026730 File Offset: 0x00025730
	public static string f(XmlReader A_0, string A_1)
	{
		string attribute = A_0.GetAttribute(A_1);
		if (attribute != null)
		{
			return attribute;
		}
		throw new SpreadsheetException("Required attribute \"" + A_1 + "\" is missing.");
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x00026760 File Offset: 0x00025760
	public static int e(XmlReader A_0, string A_1)
	{
		string a_ = cj.f(A_0, A_1);
		return cj.l(a_);
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x0002677C File Offset: 0x0002577C
	public static int a(XmlReader A_0, string A_1, int A_2)
	{
		string attribute = A_0.GetAttribute(A_1);
		if (attribute != null)
		{
			return cj.l(attribute);
		}
		return A_2;
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x0002679C File Offset: 0x0002579C
	private static int l(string A_0)
	{
		int result;
		try
		{
			result = int.Parse(A_0);
		}
		catch (OverflowException inner)
		{
			throw new SpreadsheetException("Attribute is larger than Int32.", inner);
		}
		catch (FormatException inner2)
		{
			throw new SpreadsheetException("Attribute is not in Int32 format.", inner2);
		}
		return result;
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x000267EC File Offset: 0x000257EC
	public static uint? d(XmlReader A_0, string A_1)
	{
		string attribute = A_0.GetAttribute(A_1);
		if (attribute == null)
		{
			return null;
		}
		return new uint?(cj.k(attribute));
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x0002681C File Offset: 0x0002581C
	public static uint a(XmlReader A_0, string A_1, uint A_2)
	{
		string attribute = A_0.GetAttribute(A_1);
		if (attribute != null)
		{
			return cj.k(attribute);
		}
		return A_2;
	}

	// Token: 0x060004FD RID: 1277 RVA: 0x0002683C File Offset: 0x0002583C
	private static uint k(string A_0)
	{
		uint result;
		try
		{
			result = uint.Parse(A_0);
		}
		catch (OverflowException inner)
		{
			throw new SpreadsheetException("Attribute is larger than Uint32.", inner);
		}
		catch (FormatException inner2)
		{
			throw new SpreadsheetException("Attribute is not in Uint32 format.", inner2);
		}
		return result;
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x0002688C File Offset: 0x0002588C
	public static float c(XmlReader A_0, string A_1)
	{
		string a_ = cj.f(A_0, A_1);
		return cj.j(a_);
	}

	// Token: 0x060004FF RID: 1279 RVA: 0x000268A8 File Offset: 0x000258A8
	public static float a(XmlReader A_0, string A_1, float A_2)
	{
		string attribute = A_0.GetAttribute(A_1);
		if (attribute != null)
		{
			return cj.j(attribute);
		}
		return A_2;
	}

	// Token: 0x06000500 RID: 1280 RVA: 0x000268C8 File Offset: 0x000258C8
	private static float j(string A_0)
	{
		float result;
		try
		{
			result = float.Parse(A_0, CultureInfo.InvariantCulture);
		}
		catch (OverflowException inner)
		{
			throw new SpreadsheetException("Attribute is larger than float.", inner);
		}
		catch (FormatException inner2)
		{
			throw new SpreadsheetException("Attribute is not in float format.", inner2);
		}
		return result;
	}

	// Token: 0x06000501 RID: 1281 RVA: 0x0002691C File Offset: 0x0002591C
	public static bool b(XmlReader A_0, string A_1)
	{
		string a_ = cj.f(A_0, A_1);
		return cj.i(a_);
	}

	// Token: 0x06000502 RID: 1282 RVA: 0x00026938 File Offset: 0x00025938
	public static bool a(XmlReader A_0, string A_1, bool A_2)
	{
		string attribute = A_0.GetAttribute(A_1);
		if (attribute != null)
		{
			return cj.i(attribute);
		}
		return A_2;
	}

	// Token: 0x06000503 RID: 1283 RVA: 0x00026958 File Offset: 0x00025958
	private static bool i(string A_0)
	{
		if (A_0 == "1" || A_0 == "true")
		{
			return true;
		}
		if (A_0 == "0" || A_0 == "false")
		{
			return false;
		}
		throw new SpreadsheetException("Error: attribute is not in boolean (0/1) format.");
	}

	// Token: 0x06000504 RID: 1284 RVA: 0x000269A7 File Offset: 0x000259A7
	public static string h(string A_0)
	{
		return Path.GetExtension(A_0).Remove(0, 1);
	}

	// Token: 0x06000505 RID: 1285 RVA: 0x000269B8 File Offset: 0x000259B8
	public static byte[] a(object[] A_0)
	{
		byte[] array = new byte[A_0.Length];
		for (int i = 0; i < A_0.Length; i++)
		{
			array[i] = (byte)A_0[i];
		}
		return array;
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x000269E8 File Offset: 0x000259E8
	public static object[] b(byte[] A_0)
	{
		object[] array = new object[A_0.Length];
		Array.Copy(A_0, 0, array, 0, A_0.Length);
		return array;
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x00026A0B File Offset: 0x00025A0B
	public static bool a(Array A_0, object A_1)
	{
		return Array.IndexOf(A_0, A_1) != -1;
	}

	// Token: 0x06000508 RID: 1288 RVA: 0x00026A1A File Offset: 0x00025A1A
	public static bool a(uint A_0, uint A_1)
	{
		return (A_0 & A_1) != 0U;
	}

	// Token: 0x06000509 RID: 1289 RVA: 0x00026A25 File Offset: 0x00025A25
	public static bool a(ushort A_0, ushort A_1)
	{
		return (A_0 & A_1) != 0;
	}

	// Token: 0x0600050A RID: 1290 RVA: 0x00026A30 File Offset: 0x00025A30
	public static ushort a(ushort A_0, ushort A_1, bool A_2)
	{
		if (A_2)
		{
			return A_0 | A_1;
		}
		return A_0 & ~A_1;
	}

	// Token: 0x0600050B RID: 1291 RVA: 0x00026A40 File Offset: 0x00025A40
	public static uint a(uint A_0, uint A_1, uint A_2)
	{
		A_0 &= ~A_1;
		A_0 += (A_2 & A_1);
		return A_0;
	}

	// Token: 0x0600050C RID: 1292 RVA: 0x00026A50 File Offset: 0x00025A50
	public static ushort a(ushort A_0, ushort A_1, ushort A_2)
	{
		A_0 &= ~A_1;
		A_0 += (A_2 & A_1);
		return A_0;
	}

	// Token: 0x0600050D RID: 1293 RVA: 0x00026A64 File Offset: 0x00025A64
	public static byte a(byte A_0, byte A_1, bool A_2)
	{
		A_0 &= ~A_1;
		if (A_2)
		{
			A_0 += A_1;
		}
		return A_0;
	}

	// Token: 0x0600050E RID: 1294 RVA: 0x00026A78 File Offset: 0x00025A78
	public static string a(bool A_0, byte[] A_1, int A_2, int A_3)
	{
		string result = string.Empty;
		if (A_0)
		{
			result = Encoding.Unicode.GetString(A_1, A_2, A_3 * 2);
		}
		else
		{
			result = Encoding.ASCII.GetString(A_1, A_2, A_3);
		}
		return result;
	}

	// Token: 0x0600050F RID: 1295 RVA: 0x00026AB0 File Offset: 0x00025AB0
	public static byte[] g(string A_0)
	{
		int num = cj.f(A_0);
		byte[] array = new byte[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = byte.Parse(A_0.Substring(i * 3, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
		}
		return array;
	}

	// Token: 0x06000510 RID: 1296 RVA: 0x00026AF4 File Offset: 0x00025AF4
	public static int f(string A_0)
	{
		return A_0.Length / 3 + 1;
	}

	// Token: 0x06000511 RID: 1297 RVA: 0x00026B00 File Offset: 0x00025B00
	public static string a(byte[] A_0)
	{
		int num = Math.Max(A_0.Length * 3 - 1, 1);
		StringBuilder stringBuilder = new StringBuilder(num, num);
		for (int i = 0; i < A_0.Length; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.AppendFormat("{0:X2}", A_0[i]);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x00026B58 File Offset: 0x00025B58
	public static bool a(XmlReader A_0, string A_1)
	{
		while (A_0.Read())
		{
			if (A_0.NodeType == XmlNodeType.Element && A_0.Name == A_1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x00026B80 File Offset: 0x00025B80
	public static void a(ArrayList A_0, string A_1)
	{
		foreach (string value in Directory.GetFiles(A_1))
		{
			A_0.Add(value);
		}
		foreach (string a_ in Directory.GetDirectories(A_1))
		{
			cj.a(A_0, a_);
		}
	}

	// Token: 0x06000514 RID: 1300 RVA: 0x00026BD6 File Offset: 0x00025BD6
	public static void a(string A_0, XmlTextWriter A_1)
	{
		if (A_0 != null)
		{
			A_1.WriteRaw(A_0);
		}
	}

	// Token: 0x06000515 RID: 1301 RVA: 0x00026BE4 File Offset: 0x00025BE4
	public static bool e(string A_0)
	{
		if (A_0 == null || A_0.Length == 0)
		{
			return false;
		}
		foreach (char c in A_0.ToCharArray())
		{
			if (!char.IsDigit(c))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000516 RID: 1302 RVA: 0x00026C28 File Offset: 0x00025C28
	public static bool a(Type A_0)
	{
		string fullName;
		switch (fullName = A_0.FullName)
		{
		case "System.Int32":
		case "System.Int16":
		case "System.Int64":
		case "System.UInt32":
		case "System.UInt16":
		case "System.UInt64":
		case "System.Double":
		case "System.Decimal":
		case "System.Single":
			return true;
		}
		return false;
	}

	// Token: 0x06000517 RID: 1303 RVA: 0x00026D08 File Offset: 0x00025D08
	public static void a(Type A_0, out double A_1, out double A_2)
	{
		string fullName;
		switch (fullName = A_0.FullName)
		{
		case "System.Int32":
			A_2 = 2147483647.0;
			A_1 = -2147483648.0;
			return;
		case "System.Int16":
			A_2 = 32767.0;
			A_1 = -32768.0;
			return;
		case "System.Int64":
			A_2 = 9.223372036854776E+18;
			A_1 = -9.223372036854776E+18;
			return;
		case "System.UInt32":
			A_2 = 4294967295.0;
			A_1 = 0.0;
			return;
		case "System.UInt16":
			A_2 = 65535.0;
			A_1 = 0.0;
			return;
		case "System.UInt64":
			A_2 = 1.8446744073709552E+19;
			A_1 = 0.0;
			return;
		case "System.Double":
			A_2 = double.MaxValue;
			A_1 = double.MinValue;
			return;
		case "System.Single":
			A_2 = 3.4028234663852886E+38;
			A_1 = -3.4028234663852886E+38;
			return;
		case "System.Decimal":
			A_2 = 7.922816251426434E+28;
			A_1 = -7.922816251426434E+28;
			return;
		}
		A_1 = 0.0;
		A_2 = 0.0;
	}

	// Token: 0x06000518 RID: 1304 RVA: 0x00026ED0 File Offset: 0x00025ED0
	public static MemoryStream a(Stream A_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		cj.a(A_0, memoryStream);
		return memoryStream;
	}

	// Token: 0x06000519 RID: 1305 RVA: 0x00026EEC File Offset: 0x00025EEC
	public static MemoryStream d(string A_0)
	{
		FileStream a_ = new FileStream(A_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		return cj.a(a_);
	}

	// Token: 0x0600051A RID: 1306 RVA: 0x00026F0C File Offset: 0x00025F0C
	public static void b(Stream A_0, Stream A_1)
	{
		int num = 4096;
		byte[] buffer = new byte[num];
		int count;
		while ((count = A_0.Read(buffer, 0, num)) > 0)
		{
			A_1.Write(buffer, 0, count);
		}
		A_1.Flush();
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x00026F48 File Offset: 0x00025F48
	public static void a(Stream A_0, Stream A_1)
	{
		try
		{
			cj.b(A_0, A_1);
		}
		finally
		{
			A_0.Close();
		}
		A_1.Seek(0L, SeekOrigin.Begin);
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x00026F80 File Offset: 0x00025F80
	internal static int a(string A_0, char A_1)
	{
		int num = 0;
		foreach (char c in A_0)
		{
			if (c == A_1)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x0600051D RID: 1309 RVA: 0x00026FB4 File Offset: 0x00025FB4
	internal static void a(XmlNode A_0, XmlDocument A_1, string A_2, string A_3)
	{
		XmlAttribute xmlAttribute = A_1.CreateAttribute(A_2);
		xmlAttribute.Value = A_3;
		A_0.Attributes.Append(xmlAttribute);
	}

	// Token: 0x0600051E RID: 1310 RVA: 0x00026FE0 File Offset: 0x00025FE0
	internal static XmlNode a(XmlDocument A_0, string A_1, string A_2)
	{
		XmlNode xmlNode = A_0.CreateNode(XmlNodeType.Element, A_1, "");
		xmlNode.InnerText = A_2;
		return xmlNode;
	}

	// Token: 0x0600051F RID: 1311 RVA: 0x00027003 File Offset: 0x00026003
	internal static void a(XmlNode A_0, XmlNode A_1)
	{
		if (A_1 != null)
		{
			A_0.AppendChild(A_1);
		}
	}

	// Token: 0x06000520 RID: 1312 RVA: 0x00027010 File Offset: 0x00026010
	internal static string b(Color A_0)
	{
		return (A_0.ToArgb() & 16777215).ToString("X6");
	}

	// Token: 0x06000521 RID: 1313 RVA: 0x00027038 File Offset: 0x00026038
	internal static string a(Color A_0)
	{
		return A_0.ToArgb().ToString("X8");
	}

	// Token: 0x06000522 RID: 1314 RVA: 0x0002705C File Offset: 0x0002605C
	internal static Color c(string A_0)
	{
		int argb = int.Parse(A_0, NumberStyles.AllowHexSpecifier);
		return Color.FromArgb(argb);
	}

	// Token: 0x06000523 RID: 1315 RVA: 0x0002707C File Offset: 0x0002607C
	internal static bool b(string A_0)
	{
		if (A_0 != null)
		{
			int num = A_0.Length - 6;
			for (int i = 0; i < num; i++)
			{
				if (cj.a(A_0, i))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000524 RID: 1316 RVA: 0x000270B0 File Offset: 0x000260B0
	internal static bool a(string A_0)
	{
		foreach (char a_ in A_0)
		{
			if (!cj.a(a_))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000525 RID: 1317 RVA: 0x000270E8 File Offset: 0x000260E8
	internal static bool a(string A_0, int A_1)
	{
		return A_0[A_1] == '_' && A_0[A_1 + 1] == 'x' && Uri.IsHexDigit(A_0[A_1 + 2]) && Uri.IsHexDigit(A_0[A_1 + 3]) && Uri.IsHexDigit(A_0[A_1 + 4]) && Uri.IsHexDigit(A_0[A_1 + 5]) && (A_0[A_1 + 6] == '_' || !cj.a(A_0[A_1 + 6]));
	}

	// Token: 0x06000526 RID: 1318 RVA: 0x0002716F File Offset: 0x0002616F
	internal static bool a(char A_0)
	{
		return (A_0 >= ' ' && A_0 <= '퟿') || (A_0 >= '' && A_0 <= '�') || A_0 == '\t' || A_0 == '\n' || A_0 == '\r';
	}

	// Token: 0x06000527 RID: 1319 RVA: 0x000271A0 File Offset: 0x000261A0
	internal static int a(string A_0, string A_1, float A_2, bool A_3)
	{
		Font font = new Font(A_1, A_2, A_3 ? FontStyle.Bold : FontStyle.Regular);
		Bitmap image = new Bitmap(1, 1);
		Graphics graphics = Graphics.FromImage(image);
		return Convert.ToInt32(graphics.MeasureString(A_0, font).Width);
	}

	// Token: 0x06000528 RID: 1320 RVA: 0x000271E0 File Offset: 0x000261E0
	internal static string a(string A_0, string A_1)
	{
		if (!A_0.StartsWith(A_1))
		{
			return A_1 + A_0;
		}
		return A_0;
	}

	// Token: 0x06000529 RID: 1321 RVA: 0x000271F4 File Offset: 0x000261F4
	internal static void Swap<T>(ref T a, ref T b)
	{
		T t = a;
		a = b;
		b = t;
	}

	// Token: 0x0600052A RID: 1322 RVA: 0x0002721B File Offset: 0x0002621B
	internal static bool a()
	{
		return Type.GetType("Mono.Runtime") != null;
	}

	// Token: 0x0600052B RID: 1323 RVA: 0x00027230 File Offset: 0x00026230
	internal static T[] ToArray<T>(IEnumerable<T> enumerable)
	{
		int num = 0;
		foreach (T t in enumerable)
		{
			num++;
		}
		T[] array = new T[num];
		int num2 = -1;
		foreach (T t2 in enumerable)
		{
			array[++num2] = t2;
		}
		return array;
	}
}
