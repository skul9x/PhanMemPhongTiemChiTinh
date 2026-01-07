using System;
using System.Drawing;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200001C RID: 28
	internal class JNSBC
	{
		// Token: 0x06000636 RID: 1590 RVA: 0x00036C14 File Offset: 0x00034E14
		internal JNSBC(DateTime date, Rectangle bounds)
		{
			this.a = date;
			this.a = bounds;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00036C60 File Offset: 0x00034E60
		internal JNSBC(int index, Rectangle bounds)
		{
			this.c = index;
			this.a = bounds;
			this.a = Color.Empty;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00036CB8 File Offset: 0x00034EB8
		internal JNSBC(Rectangle rect, string text)
		{
			this.a = rect;
			this.a = text;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00036D04 File Offset: 0x00034F04
		public int a()
		{
			return this.a;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00036D0C File Offset: 0x00034F0C
		public void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00036D15 File Offset: 0x00034F15
		public int b()
		{
			return this.b;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00036D1D File Offset: 0x00034F1D
		public void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00036D26 File Offset: 0x00034F26
		public DayOfWeek a()
		{
			return this.a;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00036D2E File Offset: 0x00034F2E
		public void a(DayOfWeek A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00036D37 File Offset: 0x00034F37
		public ScheduleAppointmentOwner a()
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00036D5D File Offset: 0x00034F5D
		public void a(ScheduleAppointmentOwner A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00036D66 File Offset: 0x00034F66
		public JNSAY a()
		{
			return this.a;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00036D6E File Offset: 0x00034F6E
		public void a(JNSAY A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00036D77 File Offset: 0x00034F77
		public string a()
		{
			return this.a;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00036D7F File Offset: 0x00034F7F
		public void a(string A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00036D88 File Offset: 0x00034F88
		public bool a()
		{
			return this.a;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00036D90 File Offset: 0x00034F90
		public void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00036DA2 File Offset: 0x00034FA2
		public bool b()
		{
			return this.b;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00036DAA File Offset: 0x00034FAA
		public void b(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00036DB3 File Offset: 0x00034FB3
		public int c()
		{
			return this.c;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00036DBB File Offset: 0x00034FBB
		public void c(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00036DC4 File Offset: 0x00034FC4
		public bool c()
		{
			return this.c;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00036DCC File Offset: 0x00034FCC
		public void c(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00036DD5 File Offset: 0x00034FD5
		public DateTime a()
		{
			return this.a;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00036DDD File Offset: 0x00034FDD
		public void a(DateTime A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00036DF4 File Offset: 0x00034FF4
		public bool d()
		{
			return this.d;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00036DFC File Offset: 0x00034FFC
		public void d(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00036E05 File Offset: 0x00035005
		public Color a()
		{
			return this.a;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00036E0D File Offset: 0x0003500D
		public void a(Color A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x04000271 RID: 625
		public DateRange a;

		// Token: 0x04000272 RID: 626
		private int a = -1;

		// Token: 0x04000273 RID: 627
		private int b = -1;

		// Token: 0x04000274 RID: 628
		private DayOfWeek a;

		// Token: 0x04000275 RID: 629
		private ScheduleAppointmentOwner a;

		// Token: 0x04000276 RID: 630
		private JNSAY a;

		// Token: 0x04000277 RID: 631
		private string a = string.Empty;

		// Token: 0x04000278 RID: 632
		private bool a;

		// Token: 0x04000279 RID: 633
		private bool b;

		// Token: 0x0400027A RID: 634
		public Rectangle a = Rectangle.Empty;

		// Token: 0x0400027B RID: 635
		private int c = -1;

		// Token: 0x0400027C RID: 636
		private bool c;

		// Token: 0x0400027D RID: 637
		private DateTime a;

		// Token: 0x0400027E RID: 638
		private bool d;

		// Token: 0x0400027F RID: 639
		private Color a;
	}
}
