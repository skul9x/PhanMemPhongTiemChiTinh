using System;
using System.ComponentModel;
using System.Windows.Forms.Design;

namespace Janus.Windows.EditControls.Design
{
	// Token: 0x02000124 RID: 292
	public class UIColorPickerDesigner : ControlDesigner
	{
		// Token: 0x06001C72 RID: 7282 RVA: 0x000B4E64 File Offset: 0x000B3064
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.Control.Resize += this.a;
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x000B4E84 File Offset: 0x000B3084
		private void a(object A_1, EventArgs A_2)
		{
			base.RaiseComponentChanged(null, null, null);
		}
	}
}
