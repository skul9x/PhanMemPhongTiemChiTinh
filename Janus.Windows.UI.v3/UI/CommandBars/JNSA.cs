using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000010 RID: 16
	internal interface JNSA
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060003D5 RID: 981
		bool IsInitializing { get; }

		// Token: 0x060003D6 RID: 982
		UICommandManager GetCommandManager();

		// Token: 0x060003D7 RID: 983
		ImageList GetImageList(bool smallIcons, UICommand cmd);

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060003D8 RID: 984
		ISite OwnerSite { get; }

		// Token: 0x060003D9 RID: 985
		void OnInvalidateCommand();

		// Token: 0x060003DA RID: 986
		void OnCommandMouseLeave(CommandEventArgs e);

		// Token: 0x060003DB RID: 987
		void OnCommandCollapsed(CommandEventArgs e);

		// Token: 0x060003DC RID: 988
		void OnCommandExpanded(CommandEventArgs e);

		// Token: 0x060003DD RID: 989
		void OnCommandClicked(CommandEventArgs e);

		// Token: 0x060003DE RID: 990
		void OnCommandPopUp(CommandEventArgs e);

		// Token: 0x060003DF RID: 991
		void OnCommandAdded(JNSCI e);

		// Token: 0x060003E0 RID: 992
		void OnCommandRemoved(JNSCI e);

		// Token: 0x060003E1 RID: 993
		void OnCommandCloseUp(CommandEventArgs e);

		// Token: 0x060003E2 RID: 994
		void OnCommandHover(CommandEventArgs e);

		// Token: 0x060003E3 RID: 995
		void OnCommandControlValueChanged(CommandEventArgs e);

		// Token: 0x060003E4 RID: 996
		void OnCommandClosing(CommandClosingEventArgs e);
	}
}
