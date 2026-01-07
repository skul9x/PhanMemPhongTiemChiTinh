using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x02000086 RID: 134
internal class c : en
{
	// Token: 0x06000492 RID: 1170 RVA: 0x000258DC File Offset: 0x000248DC
	public c(int A_0, BinaryReader A_1, en A_2, bf A_3)
	{
		this.c = (WorksheetWindowOptions)A_1.ReadUInt16();
		this.d = (int)A_1.ReadUInt16();
		this.e = (int)A_1.ReadUInt16();
		if (A_0 == 18)
		{
			this.b = false;
			A_1.ReadUInt16();
			A_1.ReadUInt16();
			this.f = (int)A_1.ReadUInt16();
			this.g = (int)A_1.ReadUInt16();
			A_1.ReadUInt32();
			return;
		}
		if (A_0 == 10)
		{
			this.b = true;
			A_1.ReadUInt32();
			return;
		}
		throw new Exception("Internal error: Window2 record of size " + this.a());
	}

	// Token: 0x06000493 RID: 1171 RVA: 0x0002597B File Offset: 0x0002497B
	public c(WorksheetWindowOptions A_0, int A_1, int A_2, int A_3, int A_4)
	{
		this.b = false;
		this.c = A_0;
		this.d = A_1;
		this.e = A_2;
		this.f = A_3;
		this.g = A_4;
	}

	// Token: 0x06000494 RID: 1172 RVA: 0x000259AF File Offset: 0x000249AF
	internal override int g()
	{
		return global::c.a.f;
	}

	// Token: 0x06000495 RID: 1173 RVA: 0x000259BB File Offset: 0x000249BB
	protected override int a()
	{
		if (this.b)
		{
			return 10;
		}
		return 18;
	}

	// Token: 0x06000496 RID: 1174 RVA: 0x000259CA File Offset: 0x000249CA
	public override string h()
	{
		return global::c.a.e;
	}

	// Token: 0x06000497 RID: 1175 RVA: 0x000259D8 File Offset: 0x000249D8
	protected override void a(BinaryWriter A_0)
	{
		A_0.Write((ushort)this.c);
		A_0.Write((ushort)this.d);
		A_0.Write((ushort)this.e);
		A_0.Write(64);
		A_0.Write(0);
		A_0.Write((ushort)this.f);
		A_0.Write((ushort)this.g);
		A_0.Write(0);
	}

	// Token: 0x06000498 RID: 1176 RVA: 0x00025A3C File Offset: 0x00024A3C
	public override string d()
	{
		string text = string.Concat(new object[]
		{
			this.c.ToString(),
			" firstRow:",
			this.d,
			" firstColumn:",
			this.e
		});
		if (!this.b)
		{
			object obj = text;
			text = string.Concat(new object[]
			{
				obj,
				" pageBreakViewZoom:",
				this.f,
				" zoom:",
				this.g
			});
		}
		return text;
	}

	// Token: 0x04000380 RID: 896
	private new static a6 a = eq.a("Window2");

	// Token: 0x04000381 RID: 897
	private new bool b;

	// Token: 0x04000382 RID: 898
	public new WorksheetWindowOptions c;

	// Token: 0x04000383 RID: 899
	public new int d;

	// Token: 0x04000384 RID: 900
	public int e;

	// Token: 0x04000385 RID: 901
	public int f;

	// Token: 0x04000386 RID: 902
	public int g;
}
