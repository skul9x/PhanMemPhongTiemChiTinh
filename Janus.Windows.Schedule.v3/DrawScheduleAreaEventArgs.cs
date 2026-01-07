using System;
using System.Drawing;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000020 RID: 32
	public class DrawScheduleAreaEventArgs : EventArgs
	{
		// Token: 0x06000653 RID: 1619 RVA: 0x00036E24 File Offset: 0x00035024
		internal DrawScheduleAreaEventArgs(Graphics g, Schedule schedule, OwnerDrawnArea area, Rectangle rect, object itemDrawn)
		{
			this.a = g;
			this.a = area;
			this.a = rect;
			this.a = itemDrawn;
			this.a = schedule;
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00036E5C File Offset: 0x0003505C
		public Graphics Graphics
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x00036E64 File Offset: 0x00035064
		public Rectangle Bounds
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x00036E6C File Offset: 0x0003506C
		public ScheduleAppointment Appointment
		{
			get
			{
				if (this.a is ScheduleAppointment)
				{
					return this.a as ScheduleAppointment;
				}
				return null;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00036E88 File Offset: 0x00035088
		public ScheduleAppointmentOwner Owner
		{
			get
			{
				OwnerDrawnArea ownerDrawnArea = this.a;
				if (ownerDrawnArea != OwnerDrawnArea.Appointments)
				{
					if (ownerDrawnArea != OwnerDrawnArea.DayViewRow)
					{
						if (ownerDrawnArea == OwnerDrawnArea.OwnerHeader)
						{
							if (this.a == null)
							{
								return this.a.CurrentOwner;
							}
							if (this.a is JNSBC)
							{
								return ((JNSBC)this.a).a();
							}
						}
					}
					else if (this.a is JNSBC)
					{
						return ((JNSBC)this.a).a();
					}
				}
				else if (this.Appointment != null)
				{
					return this.a.Owners.a(this.Appointment.Owner);
				}
				return null;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x00036F24 File Offset: 0x00035124
		public DateTime DateTime
		{
			get
			{
				OwnerDrawnArea ownerDrawnArea = this.a;
				if (ownerDrawnArea <= OwnerDrawnArea.DayViewRow)
				{
					if (ownerDrawnArea != OwnerDrawnArea.Appointments)
					{
						if (ownerDrawnArea != OwnerDrawnArea.DateHeader)
						{
							if (ownerDrawnArea != OwnerDrawnArea.DayViewRow)
							{
								goto IL_A0;
							}
							if (this.a is JNSBC)
							{
								return ((JNSBC)this.a).a();
							}
							goto IL_A0;
						}
					}
					else
					{
						if (this.Appointment != null)
						{
							return this.Appointment.StartTime;
						}
						goto IL_A0;
					}
				}
				else
				{
					if (ownerDrawnArea != OwnerDrawnArea.MonthViewDay)
					{
						if (ownerDrawnArea == OwnerDrawnArea.OwnerHeader)
						{
							goto IL_82;
						}
						if (ownerDrawnArea != OwnerDrawnArea.WeekViewDay)
						{
							goto IL_A0;
						}
					}
					if (this.a is JNSAY)
					{
						return ((JNSAY)this.a).a();
					}
					goto IL_A0;
				}
				IL_82:
				if (this.a is JNSBC)
				{
					return ((JNSBC)this.a).a();
				}
				IL_A0:
				return this.a.Date;
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00036FDC File Offset: 0x000351DC
		public void PaintBackground()
		{
			this.a.a(this.a, this.a, this.a, this.a);
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x00037001 File Offset: 0x00035201
		public Brush BackBrush
		{
			get
			{
				if (this.a == null)
				{
					this.a = this.a.a(this.a, this.a, this.a);
				}
				return this.a;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x00037034 File Offset: 0x00035234
		public Brush ForeBrush
		{
			get
			{
				if (this.b == null)
				{
					this.b = this.a.a(this.a, this.a);
				}
				return this.b;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00037061 File Offset: 0x00035261
		public ScheduleFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = this.a.b(this.a, this.a);
				}
				return this.a;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0003708E File Offset: 0x0003528E
		public OwnerDrawnArea OwnerDrawnArea
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00037096 File Offset: 0x00035296
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x0003709E File Offset: 0x0003529E
		public bool Handled
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x04000299 RID: 665
		private Schedule a;

		// Token: 0x0400029A RID: 666
		private object a;

		// Token: 0x0400029B RID: 667
		private Graphics a;

		// Token: 0x0400029C RID: 668
		private Rectangle a = Rectangle.Empty;

		// Token: 0x0400029D RID: 669
		private Brush a;

		// Token: 0x0400029E RID: 670
		private Brush b;

		// Token: 0x0400029F RID: 671
		private ScheduleFormatStyle a;

		// Token: 0x040002A0 RID: 672
		private OwnerDrawnArea a;

		// Token: 0x040002A1 RID: 673
		private bool a;
	}
}
