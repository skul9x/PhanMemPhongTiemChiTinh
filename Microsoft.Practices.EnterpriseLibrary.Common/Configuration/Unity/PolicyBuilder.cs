using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity.Fluent;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000B0 RID: 176
	public class PolicyBuilder<TTarget, TSource> : IPropertyAndFinishPolicyBuilding<TTarget, TSource>, IPropertyPolicyBuilding<TTarget, TSource>, IFinishPoliciesBuilding
	{
		// Token: 0x060003DF RID: 991 RVA: 0x0000AF40 File Offset: 0x00009F40
		public PolicyBuilder(string name, TSource source) : this(NamedTypeBuildKey.Make<TTarget>(name), source)
		{
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000AF4F File Offset: 0x00009F4F
		public PolicyBuilder(NamedTypeBuildKey instanceKey, TSource source)
		{
			this.instanceKey = instanceKey;
			this.source = source;
			this.selectedProperties = new List<SelectedProperty>();
			this.resolverPolicies = new Dictionary<string, IDependencyResolverPolicy>();
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000AF7B File Offset: 0x00009F7B
		public PolicyBuilder(string name, TSource source, Expression<Func<TSource, TTarget>> creationExpression) : this(NamedTypeBuildKey.Make<TTarget>(name), source, creationExpression)
		{
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000AF8C File Offset: 0x00009F8C
		public PolicyBuilder(NamedTypeBuildKey instanceKey, TSource source, Expression<Func<TSource, TTarget>> creationExpression)
		{
			Guard.ArgumentNotNull(creationExpression, "creationExpression");
			ParameterExpression parameter = creationExpression.Parameters[0];
			this.instanceKey = instanceKey;
			this.source = source;
			this.selectedProperties = new List<SelectedProperty>();
			this.resolverPolicies = new Dictionary<string, IDependencyResolverPolicy>();
			NewExpression newExpression = creationExpression.Body as NewExpression;
			if (newExpression != null)
			{
				this.InitializeForCreationWithConstructor(newExpression, parameter);
				return;
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionSuppliedCreationExpressionIsNotNewExpression, new object[]
			{
				creationExpression.ToString()
			}), "creationExpression");
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0000B034 File Offset: 0x0000A034
		private void InitializeForCreationWithConstructor(NewExpression newExpression, ParameterExpression parameter)
		{
			ConstructorInfo constructor = newExpression.Constructor;
			SelectedConstructor tempSelectedConstructor = new SelectedConstructor(constructor);
			this.SetUpCallParameters(parameter, newExpression.Arguments, constructor, delegate(string s)
			{
				tempSelectedConstructor.AddParameterKey(s);
			});
			this.selectedConstructor = tempSelectedConstructor;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000B080 File Offset: 0x0000A080
		private void SetUpCallParameters(ParameterExpression parameter, IEnumerable<Expression> argumentExpressions, MethodBase method, PolicyBuilder<TTarget, TSource>.AddParameterKey addParameterKey)
		{
			ParameterInfo[] parameters = method.GetParameters();
			int num = 0;
			foreach (Expression argumentExpression in argumentExpressions)
			{
				Type parameterType = parameters[num++].ParameterType;
				string key = this.AddResolverPolicy(parameterType, argumentExpression, parameter);
				addParameterKey(key);
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0000B0F0 File Offset: 0x0000A0F0
		public IMapProperty<TTarget, TSource, TProperty> SetProperty<TProperty>(Expression<Func<TTarget, TProperty>> propertyAccessExpression)
		{
			this.CheckFinished();
			this.propertyWaitCount++;
			PropertyInfo property = PolicyBuilder<TTarget, TSource>.ExtractProperty<TProperty>(propertyAccessExpression);
			return new PolicyBuilder<TTarget, TSource>.WaitingForPropertyValueExpression<TProperty>(this, property);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0000B120 File Offset: 0x0000A120
		public void AddPoliciesToPolicyList(IPolicyList policyList)
		{
			this.CheckFinished();
			if (this.propertyWaitCount > 0)
			{
				throw new InvalidOperationException(Resources.ExceptionPolicyBuilderStillWaitingForPropertyPolicy);
			}
			this.finished = true;
			if (this.selectedConstructor != null)
			{
				policyList.Set<IConstructorSelectorPolicy>(new FixedConstructorSelectorPolicy(this.selectedConstructor), this.instanceKey);
			}
			if (this.selectedProperties.Count > 0)
			{
				policyList.Set<IPropertySelectorPolicy>(new FixedPropertySelectorPolicy(this.selectedProperties), this.instanceKey);
			}
			foreach (KeyValuePair<string, IDependencyResolverPolicy> keyValuePair in this.resolverPolicies)
			{
				policyList.Set<IDependencyResolverPolicy>(keyValuePair.Value, keyValuePair.Key);
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0000B1F0 File Offset: 0x0000A1F0
		internal IPropertyAndFinishPolicyBuilding<TTarget, TSource> SerPropertyMapping<TProperty>(PropertyInfo property, Expression<Func<TSource, TProperty>> mappingExpression)
		{
			this.propertyWaitCount--;
			ParameterExpression parameter = mappingExpression.Parameters[0];
			string key = this.AddResolverPolicy(property.PropertyType, mappingExpression.Body, parameter);
			this.selectedProperties.Add(new SelectedProperty(property, key));
			return this;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000B240 File Offset: 0x0000A240
		private void CheckFinished()
		{
			if (this.finished)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionPolicyBuilderFinished, new object[]
				{
					this.instanceKey.Name,
					this.instanceKey.Type
				}));
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000B294 File Offset: 0x0000A294
		private string AddResolverPolicy(Type formalParameterType, Expression argumentExpression, ParameterExpression parameter)
		{
			string text = Guid.NewGuid().ToString();
			MethodCallExpression methodCallExpression = argumentExpression as MethodCallExpression;
			if (methodCallExpression != null && methodCallExpression.Method.DeclaringType == typeof(Resolve))
			{
				LambdaExpression lambdaExpression = Expression.Lambda(methodCallExpression.Arguments[0], new ParameterExpression[]
				{
					parameter
				});
				Delegate @delegate = lambdaExpression.Compile();
				object obj = @delegate.DynamicInvoke(new object[]
				{
					this.source
				});
				string name = methodCallExpression.Method.Name;
				string a;
				if ((a = name) != null)
				{
					if (a == "Reference")
					{
						this.resolverPolicies.Add(text, new ReferenceResolverPolicy(new NamedTypeBuildKey(formalParameterType, (string)obj)));
						return text;
					}
					if (a == "ReferenceCollection")
					{
						Type[] genericArguments = methodCallExpression.Method.GetGenericArguments();
						this.resolverPolicies.Add(text, new ReferenceCollectionResolverPolicy(genericArguments[0], genericArguments[1], (IEnumerable<string>)obj));
						return text;
					}
					if (!(a == "OptionalReference"))
					{
						if (a == "ReferenceDictionary")
						{
							Type[] genericArguments2 = methodCallExpression.Method.GetGenericArguments();
							this.resolverPolicies.Add(text, (IDependencyResolverPolicy)Activator.CreateInstance(typeof(ReferenceDictionaryResolverPolicy<, , >).MakeGenericType(new Type[]
							{
								genericArguments2[0],
								genericArguments2[1],
								genericArguments2[2]
							}), new object[]
							{
								obj
							}));
							return text;
						}
					}
					else
					{
						string text2 = (string)obj;
						if (!string.IsNullOrEmpty(text2))
						{
							this.resolverPolicies.Add(text, new ReferenceResolverPolicy(new NamedTypeBuildKey(formalParameterType, text2)));
							return text;
						}
						this.resolverPolicies.Add(text, new ConstantResolverPolicy(null));
						return text;
					}
				}
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionUnknownResolveMethod, new object[]
				{
					name,
					argumentExpression.ToString()
				}));
			}
			LambdaExpression lambdaExpression2 = Expression.Lambda(argumentExpression, new ParameterExpression[]
			{
				parameter
			});
			Delegate delegate2 = lambdaExpression2.Compile();
			object value = delegate2.DynamicInvoke(new object[]
			{
				this.source
			});
			this.resolverPolicies.Add(text, new ConstantResolverPolicy(value));
			return text;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000B508 File Offset: 0x0000A508
		private static PropertyInfo ExtractProperty<TProperty>(Expression<Func<TTarget, TProperty>> propertyAccessExpression)
		{
			MemberExpression memberExpression = propertyAccessExpression.Body as MemberExpression;
			if (memberExpression == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionPropertyAccessExpressionNotPropertyAccess, new object[]
				{
					propertyAccessExpression.ToString()
				}), "propertyAccessExpression");
			}
			PropertyInfo propertyInfo = memberExpression.Member as PropertyInfo;
			if (propertyInfo == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionPropertyAccessExpressionNotPropertyAccess, new object[]
				{
					propertyAccessExpression.ToString()
				}), "propertyAccessExpression");
			}
			return propertyInfo;
		}

		// Token: 0x04000119 RID: 281
		private readonly NamedTypeBuildKey instanceKey;

		// Token: 0x0400011A RID: 282
		private readonly TSource source;

		// Token: 0x0400011B RID: 283
		private SelectedConstructor selectedConstructor;

		// Token: 0x0400011C RID: 284
		private readonly List<SelectedProperty> selectedProperties;

		// Token: 0x0400011D RID: 285
		private readonly Dictionary<string, IDependencyResolverPolicy> resolverPolicies;

		// Token: 0x0400011E RID: 286
		private int propertyWaitCount;

		// Token: 0x0400011F RID: 287
		private bool finished;

		// Token: 0x020000B1 RID: 177
		// (Invoke) Token: 0x060003EC RID: 1004
		private delegate void AddParameterKey(string key);

		// Token: 0x020000B2 RID: 178
		private class WaitingForPropertyValueExpression<TProperty> : IMapProperty<TTarget, TSource, TProperty>
		{
			// Token: 0x060003EF RID: 1007 RVA: 0x0000B58A File Offset: 0x0000A58A
			public WaitingForPropertyValueExpression(PolicyBuilder<TTarget, TSource> owner, PropertyInfo property)
			{
				this.owner = owner;
				this.property = property;
			}

			// Token: 0x060003F0 RID: 1008 RVA: 0x0000B5A0 File Offset: 0x0000A5A0
			public IPropertyAndFinishPolicyBuilding<TTarget, TSource> To(Expression<Func<TSource, TProperty>> mappingExpression)
			{
				return this.owner.SerPropertyMapping<TProperty>(this.property, mappingExpression);
			}

			// Token: 0x04000120 RID: 288
			private PolicyBuilder<TTarget, TSource> owner;

			// Token: 0x04000121 RID: 289
			private PropertyInfo property;
		}
	}
}
