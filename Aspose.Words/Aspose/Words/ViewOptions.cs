using System;

namespace Aspose.Words
{
	// Token: 0x0200067A RID: 1658
	public class ViewOptions
	{
		// Token: 0x06004032 RID: 16434 RVA: 0x0014855C File Offset: 0x0014675C
		internal ViewOptions()
		{
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06004033 RID: 16435 RVA: 0x00148574 File Offset: 0x00146774
		// (set) Token: 0x06004034 RID: 16436 RVA: 0x0014857C File Offset: 0x0014677C
		public ViewType ViewType
		{
			get
			{
				return this.f0016ee;
			}
			set
			{
				this.f0016ee = value;
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06004035 RID: 16437 RVA: 0x00148588 File Offset: 0x00146788
		// (set) Token: 0x06004036 RID: 16438 RVA: 0x00148590 File Offset: 0x00146790
		public ZoomType ZoomType
		{
			get
			{
				return this.f0016ef;
			}
			set
			{
				this.f0016ef = value;
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06004037 RID: 16439 RVA: 0x0014859C File Offset: 0x0014679C
		// (set) Token: 0x06004038 RID: 16440 RVA: 0x001485A4 File Offset: 0x001467A4
		public int ZoomPercent
		{
			get
			{
				return this.f0016f0;
			}
			set
			{
				if (value == 0)
				{
					value = 100;
				}
				if (value < 10 || value > 500)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.f0016f0 = value;
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06004039 RID: 16441 RVA: 0x001485CC File Offset: 0x001467CC
		// (set) Token: 0x0600403A RID: 16442 RVA: 0x001485D4 File Offset: 0x001467D4
		public bool DoNotDisplayPageBoundaries
		{
			get
			{
				return this.f0016f1;
			}
			set
			{
				this.f0016f1 = value;
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x0600403B RID: 16443 RVA: 0x001485E0 File Offset: 0x001467E0
		// (set) Token: 0x0600403C RID: 16444 RVA: 0x001485E8 File Offset: 0x001467E8
		public bool DisplayBackgroundShape
		{
			get
			{
				return this.f0016f2;
			}
			set
			{
				this.f0016f2 = value;
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x0600403D RID: 16445 RVA: 0x001485F4 File Offset: 0x001467F4
		// (set) Token: 0x0600403E RID: 16446 RVA: 0x001485FC File Offset: 0x001467FC
		public bool FormsDesign
		{
			get
			{
				return this.f0016f3;
			}
			set
			{
				this.f0016f3 = value;
			}
		}

		// Token: 0x0600403F RID: 16447 RVA: 0x00148608 File Offset: 0x00146808
		internal ViewOptions m0000f3()
		{
			return (ViewOptions)base.MemberwiseClone();
		}

		// Token: 0x04002EB2 RID: 11954
		private ViewType f0016ee = ViewType.Normal;

		// Token: 0x04002EB3 RID: 11955
		private ZoomType f0016ef;

		// Token: 0x04002EB4 RID: 11956
		private int f0016f0 = 100;

		// Token: 0x04002EB5 RID: 11957
		private bool f0016f1;

		// Token: 0x04002EB6 RID: 11958
		private bool f0016f2;

		// Token: 0x04002EB7 RID: 11959
		private bool f0016f3;
	}
}
