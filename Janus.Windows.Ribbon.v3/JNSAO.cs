using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000042 RID: 66
	internal class JNSAO : JNSD, JNST
	{
		// Token: 0x06000825 RID: 2085 RVA: 0x000380DE File Offset: 0x000362DE
		internal JNSAO(CommandBase command, JNSAG owner, JNSD layoutItemOwner) : base(command, owner, layoutItemOwner)
		{
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x000380E9 File Offset: 0x000362E9
		public new int a()
		{
			if (this.a != null)
			{
				return this.a.Count;
			}
			return 0;
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00038100 File Offset: 0x00036300
		internal new JNSD a()
		{
			return this.a;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00038108 File Offset: 0x00036308
		internal new void a(JNSD A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Hot = false;
					if (this.a.a() is JNSP)
					{
						((JNSP)this.a.a()).InvokeMouseLeave();
					}
				}
				if (A_1 != null && A_1.a() is JNSP)
				{
					((JNSP)A_1.a()).InvokeMouseEnter();
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.Hot = true;
				}
				if (base.a().Ribbon != null)
				{
					base.a().Ribbon.d(this.a);
					return;
				}
			}
			else if (this.a != null && !this.a.Hot)
			{
				this.a.Hot = true;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x000381DC File Offset: 0x000363DC
		// (set) Token: 0x0600082A RID: 2090 RVA: 0x000381E4 File Offset: 0x000363E4
		public override bool Hot
		{
			get
			{
				return base.Hot;
			}
			set
			{
				if (value != base.Hot)
				{
					if (!value)
					{
						this.a(null);
					}
					base.Hot = value;
				}
			}
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00038200 File Offset: 0x00036400
		public override void OnMouseUp(MouseEventArgs e)
		{
			JNSD jnsd = this.a(e.X, e.Y);
			if (jnsd != null)
			{
				jnsd.OnMouseUp(e);
			}
			if (e.Button == MouseButtons.Right && this == base.a().MouseDownItem)
			{
				base.a().ShowQuickCustomizeMenu(base.a());
			}
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00038258 File Offset: 0x00036458
		public override void OnMouseDown(MouseEventArgs e)
		{
			JNSD jnsd = this.a(e.X, e.Y);
			if (jnsd != null && jnsd.CommandType != CommandType.Separator)
			{
				base.a().MouseDownItem = jnsd;
			}
			else
			{
				base.a().MouseDownItem = this;
			}
			if (jnsd != null && e.Button == MouseButtons.Left)
			{
				jnsd.Pushed = true;
			}
			if (jnsd != null)
			{
				jnsd.OnMouseDown(e);
				return;
			}
			base.a().MouseDownItem = this;
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x000382D0 File Offset: 0x000364D0
		public override void OnMouseMove(MouseEventArgs e)
		{
			JNSD jnsd = this.a(e.X, e.Y);
			if (e.Button != MouseButtons.None && jnsd != base.a().MouseDownItem)
			{
				this.a(null);
				return;
			}
			this.a(jnsd);
			if (jnsd != null)
			{
				jnsd.OnMouseMove(e);
			}
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00038320 File Offset: 0x00036520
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

		// Token: 0x0600082F RID: 2095 RVA: 0x00038384 File Offset: 0x00036584
		public new void a()
		{
			if (base.a() != null && base.a().ParentControl != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd is JNSAV)
					{
						Control control = ((JNSAV)jnsd).a();
						if (base.a().ParentControl.Controls.Contains(control))
						{
							base.a().ParentControl.Controls.Remove(control);
						}
					}
					else if (jnsd is JNSAF)
					{
						((JNSAF)jnsd).RemoveControls();
					}
				}
			}
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0003843C File Offset: 0x0003663C
		public new JNSD a(CommandBase A_1)
		{
			switch (A_1.CommandType)
			{
			case CommandType.LargeButton:
			case CommandType.SmallButton:
				return new JNSE((ButtonCommand)A_1, base.a(), this);
			case CommandType.DropDownButton:
				return new JNSK((DropDownCommand)A_1, base.a(), this);
			case CommandType.ButtonGroup:
				return new JNSDF(A_1, base.a(), this);
			case CommandType.ContainerControl:
				return new JNSAV((ContainerControlCommand)A_1, base.a(), this);
			case CommandType.Box:
				return new JNSAP(A_1 as CommandBox, base.a(), this);
			case CommandType.Gallery:
			{
				if (base.a() is JNSCU)
				{
					Gallery gallery = A_1 as Gallery;
					int num = gallery.MinGalleryColumns;
					if (num <= 0)
					{
						num = gallery.MaxGalleryColumns;
					}
					return new JNSBT(A_1 as Gallery, base.a(), this, num);
				}
				Gallery gallery2 = A_1 as Gallery;
				int num2 = gallery2.MinGalleryColumns;
				if (num2 <= 0)
				{
					num2 = gallery2.MaxGalleryColumns;
				}
				return new JNSBT(A_1 as Gallery, base.a(), this, num2);
			}
			case CommandType.Separator:
				return new JNSH(A_1, base.a(), this);
			case CommandType.Label:
				return new JNSAS(A_1 as LabelCommand, base.a(), this);
			}
			return null;
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00038578 File Offset: 0x00036778
		public new int a(JNSD A_1, int A_2)
		{
			switch (A_1.CommandType)
			{
			case CommandType.LargeButton:
			case CommandType.Gallery:
			case CommandType.Separator:
				return A_2;
			case CommandType.SmallButton:
				return base.a().SmallItemHeight;
			case CommandType.ButtonGroup:
				return ((JNSDF)A_1).a(A_2);
			case CommandType.ContainerControl:
			{
				if (!(A_1 is JNSAV) || ((JNSAV)A_1).a() == null)
				{
					return base.a().SmallItemHeight;
				}
				int num = ((JNSAV)A_1).a().Height;
				if (num < base.a().SmallItemHeight)
				{
					return base.a().SmallItemHeight;
				}
				if (num > A_2)
				{
					num = A_2;
				}
				return num;
			}
			case CommandType.Box:
				return ((JNSAP)A_1).a(A_2);
			}
			if (A_1.a() is LabelCommand && ((LabelCommand)A_1.a).SizeStyle == CommandSizeStyle.Large)
			{
				return A_2;
			}
			return base.a().SmallItemHeight;
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0003866F File Offset: 0x0003686F
		internal virtual JNSM GetDropInfo(Point pt, CommandBase command)
		{
			return null;
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x00038672 File Offset: 0x00036872
		bool JNST.CanAddCommand(CommandType commandType)
		{
			return true;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00038678 File Offset: 0x00036878
		void JNST.AddNewCommand(CommandBase command, bool editItem)
		{
			JNSQ jnsq = base.a() as JNSQ;
			if (jnsq != null)
			{
				if (base.a().Ribbon != null)
				{
					base.a().Ribbon.a(base.a(), global::a.a("ᒴᓎᓢ"));
				}
				jnsq.Commands.Add(command);
			}
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x000386CD File Offset: 0x000368CD
		Point JNST.PointToScreen(Point clientPoint)
		{
			return base.a().PointToScreen(clientPoint);
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x000386DB File Offset: 0x000368DB
		Control JNST.Control
		{
			get
			{
				return base.a().Ribbon;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x000386E8 File Offset: 0x000368E8
		ImageList JNST.DesingerImageList
		{
			get
			{
				if (base.a() != null && this.a.Ribbon != null)
				{
					return this.a.Ribbon.e;
				}
				return null;
			}
		}

		// Token: 0x040004D5 RID: 1237
		public new IList<JNSD> a;

		// Token: 0x040004D6 RID: 1238
		private new JNSD a;
	}
}
