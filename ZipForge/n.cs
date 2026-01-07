using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using ComponentAce.Compression.Archiver;

// Token: 0x02000063 RID: 99
internal class n
{
	// Token: 0x0600043C RID: 1084 RVA: 0x00017D88 File Offset: 0x00016D88
	public static string d(string A_0)
	{
		if (A_0 == null)
		{
			return "\\";
		}
		char c = A_0[A_0.Length - 1];
		if (c != '\\')
		{
			return A_0 + '\\';
		}
		return A_0;
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x00017DC4 File Offset: 0x00016DC4
	public static string c(string A_0)
	{
		char c = A_0[A_0.Length - 1];
		if (c == '\\' || c == '/')
		{
			return A_0.Substring(0, A_0.Length - 1);
		}
		return A_0;
	}

	// Token: 0x0600043E RID: 1086 RVA: 0x00017DFB File Offset: 0x00016DFB
	public static long b(byte A_0)
	{
		if (A_0 == 0)
		{
			return 1048576L;
		}
		if (A_0 <= 3)
		{
			return 524288L;
		}
		if (A_0 <= 6)
		{
			return 1048576L;
		}
		if (A_0 <= 9)
		{
			return 1572864L;
		}
		return 1048576L;
	}

	// Token: 0x0600043F RID: 1087 RVA: 0x00017E2F File Offset: 0x00016E2F
	public static CompressionLevel a(byte A_0)
	{
		if (A_0 <= 0)
		{
			return CompressionLevel.None;
		}
		if (A_0 <= 3)
		{
			return CompressionLevel.Fastest;
		}
		if (A_0 <= 6)
		{
			return CompressionLevel.Normal;
		}
		if (A_0 <= 9)
		{
			return CompressionLevel.Max;
		}
		return CompressionLevel.None;
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x00017E4C File Offset: 0x00016E4C
	public static byte a(CompressionLevel A_0)
	{
		switch (A_0)
		{
		case CompressionLevel.Fastest:
			return 1;
		case CompressionLevel.Normal:
			return 6;
		case CompressionLevel.Max:
			return 9;
		default:
			return 0;
		}
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x00017E7C File Offset: 0x00016E7C
	public static void a(ref byte[] A_0, byte A_1, int A_2)
	{
		if (A_0 == null)
		{
			return;
		}
		int num = (A_0.Length < A_2) ? A_0.Length : A_2;
		for (int i = 0; i < num; i++)
		{
			A_0[i] = A_1;
		}
	}

	// Token: 0x06000442 RID: 1090 RVA: 0x00017EAE File Offset: 0x00016EAE
	public static void a(ref byte[] A_0, byte[] A_1, int A_2)
	{
		if (A_0 == null || A_1 == null)
		{
			return;
		}
		Array.Copy(A_1, 0, A_0, 0, (A_0.Length < A_2) ? A_0.Length : A_2);
	}

	// Token: 0x06000443 RID: 1091 RVA: 0x00017ED0 File Offset: 0x00016ED0
	public static int a(int A_0)
	{
		switch (A_0)
		{
		case 0:
		case 7:
		case 8:
		case 9:
			return 55928;
		case 1:
		case 2:
			return 376;
		case 3:
		case 4:
			return 24184;
		case 5:
		case 6:
			return 40056;
		default:
			return 0;
		}
	}

	// Token: 0x06000444 RID: 1092 RVA: 0x00017F28 File Offset: 0x00016F28
	public static uint a(uint A_0, byte[] A_1, uint A_2)
	{
		uint num = A_0;
		int num2 = 0;
		while ((long)num2 != (long)((ulong)A_2))
		{
			num = (num >> 8 ^ global::n.ad[(int)((byte)num ^ A_1[num2++])]);
		}
		return num;
	}

	// Token: 0x06000445 RID: 1093 RVA: 0x00017F57 File Offset: 0x00016F57
	public static void a(byte[] A_0, uint A_1, ref uint A_2)
	{
		A_2 = global::n.a(A_2, A_0, A_1);
	}

	// Token: 0x06000446 RID: 1094 RVA: 0x00017F64 File Offset: 0x00016F64
	public static uint a(byte A_0, uint A_1)
	{
		return aj.a4[(int)((byte)(A_1 ^ (uint)A_0))] ^ (A_1 >> 8 & 16777215U);
	}

	// Token: 0x06000447 RID: 1095 RVA: 0x00017F7A File Offset: 0x00016F7A
	public static string b(string A_0)
	{
		if (A_0 == "")
		{
			return global::ab.a() + Path.PathSeparator;
		}
		return global::n.d(A_0);
	}

	// Token: 0x06000448 RID: 1096 RVA: 0x00017FA4 File Offset: 0x00016FA4
	public static string c(string A_0, string A_1)
	{
		string text;
		if (A_0 == "")
		{
			text = global::ab.a();
		}
		else
		{
			text = global::n.d(A_0);
		}
		string result;
		if (A_1 == "")
		{
			if (A_0.IndexOf(':') > 0)
			{
				result = A_0;
			}
			else
			{
				if (global::ab.a(text) || A_0 == "")
				{
					return text;
				}
				return A_0;
			}
		}
		else
		{
			lock (typeof(ab))
			{
				string a_ = global::ab.a();
				global::ab.e(text);
				result = global::ab.d(A_1);
				global::ab.e(a_);
			}
		}
		return result;
	}

	// Token: 0x06000449 RID: 1097 RVA: 0x00018048 File Offset: 0x00017048
	public static string a(string A_0, string A_1, StorePathMode A_2)
	{
		string text = "";
		string a_ = global::n.c(A_1, "");
		string text2 = global::n.c(a_, A_0);
		if (text2 != "" && (text2[text2.Length - 1] == '\\' || text2[text2.Length - 1] == '/'))
		{
			text2 = text2.Remove(text2.Length - 1, 1);
		}
		if (text2 != "" && text2[text2.Length - 1] == '\\')
		{
			text2 = text2.Remove(text2.Length - 1, 1);
		}
		switch (A_2)
		{
		case StorePathMode.NoPath:
			text2 = Path.GetFileName(text2);
			break;
		case StorePathMode.RelativePath:
		{
			string text3 = global::n.b(global::n.b(a_), text2);
			if (text3.IndexOf("..\\") < 0 && text3.IndexOf("../") < 0)
			{
				text2 = text3;
			}
			break;
		}
		case StorePathMode.FullPath:
		{
			string text3;
			if (text2.Substring(1, 2) == ":\\")
			{
				text3 = text2.Substring(3);
			}
			else
			{
				text3 = text2;
			}
			if (text3.IndexOf("..\\") < 0 && text3.IndexOf("../") < 0)
			{
				text2 = text3;
			}
			break;
		}
		}
		int i = 0;
		int length = text2.Length;
		if (A_2 != StorePathMode.FullPathWithDrive)
		{
			for (int j = 0; j < length; j++)
			{
				if (text2[j] == ':')
				{
					i = j + 1;
					break;
				}
			}
			if (i >= length)
			{
				return text;
			}
			if (i == 0)
			{
				for (int j = 0; j < length - 1; j++)
				{
					if ((text2[j] == '/' || text2[j] == '\\') && (text2[j + 1] == '/' || text2[j + 1] == '\\'))
					{
						i = j + 2;
						for (int k = i; k < length; k++)
						{
							if (text2[k] == '/' || text2[k] == '\\')
							{
								i = k + 1;
								break;
							}
						}
						break;
					}
				}
			}
			if (text2[i] == '\\' || text2[i] == '/')
			{
				i++;
			}
		}
		while (i < length)
		{
			char c = text2[i];
			if (c == '\\')
			{
				c = '/';
			}
			text += c;
			i++;
		}
		return text;
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x0001828D File Offset: 0x0001728D
	public static ushort c(uint A_0)
	{
		return (ushort)(A_0 & 65535U);
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x00018297 File Offset: 0x00017297
	public static ushort b(uint A_0)
	{
		return (ushort)(A_0 >> 16);
	}

	// Token: 0x0600044C RID: 1100 RVA: 0x0001829E File Offset: 0x0001729E
	public static byte b(ushort A_0)
	{
		return (byte)(A_0 & 255);
	}

	// Token: 0x0600044D RID: 1101 RVA: 0x000182A8 File Offset: 0x000172A8
	public static byte a(ushort A_0)
	{
		return (byte)(A_0 >> 8);
	}

	// Token: 0x0600044E RID: 1102 RVA: 0x000182B0 File Offset: 0x000172B0
	public static uint a(DateTime A_0)
	{
		int num = A_0.Second >> 1 | A_0.Minute << 5 | A_0.Hour << 11;
		int num2 = (A_0.Year - 1980 & 127) << 9 | A_0.Month << 5 | A_0.Day;
		return (uint)(num2 << 16 | num);
	}

	// Token: 0x0600044F RID: 1103 RVA: 0x00018308 File Offset: 0x00017308
	public static DateTime a(uint A_0)
	{
		int num = (int)(A_0 >> 16);
		int num2 = (int)(A_0 & 65535U);
		return new DateTime((num >> 9) + 1980, (num >> 5) % 16, num % 32, num2 >> 11, (num2 >> 5) % 64, num2 % 32 * 2);
	}

	// Token: 0x06000450 RID: 1104 RVA: 0x0001834C File Offset: 0x0001734C
	public static string a(string A_0)
	{
		string pathRoot = Path.GetPathRoot(A_0);
		if (pathRoot.Length > 0)
		{
			return pathRoot.Substring(0, pathRoot.Length - 1);
		}
		return string.Empty;
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x00018380 File Offset: 0x00017380
	public static string b(string A_0, string A_1)
	{
		if (!Path.IsPathRooted(A_1) || !Path.IsPathRooted(A_0))
		{
			return A_1;
		}
		string directoryName = Path.GetDirectoryName(global::ab.d(A_0));
		string directoryName2 = Path.GetDirectoryName(global::ab.d(A_1));
		string pathRoot = Path.GetPathRoot(directoryName);
		string pathRoot2 = Path.GetPathRoot(directoryName2);
		if (pathRoot != pathRoot2)
		{
			return A_1;
		}
		string[] array = directoryName.Split("\\/".ToCharArray());
		string[] array2 = directoryName2.Split("\\/".ToCharArray());
		StringBuilder stringBuilder = new StringBuilder();
		int i;
		for (i = 0; i < array.Length; i++)
		{
			if (i >= array2.Length)
			{
				stringBuilder.Append("..\\");
			}
			else if (!array[i].Equals(array2[i]))
			{
				stringBuilder.Append("..\\");
				break;
			}
		}
		for (int j = i; j < array2.Length; j++)
		{
			stringBuilder.Append(array2[j]);
			stringBuilder.Append('\\');
		}
		stringBuilder.Append(Path.GetFileName(A_1));
		return stringBuilder.ToString();
	}

	// Token: 0x06000452 RID: 1106 RVA: 0x00018488 File Offset: 0x00017488
	public static bool a(string A_0, string A_1)
	{
		if (A_1 == "*.*")
		{
			return true;
		}
		string text = "^" + Regex.Escape(A_1);
		text = text.Replace("\\*", ".*");
		text = text.Replace("\\?", ".");
		text += "$";
		Regex regex = new Regex(text.ToLower());
		return regex.IsMatch(A_0.ToLower());
	}

	// Token: 0x06000453 RID: 1107 RVA: 0x000184FC File Offset: 0x000174FC
	public static void a(string A_0, FileAttributes A_1)
	{
		FileInfo fileInfo = new FileInfo(A_0);
		fileInfo.Attributes = A_1;
	}

	// Token: 0x06000454 RID: 1108 RVA: 0x00018517 File Offset: 0x00017517
	public static byte[] a(string A_0, int A_1)
	{
		return Encoding.GetEncoding(A_1).GetBytes(A_0);
	}

	// Token: 0x06000455 RID: 1109 RVA: 0x00018525 File Offset: 0x00017525
	public static string a(byte[] A_0, int A_1)
	{
		return Encoding.GetEncoding(A_1).GetString(A_0, 0, A_0.Length);
	}

	// Token: 0x06000456 RID: 1110 RVA: 0x00018538 File Offset: 0x00017538
	public static void a(Stream A_0, Stream A_1)
	{
		int count;
		while ((count = A_0.Read(global::n.ae, 0, 2048)) > 0)
		{
			A_1.Write(global::n.ae, 0, count);
		}
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x0001856C File Offset: 0x0001756C
	public static void a(Stream A_0, Stream A_1, long A_2)
	{
		long num = 0L;
		long val;
		while ((val = (long)A_0.Read(global::n.ae, 0, 2048)) > 0L && num < A_2)
		{
			A_1.Write(global::n.ae, 0, (int)Math.Min(val, A_2 - num));
			num += Math.Min(val, A_2);
		}
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x000185BC File Offset: 0x000175BC
	public static void a(Stream A_0, long A_1, Stream A_2, long A_3)
	{
		long num = 0L;
		long val;
		while ((val = (long)A_0.Read(global::n.ae, (int)A_1, 2048)) > 0L && num < A_3)
		{
			A_2.Write(global::n.ae, 0, (int)Math.Min(val, A_3 - num));
			num += Math.Min(val, A_3);
		}
	}

	// Token: 0x04000317 RID: 791
	public const int a = 2048;

	// Token: 0x04000318 RID: 792
	public const int b = 256;

	// Token: 0x04000319 RID: 793
	public const int c = 1048576;

	// Token: 0x0400031A RID: 794
	public const int d = 524288;

	// Token: 0x0400031B RID: 795
	public const int e = 1048576;

	// Token: 0x0400031C RID: 796
	public const int f = 1572864;

	// Token: 0x0400031D RID: 797
	public const int g = 4;

	// Token: 0x0400031E RID: 798
	public const int h = 50;

	// Token: 0x0400031F RID: 799
	public const int i = 23;

	// Token: 0x04000320 RID: 800
	public const int j = 32;

	// Token: 0x04000321 RID: 801
	public const int k = 16;

	// Token: 0x04000322 RID: 802
	public const int l = 65536;

	// Token: 0x04000323 RID: 803
	public const int m = 20;

	// Token: 0x04000324 RID: 804
	internal const int n = 67324752;

	// Token: 0x04000325 RID: 805
	internal const int o = 33639248;

	// Token: 0x04000326 RID: 806
	internal const int p = 101010256;

	// Token: 0x04000327 RID: 807
	internal const ushort q = 20;

	// Token: 0x04000328 RID: 808
	internal const ushort r = 16660;

	// Token: 0x04000329 RID: 809
	internal const int s = 45;

	// Token: 0x0400032A RID: 810
	internal const int t = 16685;

	// Token: 0x0400032B RID: 811
	internal const int u = 0;

	// Token: 0x0400032C RID: 812
	public const int v = 65535;

	// Token: 0x0400032D RID: 813
	public static readonly byte[] w = new byte[]
	{
		2,
		3,
		4,
		5,
		7,
		8,
		10,
		13,
		16
	};

	// Token: 0x0400032E RID: 814
	public static readonly byte[] x = new byte[]
	{
		2,
		3,
		7,
		16,
		22,
		25,
		40,
		100,
		100
	};

	// Token: 0x0400032F RID: 815
	internal static readonly int y = a6.a();

	// Token: 0x04000330 RID: 816
	internal static readonly int z = global::a.a();

	// Token: 0x04000331 RID: 817
	internal static readonly int aa = global::k.a();

	// Token: 0x04000332 RID: 818
	internal static readonly uint ab = 101075792U;

	// Token: 0x04000333 RID: 819
	internal static readonly uint ac = 117853008U;

	// Token: 0x04000334 RID: 820
	internal static readonly uint[] ad = new uint[]
	{
		0U,
		1996959894U,
		3993919788U,
		2567524794U,
		124634137U,
		1886057615U,
		3915621685U,
		2657392035U,
		249268274U,
		2044508324U,
		3772115230U,
		2547177864U,
		162941995U,
		2125561021U,
		3887607047U,
		2428444049U,
		498536548U,
		1789927666U,
		4089016648U,
		2227061214U,
		450548861U,
		1843258603U,
		4107580753U,
		2211677639U,
		325883990U,
		1684777152U,
		4251122042U,
		2321926636U,
		335633487U,
		1661365465U,
		4195302755U,
		2366115317U,
		997073096U,
		1281953886U,
		3579855332U,
		2724688242U,
		1006888145U,
		1258607687U,
		3524101629U,
		2768942443U,
		901097722U,
		1119000684U,
		3686517206U,
		2898065728U,
		853044451U,
		1172266101U,
		3705015759U,
		2882616665U,
		651767980U,
		1373503546U,
		3369554304U,
		3218104598U,
		565507253U,
		1454621731U,
		3485111705U,
		3099436303U,
		671266974U,
		1594198024U,
		3322730930U,
		2970347812U,
		795835527U,
		1483230225U,
		3244367275U,
		3060149565U,
		1994146192U,
		31158534U,
		2563907772U,
		4023717930U,
		1907459465U,
		112637215U,
		2680153253U,
		3904427059U,
		2013776290U,
		251722036U,
		2517215374U,
		3775830040U,
		2137656763U,
		141376813U,
		2439277719U,
		3865271297U,
		1802195444U,
		476864866U,
		2238001368U,
		4066508878U,
		1812370925U,
		453092731U,
		2181625025U,
		4111451223U,
		1706088902U,
		314042704U,
		2344532202U,
		4240017532U,
		1658658271U,
		366619977U,
		2362670323U,
		4224994405U,
		1303535960U,
		984961486U,
		2747007092U,
		3569037538U,
		1256170817U,
		1037604311U,
		2765210733U,
		3554079995U,
		1131014506U,
		879679996U,
		2909243462U,
		3663771856U,
		1141124467U,
		855842277U,
		2852801631U,
		3708648649U,
		1342533948U,
		654459306U,
		3188396048U,
		3373015174U,
		1466479909U,
		544179635U,
		3110523913U,
		3462522015U,
		1591671054U,
		702138776U,
		2966460450U,
		3352799412U,
		1504918807U,
		783551873U,
		3082640443U,
		3233442989U,
		3988292384U,
		2596254646U,
		62317068U,
		1957810842U,
		3939845945U,
		2647816111U,
		81470997U,
		1943803523U,
		3814918930U,
		2489596804U,
		225274430U,
		2053790376U,
		3826175755U,
		2466906013U,
		167816743U,
		2097651377U,
		4027552580U,
		2265490386U,
		503444072U,
		1762050814U,
		4150417245U,
		2154129355U,
		426522225U,
		1852507879U,
		4275313526U,
		2312317920U,
		282753626U,
		1742555852U,
		4189708143U,
		2394877945U,
		397917763U,
		1622183637U,
		3604390888U,
		2714866558U,
		953729732U,
		1340076626U,
		3518719985U,
		2797360999U,
		1068828381U,
		1219638859U,
		3624741850U,
		2936675148U,
		906185462U,
		1090812512U,
		3747672003U,
		2825379669U,
		829329135U,
		1181335161U,
		3412177804U,
		3160834842U,
		628085408U,
		1382605366U,
		3423369109U,
		3138078467U,
		570562233U,
		1426400815U,
		3317316542U,
		2998733608U,
		733239954U,
		1555261956U,
		3268935591U,
		3050360625U,
		752459403U,
		1541320221U,
		2607071920U,
		3965973030U,
		1969922972U,
		40735498U,
		2617837225U,
		3943577151U,
		1913087877U,
		83908371U,
		2512341634U,
		3803740692U,
		2075208622U,
		213261112U,
		2463272603U,
		3855990285U,
		2094854071U,
		198958881U,
		2262029012U,
		4057260610U,
		1759359992U,
		534414190U,
		2176718541U,
		4139329115U,
		1873836001U,
		414664567U,
		2282248934U,
		4279200368U,
		1711684554U,
		285281116U,
		2405801727U,
		4167216745U,
		1634467795U,
		376229701U,
		2685067896U,
		3608007406U,
		1308918612U,
		956543938U,
		2808555105U,
		3495958263U,
		1231636301U,
		1047427035U,
		2932959818U,
		3654703836U,
		1088359270U,
		936918000U,
		2847714899U,
		3736837829U,
		1202900863U,
		817233897U,
		3183342108U,
		3401237130U,
		1404277552U,
		615818150U,
		3134207493U,
		3453421203U,
		1423857449U,
		601450431U,
		3009837614U,
		3294710456U,
		1567103746U,
		711928724U,
		3020668471U,
		3272380065U,
		1510334235U,
		755167117U,
		1953656656U,
		1936617321U,
		1886339872U,
		1734963833U,
		673215592U,
		824191331U,
		540621113U,
		1210087778U,
		1852139361U,
		1684361760U,
		1851878756U,
		1874568046U
	};

	// Token: 0x04000335 RID: 821
	internal static byte[] ae = new byte[2048];
}
