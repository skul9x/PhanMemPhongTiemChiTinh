using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200001C RID: 28
	public class SelectedMemberWithParameters<TMemberInfoType> : SelectedMemberWithParameters
	{
		// Token: 0x0600007B RID: 123 RVA: 0x00002BE5 File Offset: 0x00001BE5
		protected SelectedMemberWithParameters(TMemberInfoType memberInfo)
		{
			this.memberInfo = memberInfo;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002BF4 File Offset: 0x00001BF4
		protected TMemberInfoType MemberInfo
		{
			get
			{
				return this.memberInfo;
			}
		}

		// Token: 0x0400001B RID: 27
		private TMemberInfoType memberInfo;
	}
}
