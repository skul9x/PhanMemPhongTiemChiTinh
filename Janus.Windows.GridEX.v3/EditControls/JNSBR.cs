using System;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x02000050 RID: 80
	internal class JNSBR : JNSBD
	{
		// Token: 0x06000E5D RID: 3677 RVA: 0x0005F8EA File Offset: 0x0005DAEA
		internal JNSBR(JNSD editContainer, Control customControl) : base(editContainer)
		{
			this.a = customControl;
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x0005F8FA File Offset: 0x0005DAFA
		protected override Control CreateEditControl()
		{
			if (this.a != null)
			{
				this.a.Visible = true;
			}
			return this.a;
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x0005F916 File Offset: 0x0005DB16
		public override void Destroy()
		{
			if (this.a != null && this.a.Parent == base.a())
			{
				this.a.Parent = null;
				this.a.Visible = false;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x0005F94B File Offset: 0x0005DB4B
		public override EditType EditType
		{
			get
			{
				return EditType.Custom;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x0005F94F File Offset: 0x0005DB4F
		public override TextBox EditTextBox
		{
			get
			{
				if (this.a is TextBox)
				{
					return (TextBox)this.a;
				}
				return null;
			}
		}

		// Token: 0x040004BD RID: 1213
		private Control a;
	}
}
