using System;
using System.Linq.Expressions;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity.Fluent
{
	// Token: 0x020000AF RID: 175
	public interface IMapProperty<TTarget, TSource, TProperty>
	{
		// Token: 0x060003DE RID: 990
		IPropertyAndFinishPolicyBuilding<TTarget, TSource> To(Expression<Func<TSource, TProperty>> mappingExpression);
	}
}
