using System;
using System.Collections;
using System.IO;

// Token: 0x0200006E RID: 110
internal class bt : d3
{
	// Token: 0x06000409 RID: 1033 RVA: 0x000246EA File Offset: 0x000236EA
	public bt(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(bt.a, A_0, A_1)
	{
	}

	// Token: 0x0600040A RID: 1034 RVA: 0x00024704 File Offset: 0x00023704
	public bt() : base(bt.a)
	{
		base.b(null);
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x00024723 File Offset: 0x00023723
	public new void a(fh A_0)
	{
		this.b.Add(A_0);
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x00024732 File Offset: 0x00023732
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		return A_2;
	}

	// Token: 0x0600040D RID: 1037 RVA: 0x00024735 File Offset: 0x00023735
	protected override int a()
	{
		if (this.m() == null)
		{
			this.b();
			return this.c.Length;
		}
		return this.m().Length;
	}

	// Token: 0x0600040E RID: 1038 RVA: 0x00024756 File Offset: 0x00023756
	protected override void a(BinaryWriter A_0)
	{
		this.b();
		A_0.Write(this.c);
	}

	// Token: 0x0600040F RID: 1039 RVA: 0x0002476C File Offset: 0x0002376C
	private new void b()
	{
		if (this.c != null)
		{
			return;
		}
		dl dl = new dl();
		int num = 0;
		foreach (object obj in this.b)
		{
			fh fh = (fh)obj;
			byte[] array = fh.a();
			dl.a(array, num);
			num += array.Length;
		}
		this.c = dl.b();
	}

	// Token: 0x04000355 RID: 853
	private new static a6 a = eq.a("OBJ");

	// Token: 0x04000356 RID: 854
	private new ArrayList b = new ArrayList();

	// Token: 0x04000357 RID: 855
	private new byte[] c;
}
