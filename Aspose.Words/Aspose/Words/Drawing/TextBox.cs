using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;

namespace Aspose.Words.Drawing
{
	// Token: 0x0200003C RID: 60
	public class TextBox
	{
		// Token: 0x0600043C RID: 1084 RVA: 0x0000AC48 File Offset: 0x00008E48
		internal TextBox(i00019a parent)
		{
			this.f000a4c = parent;
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x0000AC58 File Offset: 0x00008E58
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x0000AC70 File Offset: 0x00008E70
		public double InternalMarginLeft
		{
			get
			{
				return c00026e.m00080d((int)this.m0006a1(129));
			}
			set
			{
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m0006a2(129, c00026e.m00080c(value));
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0000ACA0 File Offset: 0x00008EA0
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x0000ACB8 File Offset: 0x00008EB8
		public double InternalMarginRight
		{
			get
			{
				return c00026e.m00080d((int)this.m0006a1(131));
			}
			set
			{
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m0006a2(131, c00026e.m00080c(value));
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x0000ACE8 File Offset: 0x00008EE8
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x0000AD00 File Offset: 0x00008F00
		public double InternalMarginTop
		{
			get
			{
				return c00026e.m00080d((int)this.m0006a1(130));
			}
			set
			{
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m0006a2(130, c00026e.m00080c(value));
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x0000AD30 File Offset: 0x00008F30
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x0000AD48 File Offset: 0x00008F48
		public double InternalMarginBottom
		{
			get
			{
				return c00026e.m00080d((int)this.m0006a1(132));
			}
			set
			{
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m0006a2(132, c00026e.m00080c(value));
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x0000AD78 File Offset: 0x00008F78
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x0000AD8C File Offset: 0x00008F8C
		public bool FitShapeToText
		{
			get
			{
				return (bool)this.m0006a1(190);
			}
			set
			{
				this.m0006a2(190, value);
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x0000ADA0 File Offset: 0x00008FA0
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x0000ADB4 File Offset: 0x00008FB4
		public LayoutFlow LayoutFlow
		{
			get
			{
				return (LayoutFlow)this.m0006a1(136);
			}
			set
			{
				this.m0006a2(136, value);
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x0000ADC8 File Offset: 0x00008FC8
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x0000ADDC File Offset: 0x00008FDC
		public TextBoxWrapMode TextBoxWrapMode
		{
			get
			{
				return (TextBoxWrapMode)this.m0006a1(133);
			}
			set
			{
				this.m0006a2(133, value);
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0000ADF0 File Offset: 0x00008FF0
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x0000AE04 File Offset: 0x00009004
		internal enum0001a2 p0002ec
		{
			get
			{
				return (enum0001a2)this.m0006a1(135);
			}
			set
			{
				this.m0006a2(135, value);
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0000AE18 File Offset: 0x00009018
		private object m0006a1(int p0)
		{
			return this.f000a4c.m000557(p0);
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0000AE28 File Offset: 0x00009028
		private void m0006a2(int p0, object p1)
		{
			this.f000a4c.m000558(p0, p1);
		}

		// Token: 0x0400027E RID: 638
		private readonly i00019a f000a4c;
	}
}
