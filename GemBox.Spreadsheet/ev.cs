using System;
using System.Collections;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x02000089 RID: 137
internal class ev : MsoBaseRecord
{
	// Token: 0x060004A7 RID: 1191 RVA: 0x00025C9D File Offset: 0x00024C9D
	internal new ArrayList b()
	{
		return this.a;
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x00025CA5 File Offset: 0x00024CA5
	public ev(a6 A_0, a4 A_1) : base(A_0, A_1)
	{
		this.a(A_1);
		base.b(null);
	}

	// Token: 0x060004A9 RID: 1193 RVA: 0x00025CC8 File Offset: 0x00024CC8
	public ev(a6 A_0, BinaryReader A_1, a4 A_2) : base(A_0, A_1, A_2)
	{
		this.a(A_2);
	}

	// Token: 0x060004AA RID: 1194 RVA: 0x00025CE5 File Offset: 0x00024CE5
	public new void a(MsoBaseRecord A_0)
	{
		this.a.Add(A_0);
	}

	// Token: 0x060004AB RID: 1195 RVA: 0x00025CF4 File Offset: 0x00024CF4
	public override int a(BinaryReader A_0)
	{
		int result = base.a(A_0);
		while (A_0.BaseStream.Position < A_0.BaseStream.Length)
		{
			MsoBaseRecord a_ = fj.b(A_0);
			this.a(a_);
		}
		return result;
	}

	// Token: 0x060004AC RID: 1196 RVA: 0x00025D34 File Offset: 0x00024D34
	protected override byte[] a(b4 A_0)
	{
		dl dl = new dl();
		int num = 0;
		int num2 = A_0.b();
		for (int i = 0; i < this.a.Count; i++)
		{
			A_0.a(num2 + num + 8);
			MsoBaseRecord msoBaseRecord = this.a[i] as MsoBaseRecord;
			byte[] array = msoBaseRecord.b(A_0);
			dl.a(array, num, 0, array.Length);
			int num3 = array.Length;
			num += num3;
		}
		return dl.b();
	}

	// Token: 0x060004AD RID: 1197 RVA: 0x00025DB2 File Offset: 0x00024DB2
	private new void a(a4 A_0)
	{
		base.Version = 15;
		if (A_0 == a4.h)
		{
			base.Instance = 1;
		}
	}

	// Token: 0x0400038B RID: 907
	protected new ArrayList a = new ArrayList();
}
