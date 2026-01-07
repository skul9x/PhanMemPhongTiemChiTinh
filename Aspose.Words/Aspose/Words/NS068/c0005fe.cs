using System;
using System.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS068
{
	// Token: 0x02000585 RID: 1413
	internal class c0005fe : c0005fd
	{
		// Token: 0x0600361E RID: 13854 RVA: 0x00125ECC File Offset: 0x001240CC
		internal c0005fe(PointF origin, string name, SizeF size, bool isRichText) : base(origin, name)
		{
			this.f00010d = size;
			this.f001b0a = isRichText;
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x00125F34 File Offset: 0x00124134
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitFormFieldText(this);
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06003621 RID: 13857 RVA: 0x00125F40 File Offset: 0x00124140
		internal bool p000498
		{
			get
			{
				return this.f001b0a;
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06003622 RID: 13858 RVA: 0x00125F48 File Offset: 0x00124148
		// (set) Token: 0x06003623 RID: 13859 RVA: 0x00125F50 File Offset: 0x00124150
		internal int p000499
		{
			get
			{
				return this.f001b0b;
			}
			set
			{
				this.f001b0b = value;
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06003624 RID: 13860 RVA: 0x00125F5C File Offset: 0x0012415C
		// (set) Token: 0x06003625 RID: 13861 RVA: 0x00125F64 File Offset: 0x00124164
		internal string p000158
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

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06003626 RID: 13862 RVA: 0x00125F70 File Offset: 0x00124170
		// (set) Token: 0x06003627 RID: 13863 RVA: 0x00125F88 File Offset: 0x00124188
		internal string p00049a
		{
			get
			{
				if (this.f001b0a)
				{
					return this.f0013c9;
				}
				return this.f000a82;
			}
			set
			{
				if (this.f001b0a)
				{
					this.f0013c9 = value;
					return;
				}
				this.f000a82 = value;
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06003628 RID: 13864 RVA: 0x00125FA4 File Offset: 0x001241A4
		// (set) Token: 0x06003629 RID: 13865 RVA: 0x00125FAC File Offset: 0x001241AC
		internal c0001d4 p00049b
		{
			get
			{
				return this.f001b0d;
			}
			set
			{
				this.f001b0d = value;
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x0600362A RID: 13866 RVA: 0x00125FB8 File Offset: 0x001241B8
		internal SizeF p00013c
		{
			get
			{
				return this.f00010d;
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x0600362B RID: 13867 RVA: 0x00125FC0 File Offset: 0x001241C0
		// (set) Token: 0x0600362C RID: 13868 RVA: 0x00125FC8 File Offset: 0x001241C8
		internal Color p00049c
		{
			get
			{
				return this.f001b0c;
			}
			set
			{
				this.f001b0c = value;
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x0600362D RID: 13869 RVA: 0x00125FD4 File Offset: 0x001241D4
		internal override RectangleF p000496
		{
			get
			{
				return new RectangleF(base.p0001ed, this.p00013c);
			}
		}

		// Token: 0x0400278E RID: 10126
		private const int f001b09 = 0;

		// Token: 0x0400278F RID: 10127
		private string f000a82 = "";

		// Token: 0x04002790 RID: 10128
		private string f0013c9 = "";

		// Token: 0x04002791 RID: 10129
		private readonly SizeF f00010d;

		// Token: 0x04002792 RID: 10130
		private readonly bool f001b0a;

		// Token: 0x04002793 RID: 10131
		private int f001b0b;

		// Token: 0x04002794 RID: 10132
		private Color f001b0c = Color.Black;

		// Token: 0x04002795 RID: 10133
		private c0001d4 f001b0d = c0005fe.f001b0e;

		// Token: 0x04002796 RID: 10134
		private static readonly c0001d4 f001b0e = new c0001d4("Times New Roman", 12f, FontStyle.Regular);
	}
}
