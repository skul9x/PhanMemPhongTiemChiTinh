using System;
using System.Windows.Forms;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x0200002F RID: 47
	internal class JNSB : Control.ControlAccessibleObject
	{
		// Token: 0x06000A01 RID: 2561 RVA: 0x000330DF File Offset: 0x000312DF
		internal JNSB(JNSE item, Control controlOwner) : base(controlOwner)
		{
			this.a = item;
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x000330EF File Offset: 0x000312EF
		internal UICommand a()
		{
			return this.a.a;
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x000330FC File Offset: 0x000312FC
		public override AccessibleRole Role
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a();
				}
				return base.Role;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x00033118 File Offset: 0x00031318
		public override AccessibleStates State
		{
			get
			{
				if (this.a.a() != AccessibleRole.MenuItem || !this.a.c())
				{
					return AccessibleStates.Default;
				}
				if (!this.a.b())
				{
					return AccessibleStates.Unavailable | AccessibleStates.Focused;
				}
				if (this.a() != null && this.a.a.IsChecked)
				{
					return AccessibleStates.Focused | AccessibleStates.Checked;
				}
				return AccessibleStates.Focused;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x00033174 File Offset: 0x00031374
		public override string Name
		{
			get
			{
				if (this.a() != null)
				{
					string result;
					if (this.a.a() == AccessibleRole.ToolTip)
					{
						result = this.a().ToolTipText;
					}
					else
					{
						result = this.a.a.Replace(global::a.a("ᒏ"), global::a.a(""));
					}
					return result;
				}
				return global::a.a("");
			}
		}

		// Token: 0x040002C2 RID: 706
		private JNSE a;
	}
}
