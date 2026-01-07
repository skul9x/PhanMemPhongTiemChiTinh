using System;
using System.Collections;
using System.IO;
using System.Reflection;

// Token: 0x0200004B RID: 75
[DefaultMember("Item")]
internal class b3 : ICloneable
{
	// Token: 0x060002DB RID: 731 RVA: 0x00010E8D File Offset: 0x0000FE8D
	public int d()
	{
		return this.a.Count;
	}

	// Token: 0x060002DC RID: 732 RVA: 0x00010E9C File Offset: 0x0000FE9C
	public ushort b(bj A_0)
	{
		ushort num = 0;
		for (int i = 0; i < this.d(); i++)
		{
			num += (ushort)this.a(i).b(A_0);
		}
		return num;
	}

	// Token: 0x060002DD RID: 733 RVA: 0x00010ED0 File Offset: 0x0000FED0
	public void a(Stream A_0, long A_1, bj A_2)
	{
		A_0.Seek(A_1, SeekOrigin.Current);
		foreach (object obj in this.a)
		{
			bp bp = (bp)obj;
			bp.a(A_0, A_0.Position, A_2);
		}
	}

	// Token: 0x060002DE RID: 734 RVA: 0x00010F3C File Offset: 0x0000FF3C
	public byte[] a(bj A_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		foreach (object obj in this.a)
		{
			bp bp = (bp)obj;
			bp.a(memoryStream, memoryStream.Position, A_0);
		}
		return memoryStream.ToArray();
	}

	// Token: 0x060002DF RID: 735 RVA: 0x00010FB0 File Offset: 0x0000FFB0
	public bp a(int A_0)
	{
		return (bp)this.a[A_0];
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x00010FC4 File Offset: 0x0000FFC4
	public bp a(ushort A_0)
	{
		for (int i = 0; i < this.d(); i++)
		{
			if (this.a(i).i() == A_0)
			{
				return this.a(i);
			}
		}
		return null;
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x00010FFC File Offset: 0x0000FFFC
	public void a(bp A_0, z A_1)
	{
		if (A_0.i() == 1)
		{
			this.b = (b6)A_0;
			if (A_1 != null)
			{
				A_1.a(true);
			}
		}
		if (A_0.i() == 21838 && A_1 != null)
		{
			A_1.b((A_0 as cq).e());
		}
		this.a.Add(A_0);
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x00011056 File Offset: 0x00010056
	public void a(bp A_0)
	{
		this.a.Remove(A_0);
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x00011064 File Offset: 0x00010064
	public void b(ushort A_0)
	{
		this.a(this.a(A_0));
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x00011073 File Offset: 0x00010073
	public bp[] e()
	{
		return (bp[])this.a.ToArray(typeof(bp));
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x0001108F File Offset: 0x0001008F
	public b6 a()
	{
		return this.b;
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x00011098 File Offset: 0x00010098
	public object c()
	{
		b3 b = new b3();
		foreach (object obj in this.a)
		{
			bp bp = (bp)obj;
			b.a((bp)bp.a(), null);
		}
		return b;
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x00011108 File Offset: 0x00010108
	public void b()
	{
		this.a.Clear();
		this.b = null;
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x0001111C File Offset: 0x0001011C
	public static b3 a(Stream A_0, long A_1, ushort A_2, z A_3)
	{
		b3 b = new b3();
		A_0.Seek(A_1, SeekOrigin.Current);
		long num = (long)((ulong)A_2);
		BinaryReader binaryReader = new BinaryReader(A_0);
		while (num > 0L)
		{
			long position = A_0.Position;
			ushort num2 = binaryReader.ReadUInt16();
			ushort num3 = num2;
			if (num3 <= 10)
			{
				if (num3 != 1)
				{
					if (num3 != 10)
					{
						goto IL_B4;
					}
					az a_ = az.a(A_0, -2L, A_3);
					b.a(a_, A_3);
				}
				else
				{
					b6 a_2 = b6.a(A_0, -2L, A_3);
					b.a(a_2, A_3);
				}
			}
			else if (num3 != 21838)
			{
				if (num3 != 39169)
				{
					goto IL_B4;
				}
				bu a_3 = bu.a(A_0, -2L, A_3);
				b.a(a_3, A_3);
			}
			else
			{
				cq a_4 = cq.a(A_0, -2L, A_3);
				b.a(a_4, A_3);
			}
			IL_C5:
			num -= A_0.Position - position;
			continue;
			IL_B4:
			b.a(bp.a(A_0, -2L, A_3), A_3);
			goto IL_C5;
		}
		return b;
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x00011204 File Offset: 0x00010204
	public void b(Stream A_0, long A_1, ushort A_2, z A_3)
	{
		long num = (long)((ulong)A_2);
		BinaryReader binaryReader = new BinaryReader(A_0);
		ArrayList arrayList = new ArrayList();
		while (num > 0L)
		{
			long position = A_0.Position;
			ushort num2 = binaryReader.ReadUInt16();
			arrayList.Add(num2);
			bp bp = this.a(num2);
			if (bp != null)
			{
				ushort num3 = binaryReader.ReadUInt16();
				if (bp.b(bj.a) != (int)(num3 + 4))
				{
					bp.b((int)(num3 + 4));
				}
				A_0.Seek((long)((ulong)num3), SeekOrigin.Current);
			}
			else
			{
				ushort num4 = num2;
				if (num4 != 1)
				{
					if (num4 != 21838)
					{
						if (num4 != 39169)
						{
							this.a(bp.a(A_0, A_0.Position - 2L, A_3), A_3);
						}
						else
						{
							bu a_ = bu.a(A_0, A_0.Position - 2L, A_3);
							this.a(a_, A_3);
						}
					}
					else
					{
						cq a_2 = cq.a(A_0, A_0.Position - 2L, A_3);
						this.a(a_2, A_3);
					}
				}
				else
				{
					b6 a_3 = b6.a(A_0, A_0.Position - 2L, A_3);
					this.a(a_3, A_3);
				}
			}
			num -= A_0.Position - position;
		}
		foreach (object obj in this.a)
		{
			bp bp2 = (bp)obj;
			if (!arrayList.Contains(bp2.i()))
			{
				bp2.b(0);
			}
		}
	}

	// Token: 0x04000225 RID: 549
	private ArrayList a = new ArrayList();

	// Token: 0x04000226 RID: 550
	private b6 b;
}
