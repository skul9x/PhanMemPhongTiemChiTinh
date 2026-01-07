using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200001A RID: 26
	internal class JNSAY
	{
		// Token: 0x060005C0 RID: 1472 RVA: 0x0003478C File Offset: 0x0003298C
		internal JNSAY(DateTime date)
		{
			this.a = date;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x000347F4 File Offset: 0x000329F4
		internal JNSAY(DateTime date, ScheduleAppointmentOwner owner)
		{
			this.a = date;
			this.a = owner;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00034864 File Offset: 0x00032A64
		internal JNSAY(DateTime date, Rectangle bounds, string caption)
		{
			this.a = date;
			this.a = bounds;
			this.a = caption;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x000348D8 File Offset: 0x00032AD8
		internal JNSAY(DateTime date, Rectangle bounds)
		{
			this.a = date;
			this.a = bounds;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00034945 File Offset: 0x00032B45
		public ScheduleHourRangeCollection a()
		{
			return this.a;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0003494D File Offset: 0x00032B4D
		public void a(ScheduleHourRangeCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00034956 File Offset: 0x00032B56
		public ScheduleAppointmentOwner a()
		{
			return this.a;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0003495E File Offset: 0x00032B5E
		public void a(ScheduleAppointmentOwner A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00034967 File Offset: 0x00032B67
		internal int a()
		{
			return this.a;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0003496F File Offset: 0x00032B6F
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00034978 File Offset: 0x00032B78
		public ScheduleFormatStyle a()
		{
			return this.a;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00034980 File Offset: 0x00032B80
		public void a(ScheduleFormatStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00034989 File Offset: 0x00032B89
		public int b()
		{
			return this.b;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00034991 File Offset: 0x00032B91
		public void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0003499A File Offset: 0x00032B9A
		public string a()
		{
			return this.a;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x000349A2 File Offset: 0x00032BA2
		public void a(string A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x000349B9 File Offset: 0x00032BB9
		public Color a()
		{
			return this.a;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000349C1 File Offset: 0x00032BC1
		public void a(Color A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x000349D8 File Offset: 0x00032BD8
		public Color b()
		{
			return this.b;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x000349E0 File Offset: 0x00032BE0
		public void b(Color A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x000349F7 File Offset: 0x00032BF7
		public int c()
		{
			return this.c;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x000349FF File Offset: 0x00032BFF
		public void c(int A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00034A11 File Offset: 0x00032C11
		public int d()
		{
			return this.d;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00034A19 File Offset: 0x00032C19
		public void d(int A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00034A2B File Offset: 0x00032C2B
		public bool a()
		{
			return this.a;
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00034A33 File Offset: 0x00032C33
		public void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00034A3C File Offset: 0x00032C3C
		public bool b()
		{
			return this.b;
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00034A44 File Offset: 0x00032C44
		public void b(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00034A4D File Offset: 0x00032C4D
		public bool c()
		{
			return this.c;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00034A55 File Offset: 0x00032C55
		public void c(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00034A5E File Offset: 0x00032C5E
		public bool d()
		{
			return this.d;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00034A66 File Offset: 0x00032C66
		public void d(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00034A6F File Offset: 0x00032C6F
		public bool e()
		{
			return this.e;
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00034A77 File Offset: 0x00032C77
		public void e(bool A_1)
		{
			this.e = A_1;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00034A80 File Offset: 0x00032C80
		public DateTime a()
		{
			return this.a;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00034A88 File Offset: 0x00032C88
		public void a(DateTime A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00034A9F File Offset: 0x00032C9F
		public bool f()
		{
			return this.f;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00034AA7 File Offset: 0x00032CA7
		public void f(bool A_1)
		{
			this.f = A_1;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00034AB0 File Offset: 0x00032CB0
		public JNSAP a()
		{
			return this.a;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00034AB8 File Offset: 0x00032CB8
		internal bool a(MouseEventArgs A_1, Schedule A_2)
		{
			if (this.c != null && this.c.a.Contains(A_1.X, A_1.Y))
			{
				A_2.c(this);
				return true;
			}
			if (this.b != null && this.b.a.Contains(A_1.X, A_1.Y))
			{
				A_2.d(this);
				return true;
			}
			if (A_2.l() && this.a != null && this.a.a.Contains(A_1.X, A_1.Y))
			{
				A_2.b(this.a);
				return true;
			}
			return false;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00034B60 File Offset: 0x00032D60
		internal bool b(MouseEventArgs A_1, Schedule A_2)
		{
			if (this.c != null && this.c.a.Contains(A_1.X, A_1.Y))
			{
				A_2.a(this.c);
				A_2.p(null);
				return true;
			}
			if (this.b != null && this.b.a.Contains(A_1.X, A_1.Y))
			{
				A_2.a(this.b);
				A_2.p(null);
				return true;
			}
			if (A_2.l() && this.a != null && this.a.a.Contains(A_1.X, A_1.Y))
			{
				A_2.a(null);
				A_2.c(this.a);
				return true;
			}
			return false;
		}

		// Token: 0x04000240 RID: 576
		public JNSBC a;

		// Token: 0x04000241 RID: 577
		public JNSBC b;

		// Token: 0x04000242 RID: 578
		public JNSBC c;

		// Token: 0x04000243 RID: 579
		private ScheduleHourRangeCollection a;

		// Token: 0x04000244 RID: 580
		private ScheduleAppointmentOwner a;

		// Token: 0x04000245 RID: 581
		private int a = -1;

		// Token: 0x04000246 RID: 582
		private ScheduleFormatStyle a;

		// Token: 0x04000247 RID: 583
		private int b = -1;

		// Token: 0x04000248 RID: 584
		private string a = string.Empty;

		// Token: 0x04000249 RID: 585
		private Color a = Color.Empty;

		// Token: 0x0400024A RID: 586
		private Color b = Color.Empty;

		// Token: 0x0400024B RID: 587
		private int c;

		// Token: 0x0400024C RID: 588
		private int d;

		// Token: 0x0400024D RID: 589
		private bool a;

		// Token: 0x0400024E RID: 590
		private bool b;

		// Token: 0x0400024F RID: 591
		private bool c;

		// Token: 0x04000250 RID: 592
		private bool d;

		// Token: 0x04000251 RID: 593
		private bool e;

		// Token: 0x04000252 RID: 594
		private DateTime a;

		// Token: 0x04000253 RID: 595
		private bool f = true;

		// Token: 0x04000254 RID: 596
		public Rectangle a = Rectangle.Empty;

		// Token: 0x04000255 RID: 597
		private JNSAP a = new JNSAP();
	}
}
