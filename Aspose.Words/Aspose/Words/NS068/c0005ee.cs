using System;
using System.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS068
{
	// Token: 0x02000577 RID: 1399
	internal class c0005ee : c0005ec
	{
		// Token: 0x06003596 RID: 13718 RVA: 0x00124FB4 File Offset: 0x001231B4
		public c0005ee(SizeF size)
		{
			this.f00010d = size;
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x00124FC4 File Offset: 0x001231C4
		public c0005ee(float width, float height) : this(new SizeF(width, height))
		{
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06003598 RID: 13720 RVA: 0x00124FD4 File Offset: 0x001231D4
		// (set) Token: 0x06003599 RID: 13721 RVA: 0x00124FDC File Offset: 0x001231DC
		public SizeF p00013c
		{
			get
			{
				return this.f00010d;
			}
			set
			{
				this.f00010d = value;
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x0600359A RID: 13722 RVA: 0x00124FE8 File Offset: 0x001231E8
		public float p0000e9
		{
			get
			{
				return this.f00010d.Width;
			}
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x0600359B RID: 13723 RVA: 0x00124FF8 File Offset: 0x001231F8
		public float p0000b3
		{
			get
			{
				return this.f00010d.Height;
			}
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x0600359C RID: 13724 RVA: 0x00125008 File Offset: 0x00123208
		public int p000487
		{
			get
			{
				return c00026e.m0007f7((double)this.p0000e9);
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x0600359D RID: 13725 RVA: 0x00125018 File Offset: 0x00123218
		public int p000488
		{
			get
			{
				return c00026e.m0007f7((double)this.p0000b3);
			}
		}

		// Token: 0x0600359E RID: 13726 RVA: 0x00125028 File Offset: 0x00123228
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitPageStart(this);
			base.Accept(visitor);
			visitor.VisitPageEnd(this);
		}

		// Token: 0x0600359F RID: 13727 RVA: 0x00125040 File Offset: 0x00123240
		protected override bool CanInsert(c0005eb node)
		{
			return node is c0005ef || node is c0005f1 || node is c0005f9 || node is c0005fa || base.CanInsert(node);
		}

		// Token: 0x04002762 RID: 10082
		private SizeF f00010d;
	}
}
