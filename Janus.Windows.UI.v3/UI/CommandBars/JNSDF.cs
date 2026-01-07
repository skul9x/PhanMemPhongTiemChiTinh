using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000BD RID: 189
	internal class JNSDF
	{
		// Token: 0x060016FA RID: 5882 RVA: 0x000946CE File Offset: 0x000928CE
		internal JNSDF(UICommandManager commandManager, UICommand dragCommand) : this(commandManager, dragCommand, null, Rectangle.Empty)
		{
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x000946E0 File Offset: 0x000928E0
		internal JNSDF(UICommandManager commandManager, UICommand dragCommand, UICommandCollection collectionOwner, Rectangle itemBounds)
		{
			this.a = itemBounds;
			this.a = collectionOwner;
			if (this.a == null)
			{
				this.b = true;
			}
			else
			{
				this.a = Cursor.Position;
			}
			this.a = commandManager;
			this.a = dragCommand;
			this.a = (Control.ModifierKeys == Keys.Control && dragCommand.CommandType != CommandType.ControlContainer);
			Cursor cursor;
			if (this.a == null || this.a)
			{
				cursor = this.a(global::a.a("ᒽᓘᓘᓕᒫᓊᓛᒭᓛᓊᓐ"));
			}
			else
			{
				cursor = this.a(global::a.a("ᒽᓘᓘᓕᒫᓊᓛᒶᓘᓟᓎ"));
			}
			if (cursor != null)
			{
				this.a = JNSBI.d(cursor.Handle);
			}
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x000947C0 File Offset: 0x000929C0
		private bool a()
		{
			if (this.b)
			{
				return true;
			}
			Point position = Cursor.Position;
			Size dragSize = SystemInformation.DragSize;
			Rectangle rectangle = new Rectangle(this.a.X - dragSize.Width, this.a.Y - dragSize.Height, dragSize.Width * 2, dragSize.Height * 2);
			if (!rectangle.Contains(position.X, position.Y))
			{
				this.b = true;
			}
			return this.b;
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x00094848 File Offset: 0x00092A48
		internal void a()
		{
			JNSBI.b b = default(JNSBI.b);
			bool flag = false;
			while (!flag)
			{
				if (JNSBI.a())
				{
					while (!flag && JNSBI.a(ref b, 0, 0U, 0U, 0U))
					{
						bool flag2 = false;
						int num = b.a;
						if (num <= 32)
						{
							if (num != 6 && num != 28)
							{
								if (num == 32)
								{
									flag2 = true;
								}
							}
							else
							{
								this.a(true);
								flag = true;
							}
						}
						else
						{
							if (num <= 261)
							{
								switch (num)
								{
								case 161:
								case 164:
								case 167:
								case 171:
									break;
								case 162:
								case 165:
								case 168:
								case 172:
									this.a(true);
									flag2 = true;
									goto IL_1EE;
								case 163:
								case 166:
								case 169:
								case 170:
									goto IL_1EE;
								default:
									switch (num)
									{
									case 256:
										if ((int)b.b == 91)
										{
											this.a(true);
											flag = true;
										}
										else if ((int)b.b == 27)
										{
											this.a(true);
											flag = true;
										}
										else if ((int)b.b == 17)
										{
											this.a = true;
											this.a(Cursor.Position);
										}
										flag2 = true;
										goto IL_1EE;
									case 257:
									case 260:
										if ((int)b.b == 17)
										{
											this.a = false;
											this.a(Cursor.Position);
										}
										flag2 = true;
										goto IL_1EE;
									case 258:
									case 259:
										goto IL_1EE;
									case 261:
										flag2 = true;
										goto IL_1EE;
									default:
										goto IL_1EE;
									}
									break;
								}
							}
							else
							{
								switch (num)
								{
								case 512:
									if (this.a())
									{
										this.a(Cursor.Position);
									}
									flag2 = true;
									goto IL_1EE;
								case 513:
								case 516:
								case 519:
								case 523:
									break;
								case 514:
									this.a(false);
									flag = true;
									goto IL_1EE;
								case 515:
								case 518:
								case 521:
								case 522:
									goto IL_1EE;
								case 517:
								case 520:
								case 524:
									flag2 = true;
									goto IL_1EE;
								default:
									if (num != 675)
									{
										goto IL_1EE;
									}
									flag2 = true;
									goto IL_1EE;
								}
							}
							flag2 = true;
						}
						IL_1EE:
						if (flag2)
						{
							JNSBI.b b2 = default(JNSBI.b);
							JNSBI.a(ref b2, IntPtr.Zero, 0U, 0U);
						}
						else if (JNSBI.a(ref b, IntPtr.Zero, 0U, 0U))
						{
							JNSBI.a(ref b);
							JNSBI.b(ref b);
						}
					}
				}
			}
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x00094A98 File Offset: 0x00092C98
		private Cursor a(string A_1)
		{
			if (A_1 == global::a.a("ᒽᓘᓘᓕᒫᓊᓛᒭᓛᓊᓐ"))
			{
				if (this.a == null)
				{
					Stream stream = new MemoryStream(JNSAC.c());
					this.a = new Cursor(stream);
					stream.Close();
				}
				return this.a;
			}
			if (A_1 == global::a.a("ᒽᓘᓘᓕᒫᓊᓛᒲᓗᓟᓊᓕᓒᓍᒭᓛᓊᓐ"))
			{
				if (this.b == null)
				{
					Stream stream = new MemoryStream(JNSAC.d());
					this.b = new Cursor(stream);
					stream.Close();
				}
				return this.b;
			}
			if (A_1 == global::a.a("ᒽᓘᓘᓕᒫᓊᓛᒶᓘᓟᓎ"))
			{
				if (this.c == null)
				{
					Stream stream = new MemoryStream(JNSAC.e());
					this.c = new Cursor(stream);
					stream.Close();
				}
				return this.c;
			}
			return null;
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x00094B74 File Offset: 0x00092D74
		public void a(Point A_1)
		{
			UICommandBar uicommandBar = null;
			if (this.a != null && this.a.e(A_1))
			{
				uicommandBar = this.a;
			}
			if (uicommandBar == null)
			{
				foreach (object obj in this.a.CommandBars)
				{
					UICommandBar uicommandBar2 = (UICommandBar)obj;
					if (uicommandBar2.e(A_1))
					{
						uicommandBar = uicommandBar2;
						break;
					}
				}
			}
			Cursor cursor;
			if (uicommandBar != null)
			{
				if (this.a != uicommandBar)
				{
					if (this.a != null)
					{
						this.a.h(-1);
						this.a.a(null);
					}
					else
					{
						foreach (object obj2 in this.a.CommandBars)
						{
							UICommandBar uicommandBar3 = (UICommandBar)obj2;
							if (uicommandBar3 != uicommandBar)
							{
								uicommandBar3.a(null);
							}
						}
					}
					this.a = uicommandBar;
				}
				if (this.a == null || this.a)
				{
					cursor = this.a(global::a.a("ᒽᓘᓘᓕᒫᓊᓛᒭᓛᓊᓐ"));
				}
				else
				{
					cursor = this.a(global::a.a("ᒽᓘᓘᓕᒫᓊᓛᒶᓘᓟᓎ"));
				}
				if (cursor != null)
				{
					JNSBI.d(cursor.Handle);
				}
				uicommandBar.a(this.a, A_1, this.a, this.a);
				return;
			}
			if (this.a != null)
			{
				this.a.aS();
				this.a = null;
			}
			cursor = this.a(global::a.a("ᒽᓘᓘᓕᒫᓊᓛᒲᓗᓟᓊᓕᓒᓍᒭᓛᓊᓐ"));
			if (cursor != null)
			{
				JNSBI.d(cursor.Handle);
			}
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x00094D34 File Offset: 0x00092F34
		public void a(bool A_1)
		{
			if (this.a != IntPtr.Zero)
			{
				JNSBI.d(this.a);
			}
			if (!this.a())
			{
				return;
			}
			if (!A_1)
			{
				Point position = Cursor.Position;
				if (this.a.Contains(position))
				{
					return;
				}
				if (this.a != null)
				{
					if (this.a.e(position))
					{
						this.a.b(this.a, position, this.a, this.a);
						return;
					}
					if (this.a != null && !this.a)
					{
						this.a.Remove(this.a);
						this.a.a(null);
					}
					this.a.h(-1);
					this.a.a(null);
					return;
				}
				else if (this.a != null && !this.a)
				{
					if (this.a.l())
					{
						this.a.Visible = InheritableBoolean.False;
						if (this.a.a is UICommandBar && ((UICommandBar)this.a.a).ap())
						{
							this.a.a(null);
							this.a.r();
							return;
						}
					}
					this.a.Remove(this.a);
					this.a.a(null);
					return;
				}
			}
			else
			{
				foreach (object obj in this.a.CommandBars)
				{
					UICommandBar uicommandBar = (UICommandBar)obj;
					uicommandBar.h(-1);
					uicommandBar.a(null);
				}
			}
		}

		// Token: 0x040008DF RID: 2271
		private bool a;

		// Token: 0x040008E0 RID: 2272
		private Rectangle a = Rectangle.Empty;

		// Token: 0x040008E1 RID: 2273
		private UICommandCollection a;

		// Token: 0x040008E2 RID: 2274
		private UICommand a;

		// Token: 0x040008E3 RID: 2275
		private UICommandManager a;

		// Token: 0x040008E4 RID: 2276
		private IntPtr a = IntPtr.Zero;

		// Token: 0x040008E5 RID: 2277
		private bool b;

		// Token: 0x040008E6 RID: 2278
		private Point a = Point.Empty;

		// Token: 0x040008E7 RID: 2279
		private Cursor a;

		// Token: 0x040008E8 RID: 2280
		private Cursor b;

		// Token: 0x040008E9 RID: 2281
		private Cursor c;

		// Token: 0x040008EA RID: 2282
		private UICommandBar a;
	}
}
