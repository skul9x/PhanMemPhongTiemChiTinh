using System;
using System.Collections;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200002B RID: 43
	internal interface JNSL
	{
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000954 RID: 2388
		GridEXRow GridEXRow { get; }

		// Token: 0x06000955 RID: 2389
		Rectangle GetItemRect(Rectangle rect);

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000956 RID: 2390
		GridEXTable Table { get; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000957 RID: 2391
		IList Items { get; }
	}
}
