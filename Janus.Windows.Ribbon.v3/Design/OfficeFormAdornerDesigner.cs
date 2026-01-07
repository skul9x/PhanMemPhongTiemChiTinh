using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000EE RID: 238
	public class OfficeFormAdornerDesigner : ComponentDesigner
	{
		// Token: 0x06000FC4 RID: 4036 RVA: 0x0006B5B8 File Offset: 0x000697B8
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.a = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (this.a != null)
			{
				this.a.LoadComplete += this.a;
				this.a = (OfficeFormAdorner)base.Component;
				if (this.a.Form == null && this.a.RootComponent is Form)
				{
					this.a.Form = (Form)this.a.RootComponent;
				}
			}
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0006B651 File Offset: 0x00069851
		protected override void Dispose(bool disposing)
		{
			if (this.a != null)
			{
				this.a.LoadComplete -= this.a;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0006B679 File Offset: 0x00069879
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a != null && this.a.a != null)
			{
				((JNSBR)this.a.a).b(null, EventArgs.Empty);
			}
		}

		// Token: 0x04000833 RID: 2099
		private OfficeFormAdorner a;

		// Token: 0x04000834 RID: 2100
		private IDesignerHost a;
	}
}
