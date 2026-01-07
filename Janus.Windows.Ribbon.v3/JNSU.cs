using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000058 RID: 88
	internal class JNSU : JNSD, JNST
	{
		// Token: 0x0600091D RID: 2333 RVA: 0x0003E6E1 File Offset: 0x0003C8E1
		public JNSU(CommandCollection commands, JNSAG owner, JNSAM menuOwner, int smallItemHeight, ControlBoxPanelType panelType) : base(null, owner, null)
		{
			this.a = commands;
			this.a = menuOwner;
			this.a = smallItemHeight;
			this.a = panelType;
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0003E70A File Offset: 0x0003C90A
		public new void a()
		{
			this.a = null;
			this.a = null;
			this.a = null;
			this.a = null;
			base.a(null);
			this.a.Clear();
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0003E73A File Offset: 0x0003C93A
		bool JNST.CanAddCommand(CommandType commandType)
		{
			return this.a != ControlBoxPanelType.Bottom || commandType == CommandType.SmallButton;
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0003E74C File Offset: 0x0003C94C
		void JNST.AddNewCommand(CommandBase command, bool editItem)
		{
			if (this.a != null)
			{
				this.a.a(command, this.a, editItem);
			}
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0003E769 File Offset: 0x0003C969
		Point JNST.PointToScreen(Point clientPoint)
		{
			if (this.a != null)
			{
				return this.a.PointToScreen(clientPoint);
			}
			return clientPoint;
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x0003E781 File Offset: 0x0003C981
		Control JNST.Control
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x0003E789 File Offset: 0x0003C989
		ImageList JNST.DesingerImageList
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a().e;
				}
				return null;
			}
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0003E7A5 File Offset: 0x0003C9A5
		public new JNSBN a()
		{
			if (this.a == null)
			{
				this.a = new JNSBN(base.a(), this, false);
			}
			return this.a;
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0003E7C8 File Offset: 0x0003C9C8
		public new void a(JNSBN A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Dispose();
				}
				this.a = A_1;
			}
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0003E7ED File Offset: 0x0003C9ED
		internal new JNSD a()
		{
			return this.a;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0003E7F5 File Offset: 0x0003C9F5
		internal new void a(JNSD A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0003E80D File Offset: 0x0003CA0D
		internal new JNSD b()
		{
			return this.b;
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0003E815 File Offset: 0x0003CA15
		internal new void b(JNSD A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0003E830 File Offset: 0x0003CA30
		protected new JNSD a(CommandBase A_1)
		{
			if (A_1 == this.a.b)
			{
				CommandSizeStyle sizeStyle = CommandSizeStyle.Small;
				if (A_1 is ButtonCommand && this.a == ControlBoxPanelType.Left)
				{
					sizeStyle = CommandSizeStyle.Large;
				}
				this.a.a = new JNSDN(A_1, this.a, sizeStyle);
				return this.a.a;
			}
			CommandType commandType = A_1.CommandType;
			if (commandType == CommandType.ContainerControl)
			{
				return new JNSAW(A_1 as ContainerControlCommand, base.a());
			}
			switch (commandType)
			{
			case CommandType.Gallery:
				return new JNSCG(A_1 as Gallery, base.a(), -1, this.a);
			case CommandType.Separator:
			{
				JNSDB jnsdb = new JNSDB(A_1, base.a());
				if (this.a == ControlBoxPanelType.Right)
				{
					jnsdb.a = true;
				}
				return jnsdb;
			}
			default:
				if (this.a == ControlBoxPanelType.Left)
				{
					return new JNSCN(A_1 as ButtonCommand, base.a());
				}
				if (this.a == ControlBoxPanelType.Bottom)
				{
					return new JNSDO(A_1 as ButtonCommand, base.a(), this.a.a.SmallImageSize);
				}
				return new JNSBH(A_1 as ButtonCommand, base.a());
			}
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0003E944 File Offset: 0x0003CB44
		protected new int a(JNSD A_1, int A_2)
		{
			if (A_1 is JNSDN)
			{
				return ((JNSDN)A_1).a;
			}
			CommandType commandType = A_1.CommandType;
			switch (commandType)
			{
			case CommandType.LargeButton:
				return ((JNSCN)A_1).a;
			case CommandType.SmallButton:
				return A_2;
			default:
				switch (commandType)
				{
				case CommandType.Gallery:
					return ((JNSCG)A_1).b().Height;
				case CommandType.Separator:
					if (A_1 is JNSBO)
					{
						return 2;
					}
					return ((JNSDB)A_1).a(this.a.Font);
				default:
					return A_2;
				}
				break;
			}
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0003E9D4 File Offset: 0x0003CBD4
		public new int a(int A_1)
		{
			int num = 0;
			if (this.a == ControlBoxPanelType.Bottom)
			{
				return A_1;
			}
			foreach (JNSD a_ in this.a)
			{
				num += this.a(a_, A_1);
			}
			return num;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0003EA34 File Offset: 0x0003CC34
		internal new JNSD a(int A_1, int A_2)
		{
			if (this.a != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.a.Contains(A_1, A_2))
					{
						return jnsd;
					}
				}
			}
			return null;
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0003EA98 File Offset: 0x0003CC98
		internal new JNSD c()
		{
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				JNSD jnsd = this.a[i];
				if (jnsd.CommandType != CommandType.Separator)
				{
					return jnsd;
				}
			}
			return null;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0003EAD8 File Offset: 0x0003CCD8
		public new bool a(char A_1)
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				CommandBase commandBase = this.a[i].a();
				if (commandBase != null && commandBase.HasMnemonic && commandBase.IsEnabled && commandBase.Visible && commandBase is ButtonCommand)
				{
					char c = char.ToLower(((ButtonCommand)commandBase).Mnemonic);
					if (A_1 == c)
					{
						this.a.FocusItem = this.a[i];
						if (this.a.FocusItem.HasChildren)
						{
							this.a.ShowChildMenu(this.a.FocusItem, true);
						}
						else
						{
							this.a.v();
							commandBase.InvokeOnClick();
						}
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0003EBA8 File Offset: 0x0003CDA8
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = new List<JNSD>();
			foreach (object obj in this.a)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (commandBase.Visible)
				{
					JNSD item = this.a(commandBase);
					this.a.Add(item);
				}
			}
			if (this.a.m)
			{
				this.a.Add(this.a());
			}
			int num = 0;
			foreach (JNSD jnsd in this.a)
			{
				jnsd.CalculateFullItemWidth(g, textRenderer, this.a.Font);
				if (this.a == ControlBoxPanelType.Bottom)
				{
					num += jnsd.a + 6;
				}
				else if (jnsd.a > num)
				{
					num = jnsd.a;
				}
			}
			this.a = num;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0003ECC4 File Offset: 0x0003CEC4
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int panelHeight)
		{
			this.a = new Rectangle(left, top, width, panelHeight);
			int num = top;
			if (this.a != ControlBoxPanelType.Bottom)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					JNSD jnsd = this.a[i];
					int num2 = this.a(jnsd, this.a);
					jnsd.ComputeLayout(g, textRenderer, left, num, width, num2);
					if (jnsd is JNSAW && (jnsd.a.Top < this.a.Top || jnsd.a.Bottom > this.a.Bottom))
					{
						((JNSAW)jnsd).a();
					}
					num += num2;
				}
				return;
			}
			int num3 = this.a.Right + 2;
			for (int j = 0; j < this.a.Count; j++)
			{
				JNSD jnsd2 = this.a[j];
				int itemHeight = this.a(jnsd2, this.a);
				num3 -= jnsd2.a;
				jnsd2.ComputeLayout(g, textRenderer, num3, num, jnsd2.a, itemHeight);
				num3 -= 6;
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0003EDEC File Offset: 0x0003CFEC
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			if (this.a == ControlBoxPanelType.Right)
			{
				using (Brush brush = new SolidBrush(colorScheme.cE))
				{
					g.FillRectangle(brush, this.a);
				}
			}
			foreach (JNSD jnsd in this.a)
			{
				Rectangle rectangle = Rectangle.Intersect(clipRectangle, jnsd.a);
				if (rectangle.Width > 0 && rectangle.Height > 0)
				{
					jnsd.Paint(g, textRenderer, colorScheme, font, foreColor, clipRectangle);
				}
			}
		}

		// Token: 0x0400054C RID: 1356
		internal new IList<JNSD> a;

		// Token: 0x0400054D RID: 1357
		private new CommandCollection a;

		// Token: 0x0400054E RID: 1358
		private new JNSAM a;

		// Token: 0x0400054F RID: 1359
		private new int a;

		// Token: 0x04000550 RID: 1360
		private new ControlBoxPanelType a;

		// Token: 0x04000551 RID: 1361
		private new JNSD a;

		// Token: 0x04000552 RID: 1362
		private new JNSD b;

		// Token: 0x04000553 RID: 1363
		private new JNSBN a;
	}
}
