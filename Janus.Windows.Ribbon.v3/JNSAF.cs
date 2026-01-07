using System;
using System.Collections.Generic;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000089 RID: 137
	internal interface JNSAF
	{
		// Token: 0x06000C48 RID: 3144
		bool MoveRight(JNSD selectedItem);

		// Token: 0x06000C49 RID: 3145
		bool MoveLeft(JNSD selectedItem);

		// Token: 0x06000C4A RID: 3146
		bool MoveDown(JNSD selectedItem);

		// Token: 0x06000C4B RID: 3147
		bool MoveUp(JNSD selectedItem);

		// Token: 0x06000C4C RID: 3148
		bool MoveNext(JNSD selectedItem);

		// Token: 0x06000C4D RID: 3149
		bool MovePrevious(JNSD selectedItem);

		// Token: 0x06000C4E RID: 3150
		void RemoveControls();

		// Token: 0x06000C4F RID: 3151
		CommandBase GetCommandAt(int x, int y);

		// Token: 0x06000C50 RID: 3152
		JNSD GetCommandLayoutItem(CommandBase command);

		// Token: 0x06000C51 RID: 3153
		bool SelectFirstItem();

		// Token: 0x06000C52 RID: 3154
		bool SelectLastItem();

		// Token: 0x06000C53 RID: 3155
		void AddKeyTips(Graphics g, JNSF textRenderer, Font font, IList<JNSCY> keyTips, bool showToolTip);
	}
}
