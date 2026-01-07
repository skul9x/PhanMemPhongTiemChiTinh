using System;
using System.Drawing;

namespace Aspose.Words.NS068
{
	// Token: 0x02000586 RID: 1414
	internal class c0005ff : c0005fd
	{
		// Token: 0x0600362E RID: 13870 RVA: 0x00125FE8 File Offset: 0x001241E8
		public c0005ff(PointF origin, string name, float size) : base(origin, name)
		{
			this.f00010d = size;
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x00125FFC File Offset: 0x001241FC
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitFormFieldCheckbox(this);
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06003630 RID: 13872 RVA: 0x00126008 File Offset: 0x00124208
		internal override RectangleF p000496
		{
			get
			{
				return new RectangleF(base.p0001ed, new SizeF(this.f00010d, this.f00010d));
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06003631 RID: 13873 RVA: 0x00126028 File Offset: 0x00124228
		// (set) Token: 0x06003632 RID: 13874 RVA: 0x00126030 File Offset: 0x00124230
		internal bool p000158
		{
			get
			{
				return this.f000a82;
			}
			set
			{
				this.f000a82 = value;
			}
		}

		// Token: 0x04002797 RID: 10135
		private bool f000a82;

		// Token: 0x04002798 RID: 10136
		private readonly float f00010d;
	}
}
