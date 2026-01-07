using System;
using System.IO;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000029 RID: 41
	internal abstract class MsoBaseRecord : d3
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060001BC RID: 444 RVA: 0x0000E731 File Offset: 0x0000D731
		// (set) Token: 0x060001BD RID: 445 RVA: 0x0000E739 File Offset: 0x0000D739
		public MsoBaseRecord Parent
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060001BE RID: 446 RVA: 0x0000E742 File Offset: 0x0000D742
		// (set) Token: 0x060001BF RID: 447 RVA: 0x0000E74D File Offset: 0x0000D74D
		public int Version
		{
			get
			{
				return (int)(this.c & 15);
			}
			set
			{
				this.c = cj.a(this.c, 15, (ushort)value);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000E764 File Offset: 0x0000D764
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x0000E774 File Offset: 0x0000D774
		public int Instance
		{
			get
			{
				return (this.c & 65520) >> 4;
			}
			set
			{
				this.c = cj.a(this.c, 65520, (ushort)(value << 4));
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000E790 File Offset: 0x0000D790
		public MsoBaseRecord(a4 A_0) : base(null)
		{
			this.b = (ushort)A_0;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000E7A0 File Offset: 0x0000D7A0
		public MsoBaseRecord(a6 A_0, a4 A_1) : base(A_0)
		{
			this.b = (ushort)A_1;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000E7B0 File Offset: 0x0000D7B0
		public MsoBaseRecord(a6 A_0, int A_1, BinaryReader A_2, a4 A_3, bf A_4) : base(A_0, A_1, A_2)
		{
			this.b = (ushort)A_3;
			this.a = A_4;
			this.a(A_2);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000E7D3 File Offset: 0x0000D7D3
		public MsoBaseRecord(a6 A_0, BinaryReader A_1, a4 A_2) : base(A_0, 0, A_1)
		{
			this.b = (ushort)A_2;
			this.a(A_1);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000E7F0 File Offset: 0x0000D7F0
		public new virtual byte[] b(b4 A_0)
		{
			dl dl = new dl();
			byte[] array = this.a(A_0);
			dl.a(this.c, 0);
			dl.a(this.b, 2);
			dl.b(array.Length, 4);
			dl.a(array, 8, 0, array.Length);
			return dl.b();
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000E841 File Offset: 0x0000D841
		public new virtual int a(BinaryReader A_0)
		{
			return A_0.ReadInt32();
		}

		// Token: 0x060001C8 RID: 456
		protected new abstract byte[] a(b4 A_0);

		// Token: 0x0400016A RID: 362
		protected new bf a;

		// Token: 0x0400016B RID: 363
		protected new ushort b;

		// Token: 0x0400016C RID: 364
		internal new ushort c;

		// Token: 0x0400016D RID: 365
		private new MsoBaseRecord d;
	}
}
