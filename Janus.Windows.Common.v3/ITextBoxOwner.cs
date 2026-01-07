using System;
using System.Windows.Forms;

namespace Janus.Windows.Common
{
	// Token: 0x02000039 RID: 57
	public interface ITextBoxOwner
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060002A8 RID: 680
		TextBox TextBoxControl { get; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060002A9 RID: 681
		// (set) Token: 0x060002AA RID: 682
		bool UseDefaultMenu { get; set; }
	}
}
