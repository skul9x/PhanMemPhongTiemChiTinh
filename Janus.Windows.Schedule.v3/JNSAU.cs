using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000026 RID: 38
	internal class JNSAU
	{
		// Token: 0x06000704 RID: 1796 RVA: 0x0003BE9C File Offset: 0x0003A09C
		private Image a()
		{
			if (this.a.IsRecurring)
			{
				if (this.a.a == RecurrenceState.Exception)
				{
					int recurrenceExceptionImageIndex = this.a.RecurrenceExceptionImageIndex;
					if (recurrenceExceptionImageIndex == -2)
					{
						return JNSW.a(JNSAQ.e());
					}
					if (recurrenceExceptionImageIndex >= 0 && this.a != null && recurrenceExceptionImageIndex < this.a.Images.Count)
					{
						return this.a.Images[recurrenceExceptionImageIndex];
					}
				}
				else
				{
					int recurrenceImageIndex = this.a.RecurrenceImageIndex;
					if (recurrenceImageIndex == -2)
					{
						return JNSW.a(JNSAQ.d());
					}
					if (recurrenceImageIndex >= 0 && this.a != null && recurrenceImageIndex < this.a.Images.Count)
					{
						return this.a.Images[recurrenceImageIndex];
					}
				}
			}
			return null;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0003BF64 File Offset: 0x0003A164
		private Image b()
		{
			if (this.a.Reminder.Enabled)
			{
				if (this.a.RecurrenceState == RecurrenceState.Occurrence && this.a.RecurrencePattern != null && this.a.RecurrencePattern.a() >= this.a.Reminder.GetReminderDateTime())
				{
					return null;
				}
				int reminderImageIndex = this.a.ReminderImageIndex;
				if (reminderImageIndex == -2)
				{
					return JNSW.a(JNSAQ.f());
				}
				if (reminderImageIndex >= 0 && this.a != null && reminderImageIndex < this.a.Images.Count)
				{
					return this.a.Images[reminderImageIndex];
				}
			}
			return null;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0003C018 File Offset: 0x0003A218
		public void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0003C024 File Offset: 0x0003A224
		internal JNSAU(ScheduleAppointment appointment, int rowHeight, int interval, bool allDay, ScheduleView view, DateTime date, Schedule schedule, bool useCompatibleTextRendering)
		{
			this.a = useCompatibleTextRendering;
			this.b = 60 / interval;
			this.a = appointment;
			this.c = rowHeight;
			this.e = allDay;
			this.a = view;
			this.a = date;
			this.a = schedule;
			this.a = schedule.ar();
			this.f = schedule.AllowEdit;
			this.a = schedule.AllowAppointmentDrag;
			this.b();
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0003C138 File Offset: 0x0003A338
		private void a(Graphics A_1, Pen A_2, PointF A_3, int A_4, float A_5, float A_6)
		{
			float x = A_3.X + A_6 * (float)Math.Cos((double)A_4 * 3.141592653589793 / 180.0);
			float y = A_3.Y + A_6 * (float)Math.Sin((double)A_4 * 3.141592653589793 / 180.0);
			PointF pt = new PointF(x, y);
			x = A_3.X + A_5 * (float)Math.Cos((double)A_4 * 3.141592653589793 / 180.0);
			y = A_3.Y + A_5 * (float)Math.Sin((double)A_4 * 3.141592653589793 / 180.0);
			PointF pt2 = new PointF(x, y);
			A_1.DrawLine(A_2, pt, pt2);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0003C208 File Offset: 0x0003A408
		private void a(Graphics A_1, bool A_2, Rectangle A_3, bool A_4)
		{
			float x = (float)A_3.Left;
			Pen a_ = this.a;
			Brush brush = null;
			float num = 14f;
			float y;
			if (A_4)
			{
				y = (float)A_3.Top + (float)((int)((float)A_3.Height - num) / 2);
			}
			else
			{
				y = (float)A_3.Top;
			}
			bool flag = false;
			float num2;
			int num3;
			if (A_2)
			{
				x = (float)A_3.Right - num - 1f;
				num2 = (float)this.a.EndTime.TimeOfDay.TotalHours;
				num3 = this.a.EndTime.TimeOfDay.Minutes;
				if (this.a.EndTime.TimeOfDay.TotalHours >= 12.0)
				{
					a_ = SystemPens.ControlLightLight;
					brush = new SolidBrush(this.a.Color);
					flag = true;
				}
			}
			else
			{
				num2 = (float)this.a.StartTime.TimeOfDay.Hours;
				num3 = this.a.StartTime.TimeOfDay.Minutes;
				if (this.a.StartTime.TimeOfDay.TotalHours >= 12.0)
				{
					a_ = SystemPens.ControlLightLight;
					brush = new SolidBrush(this.a.Color);
					flag = true;
				}
			}
			if (num2 > 12f)
			{
				num2 -= 12f;
			}
			num2 -= 3f;
			num3 -= 15;
			RectangleF rect = new RectangleF(x, y, num, num);
			float num4 = rect.Width / 2f;
			PointF a_2 = new PointF(rect.Left + rect.Width / 2f, rect.Top + rect.Height / 2f);
			if (this.a.ClockStyle == ClockStyle.Flat)
			{
				A_1.DrawEllipse(this.a, rect);
				if (brush != null)
				{
					A_1.FillEllipse(brush, rect);
				}
				for (int i = 0; i <= 360; i += 30)
				{
					this.a(A_1, a_, a_2, i, num4 - 1f, num4);
				}
			}
			else
			{
				a_ = SystemPens.ControlDarkDark;
				Bitmap image;
				if (flag)
				{
					image = JNSW.a(JNSAQ.b());
				}
				else
				{
					image = JNSW.a(JNSAQ.a());
				}
				A_1.DrawImageUnscaled(image, (int)rect.X, (int)rect.Y);
			}
			float num5;
			if (num2 < 0f)
			{
				num5 = 360f + num2 * 30f;
			}
			else
			{
				num5 = num2 * 30f;
			}
			int a_3;
			if (num3 < 0)
			{
				a_3 = 360 + num3 * 6;
			}
			else
			{
				a_3 = num3 * 6;
			}
			this.a(A_1, a_, a_2, (int)num5, 0f, num4 / 2f - 1f);
			this.a(A_1, a_, a_2, a_3, 0f, num4 - 2f);
			if (flag)
			{
				brush.Dispose();
			}
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0003C502 File Offset: 0x0003A702
		public bool a()
		{
			return this.e;
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0003C50A File Offset: 0x0003A70A
		public void a(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0003C51C File Offset: 0x0003A71C
		public ScheduleAppointmentOwner a()
		{
			return this.a;
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0003C524 File Offset: 0x0003A724
		public void a(ScheduleAppointmentOwner A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0003C52D File Offset: 0x0003A72D
		public int a()
		{
			return this.b;
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0003C535 File Offset: 0x0003A735
		public void a(int A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0003C547 File Offset: 0x0003A747
		public void a()
		{
			this.a.Stop();
			this.h();
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0003C55C File Offset: 0x0003A75C
		internal bool a(int A_1, int A_2)
		{
			Size dragSize = SystemInformation.DragSize;
			Rectangle rectangle = new Rectangle(this.a.X - dragSize.Width, this.a.Y - dragSize.Height, dragSize.Width * 2, dragSize.Height * 2);
			return !rectangle.Contains(A_1, A_2);
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0003C5BC File Offset: 0x0003A7BC
		internal AppointmentState a()
		{
			return this.a;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0003C5C4 File Offset: 0x0003A7C4
		internal void a(AppointmentState A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a.Stop();
				if (this.a == ScheduleView.DayView)
				{
					if (this.a == AppointmentState.Focus)
					{
						this.a.Y = this.a.Y - 5;
						this.a.Height = this.a.Height + 10;
						this.b = this.a;
						this.c = new Rectangle(this.a.Left, this.a.Top + 5, 6, this.a.Height - 10);
						this.d = new Rectangle(this.c.Right - 1, this.c.Top, this.a.Right - this.c.Right + 1, this.c.Height);
						if (this.a.C() != null)
						{
							this.a.C().a.Font = this.a;
						}
					}
					else
					{
						this.a.Y = this.a.Y + 5;
						this.a.Height = this.a.Height - 10;
						this.b = Rectangle.Empty;
						this.c = this.a;
						this.c.Width = 6;
						this.d = new Rectangle(this.c.Right - 1, this.c.Top, this.a.Right - this.c.Right + 1, this.c.Height);
						this.c();
					}
				}
				else if (this.a == AppointmentState.Focus)
				{
					if (this.a.C() != null)
					{
						this.a.C().a.Font = this.a;
					}
				}
				else
				{
					this.c();
				}
				this.a.Invalidate(this.a);
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0003C7C3 File Offset: 0x0003A9C3
		private void b()
		{
			this.a = new Timer();
			this.a.Interval = 506;
			this.a.Tick += this.a;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0003C7F7 File Offset: 0x0003A9F7
		public ScheduleView a()
		{
			return this.a;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0003C7FF File Offset: 0x0003A9FF
		public void a(ScheduleView A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0003C814 File Offset: 0x0003AA14
		public void a(DragEventArgs A_1)
		{
			if (this.a.c && this.a.a == DragType.Move)
			{
				if (this.a.b && Control.ModifierKeys == Keys.Control)
				{
					A_1.Effect = DragDropEffects.Copy;
					return;
				}
				A_1.Effect = DragDropEffects.Move;
			}
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0003C863 File Offset: 0x0003AA63
		public AllowAppointmentDrag a()
		{
			return this.a;
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0003C86B File Offset: 0x0003AA6B
		public void a(AllowAppointmentDrag A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0003C874 File Offset: 0x0003AA74
		public bool b()
		{
			return this.f;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0003C87C File Offset: 0x0003AA7C
		public void b(bool A_1)
		{
			this.f = A_1;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x0003C885 File Offset: 0x0003AA85
		public void a(MouseEventArgs A_1)
		{
			if (this.q)
			{
				this.a = Point.Empty;
				if (!this.g)
				{
					this.d();
				}
				else
				{
					this.g = false;
				}
				this.q = false;
			}
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x0003C8B8 File Offset: 0x0003AAB8
		internal void c()
		{
			if (this.a.C() != null && this.a.C().a.Equals(this.a))
			{
				this.a.D();
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0003C8EF File Offset: 0x0003AAEF
		internal void d()
		{
			if (this.f && this.a == AppointmentState.Focus && this.c())
			{
				this.a.Start();
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0003C914 File Offset: 0x0003AB14
		internal void e()
		{
			this.a.d = true;
			this.c = true;
			if (this.a.O)
			{
				this.a.Update();
			}
			if (this.a.View == ScheduleView.DayView && this.e)
			{
				this.a.g.Add(this);
			}
			else
			{
				this.a.f.Add(this);
			}
			this.a.a(this, global::a.a(""));
			this.b = false;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0003C9A4 File Offset: 0x0003ABA4
		private bool c()
		{
			return (this.a.C() == null || this.a.C().a.Equals(this.a)) && !this.a.Enabled && this.d && (this.a.SelectedAppointments == null || this.a.SelectedAppointments.Count <= 1);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0003CA18 File Offset: 0x0003AC18
		internal void f()
		{
			if (this.a.VisualStyle == VisualStyle.Office2007)
			{
				this.b = Rectangle.Empty;
				this.c = Rectangle.Empty;
				this.d = this.a;
			}
			else if (this.a == ScheduleView.DayView)
			{
				if (this.a == AppointmentState.Focus)
				{
					this.a.Height = this.a.Height + 10;
					this.a.Y = this.a.Y - 5;
					this.b = this.a;
					this.c = new Rectangle(this.a.Left, this.a.Top + 5, 6, this.b.Height - 10);
					this.d = new Rectangle(this.c.Right - 1, this.c.Top, this.a.Right - this.c.Right + 1, this.c.Height);
				}
				else
				{
					this.b = Rectangle.Empty;
					this.c = new Rectangle(this.a.Left, this.a.Top, 6, this.a.Height);
					this.d = new Rectangle(this.c.Right - 1, this.c.Top, this.a.Right - this.c.Right + 1, this.c.Height);
				}
			}
			this.a.Invalidate(this.a);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0003CBAE File Offset: 0x0003ADAE
		public ScheduleAppointment a()
		{
			return this.a;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0003CBB6 File Offset: 0x0003ADB6
		public void a(ScheduleAppointment A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0003CBC8 File Offset: 0x0003ADC8
		internal string a()
		{
			return this.a;
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0003CBD0 File Offset: 0x0003ADD0
		internal void a(string A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0003CBE7 File Offset: 0x0003ADE7
		public bool d()
		{
			return this.h;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0003CBEF File Offset: 0x0003ADEF
		public void c(bool A_1)
		{
			if (this.h != A_1)
			{
				this.h = A_1;
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0003CC01 File Offset: 0x0003AE01
		public bool e()
		{
			return this.i;
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0003CC09 File Offset: 0x0003AE09
		public void d(bool A_1)
		{
			this.i = A_1;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0003CC12 File Offset: 0x0003AE12
		public bool f()
		{
			return this.j;
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0003CC1A File Offset: 0x0003AE1A
		public void e(bool A_1)
		{
			this.j = A_1;
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0003CC23 File Offset: 0x0003AE23
		public bool g()
		{
			return this.k;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x0003CC2B File Offset: 0x0003AE2B
		public void f(bool A_1)
		{
			if (this.k != A_1)
			{
				this.k = A_1;
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0003CC3D File Offset: 0x0003AE3D
		public StringAlignment a()
		{
			return this.a;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0003CC45 File Offset: 0x0003AE45
		public void a(StringAlignment A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0003CC58 File Offset: 0x0003AE58
		public ScheduleFormatStyle a()
		{
			if (this.a == null)
			{
				ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.a.AppointmentsFormatStyle);
				this.a = scheduleFormatStyle;
				ScheduleFormatStyle scheduleFormatStyle2 = new ScheduleFormatStyle(this.a);
				foreach (object obj in this.a.FormatConditions)
				{
					ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)obj;
					if (scheduleFormatCondition.Enabled && scheduleFormatCondition.a(this.a))
					{
						if (scheduleFormatCondition.AllowMerge)
						{
							scheduleFormatStyle2 = scheduleFormatStyle2.a(scheduleFormatCondition.FormatStyle);
						}
						else
						{
							scheduleFormatStyle2 = this.a.a(scheduleFormatCondition.FormatStyle);
						}
					}
				}
				this.a = scheduleFormatStyle2;
				if (!this.a.FormatStyle.b())
				{
					this.a = this.a.a(this.a.FormatStyle);
				}
				this.b = this.a.ForeColor;
				this.a = this.a.BackColor;
				if (this.a == AppointmentState.Focus && (this.a != ScheduleView.DayView || this.e) && this.a.VisualStyle != VisualStyle.Office2007)
				{
					if (this.a.ContainsFocus)
					{
						this.a = this.a.a(this.a.SelectedFormatStyle);
					}
					else
					{
						this.a = this.a.a(this.a.SelectedInactiveFormatStyle);
					}
				}
			}
			return this.a;
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0003CDEC File Offset: 0x0003AFEC
		private void a(Graphics A_1, Rectangle A_2)
		{
			Region region = null;
			JNSA jnsa = new JNSA(!this.a);
			jnsa.b(StringAlignment.Center);
			jnsa.a(false);
			int num = JNSW.a(this.a, this.a.ImageIndex1, this.a.ImageKey1);
			int num2 = JNSW.a(this.a, this.a.ImageIndex2, this.a.ImageKey2);
			int num3 = JNSW.a(this.a, this.a.ImageIndex3, this.a.ImageKey3);
			int num4 = JNSW.a(this.a, this.a.ImageIndex4, this.a.ImageKey4);
			foreach (object obj in this.a.FormatConditions)
			{
				ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)obj;
				if (scheduleFormatCondition.Enabled && scheduleFormatCondition.a(this.a))
				{
					int num5 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex1, scheduleFormatCondition.ImageKey1);
					int num6 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex2, scheduleFormatCondition.ImageKey2);
					int num7 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex3, scheduleFormatCondition.ImageKey3);
					int num8 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex4, scheduleFormatCondition.ImageKey4);
					if (scheduleFormatCondition.AllowMerge)
					{
						if (num5 != -1)
						{
							num = num5;
						}
						if (num6 != -1)
						{
							num2 = num6;
						}
						if (num7 != -1)
						{
							num3 = num7;
						}
						if (num8 != -1)
						{
							num4 = num8;
						}
					}
					else
					{
						if (num5 != -1)
						{
							num = num5;
						}
						else
						{
							num = JNSW.a(this.a, this.a.ImageIndex1, this.a.ImageKey1);
						}
						if (num6 != -1)
						{
							num2 = num6;
						}
						else
						{
							num2 = JNSW.a(this.a, this.a.ImageIndex2, this.a.ImageKey2);
						}
						if (num7 != -1)
						{
							num3 = num7;
						}
						else
						{
							num3 = JNSW.a(this.a, this.a.ImageIndex3, this.a.ImageKey3);
						}
						if (num8 != -1)
						{
							num4 = num8;
						}
						else
						{
							num4 = JNSW.a(this.a, this.a.ImageIndex4, this.a.ImageKey4);
						}
					}
				}
			}
			if (this.m || this.l)
			{
				if (this.a.ClockStyle != ClockStyle.None)
				{
					this.e = Rectangle.Empty;
					if (this.l)
					{
						if (this.h)
						{
							this.a(A_1, false, A_2, true);
							A_2.X += 15;
							A_2.Width -= 15;
						}
						if (this.k)
						{
							this.a(A_1, true, A_2, true);
							A_2.Width -= 15;
						}
					}
					else
					{
						this.e = this.a(A_1, this.a, true);
						if (this.e != Rectangle.Empty)
						{
							int right = A_2.Right;
							A_2.X = this.e.Right + 2;
							A_2.Width = right - A_2.X;
						}
						jnsa.a(StringAlignment.Near);
					}
				}
			}
			else
			{
				A_2 = this.a(A_1, A_2);
				this.e = this.a;
				this.e.Width = A_2.Left;
				jnsa.a(StringAlignment.Near);
			}
			Region clip = A_1.Clip;
			jnsa.a(StringAlignment.Near);
			if (this.a.Duration.TotalDays >= 1.0)
			{
				jnsa.a(this.a.AllDayEventsAlignment);
			}
			if (this.a(num, num2, num3, num4))
			{
				this.f = A_2.Left;
				int left = A_2.Left;
				region = new Region(A_2);
				A_1.Clip = region;
				this.a(A_1, A_2.Width, A_2.Left, A_2.Top, A_2.Height, this.a, num, num2, num3, num4, true);
				A_2.X = this.f;
				A_2.Width -= A_2.X - left;
				if (this.a.AllDayEventsAlignment == StringAlignment.Far)
				{
					A_2.Width = this.g;
				}
				jnsa.a(StringAlignment.Near);
			}
			string text = global::a.a("");
			if (this.a().Prefix != global::a.a(""))
			{
				text = this.a().Prefix + global::a.a("ᒉ") + this.a().Text;
			}
			else if (this.a.AppointmentsPrefix != global::a.a(""))
			{
				text = this.a.AppointmentsPrefix + global::a.a("ᒉ") + this.a().Text;
			}
			else
			{
				text = this.a().Text;
			}
			if (this.a.Description != global::a.a(""))
			{
				this.n = true;
			}
			else
			{
				int width = jnsa.a(A_1, text, this.a().a(this.a), 0).ToSize().Width;
				if (width > A_2.Width)
				{
					this.n = true;
				}
				else
				{
					this.n = false;
				}
			}
			if (text.Length > 0 && A_2.Width > 0)
			{
				jnsa.b(StringAlignment.Center);
				jnsa.a(StringTrimming.EllipsisCharacter);
				jnsa.a(A_1, text, A_2, this.a().a(this.a), this.a().a(this.a.r()));
			}
			jnsa.c();
			if (region != null)
			{
				region.Dispose();
				region = null;
				A_1.Clip = clip;
			}
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0003D400 File Offset: 0x0003B600
		private void a(Graphics A_1, bool A_2)
		{
			Rectangle a_ = this.a;
			if (this.l || this.a == AppointmentState.Focus)
			{
				if (this.d())
				{
					a_.X++;
					a_.Width--;
				}
				if (this.k)
				{
					a_.Width--;
				}
				a_.Y++;
				a_.Height -= 2;
			}
			Brush brush = this.a().a(this.a);
			if (brush != null)
			{
				A_1.FillRectangle(brush, this.a);
			}
			if (A_2)
			{
				this.a(A_1, a_);
			}
			if (this.l || this.a == AppointmentState.Focus)
			{
				this.b(A_1);
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0003D4C4 File Offset: 0x0003B6C4
		private void b(Graphics A_1, bool A_2)
		{
			Rectangle rectangle = this.a;
			Color a_ = Color.Empty;
			foreach (object obj in this.a.FormatConditions)
			{
				ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)obj;
				if (!scheduleFormatCondition.BorderColor.IsEmpty && scheduleFormatCondition.Enabled && scheduleFormatCondition.a(this.a))
				{
					a_ = scheduleFormatCondition.BorderColor;
				}
			}
			if (a_.IsEmpty && !this.a.BorderColor.IsEmpty && this.a.BorderColor != Color.Blue)
			{
				a_ = this.a.BorderColor;
			}
			this.a.aM().a(A_1, this, this.a(), a_, this.a.Selected, !this.a.c, this.a.Duration, this.a.MinuteInterval);
			if (A_2)
			{
				rectangle.Inflate(-2, -2);
				if (this.b)
				{
					JNSA jnsa = new JNSA(!this.a);
					jnsa.a(StringAlignment.Center);
					jnsa.b(StringAlignment.Center);
					jnsa.a(StringTrimming.EllipsisCharacter);
					using (Brush brush = new SolidBrush(this.a.aM().v))
					{
						jnsa.a(A_1, this.a.NewAppointmentText, rectangle, this.a().a(this.a), brush);
						goto IL_1B7;
					}
				}
				if (this.a != ScheduleView.DayView || this.e || this.b)
				{
					this.b(A_1, rectangle);
				}
				else
				{
					this.a(A_1);
				}
			}
			IL_1B7:
			if (this.a == ScheduleView.DayView && !this.e && !this.b)
			{
				new Rectangle(this.a.Left + 5, this.a.Y, this.a.Width, this.a.Height);
				this.a.aM().c(A_1, this.a);
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0003D708 File Offset: 0x0003B908
		private void b(Graphics A_1, Rectangle A_2)
		{
			Region region = null;
			JNSA jnsa = new JNSA(!this.a);
			jnsa.b(StringAlignment.Center);
			jnsa.a(false);
			int num = JNSW.a(this.a, this.a.ImageIndex1, this.a.ImageKey1);
			int num2 = JNSW.a(this.a, this.a.ImageIndex2, this.a.ImageKey2);
			int num3 = JNSW.a(this.a, this.a.ImageIndex3, this.a.ImageKey3);
			int num4 = JNSW.a(this.a, this.a.ImageIndex4, this.a.ImageKey4);
			foreach (object obj in this.a.FormatConditions)
			{
				ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)obj;
				if (scheduleFormatCondition.Enabled && scheduleFormatCondition.a(this.a))
				{
					int num5 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex1, scheduleFormatCondition.ImageKey1);
					int num6 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex2, scheduleFormatCondition.ImageKey2);
					int num7 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex3, scheduleFormatCondition.ImageKey3);
					int num8 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex4, scheduleFormatCondition.ImageKey4);
					if (scheduleFormatCondition.AllowMerge)
					{
						if (num5 != -1)
						{
							num = num5;
						}
						if (num6 != -1)
						{
							num2 = num6;
						}
						if (num7 != -1)
						{
							num3 = num7;
						}
						if (num8 != -1)
						{
							num4 = num8;
						}
					}
					else
					{
						if (num5 != -1)
						{
							num = num5;
						}
						else
						{
							num = JNSW.a(this.a, this.a.ImageIndex1, this.a.ImageKey1);
						}
						if (num6 != -1)
						{
							num2 = num6;
						}
						else
						{
							num2 = JNSW.a(this.a, this.a.ImageIndex2, this.a.ImageKey2);
						}
						if (num7 != -1)
						{
							num3 = num7;
						}
						else
						{
							num3 = JNSW.a(this.a, this.a.ImageIndex3, this.a.ImageKey3);
						}
						if (num8 != -1)
						{
							num4 = num8;
						}
						else
						{
							num4 = JNSW.a(this.a, this.a.ImageIndex4, this.a.ImageKey4);
						}
					}
				}
			}
			if (this.a.ClockStyle != ClockStyle.None)
			{
				A_2 = this.b(A_1, A_2);
				this.e = this.a;
				this.e.Width = A_2.Left;
				jnsa.a(StringAlignment.Near);
			}
			Region clip = A_1.Clip;
			jnsa.a(StringAlignment.Near);
			if (this.a.Duration.TotalDays >= 1.0)
			{
				jnsa.a(this.a.AllDayEventsAlignment);
			}
			if (this.a(num, num2, num3, num4))
			{
				this.f = A_2.Left;
				int left = A_2.Left;
				region = new Region(A_2);
				A_1.Clip = region;
				this.a(A_1, A_2.Width, A_2.Left, A_2.Top, A_2.Height, this.a, num, num2, num3, num4, true);
				A_2.X = this.f;
				A_2.Width -= A_2.X - left;
				if (this.a.AllDayEventsAlignment == StringAlignment.Far)
				{
					A_2.Width = this.g;
				}
				jnsa.a(StringAlignment.Near);
			}
			string text = global::a.a("");
			if (this.a().Prefix != global::a.a(""))
			{
				text = this.a().Prefix + global::a.a("ᒉ") + this.a().Text;
			}
			else if (this.a.AppointmentsPrefix != global::a.a(""))
			{
				text = this.a.AppointmentsPrefix + global::a.a("ᒉ") + this.a().Text;
			}
			else
			{
				text = this.a().Text;
			}
			if (this.a.Description != global::a.a(""))
			{
				this.n = true;
			}
			else
			{
				int width = jnsa.a(A_1, text, this.a().a(this.a), 0).ToSize().Width;
				if (width > A_2.Width)
				{
					this.n = true;
				}
				else
				{
					this.n = false;
				}
			}
			if (text.Length > 0 && A_2.Width > 0)
			{
				jnsa.a(StringTrimming.EllipsisCharacter);
				jnsa.a(A_1, text, A_2, this.a().a(this.a), this.a().a(this.a.r()));
			}
			jnsa.c();
			if (region != null)
			{
				region.Dispose();
				region = null;
				A_1.Clip = clip;
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0003DC34 File Offset: 0x0003BE34
		private void a(Graphics A_1)
		{
			int num = JNSW.a(this.a, this.a.ImageIndex1, this.a.ImageKey1);
			int num2 = JNSW.a(this.a, this.a.ImageIndex2, this.a.ImageKey2);
			int num3 = JNSW.a(this.a, this.a.ImageIndex3, this.a.ImageKey3);
			int num4 = JNSW.a(this.a, this.a.ImageIndex4, this.a.ImageKey4);
			Color left = Color.Empty;
			foreach (object obj in this.a.FormatConditions)
			{
				ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)obj;
				if (scheduleFormatCondition.Enabled && scheduleFormatCondition.a(this.a))
				{
					int num5 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex1, scheduleFormatCondition.ImageKey1);
					int num6 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex2, scheduleFormatCondition.ImageKey2);
					int num7 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex3, scheduleFormatCondition.ImageKey3);
					int num8 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex4, scheduleFormatCondition.ImageKey4);
					if (scheduleFormatCondition.AllowMerge)
					{
						if (num5 != -1)
						{
							num = num5;
						}
						if (num6 != -1)
						{
							num2 = num6;
						}
						if (num7 != -1)
						{
							num3 = num7;
						}
						if (num8 != -1)
						{
							num4 = num8;
						}
					}
					else
					{
						if (num5 != -1)
						{
							num = num5;
						}
						else
						{
							num = JNSW.a(this.a, this.a.ImageIndex1, this.a.ImageKey1);
						}
						if (num6 != -1)
						{
							num2 = num6;
						}
						else
						{
							num2 = JNSW.a(this.a, this.a.ImageIndex2, this.a.ImageKey2);
						}
						if (num7 != -1)
						{
							num3 = num7;
						}
						else
						{
							num3 = JNSW.a(this.a, this.a.ImageIndex3, this.a.ImageKey3);
						}
						if (num8 != -1)
						{
							num4 = num8;
						}
						else
						{
							num4 = JNSW.a(this.a, this.a.ImageIndex4, this.a.ImageKey4);
						}
					}
					if (!scheduleFormatCondition.BorderColor.IsEmpty)
					{
						left = scheduleFormatCondition.BorderColor;
					}
				}
			}
			Region region = null;
			Region clip = A_1.Clip;
			Rectangle rect = this.a;
			rect = this.d;
			rect.Inflate(-2, -2);
			if (left.IsEmpty && !this.a.BorderColor.IsEmpty && this.a.BorderColor != Color.Blue)
			{
				left = this.a.BorderColor;
			}
			if (this.a.a.TotalMinutes < (double)this.a.MinuteInterval)
			{
				rect.X += 5;
				rect.Width -= 5;
			}
			else if (!left.IsEmpty && left != Color.Blue)
			{
				rect.X += 5;
				rect.Width -= 5;
			}
			this.f = rect.X;
			if (this.a(num, num2, num3, num4))
			{
				region = new Region(rect);
				A_1.Clip = region;
				this.a(A_1, rect.Width, rect.Left, rect.Top, rect.Height, this.a, num, num2, num3, num4, true);
			}
			if (this.a == AppointmentState.Normal || !this.a.U)
			{
				Font font = this.a().a(this.a);
				if (this.c - 4 > font.Height)
				{
					rect.Inflate(0, -2);
				}
				Rectangle a_ = new Rectangle(this.f, rect.Top, rect.Right - this.f, rect.Height);
				if (!this.o)
				{
					this.a = this.a.f;
				}
				string a_2 = global::a.a("");
				if (this.a().Prefix != global::a.a(""))
				{
					a_2 = this.a().Prefix + global::a.a("ᒉ") + this.a().Text;
				}
				else if (this.a.AppointmentsPrefix != global::a.a(""))
				{
					a_2 = this.a.AppointmentsPrefix + global::a.a("ᒉ") + this.a().Text;
				}
				else
				{
					a_2 = this.a().Text;
				}
				this.a(A_1, a_2, a_, this.a().a(this.a), this.a().a(this.a.r()), this.h());
			}
			if (region != null)
			{
				region.Dispose();
				A_1.Clip = clip;
			}
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0003E168 File Offset: 0x0003C368
		internal void a(Graphics A_1, Rectangle A_2, Color A_3, bool A_4, Pen A_5)
		{
			RectangleF rect = Rectangle.Empty;
			try
			{
				this.c = A_2;
				this.c.Width = 6;
				if (this.a == AppointmentState.Focus)
				{
					this.c.Y = this.c.Y + 5;
					this.c.Height = this.c.Height - 10;
				}
				int num = (int)this.a.a(this.a).TotalMinutes;
				int num2 = (int)this.a.b(this.a).TotalMinutes;
				A_1.FillRectangle(this.a(), this.c);
				int num3 = (int)(this.b.TotalMinutes - this.a.TotalMinutes);
				int num4 = (int)((double)num - this.a.TotalMinutes);
				float num5 = (float)this.c.Height / (float)num3;
				float num6 = (float)num4 * num5 + (float)this.c.Top;
				float num7 = num5 * (float)num2;
				if (num7 + num6 > (float)this.c.Bottom)
				{
					num7 = (float)this.c.Bottom - num6;
				}
				rect = new RectangleF((float)this.c.Left, num6, (float)this.c.Width, num7);
				if (A_4)
				{
					Brush brush = this.a(A_3);
					if (brush != null)
					{
						A_1.FillRectangle(brush, rect);
					}
				}
				if (this.p)
				{
					A_1.DrawRectangle(A_5, this.c.Left, this.c.Top, this.c.Width - 1, this.c.Height - 1);
				}
				else
				{
					A_1.DrawRectangle(A_5, this.c.Left, this.c.Top, this.c.Width - 1, A_2.Height - 1);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0003E35C File Offset: 0x0003C55C
		public TimeSpan a()
		{
			return this.a;
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x0003E364 File Offset: 0x0003C564
		public void a(TimeSpan A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0003E36D File Offset: 0x0003C56D
		public TimeSpan b()
		{
			return this.b;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0003E375 File Offset: 0x0003C575
		public void b(TimeSpan A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0003E380 File Offset: 0x0003C580
		internal bool a(int A_1, int A_2, int A_3, int A_4)
		{
			if (this.a.U && this.a.C() != null && this.a.C().a.Equals(this.a))
			{
				return false;
			}
			if (this.a != null)
			{
				if (A_1 != -1)
				{
					return true;
				}
				if (A_2 != -1)
				{
					return true;
				}
				if (A_3 != -1)
				{
					return true;
				}
				if (A_4 != -1)
				{
					return true;
				}
			}
			return this.b() != null || this.a() != null;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0003E3FC File Offset: 0x0003C5FC
		private bool h()
		{
			if (this.a.ShowTimeHintOnAppointments == TimeHintOnAppointments.Never)
			{
				return false;
			}
			if (this.a.ShowTimeHintOnAppointments == TimeHintOnAppointments.Always)
			{
				return true;
			}
			if (this.a != this.a.StartTime.TimeOfDay)
			{
				return true;
			}
			TimeSpan t = this.a.f;
			t = t.Add(new TimeSpan(0, this.a.o().g() * this.a.MinuteInterval, 0));
			return this.b > t;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0003E494 File Offset: 0x0003C694
		internal void a(Graphics A_1, string A_2, Rectangle A_3, Font A_4, Color A_5, bool A_6)
		{
			if (A_3.Width <= 0 || A_3.Height <= 0 || A_5.IsEmpty)
			{
				this.n = true;
				return;
			}
			JNSA jnsa = new JNSA(!this.a);
			jnsa.b(StringAlignment.Near);
			jnsa.a(StringAlignment.Near);
			jnsa.a(true);
			string text = A_2;
			if (A_6)
			{
				if (this.a.TimeFormat == TimeFormat.TwelveHours)
				{
					text = this.a.StartTime.ToShortTimeString() + global::a.a("ᒖ") + this.a.EndTime.ToShortTimeString();
				}
				else
				{
					text = this.a.StartTime.ToString(global::a.a("ᒎᒱᒣᓖᓖ")) + global::a.a("ᒖ") + this.a.EndTime.ToString(global::a.a("ᒎᒱᒣᓖᓖ"));
				}
				text = text.Trim();
				if (jnsa.a(A_1, text, A_4, 0).Width > (float)A_3.Width)
				{
					jnsa.a(true);
					int height = A_3.Height;
					A_3.Height = this.c;
					jnsa.a(A_1, text, A_3, A_4, A_5);
					A_3.Y += this.c;
					A_3.Height = height - this.c;
					jnsa.a(false);
					text = A_2;
				}
				else
				{
					text = text + global::a.a("ᒉ") + A_2;
				}
			}
			if (this.a.Description != global::a.a(""))
			{
				text = text + global::a.a("ᑳ") + this.a.Description;
			}
			else
			{
				jnsa.a(StringTrimming.EllipsisCharacter);
			}
			this.b = text;
			jnsa.a(A_1, text, A_3, A_4, A_5);
			if (this.a.Description != global::a.a(""))
			{
				this.n = true;
			}
			else
			{
				Size size = jnsa.a(A_1, text, A_4, A_3.Width + 1).ToSize();
				if (size.Width > A_3.Width || size.Height > A_3.Height)
				{
					this.n = true;
				}
				else
				{
					this.n = false;
				}
			}
			jnsa.c();
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0003E6E4 File Offset: 0x0003C8E4
		internal void a(Graphics A_1, int A_2, int A_3, int A_4, int A_5, ScheduleAppointment A_6, int A_7, int A_8, int A_9, int A_10, bool A_11)
		{
			try
			{
				int num;
				if (this.a != null)
				{
					num = this.a.ImageSize.Height;
					this.h = this.a.ImageSize.Width;
				}
				else
				{
					A_7 = -1;
					A_8 = -1;
					A_9 = -1;
					A_10 = -1;
					num = 16;
					this.h = 16;
				}
				int num2 = A_4;
				int num3 = 1;
				this.e = A_3 + 3;
				int num4 = 0;
				if (this.a == ScheduleView.DayView)
				{
					int num5 = A_5 / (num + 3);
					this.e = A_3 + 3;
					Image image = this.b();
					if (image != null)
					{
						A_1.DrawImageUnscaled(image, this.e, num2);
						num4++;
						if (num5 > num3)
						{
							num2 += num + 3;
							num3++;
						}
						else
						{
							num2 = A_4;
							this.e += this.h + 3;
							num3 = 1;
							num4 = 0;
						}
					}
					image = this.a();
					if (image != null)
					{
						A_1.DrawImageUnscaled(image, this.e, num2);
						num4++;
						if (num5 > num3)
						{
							num2 += num + 3;
							num3++;
						}
						else
						{
							num2 = A_4;
							this.e += this.h + 3;
							num3 = 1;
							num4 = 0;
						}
					}
					if (A_7 >= 0 && A_7 < this.a.Images.Count)
					{
						if (A_11)
						{
							this.a.Draw(A_1, this.e, num2, A_7);
						}
						else
						{
							A_1.DrawImageUnscaled(this.a.Images[A_7], this.e, num2);
						}
						num4++;
						if (num5 > num3)
						{
							num2 += num + 3;
							num3++;
						}
						else
						{
							num2 = A_4;
							this.e += this.h + 3;
							num3 = 1;
							num4 = 0;
						}
					}
					if (A_8 >= 0 && A_8 < this.a.Images.Count)
					{
						if (A_11)
						{
							this.a.Draw(A_1, this.e, num2, A_8);
						}
						else
						{
							A_1.DrawImageUnscaled(this.a.Images[A_8], this.e, num2);
						}
						num4++;
						if (num5 > num3)
						{
							num2 += num + 3;
							num3++;
						}
						else
						{
							num2 = A_4;
							this.e += this.h + 3;
							num3 = 1;
							num4 = 0;
						}
					}
					if (A_9 >= 0 && A_9 < this.a.Images.Count)
					{
						if (A_11)
						{
							this.a.Draw(A_1, this.e, num2, A_9);
						}
						else
						{
							A_1.DrawImageUnscaled(this.a.Images[A_9], this.e, num2);
						}
						num4++;
						if (num5 > num3)
						{
							num2 += num + 3;
							num3++;
						}
						else
						{
							num2 = A_4;
							this.e += this.h + 3;
							num3 = 1;
							num4 = 0;
						}
					}
					if (A_10 >= 0 && A_10 < this.a.Images.Count)
					{
						num4++;
						if (A_11)
						{
							this.a.Draw(A_1, this.e, num2, A_10);
						}
						else
						{
							A_1.DrawImageUnscaled(this.a.Images[A_10], this.e, num2);
						}
						if (num5 > num3)
						{
							num2 += num + 3;
							num3++;
						}
						else
						{
							this.e += this.h + 3;
							num4 = 0;
						}
					}
				}
				else
				{
					JNSA jnsa = new JNSA(!this.a);
					int num6 = (int)jnsa.a(A_1, A_6.Text, this.a, 0).Width;
					jnsa.c();
					if (A_5 > num)
					{
						num2 += (A_5 - num) / 2;
					}
					Image image2 = this.b();
					Image image3 = this.a();
					if (image2 != null)
					{
						num4++;
					}
					if (image3 != null)
					{
						num4++;
					}
					if (A_7 != -1)
					{
						num4++;
					}
					if (A_8 != -1)
					{
						num4++;
					}
					if (A_9 != -1)
					{
						num4++;
					}
					if (A_10 != -1)
					{
						num4++;
					}
					int num7 = num4 * this.h + num4 * 3;
					switch (this.a.AllDayEventsAlignment)
					{
					case StringAlignment.Near:
						this.e = A_3 + 3;
						break;
					case StringAlignment.Center:
						if (this.l)
						{
							this.e = (A_2 - num7 - num6) / 2;
						}
						else
						{
							this.e = 3;
						}
						if (this.e < 0)
						{
							this.e = A_3 + 3;
						}
						else
						{
							this.e += A_3;
						}
						break;
					case StringAlignment.Far:
						this.e = A_3 + A_2 - num7;
						if (this.e < 0)
						{
							this.e = A_3 + 3;
						}
						break;
					}
					if (image2 != null)
					{
						A_1.DrawImageUnscaled(image2, this.e, num2);
						this.e += this.h + 3;
					}
					if (image3 != null)
					{
						A_1.DrawImageUnscaled(image3, this.e, num2);
						this.e += this.h + 3;
					}
					if (A_7 >= 0 && A_7 < this.a.Images.Count)
					{
						if (A_11)
						{
							RectangleF clipBounds = A_1.ClipBounds;
							if (clipBounds.X <= (float)this.e && clipBounds.Right >= (float)(this.e + this.a.ImageSize.Width))
							{
								this.a.Draw(A_1, this.e, num2, A_7);
							}
							else
							{
								A_1.DrawImageUnscaled(this.a.Images[A_7], this.e, num2);
							}
						}
						else
						{
							A_1.DrawImageUnscaled(this.a.Images[A_7], this.e, num2);
						}
						this.e += this.h + 3;
					}
					if (A_8 >= 0 && A_8 < this.a.Images.Count)
					{
						if (A_11)
						{
							RectangleF clipBounds2 = A_1.ClipBounds;
							if (clipBounds2.X <= (float)this.e && clipBounds2.Right >= (float)(this.e + this.a.ImageSize.Width))
							{
								this.a.Draw(A_1, this.e, num2, A_8);
							}
							else
							{
								A_1.DrawImageUnscaled(this.a.Images[A_8], this.e, num2);
							}
						}
						else
						{
							A_1.DrawImageUnscaled(this.a.Images[A_8], this.e, num2);
						}
						this.e += this.h + 3;
					}
					if (A_9 >= 0 && A_9 < this.a.Images.Count)
					{
						if (A_11)
						{
							RectangleF clipBounds3 = A_1.ClipBounds;
							if (clipBounds3.X <= (float)this.e && clipBounds3.Right >= (float)(this.e + this.a.ImageSize.Width))
							{
								this.a.Draw(A_1, this.e, num2, A_9);
							}
							else
							{
								A_1.DrawImageUnscaled(this.a.Images[A_9], this.e, num2);
							}
						}
						else
						{
							A_1.DrawImageUnscaled(this.a.Images[A_9], this.e, num2);
						}
						this.e += this.h + 3;
					}
					if (A_10 >= 0 && A_10 < this.a.Images.Count)
					{
						if (A_11)
						{
							RectangleF clipBounds4 = A_1.ClipBounds;
							if (clipBounds4.X <= (float)this.e && clipBounds4.Right >= (float)(this.e + this.a.ImageSize.Width))
							{
								this.a.Draw(A_1, this.e, num2, A_10);
							}
							else
							{
								A_1.DrawImageUnscaled(this.a.Images[A_10], this.e, num2);
							}
						}
						else
						{
							A_1.DrawImageUnscaled(this.a.Images[A_10], this.e, num2);
						}
						this.e += this.h + 3;
					}
				}
				if (this.a == ScheduleView.DayView)
				{
					if (num4 > 0 && num4 < num3)
					{
						this.f = this.e + this.h + 3;
					}
					else
					{
						this.f = this.e;
					}
				}
				else if (this.a.AllDayEventsAlignment != StringAlignment.Far)
				{
					this.f = this.e;
				}
				else
				{
					this.g = A_2 - this.h - 3;
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0003EF78 File Offset: 0x0003D178
		public void a(EventArgs A_1)
		{
			this.a.Stop();
			this.a.z(this.a);
			this.g = true;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0003EFA0 File Offset: 0x0003D1A0
		private void c(Graphics A_1, Rectangle A_2)
		{
			A_2.Width -= 4;
			Color color = Color.FromArgb(0, 0, 0, 0);
			Color black = Color.Black;
			Color color2 = Color.FromArgb(60, black);
			JNSW.a(A_1, new Point(A_2.Right - 1, A_2.Bottom), 40, -8, Color.Black, 80);
			JNSW.a(A_1, new Point(A_2.Right - 1, A_2.Top), 20, 8, Color.Black, 80);
			Rectangle rect = new Rectangle(A_2.X + 1, A_2.Bottom - 1, A_2.Width - 2, 6);
			Rectangle rect2 = new Rectangle(A_2.Right - 1, A_2.Y + 5, 6, A_2.Height - 5);
			if (rect.Width > 0 && rect.Height > 0)
			{
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color2, color, 90f);
				A_1.FillRectangle(linearGradientBrush, rect);
				linearGradientBrush.Dispose();
			}
			if (rect2.Width > 0 && rect2.Height > 0)
			{
				LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect2, color2, color, 0f);
				rect2.Width--;
				A_1.FillRectangle(linearGradientBrush2, rect2);
				rect2.Width++;
				linearGradientBrush2.Dispose();
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0003F0F4 File Offset: 0x0003D2F4
		private void c(Graphics A_1, bool A_2)
		{
			int a_ = JNSW.a(this.a, this.a.ImageIndex1, this.a.ImageKey1);
			int a_2 = JNSW.a(this.a, this.a.ImageIndex2, this.a.ImageKey2);
			int a_3 = JNSW.a(this.a, this.a.ImageIndex3, this.a.ImageKey3);
			int a_4 = JNSW.a(this.a, this.a.ImageIndex4, this.a.ImageKey4);
			Color borderColor = this.a.BorderColor;
			foreach (object obj in this.a.FormatConditions)
			{
				ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)obj;
				if (scheduleFormatCondition.Enabled && scheduleFormatCondition.a(this.a))
				{
					int num = JNSW.a(this.a, scheduleFormatCondition.ImageIndex1, scheduleFormatCondition.ImageKey1);
					int num2 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex2, scheduleFormatCondition.ImageKey2);
					int num3 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex3, scheduleFormatCondition.ImageKey3);
					int num4 = JNSW.a(this.a, scheduleFormatCondition.ImageIndex4, scheduleFormatCondition.ImageKey4);
					if (scheduleFormatCondition.AllowMerge)
					{
						if (num != -1)
						{
							a_ = num;
						}
						if (num2 != -1)
						{
							a_2 = num2;
						}
						if (num3 != -1)
						{
							a_3 = num3;
						}
						if (num4 != -1)
						{
							a_4 = num4;
						}
					}
					else
					{
						if (num != -1)
						{
							a_ = num;
						}
						else
						{
							a_ = JNSW.a(this.a, this.a.ImageIndex1, this.a.ImageKey1);
						}
						if (num2 != -1)
						{
							a_2 = num2;
						}
						else
						{
							a_2 = JNSW.a(this.a, this.a.ImageIndex2, this.a.ImageKey2);
						}
						if (num3 != -1)
						{
							a_3 = num3;
						}
						else
						{
							a_3 = JNSW.a(this.a, this.a.ImageIndex3, this.a.ImageKey3);
						}
						if (num4 != -1)
						{
							a_4 = num4;
						}
						else
						{
							a_4 = JNSW.a(this.a, this.a.ImageIndex4, this.a.ImageKey4);
						}
					}
					if (!scheduleFormatCondition.BorderColor.IsEmpty)
					{
						borderColor = scheduleFormatCondition.BorderColor;
					}
				}
			}
			this.f = this.a.Left + 6;
			Rectangle rectangle;
			Brush brush;
			if (this.b != Rectangle.Empty)
			{
				A_1.DrawRectangle(this.a, this.b.Left, this.b.Top, this.b.Width - 1, this.b.Height - 1);
				rectangle = this.b;
				rectangle.Inflate(-1, -1);
				brush = this.a(borderColor);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
				}
			}
			else if (JNSW.a(this.a.a(ScheduleArea.AppointmetsBorder)))
			{
				Rectangle a_5 = new Rectangle(this.a.Left + 5, this.a.Y, this.a.Width, this.a.Height);
				this.c(A_1, a_5);
			}
			if (this.d == Rectangle.Empty)
			{
				this.d = new Rectangle(this.a.Left + 5, this.a.Top, this.a.Width - 5, this.a.Height);
			}
			A_1.DrawRectangle(this.a, this.d.Left, this.d.Top, this.d.Width - 1, this.d.Height - 1);
			rectangle = this.d;
			rectangle.Inflate(-1, -1);
			brush = this.a().a(rectangle);
			if (brush != null)
			{
				A_1.FillRectangle(brush, rectangle);
			}
			this.a(A_1, this.a, borderColor, true, this.a);
			if (A_2)
			{
				this.a(A_1, a_, a_2, a_3, a_4, rectangle);
			}
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0003F53C File Offset: 0x0003D73C
		private void a(Graphics A_1, int A_2, int A_3, int A_4, int A_5, Rectangle A_6)
		{
			Region region = null;
			Region clip = A_1.Clip;
			if (this.a(A_2, A_3, A_4, A_5))
			{
				region = new Region(A_6);
				A_1.Clip = region;
				this.a(A_1, A_6.Width, A_6.Left, A_6.Top, A_6.Height, this.a, A_2, A_3, A_4, A_5, true);
			}
			if (this.a == AppointmentState.Normal || !this.a.U)
			{
				Rectangle a_ = new Rectangle(this.f, A_6.Top, A_6.Right - this.f, A_6.Height);
				if (!this.o)
				{
					this.a = this.a.f;
				}
				string a_2 = global::a.a("");
				if (this.a().Prefix != global::a.a(""))
				{
					a_2 = this.a().Prefix + global::a.a("ᒉ") + this.a().Text;
				}
				else if (this.a.AppointmentsPrefix != global::a.a(""))
				{
					a_2 = this.a.AppointmentsPrefix + global::a.a("ᒉ") + this.a().Text;
				}
				else
				{
					a_2 = this.a().Text;
				}
				this.a(A_1, a_2, a_, this.a().a(this.a), this.a().a(this.a.r()), this.h());
			}
			if (region != null)
			{
				region.Dispose();
				A_1.Clip = clip;
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0003F6E4 File Offset: 0x0003D8E4
		public Brush a(Color A_1)
		{
			if (this.a == null)
			{
				this.a = new ScheduleFormatStyle(this.a.SelectedFormatStyle)
				{
					BackColor = A_1,
					BackgroundGradientMode = BackgroundGradientMode.Solid
				}.a(Rectangle.Empty);
			}
			return this.a;
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0003F730 File Offset: 0x0003D930
		public Brush a()
		{
			if (this.b == null)
			{
				this.b = new ScheduleFormatStyle(this.a.SelectedFormatStyle)
				{
					BackColor = this.a.s(),
					BackgroundGradientMode = BackgroundGradientMode.Solid
				}.a(Rectangle.Empty);
			}
			return this.b;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0003F788 File Offset: 0x0003D988
		private void g()
		{
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.c();
				this.a = null;
			}
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0003F7E4 File Offset: 0x0003D9E4
		private void b(Graphics A_1)
		{
			Pen pen = this.a;
			Rectangle rectangle = this.a;
			A_1.DrawLine(pen, rectangle.Left, rectangle.Top, rectangle.Right - 1, rectangle.Top);
			A_1.DrawLine(pen, rectangle.Left, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Bottom - 1);
			if (this.d())
			{
				A_1.DrawLine(pen, rectangle.Left, rectangle.Top, rectangle.Left, rectangle.Bottom - 1);
				rectangle.X++;
				rectangle.Width--;
			}
			if (this.k)
			{
				A_1.DrawLine(pen, rectangle.Right - 1, rectangle.Top, rectangle.Right - 1, rectangle.Bottom - 1);
			}
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0003F8C9 File Offset: 0x0003DAC9
		public void c(Graphics A_1)
		{
			this.d(A_1, true);
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0003F8D4 File Offset: 0x0003DAD4
		public void d(Graphics A_1, bool A_2)
		{
			this.a = this.a.aj();
			if (this.a.VisualStyle == VisualStyle.Office2007)
			{
				this.b(A_1, A_2);
			}
			else if (this.a != ScheduleView.DayView || this.e)
			{
				this.a(A_1, A_2);
			}
			else
			{
				this.c(A_1, A_2);
			}
			this.g();
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0003F932 File Offset: 0x0003DB32
		public void b(EventArgs A_1)
		{
			this.a.a(null);
			this.h();
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0003F946 File Offset: 0x0003DB46
		public void h()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.s();
				this.a = null;
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0003F97C File Offset: 0x0003DB7C
		public int b()
		{
			return this.i;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0003F984 File Offset: 0x0003DB84
		public void b(int A_1)
		{
			this.i = A_1;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0003F990 File Offset: 0x0003DB90
		private void i()
		{
			if (!this.a.ShowToolTips)
			{
				return;
			}
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			Form form = null;
			try
			{
				form = this.a.FindForm();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (form == null || form.ContainsFocus)
			{
				if (JNSAV.b())
				{
					if (this.a == null)
					{
						this.a = new JNSU();
						if (this.a.f() != null)
						{
							this.a.b(this.a.f().InfoColor);
							this.a.a(this.a.f().InfoTextColor);
						}
						string text = global::a.a("");
						if (this.a().Prefix != global::a.a(""))
						{
							text = this.a().Prefix + global::a.a("ᒉ") + this.a().Text;
						}
						else if (this.a.AppointmentsPrefix != global::a.a(""))
						{
							text = this.a.AppointmentsPrefix + global::a.a("ᒉ") + this.a().Text;
						}
						else
						{
							text = this.a().Text;
						}
						string text2 = global::a.a("");
						if (this.a.ShowTimeHintOnAppointments != TimeHintOnAppointments.Never)
						{
							if (this.a.TimeFormat == TimeFormat.TwelveHours)
							{
								text2 = string.Concat(new string[]
								{
									this.a.StartTime.ToShortTimeString(),
									global::a.a("ᒉ"),
									this.a.EndTime.ToShortTimeString(),
									global::a.a("ᒉᒉ"),
									text
								});
							}
							else
							{
								text2 = string.Concat(new string[]
								{
									this.a.StartTime.ToString(global::a.a("ᒎᒱᒣᓖᓖ")),
									global::a.a("ᒉ"),
									this.a.EndTime.ToString(global::a.a("ᒎᒱᒣᓖᓖ")),
									global::a.a("ᒉᒉ"),
									text
								});
							}
						}
						else
						{
							text2 = text;
						}
						if (this.a.Description != global::a.a(""))
						{
							text2 = text2 + global::a.a("ᑳ") + this.a.Description;
						}
						Point a_ = this.a.Location;
						a_.Y += this.a.Height;
						a_ = this.a.PointToScreen(a_);
						if (this.a.Width > 120)
						{
							this.a.a(new Size(this.a.Width, 0));
						}
						this.a.a(this.a.a(null));
						this.a.b(0);
						this.a.a(text2, a_, this.a);
						return;
					}
				}
				else if (this.a == null)
				{
					this.a = new ToolTip();
					this.a.ShowAlways = true;
					string text3 = global::a.a("");
					if (this.a().Prefix != global::a.a(""))
					{
						text3 = this.a().Prefix + global::a.a("ᒉ") + this.a().Text;
					}
					else if (this.a.AppointmentsPrefix != global::a.a(""))
					{
						text3 = this.a.AppointmentsPrefix + global::a.a("ᒉ") + this.a().Text;
					}
					else
					{
						text3 = this.a().Text;
					}
					string text4 = global::a.a("");
					if (this.a.ShowTimeHintOnAppointments != TimeHintOnAppointments.Never)
					{
						if (this.a.TimeFormat == TimeFormat.TwelveHours)
						{
							text4 = string.Concat(new string[]
							{
								this.a.StartTime.ToShortTimeString(),
								global::a.a("ᒉ"),
								this.a.EndTime.ToShortTimeString(),
								global::a.a("ᒉᒉ"),
								text3,
								global::a.a("ᑳ")
							});
						}
						else
						{
							text4 = string.Concat(new string[]
							{
								this.a.StartTime.ToString(global::a.a("ᒏᒱᒣᓖᓖ")),
								global::a.a("ᒉ"),
								this.a.EndTime.ToString(global::a.a("ᒎᒱᒣᓖᓖ")),
								global::a.a("ᒉᒉ"),
								text3,
								global::a.a("ᑳ")
							});
						}
					}
					else
					{
						text4 = text3 + global::a.a("ᑳ");
					}
					text4 += this.a.Description;
					this.a.SetToolTip(this.a, text4);
				}
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0003FEEC File Offset: 0x0003E0EC
		public void b(MouseEventArgs A_1)
		{
			if (A_1.Button == MouseButtons.None && this.n && !this.a.ab)
			{
				this.i();
			}
			if (this.a == AllowAppointmentDrag.None)
			{
				return;
			}
			if (A_1.Button == MouseButtons.Left && this.a != Point.Empty)
			{
				Point position = Cursor.Position;
				if (this.a(position.X, position.Y))
				{
					this.h();
					this.c();
					this.a.b = this.a;
					this.a.c = true;
					this.a.a(this.a, this.a.Add(this.a), this.a);
					this.a.c = false;
					this.a = Point.Empty;
				}
				return;
			}
			if (this.a == ScheduleView.DayView)
			{
				Rectangle rectangle = this.a;
				rectangle.Width = 7;
				this.d = true;
				int num = 5;
				if (this.a == AppointmentState.Focus)
				{
					num += 5;
				}
				if (rectangle.Contains(A_1.X, A_1.Y))
				{
					this.d = false;
					if ((this.a & AllowAppointmentDrag.Move) != AllowAppointmentDrag.None)
					{
						this.a.a(null);
						this.a = DragType.Move;
					}
				}
				else if (A_1.Y >= this.a.Bottom - num && (this.a & AllowAppointmentDrag.Resize) != AllowAppointmentDrag.None)
				{
					if (this.a.a(this.a, AppointmentDragType.EndTimeChange))
					{
						this.a.a(Cursors.SizeNS);
						this.a = DragType.ResizeRight;
					}
				}
				else if (A_1.Y <= this.a.Top + num && (this.a & AllowAppointmentDrag.Resize) != AllowAppointmentDrag.None)
				{
					if (this.a.a(this.a, AppointmentDragType.StartTimeChange))
					{
						this.a.a(Cursors.SizeNS);
						this.a = DragType.ResizeLeft;
					}
				}
				else
				{
					this.a.a(null);
					this.a = DragType.Move;
				}
			}
			else
			{
				this.d = true;
				if (A_1.X <= this.a.Left + 5 && this.h && (this.a & AllowAppointmentDrag.Resize) != AllowAppointmentDrag.None)
				{
					this.a = DragType.ResizeLeft;
					this.a.a(Cursors.SizeWE);
				}
				else if (A_1.X >= this.a.Right - 5 && (this.k || this.e()) && (this.a & AllowAppointmentDrag.Resize) != AllowAppointmentDrag.None)
				{
					this.a = DragType.ResizeRight;
					this.a.a(Cursors.SizeWE);
				}
				else if (this.e.Contains(A_1.X, A_1.Y))
				{
					if ((this.a & AllowAppointmentDrag.Move) != AllowAppointmentDrag.None)
					{
						this.a.a(Cursors.SizeAll);
						this.a = DragType.Move;
					}
				}
				else
				{
					this.a = DragType.Move;
					this.a.a(null);
				}
			}
			this.a.a = this.a;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x000401F0 File Offset: 0x0003E3F0
		public void c(MouseEventArgs A_1)
		{
			this.h();
			this.q = true;
			this.a = Cursor.Position;
			this.a.c(this.a);
			this.a.b(this);
			this.a.b = this;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00040240 File Offset: 0x0003E440
		internal Rectangle a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			Rectangle empty = Rectangle.Empty;
			if (A_2.Width - 36 >= 50)
			{
				empty = new Rectangle(A_2.Left + 1, A_2.Top, 33, A_2.Height);
				this.a(A_1, false, empty, A_3);
				this.a(A_1, true, empty, A_3);
			}
			else if (A_2.Width - 18 >= 50)
			{
				empty = new Rectangle(A_2.Left + 1, A_2.Top, 18, A_2.Height);
				this.a(A_1, false, empty, A_3);
			}
			return empty;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x000402D0 File Offset: 0x0003E4D0
		internal Rectangle a(Graphics A_1, Rectangle A_2)
		{
			JNSA jnsa = new JNSA(!this.a);
			jnsa.a(StringAlignment.Near);
			jnsa.b(StringAlignment.Center);
			string text;
			string a_;
			if (this.a.TimeFormat == TimeFormat.TwentyFourHours)
			{
				text = this.a.d.ToString(global::a.a("ᒎᒱᒣᓖᓖ"));
				a_ = text + global::a.a("ᒖ") + this.a.c.ToString(global::a.a("ᒎᒱᒣᓖᓖ"));
			}
			else
			{
				text = this.a.d.ToString(global::a.a("ᓝ"), Application.CurrentCulture);
				a_ = text + global::a.a("ᒉ") + this.a.c.ToString(global::a.a("ᓝ"), Application.CurrentCulture);
			}
			Font font = this.a().a(this.a);
			int num = (int)jnsa.a(A_1, a_, font, 0).Width;
			if (this.a.Width - num >= 50)
			{
				jnsa.a(A_1, a_, A_2, font, this.a().a(this.a.r()));
			}
			else
			{
				num = (int)jnsa.a(A_1, text, font, 0).Width;
				if (this.a.Width - num >= 50)
				{
					jnsa.a(A_1, text, A_2, font, this.a().a(this.a.r()));
				}
				else
				{
					num = 0;
				}
			}
			A_2.Width -= num;
			A_2.X += num;
			jnsa.c();
			return A_2;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00040470 File Offset: 0x0003E670
		private string a(DateTime A_1)
		{
			if (this.a.TimeFormat == TimeFormat.TwentyFourHours)
			{
				return A_1.ToString(global::a.a("ᒎᒱᒣᓖᓖ"));
			}
			return A_1.ToString(global::a.a("ᓝ"), Application.CurrentCulture);
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x000404A8 File Offset: 0x0003E6A8
		internal Rectangle b(Graphics A_1, Rectangle A_2)
		{
			JNSA jnsa = new JNSA(!this.a);
			jnsa.a(StringAlignment.Near);
			jnsa.b(StringAlignment.Center);
			string text = global::a.a("");
			string text2 = global::a.a("");
			if (this.a.Duration.TotalDays < 1.0)
			{
				text = this.a(this.a.StartTime);
				text2 = text + global::a.a("ᒖ") + this.a(this.a.EndTime);
				Font font = this.a().a(this.a);
				int num = (int)jnsa.a(A_1, text2, font, 0).Width;
				if (this.a.Width - num >= 50)
				{
					jnsa.a(A_1, text2, A_2, font, this.a().a(this.a.r()));
				}
				else
				{
					num = (int)jnsa.a(A_1, text, font, 0).Width;
					if (this.a.Width - num >= 50)
					{
						jnsa.a(A_1, text, A_2, font, this.a().a(this.a.r()));
					}
					else
					{
						num = 0;
					}
				}
				A_2.Width -= num;
				A_2.X += num;
			}
			else
			{
				if (this.h)
				{
					if (this.a.StartTime.TimeOfDay != TimeSpan.Zero)
					{
						text = this.a(this.a.StartTime);
					}
				}
				else
				{
					text = this.a.FromText + global::a.a("ᒉ") + this.a.StartTime.ToString(global::a.a("ᒶᒶᒶᒉᓍᓍ"));
				}
				if (this.k)
				{
					if (this.a.EndTime.TimeOfDay != TimeSpan.Zero)
					{
						text2 = this.a(this.a.EndTime);
					}
				}
				else
				{
					text2 = this.a.ToText + global::a.a("ᒉ") + this.a.EndTime.ToString(global::a.a("ᒶᒶᒶᒉᓍᓍ"));
				}
				Font font2 = this.a().a(this.a);
				int num2 = 0;
				int num3 = 0;
				if (text.Length > 0)
				{
					num2 = (int)jnsa.a(A_1, text, font2, 0).Width;
				}
				if (text2.Length > 0)
				{
					num3 = (int)jnsa.a(A_1, text2, font2, 0).Width;
				}
				if (this.a.Width - num2 - num3 >= 50)
				{
					jnsa.a(A_1, text, A_2, font2, this.a().a(this.a.r()));
					jnsa.a(StringAlignment.Far);
					jnsa.a(A_1, text2, A_2, font2, this.a().a(this.a.r()));
					jnsa.a(StringAlignment.Near);
					A_2.X += num2;
					A_2.Width -= num3 + num2;
				}
			}
			jnsa.c();
			return A_2;
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x000407E0 File Offset: 0x0003E9E0
		private Rectangle a(Graphics A_1)
		{
			JNSA jnsa = new JNSA(!this.a);
			jnsa.a(false);
			Rectangle empty = Rectangle.Empty;
			string text = this.a.d.ToString(global::a.a("ᓝ"), Application.CurrentCulture);
			string a_ = text + global::a.a("ᒉ") + this.a.c.ToString(global::a.a("ᓝ"), Application.CurrentCulture);
			int num = (int)jnsa.a(A_1, a_, this.a, 0).Width;
			if (this.a.Width - num < 50)
			{
				num = (int)jnsa.a(A_1, text, this.a, 0).Width;
			}
			if (this.a.Width - num < 50)
			{
				empty = new Rectangle(this.a.Left + 1, this.a.Top + 1, this.a.Width - 2, this.a.Height - 2);
			}
			else
			{
				empty = new Rectangle(this.a.Left + num + 2, this.a.Top + 1, this.a.Width - num - 3, this.a.Height - 2);
			}
			jnsa.c();
			return empty;
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00040938 File Offset: 0x0003EB38
		internal void a(Graphics A_1, JNSQ A_2)
		{
			if (this.a.VisualStyle == VisualStyle.Office2007)
			{
				Rectangle bounds = this.a;
				if (this.a == ScheduleView.DayView && !this.e)
				{
					if (this.a.a.TotalMinutes < (double)this.a.MinuteInterval)
					{
						bounds.X += 5;
						bounds.Width -= 5;
					}
					else if (!this.a.BorderColor.IsEmpty && this.a.BorderColor != Color.Blue)
					{
						bounds.X += 5;
						bounds.Width -= 5;
					}
					bounds.Inflate(-4, -2);
					if (this.c - 4 > A_2.a.Font.Height)
					{
						bounds.Inflate(0, -2);
					}
				}
				else
				{
					bounds.Inflate(-4, -2);
				}
				A_2.Bounds = bounds;
				StringAlignment stringAlignment = StringAlignment.Near;
				if (this.a.Duration.TotalDays >= 1.0)
				{
					stringAlignment = this.a.AllDayEventsAlignment;
				}
				switch (stringAlignment)
				{
				case StringAlignment.Near:
					A_2.a.TextAlign = HorizontalAlignment.Left;
					return;
				case StringAlignment.Center:
					A_2.a.TextAlign = HorizontalAlignment.Center;
					return;
				case StringAlignment.Far:
					A_2.a.TextAlign = HorizontalAlignment.Right;
					return;
				default:
					return;
				}
			}
			else
			{
				if (this.a == ScheduleView.DayView)
				{
					A_2.Bounds = new Rectangle(this.a.Left + 6, this.d.Top, this.a.Width - 7, this.d.Height);
					return;
				}
				if (!this.l && !this.m)
				{
					A_2.Bounds = this.a(A_1);
					return;
				}
				if (this.a.ClockStyle == ClockStyle.None)
				{
					Rectangle bounds2 = new Rectangle(this.a.Left + 1, this.a.Top + 1, this.a.Width - 2, this.a.Height - 2);
					if (!this.h)
					{
						bounds2.X--;
						bounds2.Width++;
					}
					if (!this.k)
					{
						bounds2.Width++;
					}
					A_2.Bounds = bounds2;
					return;
				}
				if (this.l)
				{
					Rectangle bounds3 = new Rectangle(this.a.Left + 1, this.a.Top + 1, this.a.Width - 2, this.a.Height - 2);
					if (!this.h)
					{
						bounds3.X--;
						bounds3.Width++;
					}
					if (!this.k)
					{
						bounds3.Width++;
					}
					A_2.Bounds = bounds3;
					return;
				}
				Rectangle bounds4 = new Rectangle(this.a.Left + 1, this.a.Top + 1, this.a.Width - 2, this.a.Height - 2);
				if (bounds4.Width - 36 >= 48)
				{
					bounds4.X += 38;
					bounds4.Width -= 38;
				}
				else if (bounds4.Width - 18 >= 48)
				{
					bounds4.X += 20;
					bounds4.Width -= 20;
				}
				A_2.Bounds = bounds4;
				return;
			}
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00040CCC File Offset: 0x0003EECC
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.Stop();
			}
			if (this.a != null && this.a != null)
			{
				this.a.a(this, this.a.b);
			}
		}

		// Token: 0x04000302 RID: 770
		private const int _Deleted;

		// Token: 0x04000303 RID: 771
		private const int $FD$63B;

		// Token: 0x04000304 RID: 772
		private Timer a;

		// Token: 0x04000305 RID: 773
		private bool a;

		// Token: 0x04000306 RID: 774
		internal bool b;

		// Token: 0x04000307 RID: 775
		public bool c;

		// Token: 0x04000308 RID: 776
		private bool d;

		// Token: 0x04000309 RID: 777
		private Pen a;

		// Token: 0x0400030A RID: 778
		public Rectangle a = Rectangle.Empty;

		// Token: 0x0400030B RID: 779
		private Schedule a;

		// Token: 0x0400030C RID: 780
		internal int a;

		// Token: 0x0400030D RID: 781
		private bool e;

		// Token: 0x0400030E RID: 782
		private ScheduleAppointmentOwner a;

		// Token: 0x0400030F RID: 783
		private int b;

		// Token: 0x04000310 RID: 784
		internal int c;

		// Token: 0x04000311 RID: 785
		internal DateTime a;

		// Token: 0x04000312 RID: 786
		private AppointmentState a = AppointmentState.Normal;

		// Token: 0x04000313 RID: 787
		public Font a;

		// Token: 0x04000314 RID: 788
		private ScheduleView a;

		// Token: 0x04000315 RID: 789
		private AllowAppointmentDrag a;

		// Token: 0x04000316 RID: 790
		private bool f = true;

		// Token: 0x04000317 RID: 791
		private bool g;

		// Token: 0x04000318 RID: 792
		private ScheduleAppointment a;

		// Token: 0x04000319 RID: 793
		private Rectangle b = Rectangle.Empty;

		// Token: 0x0400031A RID: 794
		private Rectangle c = Rectangle.Empty;

		// Token: 0x0400031B RID: 795
		private Rectangle d = Rectangle.Empty;

		// Token: 0x0400031C RID: 796
		private string a;

		// Token: 0x0400031D RID: 797
		private bool h = true;

		// Token: 0x0400031E RID: 798
		private bool i;

		// Token: 0x0400031F RID: 799
		private bool j;

		// Token: 0x04000320 RID: 800
		private bool k = true;

		// Token: 0x04000321 RID: 801
		private StringAlignment a;

		// Token: 0x04000322 RID: 802
		private ScheduleFormatStyle a;

		// Token: 0x04000323 RID: 803
		internal Color a = Color.Empty;

		// Token: 0x04000324 RID: 804
		internal Color b = Color.Empty;

		// Token: 0x04000325 RID: 805
		public bool l;

		// Token: 0x04000326 RID: 806
		public bool m = true;

		// Token: 0x04000327 RID: 807
		private Rectangle e = Rectangle.Empty;

		// Token: 0x04000328 RID: 808
		internal int d;

		// Token: 0x04000329 RID: 809
		private TimeSpan a;

		// Token: 0x0400032A RID: 810
		private TimeSpan b;

		// Token: 0x0400032B RID: 811
		internal ImageList a;

		// Token: 0x0400032C RID: 812
		private ToolTip a;

		// Token: 0x0400032D RID: 813
		private string b = string.Empty;

		// Token: 0x0400032E RID: 814
		private bool n;

		// Token: 0x0400032F RID: 815
		internal int e;

		// Token: 0x04000330 RID: 816
		internal int f;

		// Token: 0x04000331 RID: 817
		internal int g;

		// Token: 0x04000332 RID: 818
		internal int h;

		// Token: 0x04000333 RID: 819
		internal bool o = true;

		// Token: 0x04000334 RID: 820
		internal bool p = true;

		// Token: 0x04000335 RID: 821
		private Brush a;

		// Token: 0x04000336 RID: 822
		private Brush b;

		// Token: 0x04000337 RID: 823
		private DragType a;

		// Token: 0x04000338 RID: 824
		private int i;

		// Token: 0x04000339 RID: 825
		private JNSU a;

		// Token: 0x0400033A RID: 826
		private Point a = Point.Empty;

		// Token: 0x0400033B RID: 827
		internal bool q;
	}
}
