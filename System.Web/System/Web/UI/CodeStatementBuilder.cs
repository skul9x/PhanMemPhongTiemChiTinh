using System;
using System.CodeDom;

namespace System.Web.UI
{
	// Token: 0x02000256 RID: 598
	public abstract class CodeStatementBuilder : ControlBuilder
	{
		// Token: 0x06001B9E RID: 7070
		public abstract CodeStatement BuildStatement(CodeArgumentReferenceExpression writerReferenceExpression);
	}
}
