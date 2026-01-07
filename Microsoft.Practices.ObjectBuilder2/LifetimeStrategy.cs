using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000046 RID: 70
	public class LifetimeStrategy : BuilderStrategy
	{
		// Token: 0x0600014E RID: 334 RVA: 0x000049E0 File Offset: 0x000039E0
		public override void PreBuildUp(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			if (context.Existing == null)
			{
				ILifetimePolicy lifetimePolicy = LifetimeStrategy.GetLifetimePolicy(context);
				IRequiresRecovery requiresRecovery = lifetimePolicy as IRequiresRecovery;
				if (requiresRecovery != null)
				{
					context.RecoveryStack.Add(requiresRecovery);
				}
				object value = lifetimePolicy.GetValue();
				if (value != null)
				{
					context.Existing = value;
					context.BuildComplete = true;
				}
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00004A38 File Offset: 0x00003A38
		public override void PostBuildUp(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			ILifetimePolicy lifetimePolicy = LifetimeStrategy.GetLifetimePolicy(context);
			lifetimePolicy.SetValue(context.Existing);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00004A64 File Offset: 0x00003A64
		private static ILifetimePolicy GetLifetimePolicy(IBuilderContext context)
		{
			ILifetimePolicy lifetimePolicy = context.Policies.GetNoDefault<ILifetimePolicy>(context.BuildKey, false);
			if (lifetimePolicy == null && BuildKey.GetType(context.BuildKey).IsGenericType)
			{
				lifetimePolicy = LifetimeStrategy.GetLifetimePolicyForGenericType(context);
			}
			if (lifetimePolicy == null)
			{
				lifetimePolicy = new TransientLifetimePolicy();
				context.PersistentPolicies.Set<ILifetimePolicy>(lifetimePolicy, context.BuildKey);
			}
			return lifetimePolicy;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00004ABC File Offset: 0x00003ABC
		private static ILifetimePolicy GetLifetimePolicyForGenericType(IBuilderContext context)
		{
			Type type = BuildKey.GetType(context.BuildKey);
			object buildKey = BuildKey.ReplaceType(context.BuildKey, type.GetGenericTypeDefinition());
			ILifetimeFactoryPolicy lifetimeFactoryPolicy = context.Policies.Get<ILifetimeFactoryPolicy>(buildKey);
			if (lifetimeFactoryPolicy != null)
			{
				ILifetimePolicy lifetimePolicy = lifetimeFactoryPolicy.CreateLifetimePolicy();
				context.PersistentPolicies.Set<ILifetimePolicy>(lifetimePolicy, context.BuildKey);
				return lifetimePolicy;
			}
			return null;
		}
	}
}
