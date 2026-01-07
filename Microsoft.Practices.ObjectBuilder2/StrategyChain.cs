using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200004A RID: 74
	public class StrategyChain : IStrategyChain, IEnumerable<IBuilderStrategy>, IEnumerable
	{
		// Token: 0x06000165 RID: 357 RVA: 0x00004DD5 File Offset: 0x00003DD5
		public StrategyChain()
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00004DE8 File Offset: 0x00003DE8
		public StrategyChain(IEnumerable strategies)
		{
			this.AddRange(strategies);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00004E02 File Offset: 0x00003E02
		public void Add(IBuilderStrategy strategy)
		{
			this.strategies.Add(strategy);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00004E10 File Offset: 0x00003E10
		public void AddRange(IEnumerable strategyEnumerable)
		{
			Guard.ArgumentNotNull(strategyEnumerable, "strategyEnumerable");
			foreach (object obj in strategyEnumerable)
			{
				IBuilderStrategy strategy = (IBuilderStrategy)obj;
				this.Add(strategy);
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00004E70 File Offset: 0x00003E70
		public IStrategyChain Reverse()
		{
			List<IBuilderStrategy> list = new List<IBuilderStrategy>(this.strategies);
			list.Reverse();
			return new StrategyChain(list);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00004E98 File Offset: 0x00003E98
		public object ExecuteBuildUp(IBuilderContext context)
		{
			int i = 0;
			object existing;
			try
			{
				while (i < this.strategies.Count && !context.BuildComplete)
				{
					this.strategies[i].PreBuildUp(context);
					i++;
				}
				if (context.BuildComplete)
				{
					i--;
				}
				for (i--; i >= 0; i--)
				{
					this.strategies[i].PostBuildUp(context);
				}
				existing = context.Existing;
			}
			catch (Exception innerException)
			{
				context.RecoveryStack.ExecuteRecovery();
				throw new BuildFailedException(this.strategies[i], i, context.BuildKey, innerException);
			}
			return existing;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00004F44 File Offset: 0x00003F44
		public void ExecuteTearDown(IBuilderContext context)
		{
			int i = 0;
			try
			{
				while (i < this.strategies.Count)
				{
					if (context.BuildComplete)
					{
						i--;
						break;
					}
					this.strategies[i].PreTearDown(context);
					i++;
				}
				for (i--; i >= 0; i--)
				{
					this.strategies[i].PostTearDown(context);
				}
			}
			catch (Exception innerException)
			{
				context.RecoveryStack.ExecuteRecovery();
				throw new BuildFailedException(this.strategies[i], i, context.BuildKey, innerException);
			}
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00004FE0 File Offset: 0x00003FE0
		IEnumerator<IBuilderStrategy> IEnumerable<IBuilderStrategy>.GetEnumerator()
		{
			return this.strategies.GetEnumerator();
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00004FF2 File Offset: 0x00003FF2
		public IEnumerator GetEnumerator()
		{
			return this.strategies.GetEnumerator();
		}

		// Token: 0x04000042 RID: 66
		private readonly List<IBuilderStrategy> strategies = new List<IBuilderStrategy>();
	}
}
