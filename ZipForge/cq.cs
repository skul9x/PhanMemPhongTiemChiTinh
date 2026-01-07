using System;
using System.IO;
using System.Text;

// Token: 0x02000046 RID: 70
internal class cq : bp
{
	// Token: 0x0600029F RID: 671 RVA: 0x0001042E File Offset: 0x0000F42E
	public cq() : this("")
	{
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x0001043B File Offset: 0x0000F43B
	public cq(string A_0)
	{
		this.a = 21838;
		this.c = A_0;
		this.d = A_0.Length;
		this.b();
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x00010468 File Offset: 0x0000F468
	public new static cq a(Stream A_0, long A_1, z A_2)
	{
		A_0.Seek(A_1, SeekOrigin.Current);
		BinaryReader binaryReader = new BinaryReader(A_0);
		binaryReader.ReadUInt16();
		binaryReader.ReadUInt16();
		int num = binaryReader.ReadInt32();
		if (num != 1480807758)
		{
			throw b2.a(34);
		}
		int num2 = binaryReader.ReadInt32();
		byte[] array = binaryReader.ReadBytes(num2 * 2);
		string @string = Encoding.Unicode.GetString(array, 0, array.Length);
		return new cq(@string);
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x000104D4 File Offset: 0x0000F4D4
	public override object a()
	{
		return new cq(this.c)
		{
			d = this.d
		};
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x000104FA File Offset: 0x0000F4FA
	public string e()
	{
		return this.c;
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x00010502 File Offset: 0x0000F502
	public new void a(string A_0)
	{
		this.d = A_0.Length;
		this.c = A_0;
		this.b();
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x0001051D File Offset: 0x0000F51D
	public int f()
	{
		return this.d;
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x00010525 File Offset: 0x0000F525
	private new ushort d()
	{
		return (ushort)(8 + this.d * 2);
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x00010534 File Offset: 0x0000F534
	private new byte[] c()
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(1480807758);
		binaryWriter.Write(this.d);
		binaryWriter.Write(Encoding.Unicode.GetBytes(this.c));
		return memoryStream.ToArray();
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x00010581 File Offset: 0x0000F581
	private new void b()
	{
		this.b = this.d();
		this.c = this.c();
	}

	// Token: 0x0400020E RID: 526
	private new const int a = 1480807758;

	// Token: 0x0400020F RID: 527
	private new const ushort b = 21838;

	// Token: 0x04000210 RID: 528
	private new string c;

	// Token: 0x04000211 RID: 529
	private new int d;
}
