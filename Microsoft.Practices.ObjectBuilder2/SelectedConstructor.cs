using System;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200001D RID: 29
	public class SelectedConstructor : SelectedMemberWithParameters<ConstructorInfo>
	{
		// Token: 0x0600007D RID: 125 RVA: 0x00002BFC File Offset: 0x00001BFC
		public SelectedConstructor(ConstructorInfo constructor) : base(constructor)
		{
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002C05 File Offset: 0x00001C05
		public ConstructorInfo Constructor
		{
			get
			{
				return base.MemberInfo;
			}
		}
	}
}
