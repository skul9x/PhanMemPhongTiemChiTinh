using System;
using System.Drawing;
using Janus.Windows.Common;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200000B RID: 11
	internal class JNSDD
	{
		// Token: 0x060005B9 RID: 1465 RVA: 0x0002B33D File Offset: 0x0002953D
		internal JNSDD(JanusColorScheme janusColorScheme, bool useTextRenderer)
		{
			this.a = janusColorScheme;
			this.b = false;
			this.a(VisualStyle.Standard);
			this.a = useTextRenderer;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0002B361 File Offset: 0x00029561
		internal Office2007ControlRenderer a()
		{
			if (this.a() == VisualStyle.Office2007)
			{
				if (this.a == null)
				{
					this.a = Office2007SchemeInformation.GetControlRenderer(JNSDI.a(this.a()), this.a());
				}
				return this.a;
			}
			return null;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0002B398 File Offset: 0x00029598
		internal VisualStyle a()
		{
			return this.a;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0002B3A0 File Offset: 0x000295A0
		internal void a(VisualStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a = null;
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0002B3B9 File Offset: 0x000295B9
		internal Office2007ColorScheme a()
		{
			return this.a;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0002B3C1 File Offset: 0x000295C1
		internal void a(Office2007ColorScheme A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a = null;
			}
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0002B3DA File Offset: 0x000295DA
		internal Color a()
		{
			return this.a;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0002B3E2 File Offset: 0x000295E2
		internal void a(Color A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a = null;
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0002B400 File Offset: 0x00029600
		internal bool a()
		{
			return this.a() == VisualStyle.Office2003 || this.a() == VisualStyle.VS2005 || this.a() == VisualStyle.Office2007;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0002B420 File Offset: 0x00029620
		internal JNSDC a()
		{
			if (this.a == null)
			{
				if (this.a == null)
				{
					this.a = new JNSDC(this.a(), this.b, this.a, this.a);
				}
				else
				{
					this.a = new JNSDC(this.a);
				}
			}
			return this.a;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0002B479 File Offset: 0x00029679
		internal bool b()
		{
			return this.a;
		}

		// Token: 0x040001C9 RID: 457
		private bool a;

		// Token: 0x040001CA RID: 458
		private JanusColorScheme a;

		// Token: 0x040001CB RID: 459
		private Office2007ControlRenderer a;

		// Token: 0x040001CC RID: 460
		private VisualStyle a;

		// Token: 0x040001CD RID: 461
		private Office2007ColorScheme a;

		// Token: 0x040001CE RID: 462
		private Color a;

		// Token: 0x040001CF RID: 463
		internal bool b;

		// Token: 0x040001D0 RID: 464
		private JNSDC a;
	}
}
