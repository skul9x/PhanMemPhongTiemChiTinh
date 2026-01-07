using System;
using ComponentAce.Compression.Archiver;

// Token: 0x02000042 RID: 66
internal class b2
{
	// Token: 0x0600028C RID: 652 RVA: 0x000101C4 File Offset: 0x0000F1C4
	internal static Exception a(int A_0, Exception A_1)
	{
		string text = aj.a3[A_0];
		string message = text;
		return new ArchiverException(message, A_0, null, A_1);
	}

	// Token: 0x0600028D RID: 653 RVA: 0x000101E4 File Offset: 0x0000F1E4
	internal static Exception a(int A_0)
	{
		string text = aj.a3[A_0];
		string message = text;
		return new ArchiverException(message, A_0, null, null);
	}

	// Token: 0x0600028E RID: 654 RVA: 0x00010204 File Offset: 0x0000F204
	internal static Exception a(int A_0, object[] A_1, Exception A_2)
	{
		string format = aj.a3[A_0];
		string message = string.Format(format, A_1);
		return new ArchiverException(message, A_0, A_1, A_2);
	}

	// Token: 0x0600028F RID: 655 RVA: 0x0001022C File Offset: 0x0000F22C
	internal static Exception a(int A_0, object[] A_1)
	{
		string format = aj.a3[A_0];
		string message = string.Format(format, A_1);
		return new ArchiverException(message, A_0, A_1, null);
	}
}
