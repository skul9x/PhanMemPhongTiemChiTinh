using System;
using System.Drawing.Drawing2D;
using Aspose.Words.NS050;

namespace Aspose.Words.NS068
{
	// Token: 0x02000580 RID: 1408
	internal class c0005f9 : c0005ec, i0005f0
	{
		// Token: 0x060035FE RID: 13822 RVA: 0x00125CA0 File Offset: 0x00123EA0
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitCanvasStart(this);
			base.Accept(visitor);
			visitor.VisitCanvasEnd(this);
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x00125CB8 File Offset: 0x00123EB8
		protected override bool CanInsert(c0005eb node)
		{
			return node is c0005ef || node is c0005f1 || node is c0005f9 || node is c0005fa || node is c0005fb || node is c0005fc || node is c0005fd || base.CanInsert(node);
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06003600 RID: 13824 RVA: 0x00125D14 File Offset: 0x00123F14
		// (set) Token: 0x06003601 RID: 13825 RVA: 0x00125D2C File Offset: 0x00123F2C
		public Matrix p000489
		{
			get
			{
				if (this.f001afc != null)
				{
					return this.f001afc.p0002a0;
				}
				return null;
			}
			set
			{
				this.f001afc = new c0003cc(value);
			}
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06003602 RID: 13826 RVA: 0x00125D3C File Offset: 0x00123F3C
		// (set) Token: 0x06003603 RID: 13827 RVA: 0x00125D44 File Offset: 0x00123F44
		public c0005f1 p00048a
		{
			get
			{
				return this.f001afb;
			}
			set
			{
				this.f001afb = value;
			}
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06003604 RID: 13828 RVA: 0x00125D50 File Offset: 0x00123F50
		// (set) Token: 0x06003605 RID: 13829 RVA: 0x00125D58 File Offset: 0x00123F58
		public c0005f8 p000495
		{
			get
			{
				return this.f001b06;
			}
			set
			{
				this.f001b06 = value;
			}
		}

		// Token: 0x0400277E RID: 10110
		private c0003cc f001afc;

		// Token: 0x0400277F RID: 10111
		private c0005f1 f001afb;

		// Token: 0x04002780 RID: 10112
		private c0005f8 f001b06;
	}
}
