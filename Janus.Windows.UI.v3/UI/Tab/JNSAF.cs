using System;
using System.Windows.Forms;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Tab
{
	// Token: 0x02000100 RID: 256
	internal class JNSAF : AccessibleObject
	{
		// Token: 0x06001A59 RID: 6745 RVA: 0x000AB072 File Offset: 0x000A9272
		public JNSAF(JNSCD tabItem)
		{
			this.a = tabItem;
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001A5A RID: 6746 RVA: 0x000AB081 File Offset: 0x000A9281
		public override AccessibleRole Role
		{
			get
			{
				if (this.a.a() != null)
				{
					return AccessibleRole.PageTab;
				}
				return AccessibleRole.SpinButton;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001A5B RID: 6747 RVA: 0x000AB095 File Offset: 0x000A9295
		public override AccessibleStates State
		{
			get
			{
				return AccessibleStates.Focused;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001A5C RID: 6748 RVA: 0x000AB098 File Offset: 0x000A9298
		public override string Name
		{
			get
			{
				if (this.a != null)
				{
					string text = this.a.a().Text;
					return text.Replace(global::a.a("ᒏ"), global::a.a(""));
				}
				return global::a.a("");
			}
		}

		// Token: 0x04000B0B RID: 2827
		private JNSCD a;
	}
}
