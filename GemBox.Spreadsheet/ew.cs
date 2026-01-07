using System;
using System.Text;

// Token: 0x02000087 RID: 135
internal class ew : c8
{
	// Token: 0x0600049A RID: 1178 RVA: 0x00025AF0 File Offset: 0x00024AF0
	public ew() : base(bo.ab, 9, e8.d)
	{
	}

	// Token: 0x0600049B RID: 1179 RVA: 0x00025AFD File Offset: 0x00024AFD
	public override void a(object[] A_0)
	{
		this.b = (string)A_0[0];
	}

	// Token: 0x0600049C RID: 1180 RVA: 0x00025B10 File Offset: 0x00024B10
	public override void a(byte[] A_0, int A_1)
	{
		this.c = (A_0[A_1 + 1] == 1);
		byte a_ = A_0[A_1];
		this.b = cj.a(this.c, A_0, A_1 + 2, (int)a_);
	}

	// Token: 0x0600049D RID: 1181 RVA: 0x00025B48 File Offset: 0x00024B48
	public override byte[] b()
	{
		byte[] array = new byte[this.b.Length * 2 + 3];
		array[0] = base.o();
		array[1] = (byte)this.b.Length;
		array[2] = 1;
		byte[] bytes = Encoding.Unicode.GetBytes(this.b);
		bytes.CopyTo(array, 3);
		return array;
	}

	// Token: 0x0600049E RID: 1182 RVA: 0x00025BA0 File Offset: 0x00024BA0
	public override string a()
	{
		return "\"" + this.b + "\"";
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x00025BB8 File Offset: 0x00024BB8
	public override int e()
	{
		int length = this.b.Length;
		if (!this.c)
		{
			return length + 3;
		}
		return length * 2 + 3;
	}

	// Token: 0x04000387 RID: 903
	public new const char a = '"';

	// Token: 0x04000388 RID: 904
	private new string b;

	// Token: 0x04000389 RID: 905
	private bool c;
}
