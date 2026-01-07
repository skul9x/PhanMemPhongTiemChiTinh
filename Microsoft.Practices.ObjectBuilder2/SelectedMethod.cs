using System;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200002C RID: 44
	public class SelectedMethod : SelectedMemberWithParameters<MethodInfo>
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00003EDE File Offset: 0x00002EDE
		public SelectedMethod(MethodInfo method) : base(method)
		{
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00003EE7 File Offset: 0x00002EE7
		public MethodInfo Method
		{
			get
			{
				return base.MemberInfo;
			}
		}
	}
}
