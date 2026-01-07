using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000A4 RID: 164
	internal class JNSBJ : JNSD, JNSJ
	{
		// Token: 0x06000DD8 RID: 3544 RVA: 0x0005D2F0 File Offset: 0x0005B4F0
		public JNSBJ(Ribbon ribbon)
		{
			this.a = ribbon;
			this.c = 255;
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0005D30A File Offset: 0x0005B50A
		public new bool a()
		{
			return this.a;
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0005D312 File Offset: 0x0005B512
		public new void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x0005D32A File Offset: 0x0005B52A
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x0005D332 File Offset: 0x0005B532
		public override bool Hot
		{
			get
			{
				return base.Hot;
			}
			set
			{
				if (base.Hot != value)
				{
					if (!value)
					{
						base.b();
					}
					base.Hot = value;
					if (value)
					{
						this.a();
						return;
					}
					this.b();
				}
			}
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0005D360 File Offset: 0x0005B560
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			bool flag = this.Hot || this.c || this.Active;
			if (this.Pushed || this.a())
			{
				JNSBL.b(g, this.a, colorScheme);
			}
			else if (flag)
			{
				if (this.c != 255)
				{
					JNSBL.a(g, this.a, colorScheme);
				}
				JNSBL.a(g, this.a, this.a.a.c, colorScheme);
			}
			else
			{
				JNSBL.a(g, this.a, colorScheme);
			}
			if (this.a.m() != null)
			{
				Rectangle a_ = this.a;
				a_.Inflate(-6, -6);
				a_.X++;
				a_.Y++;
				JNSDL.a(g, this.a.m().Icon, a_, true, SystemColors.Window, this.a.j());
			}
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0005D454 File Offset: 0x0005B654
		public override void Invalidate()
		{
			if (this.a != null)
			{
				this.a.Invalidate(this.a.b);
				this.a.Update();
				if (this.a.a != null)
				{
					this.a.a.f();
				}
			}
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0005D4A8 File Offset: 0x0005B6A8
		internal new void a()
		{
			if (!this.a.ControlBoxMenu.SuperTipSettings.IsEmpty)
			{
				this.a.a.InitialDelay = 900;
				if (this.a.SuperTipDelay <= 0)
				{
					this.a.a.ShowAlways = true;
				}
				else
				{
					this.a.a.ShowAlways = false;
					this.a.a.AutoPopDelay = this.a.SuperTipDelay;
				}
				this.a.a.BodyWidth = this.a.SuperTipWidth;
				this.a.a.Office2007ColorScheme = JNSDL.a(this.a.Office2007ColorScheme);
				this.a.a.Office2007CustomColor = this.a.Office2007CustomColor;
				this.a.a.Show(this.a.ControlBoxMenu.SuperTipSettings, this.a, Cursor.Position, this.a.SuperTipDelay);
			}
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0005D5BD File Offset: 0x0005B7BD
		internal new void b()
		{
			if (!this.a.ControlBoxMenu.SuperTipSettings.IsEmpty)
			{
				this.a.a.HideActiveToolTip();
			}
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0005D5E8 File Offset: 0x0005B7E8
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			int num = (int)textRenderer.a(g, keyTip, font, 0, 0).Width;
			Rectangle b = this.a.b;
			int x = b.X + (b.Width - num) / 2;
			int y = b.Y + b.Height / 2 - 8;
			return new Point(x, y);
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0005D647 File Offset: 0x0005B847
		void JNSJ.DropDown(bool selectFirstItem)
		{
			this.a.ah();
		}

		// Token: 0x04000703 RID: 1795
		private new Ribbon a;

		// Token: 0x04000704 RID: 1796
		private new bool a;
	}
}
