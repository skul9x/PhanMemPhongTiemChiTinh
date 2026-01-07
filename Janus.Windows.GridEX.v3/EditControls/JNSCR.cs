using System;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x02000039 RID: 57
	internal class JNSCR : MaskEdit
	{
		// Token: 0x06000B6A RID: 2922 RVA: 0x00056A10 File Offset: 0x00054C10
		internal JNSCR() : base(false)
		{
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x00056A1C File Offset: 0x00054C1C
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool IsInputKey(Keys keyData)
		{
			Control control = JNSDI.b(this);
			return ((control != null && control is JNST) || (keyData != Keys.Up && keyData != Keys.Down && keyData != Keys.Return)) && base.IsInputKey(keyData);
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x00056A54 File Offset: 0x00054C54
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				if (!base.Multiline && base.TextAlign == HorizontalAlignment.Left)
				{
					if ((createParams.Style & 64) != 0)
					{
						createParams.Style ^= 64;
					}
					createParams.Style |= 132;
				}
				return createParams;
			}
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00056AA5 File Offset: 0x00054CA5
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			if (!this.Multiline && (e.KeyChar == '\n' || e.KeyChar == '\r'))
			{
				e.Handled = true;
			}
			base.OnKeyPress(e);
		}
	}
}
