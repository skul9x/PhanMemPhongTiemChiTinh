using System;
using System.Linq.Expressions;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity.Fluent
{
	// Token: 0x020000AD RID: 173
	public interface IPropertyPolicyBuilding<TTarget, TSource>
	{
		// Token: 0x060003DD RID: 989
		IMapProperty<TTarget, TSource, TProperty> SetProperty<TProperty>(Expression<Func<TTarget, TProperty>> propertyAccessExpression);
	}
}
