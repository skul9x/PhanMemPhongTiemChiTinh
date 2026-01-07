using System;

namespace ComponentAce.Encryption
{
	// Token: 0x02000005 RID: 5
	public class TProtection
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00008703 File Offset: 0x00007703
		// (set) Token: 0x060000FA RID: 250 RVA: 0x0000870B File Offset: 0x0000770B
		public TProtection Protection
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00008714 File Offset: 0x00007714
		// (set) Token: 0x060000FC RID: 252 RVA: 0x0000871C File Offset: 0x0000771C
		public TPAction[] Actions
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00008725 File Offset: 0x00007725
		public int RefCount
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00008730 File Offset: 0x00007730
		public bool SetProtection_CheckProtection(TProtection P)
		{
			return P != this && this.SetProtection_CheckProtection(P.b);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00008755 File Offset: 0x00007755
		protected virtual void CodeInit(TPAction Action)
		{
			if (this.Protection != null)
			{
				this.Protection.CodeInit(Action);
			}
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000876B File Offset: 0x0000776B
		protected virtual void CodeDone(TPAction Action)
		{
			if (this.Protection != null)
			{
				this.Protection.CodeDone(Action);
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00008781 File Offset: 0x00007781
		protected virtual void CodeBuf(byte[] Buffer, int BufferSize, TPAction Action)
		{
			if (this.Protection != null)
			{
				this.Protection.CodeBuf(Buffer, BufferSize, Action);
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000879C File Offset: 0x0000779C
		public virtual int CodeBuffer(ref byte[] Buffer, int BufferSize, TPAction Action)
		{
			this.CodeInit(Action);
			try
			{
				this.CodeBuf(Buffer, BufferSize, Action);
			}
			finally
			{
				this.CodeDone(Action);
			}
			return BufferSize;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000087D8 File Offset: 0x000077D8
		~TProtection()
		{
			this.Protection = null;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00008808 File Offset: 0x00007808
		public TProtection()
		{
			TPAction[] array = new TPAction[1];
			this.c = array;
			base..ctor();
		}

		// Token: 0x0400004C RID: 76
		private int a;

		// Token: 0x0400004D RID: 77
		private TProtection b;

		// Token: 0x0400004E RID: 78
		private TPAction[] c;
	}
}
