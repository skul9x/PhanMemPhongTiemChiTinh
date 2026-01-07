using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000015 RID: 21
	internal interface JNSAG
	{
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003F7 RID: 1015
		Control ParentControl { get; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003F8 RID: 1016
		int SmallItemHeight { get; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003F9 RID: 1017
		Size SmallImageSize { get; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003FA RID: 1018
		Size LargeImageSize { get; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003FB RID: 1019
		Font Font { get; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003FC RID: 1020
		JNSDG ColorScheme { get; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003FD RID: 1021
		// (set) Token: 0x060003FE RID: 1022
		JNSD FocusItem { get; set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003FF RID: 1023
		// (set) Token: 0x06000400 RID: 1024
		JNSD MouseDownItem { get; set; }

		// Token: 0x06000401 RID: 1025
		ImageList GetImageList(CommandBase command);

		// Token: 0x06000402 RID: 1026
		ImageList GetLargeImageList(CommandBase command);

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000403 RID: 1027
		int MaxItemRows { get; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000404 RID: 1028
		// (set) Token: 0x06000405 RID: 1029
		JNSD ActiveInputItem { get; set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000406 RID: 1030
		ISite Site { get; }

		// Token: 0x06000407 RID: 1031
		Point PointToScreen(Point clientPoint);

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000408 RID: 1032
		bool UseCompatibleTextRendering { get; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000409 RID: 1033
		RightToLeft RightToLeft { get; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600040A RID: 1034
		bool IsInDesignMode { get; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600040B RID: 1035
		// (set) Token: 0x0600040C RID: 1036
		JNSAM ChildMenu { get; set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600040D RID: 1037
		CommandCollection Commands { get; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600040E RID: 1038
		Form ParentForm { get; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600040F RID: 1039
		// (set) Token: 0x06000410 RID: 1040
		JNSD SelectedItem { get; set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000411 RID: 1041
		bool ShowToolTips { get; }

		// Token: 0x06000412 RID: 1042
		void ShowQuickCustomizeMenu(CommandBase command);

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000413 RID: 1043
		Ribbon Ribbon { get; }
	}
}
