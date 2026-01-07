using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x02000093 RID: 147
internal class ab : MsoBaseRecord
{
	// Token: 0x06000535 RID: 1333 RVA: 0x0002740F File Offset: 0x0002640F
	public ab() : base(ab.a, a4.p)
	{
		base.Version = 1;
		base.b(null);
	}

	// Token: 0x06000536 RID: 1334 RVA: 0x0002742F File Offset: 0x0002642F
	public ab(BinaryReader A_0) : base(ab.a, A_0, a4.p)
	{
		base.Version = 1;
	}

	// Token: 0x06000537 RID: 1335 RVA: 0x0002744C File Offset: 0x0002644C
	public override int a(BinaryReader A_0)
	{
		int result = base.a(A_0);
		A_0.ReadBytes(16);
		return result;
	}

	// Token: 0x06000538 RID: 1336 RVA: 0x0002746C File Offset: 0x0002646C
	protected override byte[] a(b4 A_0)
	{
		byte[] array = new byte[16];
		int value = 0;
		BitConverter.GetBytes(value).CopyTo(array, 0);
		BitConverter.GetBytes(value).CopyTo(array, 4);
		BitConverter.GetBytes(value).CopyTo(array, 8);
		BitConverter.GetBytes(value).CopyTo(array, 12);
		return array;
	}

	// Token: 0x040003A8 RID: 936
	private new static a6 a = eq.a("MSOFBTSPGR");
}
