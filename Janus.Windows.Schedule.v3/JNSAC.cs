using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000025 RID: 37
	internal class JNSAC : Control
	{
		// Token: 0x060006D5 RID: 1749 RVA: 0x00039360 File Offset: 0x00037560
		internal JNSAC(Schedule schedule, DateCollection dates, int rowHeight, int leftDayPanel, ScheduleDayOfWeek workWeek, ScheduleDayOfWeek startDay)
		{
			this.a(dates);
			this.a = rowHeight;
			this.a(leftDayPanel);
			this.a = workWeek;
			this.b = startDay;
			this.a = schedule;
			this.d = this.b().Count;
			this.a(schedule.DayNavigationButtons);
			this.a = schedule.ScrollBarStyle;
			this.a();
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			this.BackColor = this.a.s();
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0003943A File Offset: 0x0003763A
		protected override void OnDoubleClick(EventArgs e)
		{
			if (this.a.Contains(this.a) || this.b.Contains(this.a))
			{
				return;
			}
			base.OnDoubleClick(e);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0003946C File Offset: 0x0003766C
		protected override void OnMouseDown(MouseEventArgs e)
		{
			Point a_ = new Point(e.X, e.Y);
			if ((!this.a.a(ThemedArea.Headers) && this.a.HeaderAppearance == Appearance.Flat) || this.a.HeaderAppearance == Appearance.PopUp || this.a.HeaderAppearance == Appearance.FlatBorderless)
			{
				JNSBC a_2 = this.a(a_);
				this.a(a_2);
			}
			if (e.Button == MouseButtons.Left)
			{
				if (this.e() && this.a(a_, true, true))
				{
					return;
				}
				if (this.a != null && this.a != null)
				{
					foreach (object obj in this.a)
					{
						JNSAY jnsay = (JNSAY)obj;
						if (jnsay.b != null && jnsay.b.a.Contains(e.X, e.Y))
						{
							if (this.a.HiddenAppointmentMode == HiddenAppointmentMode.Manual)
							{
								this.a.i(jnsay.a());
								return;
							}
							this.a.d(this.a.i());
							return;
						}
						else if (jnsay.c != null && jnsay.c.a.Contains(e.X, e.Y))
						{
							if (this.a.HiddenAppointmentMode == HiddenAppointmentMode.Manual)
							{
								this.a.i(jnsay.a());
								return;
							}
							this.a.d(this.a.h());
							return;
						}
					}
				}
			}
			base.OnMouseDown(e);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00039628 File Offset: 0x00037828
		private void a()
		{
			this.a = new Container();
			this.a = new Timer(this.a);
			this.a.Interval = 150;
			this.a.Tick += this.b;
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00039678 File Offset: 0x00037878
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00039697 File Offset: 0x00037897
		internal DateCollection b()
		{
			return this.a;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0003969F File Offset: 0x0003789F
		internal void a(DateCollection A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a = true;
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x000396B8 File Offset: 0x000378B8
		internal int c()
		{
			return this.b;
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x000396C0 File Offset: 0x000378C0
		internal void a(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x000396CC File Offset: 0x000378CC
		private void a(Graphics A_1, Rectangle A_2)
		{
			ScheduleFormatStyle scheduleFormatStyle = null;
			if (!this.a.ContainsFocus && this.a.HideSelection != HideSelection.Highlight)
			{
				if (this.a.HideSelection == HideSelection.HighlightInactive)
				{
					scheduleFormatStyle = new ScheduleFormatStyle(this.a.SelectedInactiveFormatStyle);
				}
			}
			else
			{
				scheduleFormatStyle = new ScheduleFormatStyle(this.a.SelectedFormatStyle);
			}
			if (scheduleFormatStyle != null)
			{
				Brush brush = scheduleFormatStyle.a(A_2);
				if (brush != null)
				{
					A_1.FillRectangle(brush, A_2);
					brush.Dispose();
				}
			}
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00039744 File Offset: 0x00037944
		private void a(Graphics A_1)
		{
			Region region = new Region(this.c);
			Region clip = A_1.Clip;
			A_1.Clip = region;
			if (this.d == 0)
			{
				this.d = 1;
			}
			if (this.d > this.a.DayColumns && this.a.DayColumns > 0)
			{
				this.d = this.a.DayColumns;
			}
			int num = (this.d.Width - this.c() + 1) % this.d;
			this.c();
			int num2 = this.d.Top;
			if (this.c && this.a.Count > 1 && this.a.ShowOwnersHeader)
			{
				num2 += this.a;
			}
			new Rectangle(this.c() + 1, num2, this.d.Width - this.c() - 2, this.a);
			int num3 = this.a.p - 5 - this.d.Left;
			int num4 = this.d.Right;
			if (this.e)
			{
				num3 += this.a;
				num4 -= this.a;
			}
			VisualStyle visualStyle = this.a.a(ScheduleArea.AllDayArea);
			Pen pen = null;
			if (JNSW.a(visualStyle) && this.a.a(ThemedArea.Headers))
			{
				pen = new Pen(JNSV.a(this.a.VisualStyle));
			}
			else
			{
				pen = new Pen(ControlPaint.DarkDark(this.a.a(visualStyle)));
			}
			bool flag = this.a.SelectedDays.End.Subtract(this.a.SelectedDays.Start).TotalDays >= 1.0;
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSBC jnsbc = this.a.a(i);
				DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.DateHeader, jnsbc.a, jnsbc);
				this.a.a(drawScheduleAreaEventArgs);
				if (!drawScheduleAreaEventArgs.Handled)
				{
					this.a(A_1, jnsbc, jnsbc.a(), true);
					if (!this.c || !this.a.ShowOwnersHeader)
					{
						if (flag && this.a.SelectedDays.Start.Date <= jnsbc.a() && this.a.SelectedDays.End > jnsbc.a())
						{
							Rectangle a_ = new Rectangle(jnsbc.a.X + 1, jnsbc.a.Bottom, jnsbc.a.Width - 2, base.Bounds.Bottom - jnsbc.a.Bottom);
							this.a(A_1, a_);
						}
						if (visualStyle == VisualStyle.Office2007)
						{
							Rectangle rectangle = jnsbc.a;
							if (this.e)
							{
								if (i == 0)
								{
									rectangle.X -= this.a.Width;
									rectangle.Width += this.a.Width;
								}
								if (i == this.a.Count - 1)
								{
									rectangle.Width += this.b.Width;
								}
							}
							if (jnsbc.a().Date == DateTime.Today && this.a.HighlightCurrentTime != TriState.False)
							{
								using (Pen pen2 = new Pen(this.a.aM().p))
								{
									A_1.DrawLine(pen2, rectangle.Right - 1, rectangle.Bottom, rectangle.Right - 1, base.Bounds.Bottom - 1);
									A_1.DrawLine(pen2, rectangle.Right - 2, rectangle.Bottom, rectangle.Right - 2, base.Bounds.Bottom - 1);
									A_1.DrawLine(pen2, rectangle.X, rectangle.Bottom, rectangle.X, base.Bounds.Bottom - 1);
									A_1.DrawLine(pen2, rectangle.X + 1, rectangle.Bottom, rectangle.X + 1, base.Bounds.Bottom - 1);
									A_1.DrawLine(pen2, rectangle.X, base.Bounds.Bottom - 2, rectangle.Right - 1, base.Bounds.Bottom - 2);
									goto IL_684;
								}
							}
							using (Pen pen3 = new Pen(this.a.aM().j))
							{
								A_1.DrawLine(pen3, rectangle.Right - 1, rectangle.Bottom, rectangle.Right - 1, base.Bounds.Bottom - 1);
								A_1.DrawLine(pen3, rectangle.X, rectangle.Bottom, rectangle.X, base.Bounds.Bottom - 1);
								A_1.DrawLine(pen3, rectangle.X, base.Bounds.Bottom - 2, rectangle.Right - 1, base.Bounds.Bottom - 2);
								goto IL_684;
							}
						}
						if ((this.a.HeaderAppearance != Appearance.Flat || this.a.ao()) && jnsbc.a.Right < num4 && jnsbc.a.Right > num3)
						{
							if (JNSW.a(visualStyle))
							{
								A_1.DrawLine(pen, jnsbc.a.Right - 1, jnsbc.a.Bottom + 3, jnsbc.a.Right - 1, base.Bounds.Bottom - 7);
								A_1.DrawLine(SystemPens.ControlLightLight, jnsbc.a.Right, jnsbc.a.Bottom + 4, jnsbc.a.Right, base.Bounds.Bottom - 6);
							}
							else
							{
								A_1.DrawLine(pen, jnsbc.a.Right, jnsbc.a.Bottom + 1, jnsbc.a.Right, base.Bounds.Bottom - 2);
							}
						}
					}
				}
				IL_684:;
			}
			if (this.c && this.a.ShowOwnersHeader)
			{
				num2 = this.d.Top + this.a;
				int num5 = num2 + this.a;
				num3 = this.a.p - this.a.a - this.d.Left;
				new Rectangle(this.c() + 1, num2, this.d.Width - this.c() - 2, this.a);
				foreach (object obj in this.b)
				{
					JNSBC jnsbc2 = (JNSBC)obj;
					DrawScheduleAreaEventArgs drawScheduleAreaEventArgs2 = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.OwnerHeader, jnsbc2.a, jnsbc2);
					this.a.a(drawScheduleAreaEventArgs2);
					if (!drawScheduleAreaEventArgs2.Handled)
					{
						this.a(A_1, jnsbc2, false, false);
						if (flag && this.a.SelectedDays.Start.Date <= jnsbc2.a() && this.a.SelectedDays.End > jnsbc2.a() && this.a.CurrentOwner == jnsbc2.a())
						{
							Rectangle a_2 = new Rectangle(jnsbc2.a.X + 1, jnsbc2.a.Bottom, jnsbc2.a.Width - 2, base.Bounds.Bottom - jnsbc2.a.Bottom);
							this.a(A_1, a_2);
						}
						if (visualStyle == VisualStyle.Office2007)
						{
							using (Pen pen4 = new Pen(this.a.aM().j))
							{
								A_1.DrawLine(pen4, jnsbc2.a.Right - 1, jnsbc2.a.Bottom, jnsbc2.a.Right - 1, base.Bounds.Bottom - 1);
								A_1.DrawLine(pen4, jnsbc2.a.X, jnsbc2.a.Bottom - 1, jnsbc2.a.X, base.Bounds.Bottom - 1);
								A_1.DrawLine(pen4, jnsbc2.a.X, base.Bounds.Bottom - 1, jnsbc2.a.Right - 1, base.Bounds.Bottom - 1);
								continue;
							}
						}
						if ((this.a.HeaderAppearance != Appearance.Flat || this.a.ao()) && jnsbc2.a.Right < this.d.Right && jnsbc2.a.Right > num3)
						{
							if (JNSW.a(visualStyle))
							{
								A_1.DrawLine(pen, jnsbc2.a.Right - 1, num5 + 3, jnsbc2.a.Right - 1, base.Bounds.Bottom - 7);
								A_1.DrawLine(SystemPens.ControlLightLight, jnsbc2.a.Right, num5 + 4, jnsbc2.a.Right, base.Bounds.Bottom - 6);
							}
							else
							{
								A_1.DrawLine(pen, jnsbc2.a.Right, num5 + 1, jnsbc2.a.Right, base.Bounds.Bottom - 2);
							}
						}
					}
				}
				if (visualStyle == VisualStyle.Office2007 && this.a.HighlightCurrentTime != TriState.False)
				{
					foreach (object obj2 in this.a)
					{
						JNSBC jnsbc3 = (JNSBC)obj2;
						if (jnsbc3.a().Date == DateTime.Today && this.a.HighlightCurrentTime != TriState.False)
						{
							using (Pen pen5 = new Pen(this.a.aM().p))
							{
								A_1.DrawLine(pen5, jnsbc3.a.Right - 1, this.e, jnsbc3.a.Right - 1, base.Bounds.Bottom - 1);
								A_1.DrawLine(pen5, jnsbc3.a.Right - 2, this.e, jnsbc3.a.Right - 2, base.Bounds.Bottom - 1);
								A_1.DrawLine(pen5, jnsbc3.a.X, this.e, jnsbc3.a.X, base.Bounds.Bottom - 1);
								A_1.DrawLine(pen5, jnsbc3.a.X + 1, this.e, jnsbc3.a.X + 1, base.Bounds.Bottom - 1);
								A_1.DrawLine(pen5, jnsbc3.a.X, base.Bounds.Bottom - 1, jnsbc3.a.Right - 1, base.Bounds.Bottom - 1);
							}
						}
					}
				}
			}
			pen.Dispose();
			pen = null;
			if (this.e)
			{
				this.a(A_1, -1, this.a, this.f, this.i);
				this.a(A_1, 1, this.b, this.g, this.h);
			}
			region.Dispose();
			region = null;
			A_1.Clip = clip;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0003A468 File Offset: 0x00038668
		private void d()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.a.j();
			if (this.a != null)
			{
				this.a.am();
			}
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0003A4A2 File Offset: 0x000386A2
		public bool e()
		{
			return this.e;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0003A4AA File Offset: 0x000386AA
		public void a(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.a = true;
				base.Invalidate();
			}
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0003A4CC File Offset: 0x000386CC
		private void f()
		{
			if (this.c)
			{
				this.d = this.a.b.Count * this.a.Count;
			}
			else
			{
				this.d = this.a.Count;
			}
			if (this.d > this.a.DayColumns && this.a.DayColumns > 0)
			{
				this.d = this.a.DayColumns;
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0003A548 File Offset: 0x00038748
		internal void g()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0003A564 File Offset: 0x00038764
		private void a(object A_1, EventArgs A_2)
		{
			this.a.d = this.a.j();
			this.a.au();
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0003A588 File Offset: 0x00038788
		internal void a(Rectangle A_1)
		{
			if (this.a == null)
			{
				this.a = new JNSAZ(ScrollBarType.Vertical);
				this.a.Bounds = A_1;
				this.a.a(new EventHandler(this.a));
				base.Controls.Add(this.a);
			}
			else
			{
				this.a.Bounds = A_1;
			}
			this.a.a(this.a.VisualStyle);
			this.a.a = this.a.ScrollBarStyle;
			this.a.a(this.a.Office2007ColorScheme);
			this.a.a(this.a.Office2007CustomColor);
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0003A644 File Offset: 0x00038844
		internal void b(Graphics A_1)
		{
			int num = 0;
			if (this.a.d())
			{
				num = SystemInformation.VerticalScrollBarWidth;
			}
			int top = base.ClientRectangle.Top;
			this.e = this.a;
			int num2 = base.ClientRectangle.Top;
			int num3 = this.a.p - this.a.ClientRectangle.Left - this.a.a;
			int num4 = base.ClientRectangle.Width - num;
			this.d = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Top, num4, base.ClientRectangle.Height);
			this.c = new Rectangle(num3, this.d.Top, this.d.Width - num3, this.d.Height);
			this.f();
			if (this.c && this.a.ShowOwnersHeader)
			{
				num2 += this.a;
				this.e += this.a;
			}
			int y = this.e + this.d.Top;
			this.b = null;
			this.a = new JNSAP();
			int num5 = this.c();
			int height = this.d.Height - this.e;
			int num6 = this.a.p - this.a.a - this.a.ClientRectangle.Left;
			int num7 = num4 - (num6 + this.c * this.d);
			int num8 = this.c;
			int num9 = 1;
			this.a.a();
			int count = this.a.b.Count;
			int num10 = 0;
			if (this.c)
			{
				using (IEnumerator enumerator = this.b().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DateTime dateTime = (DateTime)obj;
						if (num5 + num8 * count + num8 > this.d.Left + num4 - num7)
						{
							num10 += num7;
						}
						else
						{
							num10 = 0;
						}
						JNSAY jnsay = new JNSAY(dateTime);
						jnsay.a = new Rectangle(num5, y, num8 * count + num10, height);
						Rectangle rect = new Rectangle(num5, top, num8 * count + num10, this.a);
						this.a.a(jnsay);
						num5 += num8 * count + num10;
						string empty = string.Empty;
						JNSBC jnsbc = new JNSBC(rect, empty);
						jnsbc.a(dateTime);
						this.a.a(jnsbc);
						jnsay.a = jnsbc;
						num9++;
					}
					goto IL_3E9;
				}
			}
			foreach (object obj2 in this.b())
			{
				DateTime dateTime2 = (DateTime)obj2;
				if (this.d.Right - num5 - num8 < this.d && this.d.Left + num4 - num5 - num8 > 0)
				{
					num7 = this.d.Left + num4 - num5 - num8;
				}
				else
				{
					num7 = 0;
				}
				JNSAY jnsay2 = new JNSAY(dateTime2);
				jnsay2.a = new Rectangle(num5, y, num8 + num7, height);
				Rectangle rect2 = new Rectangle(num5, top, num8 + num7, this.a);
				this.a.a(jnsay2);
				num5 += num8 + num7;
				string empty2 = string.Empty;
				JNSBC jnsbc2 = new JNSBC(rect2, empty2);
				jnsbc2.a(dateTime2);
				this.a.a(jnsbc2);
				jnsay2.a = jnsbc2;
				num9++;
			}
			IL_3E9:
			if (this.e)
			{
				JNSBC jnsbc3 = this.a(new Point(num6 + 2, top + 2));
				JNSBC jnsbc4 = this.a(new Point(this.d.Left + num4 - 2, top + 2));
				if (jnsbc3 != null && jnsbc4 != null)
				{
					Rectangle rectangle = jnsbc3.a;
					Rectangle rectangle2 = new Rectangle(this.d.Left + num4 - this.a, top, this.a, this.a);
					rectangle.X = num6;
					rectangle.Height = this.a;
					this.a = rectangle;
					this.b = rectangle2;
					this.a.Width = this.a.Height;
					rectangle.Width -= rectangle.Height;
					rectangle.X += rectangle.Height;
					JNSBC jnsbc5 = jnsbc3;
					jnsbc5.a.X = jnsbc5.a.X + rectangle.Height;
					JNSBC jnsbc6 = jnsbc3;
					jnsbc6.a.Width = jnsbc6.a.Width - rectangle.Height;
					JNSBC jnsbc7 = jnsbc4;
					jnsbc7.a.Width = jnsbc7.a.Width - rectangle2.Height;
				}
			}
			else
			{
				this.a = Rectangle.Empty;
				this.b = Rectangle.Empty;
			}
			if (this.c)
			{
				this.b = new JNSAP();
				ArrayList arrayList = this.a.b;
				num9 = 1;
				num5 = this.c();
				num8 = this.c;
				foreach (object obj3 in this.b())
				{
					DateTime a_ = (DateTime)obj3;
					num8 = this.c;
					foreach (object obj4 in arrayList)
					{
						ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)obj4;
						if (this.d.Right - num5 - num8 < this.d && this.d.Left + num4 - num5 - num8 > 0)
						{
							if (this.d > num8 && num9 < this.d)
							{
								num7 = 0;
							}
							else
							{
								num7 = this.d.Left + num4 - num5 - num8;
							}
						}
						else
						{
							num7 = 0;
						}
						Rectangle rect3 = new Rectangle(num5, num2, num8 + num7, this.a);
						num5 += num8 + num7;
						JNSBC jnsbc8 = new JNSBC(rect3, scheduleAppointmentOwner.Text);
						jnsbc8.a(scheduleAppointmentOwner.ImageIndex);
						jnsbc8.a(a_);
						jnsbc8.a(scheduleAppointmentOwner);
						this.b.a(jnsbc8);
						num9++;
					}
				}
			}
			bool flag = true;
			if (this.a.CustomDateFormat == global::a.a(""))
			{
				this.c(A_1);
				flag = false;
			}
			if (this.a.d())
			{
				Rectangle a_2 = new Rectangle(this.d.Right, this.d.Top, num, this.d.Height);
				this.a(a_2);
				int num11 = (this.d.Height - this.e) / (this.a + this.a.e);
				if (this.a.MaxAllDayRows > 0)
				{
					int num12 = this.a.MaxAllDayRows;
					if (this.a.AddNewMode == AddNewMode.Automatic)
					{
						num12++;
					}
					if (num11 > num12)
					{
						num11 = num12;
					}
				}
				this.a(0, this.a.c - 1, num11, this.a.d);
			}
			else
			{
				this.g();
			}
			foreach (object obj5 in this.a)
			{
				JNSBC jnsbc9 = (JNSBC)obj5;
				if (flag)
				{
					try
					{
						jnsbc9.a(jnsbc9.a().Date.ToString(this.a.CustomDateFormat, Application.CurrentCulture));
						continue;
					}
					catch
					{
						jnsbc9.a(global::a.a(""));
						continue;
					}
				}
				if (this.d)
				{
					jnsbc9.a(jnsbc9.a().Date.ToLongDateString());
				}
				else
				{
					jnsbc9.a(jnsbc9.a().Date.ToShortDateString());
				}
			}
			foreach (object obj6 in this.a.a)
			{
				JNSAY jnsay3 = (JNSAY)obj6;
				JNSAY jnsay4 = this.a.a(jnsay3.a(), jnsay3.a());
				if (jnsay4 != null)
				{
					if (jnsay3.c())
					{
						Rectangle bounds = new Rectangle(jnsay4.a.Right - 16, jnsay4.a.Top + 2, 13, 13);
						jnsay4.c = new JNSBC(jnsay3.a(), bounds);
					}
					if (jnsay3.d())
					{
						Rectangle bounds2 = new Rectangle(jnsay4.a.Right - 16, jnsay4.a.Bottom - 15, 13, 13);
						jnsay4.b = new JNSBC(jnsay3.a(), bounds2);
					}
				}
			}
			this.a = false;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0003B080 File Offset: 0x00039280
		internal void a(int A_1, int A_2, int A_3, int A_4)
		{
			try
			{
				this.a.b(A_1);
				this.a.c(A_2);
				if (A_3 > 0)
				{
					this.a.a(A_3);
				}
				else
				{
					this.a.a(1);
				}
				this.a.d(A_4);
				if (A_3 > A_2)
				{
					this.a.Enabled = false;
				}
				else
				{
					this.a.Enabled = true;
				}
			}
			catch
			{
			}
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0003B104 File Offset: 0x00039304
		private void c(Graphics A_1)
		{
			this.d = true;
			int num = this.a.p - this.a.a - this.a.ClientRectangle.Left;
			foreach (object obj in this.a)
			{
				JNSBC jnsbc = (JNSBC)obj;
				string a_ = jnsbc.a().Date.ToLongDateString();
				JNSA jnsa = new JNSA(!this.a.UseCompatibleTextRendering);
				int num2 = (int)jnsa.a(A_1, a_, this.Font, 0).Width;
				jnsa.c();
				int num3 = jnsbc.a.Width;
				if (jnsbc.a.X < num)
				{
					num3 = jnsbc.a.Right - num;
					if (this.e)
					{
						num3 -= this.a;
					}
				}
				if (jnsbc.a.Right > this.d.Right)
				{
					num3 = this.d.Right - jnsbc.a.X;
					if (this.e)
					{
						num3 -= this.a;
					}
				}
				if (num2 >= num3 && num3 > 0)
				{
					this.d = false;
					break;
				}
			}
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0003B278 File Offset: 0x00039478
		internal void b(Graphics A_1, Rectangle A_2)
		{
			Rectangle rect = Rectangle.Intersect(base.ClientRectangle, A_2);
			Brush brush = new SolidBrush(this.a.s());
			A_1.FillRectangle(brush, rect);
			brush.Dispose();
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.a.TimeNavigatorFormatStyle);
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Width = this.c.Left + 1;
			clientRectangle.Height = base.ClientRectangle.Height + this.a.ClientRectangle.Height;
			if (!this.a.a(ThemedArea.TimeNavigator))
			{
				brush = scheduleFormatStyle.a(clientRectangle);
				if (brush != null)
				{
					A_1.FillRectangle(brush, clientRectangle);
				}
			}
			else
			{
				this.a.a(A_1, clientRectangle);
			}
			Rectangle rectangle = this.c;
			rectangle.Y += this.a;
			rectangle.Height -= this.a;
			if (this.c && this.a.ShowOwnersHeader)
			{
				rectangle.Y += this.a;
				rectangle.Height -= this.a;
			}
			if (!this.a.a(ThemedArea.AllDayArea))
			{
				ScheduleFormatStyle scheduleFormatStyle2 = new ScheduleFormatStyle(this.a.AllDayAreaBackgroundStyle);
				Rectangle a_ = rectangle;
				a_.Inflate(1, 0);
				brush = scheduleFormatStyle2.a(a_);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
				}
				scheduleFormatStyle2.c();
			}
			else
			{
				this.a.b(A_1, rectangle);
			}
			scheduleFormatStyle.c();
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0003B408 File Offset: 0x00039608
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.a != null)
			{
				this.a.k(e.Graphics);
				if (this.a)
				{
					this.b(e.Graphics);
				}
				DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(e.Graphics, this.a, OwnerDrawnArea.AllDayArea, this.d, null);
				this.a.a(drawScheduleAreaEventArgs);
				if (!drawScheduleAreaEventArgs.Handled)
				{
					this.b(e.Graphics, e.ClipRectangle);
				}
				this.a(e.Graphics);
				this.c(e.Graphics, e.ClipRectangle);
				if (this.a.VisualStyle == VisualStyle.Office2007)
				{
					using (IEnumerator enumerator = this.a.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							JNSAY jnsay = (JNSAY)obj;
							JNSAY jnsay2 = this.a.a(jnsay.a(), jnsay.a());
							if (jnsay2 != null)
							{
								if (jnsay.c != null)
								{
									this.a.aM().a(e.Graphics, jnsay.c.a, -1, jnsay.c.a());
								}
								if (jnsay.b != null)
								{
									this.a.aM().a(e.Graphics, jnsay.b.a, 1, jnsay.b.a());
								}
							}
						}
						goto IL_1F0;
					}
				}
				if (this.b)
				{
					if (this.a == null)
					{
						this.a = new JNSAS(this.a, this.a[0], -1, HiddenAppointmentMode.Manual);
						base.Controls.Add(this.a);
					}
					this.a.Bounds = new Rectangle(this.d.Right - 24, this.d.Height - 12, 20, 8);
				}
				else if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				IL_1F0:
				this.d();
				return;
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0003B61C File Offset: 0x0003981C
		private void c(Graphics A_1, Rectangle A_2)
		{
			foreach (object obj in this.a.g)
			{
				JNSAU jnsau = (JNSAU)obj;
				if (!jnsau.c || jnsau.a.Bottom > this.d.Bottom || jnsau.a.Top < this.d.Top + this.e)
				{
					if (jnsau.c)
					{
						jnsau.c = false;
					}
					this.b = true;
					jnsau.a = Rectangle.Empty;
				}
				else if (!Rectangle.Intersect(A_2, jnsau.a).IsEmpty && jnsau.a.Left >= this.c.Left)
				{
					DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.Appointments, jnsau.a, jnsau.a());
					this.a.a(drawScheduleAreaEventArgs);
					if (!drawScheduleAreaEventArgs.Handled)
					{
						jnsau.c(A_1);
					}
				}
			}
			if (this.a.aN() != null && base.Bounds.Contains(this.a.aN().a))
			{
				this.a.aN().c(A_1);
			}
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0003B780 File Offset: 0x00039980
		private void h()
		{
			this.a.MovePrevious();
			this.a = true;
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0003B794 File Offset: 0x00039994
		private void i()
		{
			this.a.MoveNext();
			this.a = true;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0003B7A8 File Offset: 0x000399A8
		public bool j()
		{
			return this.f;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0003B7B0 File Offset: 0x000399B0
		public void b(bool A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				base.Invalidate(this.a);
				if (A_1)
				{
					this.h();
					this.a.Interval = SystemInformation.DoubleClickTime;
					this.a.Start();
					return;
				}
				this.a.Stop();
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0003B809 File Offset: 0x00039A09
		public bool k()
		{
			return this.g;
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0003B814 File Offset: 0x00039A14
		public void c(bool A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				base.Invalidate(this.b);
				if (!this.a.Enabled && A_1)
				{
					this.i();
					this.a.Interval = SystemInformation.DoubleClickTime;
					this.a.Start();
					return;
				}
				if (this.a.Enabled && !A_1)
				{
					this.a.Stop();
				}
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0003B88A File Offset: 0x00039A8A
		public bool l()
		{
			return this.h;
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0003B892 File Offset: 0x00039A92
		public void d(bool A_1)
		{
			if (this.h != A_1)
			{
				this.h = A_1;
				base.Invalidate(this.b);
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0003B8B0 File Offset: 0x00039AB0
		public void a(JNSBC A_1)
		{
			if (A_1 != this.a)
			{
				if (this.a != null)
				{
					this.a.a(false);
				}
				this.a = A_1;
				if (A_1 != null)
				{
					this.a.a(true);
				}
				base.Invalidate();
			}
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0003B8EC File Offset: 0x00039AEC
		private void a(Graphics A_1, JNSBC A_2, bool A_3, bool A_4)
		{
			Rectangle a_ = A_2.a;
			if (!A_2.Equals(this.a) && !A_2.Equals(this.b))
			{
				int num = this.a.p - this.a.a - this.a.ClientRectangle.Left;
				if (a_.X < num && a_.Right > num)
				{
					int num2 = this.a.p - this.a.a - a_.X - this.a.b;
					a_.X += num2;
					a_.Width -= num2;
				}
				if (a_.Right > this.d.Right)
				{
					int num3 = this.d.Right - a_.X;
					if (this.e)
					{
						num3 -= this.a;
					}
					a_.Width = num3;
				}
			}
			this.a.a(A_1, A_2, A_3, a_, A_4);
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0003BA09 File Offset: 0x00039C09
		public bool m()
		{
			return this.i;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0003BA11 File Offset: 0x00039C11
		public void e(bool A_1)
		{
			if (this.i != A_1)
			{
				this.i = A_1;
				base.Invalidate(this.a);
			}
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0003BA30 File Offset: 0x00039C30
		internal JNSBC a(Point A_1)
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSBC jnsbc = (JNSBC)obj;
					if (jnsbc.a.Contains(A_1))
					{
						return jnsbc;
					}
				}
			}
			if (this.b != null)
			{
				foreach (object obj2 in this.b)
				{
					JNSBC jnsbc2 = (JNSBC)obj2;
					if (jnsbc2.a.Contains(A_1))
					{
						return jnsbc2;
					}
				}
			}
			return null;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0003BB04 File Offset: 0x00039D04
		private bool a(Point A_1, bool A_2, bool A_3)
		{
			if (this.a.Contains(A_1))
			{
				this.e(A_2);
				this.b(A_3);
				return true;
			}
			this.e(false);
			this.b(false);
			if (this.b.Contains(A_1))
			{
				this.d(A_2);
				this.c(A_3);
				return true;
			}
			this.d(false);
			this.c(false);
			return false;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0003BB6C File Offset: 0x00039D6C
		protected override void OnMouseMove(MouseEventArgs e)
		{
			Point a_ = new Point(e.X, e.Y);
			if (e.Button != MouseButtons.Left)
			{
				if (this.a.HeaderAppearance == Appearance.PopUp)
				{
					this.a(a_, true, false);
				}
				if (this.a.a(ThemedArea.Headers))
				{
					this.a(a_, true, false);
				}
				base.OnMouseMove(e);
				return;
			}
			if (this.a(a_, true, true))
			{
				return;
			}
			base.OnMouseMove(e);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0003BBE4 File Offset: 0x00039DE4
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.e(false);
			this.d(false);
			this.b(false);
			this.c(false);
			this.a(null);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0003BC10 File Offset: 0x00039E10
		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.b(false);
			this.c(false);
			this.a = new Point(e.X, e.Y);
			base.OnMouseUp(e);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0003BC40 File Offset: 0x00039E40
		private Brush b(Rectangle A_1)
		{
			if (this.a == null)
			{
				ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.a.AllDayAreaBackgroundStyle);
				this.a = scheduleFormatStyle.a(A_1);
			}
			return this.a;
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0003BC7C File Offset: 0x00039E7C
		private Brush c(Rectangle A_1)
		{
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.a.HeadersFormatStyle);
			this.b = scheduleFormatStyle.a(A_1);
			return this.b;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0003BCB0 File Offset: 0x00039EB0
		private void a(Graphics A_1, int A_2, Rectangle A_3, bool A_4, bool A_5)
		{
			DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.ScrollDayButton, A_3, null);
			this.a.a(drawScheduleAreaEventArgs);
			if (drawScheduleAreaEventArgs.Handled)
			{
				return;
			}
			if (!this.a.a(ThemedArea.Headers))
			{
				Color a_ = Color.Empty;
				ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.a.HeadersFormatStyle);
				Rectangle a_2 = this.d;
				a_2.Width -= this.c();
				a_2.X = this.c();
				a_2.Height = A_3.Height;
				Brush a_3 = scheduleFormatStyle.a(a_2);
				a_ = scheduleFormatStyle.BackColor;
				Color color = scheduleFormatStyle.ForeColor;
				if (color == Color.Empty)
				{
					color = this.a.r();
				}
				if (this.a.HeaderAppearance == Appearance.Flat)
				{
					A_3.Inflate(1, 1);
					if (A_3.Left <= this.c())
					{
						A_3.X++;
						A_3.Width--;
					}
					if (A_3.Right >= this.d.Right)
					{
						A_3.Width--;
					}
				}
				this.a.a(A_1, A_3, A_5, A_4, this.a.HeaderAppearance, a_, a_3);
				A_3.Inflate(-2, -2);
				this.a.a(A_1, A_3, color, A_2, false, false, true, this.a.HeaderAppearance);
				scheduleFormatStyle.c();
				this.a.j();
				return;
			}
			bool a_4 = false;
			if (A_2 == -1)
			{
				a_4 = true;
			}
			this.a.a(A_1, A_3, a_4, A_4, A_5);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0003BE54 File Offset: 0x0003A054
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0003BE56 File Offset: 0x0003A056
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.a = true;
			base.Invalidate();
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0003BE6C File Offset: 0x0003A06C
		private void b(object A_1, EventArgs A_2)
		{
			this.a.Interval = 150;
			if (this.f)
			{
				this.h();
				return;
			}
			if (this.g)
			{
				this.i();
			}
		}

		// Token: 0x040002E0 RID: 736
		private IContainer a;

		// Token: 0x040002E1 RID: 737
		internal bool a = true;

		// Token: 0x040002E2 RID: 738
		internal bool b;

		// Token: 0x040002E3 RID: 739
		private Schedule a;

		// Token: 0x040002E4 RID: 740
		private Timer a;

		// Token: 0x040002E5 RID: 741
		internal int a;

		// Token: 0x040002E6 RID: 742
		private DateCollection a;

		// Token: 0x040002E7 RID: 743
		internal bool c;

		// Token: 0x040002E8 RID: 744
		private int b;

		// Token: 0x040002E9 RID: 745
		private ScheduleDayOfWeek a;

		// Token: 0x040002EA RID: 746
		private ScheduleDayOfWeek b;

		// Token: 0x040002EB RID: 747
		internal int c;

		// Token: 0x040002EC RID: 748
		internal int d;

		// Token: 0x040002ED RID: 749
		private Rectangle a = Rectangle.Empty;

		// Token: 0x040002EE RID: 750
		private Rectangle b = Rectangle.Empty;

		// Token: 0x040002EF RID: 751
		private ScrollBarStyle a;

		// Token: 0x040002F0 RID: 752
		internal JNSAR a = new JNSAR();

		// Token: 0x040002F1 RID: 753
		internal JNSAP a;

		// Token: 0x040002F2 RID: 754
		internal JNSAP b;

		// Token: 0x040002F3 RID: 755
		private JNSAS a;

		// Token: 0x040002F4 RID: 756
		private bool d = true;

		// Token: 0x040002F5 RID: 757
		private Rectangle c;

		// Token: 0x040002F6 RID: 758
		private JNSAZ a;

		// Token: 0x040002F7 RID: 759
		private Rectangle d;

		// Token: 0x040002F8 RID: 760
		private int e;

		// Token: 0x040002F9 RID: 761
		private bool e;

		// Token: 0x040002FA RID: 762
		private bool f;

		// Token: 0x040002FB RID: 763
		private bool g;

		// Token: 0x040002FC RID: 764
		private bool h;

		// Token: 0x040002FD RID: 765
		private JNSBC a;

		// Token: 0x040002FE RID: 766
		private bool i;

		// Token: 0x040002FF RID: 767
		private Point a = Point.Empty;

		// Token: 0x04000300 RID: 768
		private Brush a;

		// Token: 0x04000301 RID: 769
		private Brush b;
	}
}
