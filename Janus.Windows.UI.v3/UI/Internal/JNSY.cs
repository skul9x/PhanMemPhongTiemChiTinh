using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x020000D0 RID: 208
	internal interface JNSY
	{
		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001880 RID: 6272
		// (set) Token: 0x06001881 RID: 6273
		JNSCZ ChildMenu { get; set; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001882 RID: 6274
		UICommandCollection Commands { get; }

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001883 RID: 6275
		UICommandManager CommandManagerOwner { get; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001884 RID: 6276
		Size SmallImageSize { get; }

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001885 RID: 6277
		Size LargeImageSize { get; }

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001886 RID: 6278
		bool UseSmallImages { get; }

		// Token: 0x06001887 RID: 6279
		ImageList ImageList(UICommand cmd);

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001888 RID: 6280
		VisualStyle RealStyle { get; }

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001889 RID: 6281
		Office2007ColorScheme Office2007ColorScheme { get; }

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x0600188A RID: 6282
		Color Office2007CustomColor { get; }

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x0600188B RID: 6283
		DropDownAnimation RealAnimation { get; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x0600188C RID: 6284
		bool CanUseThemes { get; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x0600188D RID: 6285
		Font Font { get; }

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x0600188E RID: 6286
		// (set) Token: 0x0600188F RID: 6287
		Point MousePoint { get; set; }

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001890 RID: 6288
		Form FindForm { get; }

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06001891 RID: 6289
		// (set) Token: 0x06001892 RID: 6290
		UICommand SelectedCommand { get; set; }

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06001893 RID: 6291
		bool ShowToolTips { get; }

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001894 RID: 6292
		// (set) Token: 0x06001895 RID: 6293
		bool ShowInfrequentItems { get; set; }
	}
}
