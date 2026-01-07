using System;
using System.IO;

// Token: 0x0200004F RID: 79
internal class ab
{
	// Token: 0x06000303 RID: 771 RVA: 0x00011707 File Offset: 0x00010707
	public static string a()
	{
		return ab.a;
	}

	// Token: 0x06000304 RID: 772 RVA: 0x0001170E File Offset: 0x0001070E
	public static void e(string A_0)
	{
		ab.a = Path.GetFullPath(A_0);
		if (ab.a.EndsWith("\\"))
		{
			ab.a = ab.a.Remove(ab.a.Length - 1, 1);
		}
	}

	// Token: 0x06000305 RID: 773 RVA: 0x00011748 File Offset: 0x00010748
	public static string d(string A_0)
	{
		if (!Path.IsPathRooted(A_0))
		{
			return n.d(ab.a()) + A_0;
		}
		return A_0;
	}

	// Token: 0x06000306 RID: 774 RVA: 0x00011764 File Offset: 0x00010764
	public static FileAttributes c(string A_0)
	{
		FileInfo fileInfo = new FileInfo(A_0);
		return fileInfo.Attributes;
	}

	// Token: 0x06000307 RID: 775 RVA: 0x00011780 File Offset: 0x00010780
	public static void a(string A_0, DateTime A_1)
	{
		FileInfo fileInfo = new FileInfo(A_0);
		fileInfo.LastWriteTime = A_1;
	}

	// Token: 0x06000308 RID: 776 RVA: 0x0001179B File Offset: 0x0001079B
	public static string b(string A_0)
	{
		if (A_0.EndsWith("\\"))
		{
			return A_0.Substring(0, A_0.Length - 1);
		}
		return A_0;
	}

	// Token: 0x06000309 RID: 777 RVA: 0x000117BB File Offset: 0x000107BB
	public static bool a(string A_0)
	{
		return Directory.Exists(ab.b(A_0));
	}

	// Token: 0x0400026A RID: 618
	private static string a = Directory.GetCurrentDirectory();
}
