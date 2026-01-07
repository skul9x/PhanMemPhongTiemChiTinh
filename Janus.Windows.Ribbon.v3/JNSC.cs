using System;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000013 RID: 19
	internal class JNSC
	{
		// Token: 0x060003CD RID: 973 RVA: 0x00011C0D File Offset: 0x0000FE0D
		public JNSC()
		{
			this.b = true;
			this.a = true;
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00011C23 File Offset: 0x0000FE23
		// (set) Token: 0x060003CF RID: 975 RVA: 0x00011C2B File Offset: 0x0000FE2B
		public virtual bool Selected
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
				}
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00011C3D File Offset: 0x0000FE3D
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x00011C45 File Offset: 0x0000FE45
		public virtual bool Hot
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

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00011C4E File Offset: 0x0000FE4E
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x00011C56 File Offset: 0x0000FE56
		public virtual bool Pushed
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

		// Token: 0x060003D4 RID: 980 RVA: 0x00011C5F File Offset: 0x0000FE5F
		public int a()
		{
			return this.a;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00011C67 File Offset: 0x0000FE67
		public void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0400012C RID: 300
		public Rectangle a;

		// Token: 0x0400012D RID: 301
		public Rectangle b;

		// Token: 0x0400012E RID: 302
		public Rectangle c;

		// Token: 0x0400012F RID: 303
		public bool a;

		// Token: 0x04000130 RID: 304
		public bool b;

		// Token: 0x04000131 RID: 305
		private bool c;

		// Token: 0x04000132 RID: 306
		private bool d;

		// Token: 0x04000133 RID: 307
		private bool e;

		// Token: 0x04000134 RID: 308
		private int a;
	}
}
