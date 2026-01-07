using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using \u0017\u0004\u0002;

namespace C1.C1Excel.Design
{
	// Token: 0x02000003 RID: 3
	internal class C1XLBookDesigner : ComponentDesigner
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00004008 File Offset: 0x00000808
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.Verbs.Add(new DesignerVerb(\u0019\u0004\u0002.\u0086\u0005\u0002("About C1Excel..."), new EventHandler(this.ShowAboutBox)));
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00004038 File Offset: 0x00000838
		private void ShowAboutBox(object sender, EventArgs e)
		{
			C1XLBook c1XLBook = (C1XLBook)base.Component;
			c1XLBook.ShowAboutBox();
		}
	}
}
