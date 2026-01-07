using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000049 RID: 73
	public class StagedStrategyChain<TStageEnum> : IStagedStrategyChain
	{
		// Token: 0x0600015D RID: 349 RVA: 0x00004BD4 File Offset: 0x00003BD4
		public StagedStrategyChain()
		{
			this.stages = new List<IBuilderStrategy>[StagedStrategyChain<TStageEnum>.NumberOfEnumValues()];
			for (int i = 0; i < this.stages.Length; i++)
			{
				this.stages[i] = new List<IBuilderStrategy>();
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00004C22 File Offset: 0x00003C22
		public StagedStrategyChain(StagedStrategyChain<TStageEnum> innerChain) : this()
		{
			this.innerChain = innerChain;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00004C34 File Offset: 0x00003C34
		public void Add(IBuilderStrategy strategy, TStageEnum stage)
		{
			lock (this.lockObject)
			{
				this.stages[Convert.ToInt32(stage)].Add(strategy);
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00004C80 File Offset: 0x00003C80
		public void AddNew<TStrategy>(TStageEnum stage) where TStrategy : IBuilderStrategy, new()
		{
			this.Add((default(TStrategy) == null) ? Activator.CreateInstance<TStrategy>() : default(TStrategy), stage);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00004CBC File Offset: 0x00003CBC
		public void Clear()
		{
			lock (this.lockObject)
			{
				foreach (List<IBuilderStrategy> list in this.stages)
				{
					list.Clear();
				}
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00004D10 File Offset: 0x00003D10
		public IStrategyChain MakeStrategyChain()
		{
			IStrategyChain result;
			lock (this.lockObject)
			{
				StrategyChain strategyChain = new StrategyChain();
				for (int i = 0; i < this.stages.Length; i++)
				{
					this.FillStrategyChain(strategyChain, i);
				}
				result = strategyChain;
			}
			return result;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00004D68 File Offset: 0x00003D68
		private void FillStrategyChain(StrategyChain chain, int index)
		{
			lock (this.lockObject)
			{
				if (this.innerChain != null)
				{
					this.innerChain.FillStrategyChain(chain, index);
				}
				chain.AddRange(this.stages[index]);
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00004DC0 File Offset: 0x00003DC0
		private static int NumberOfEnumValues()
		{
			return typeof(TStageEnum).GetFields(BindingFlags.Static | BindingFlags.Public).Length;
		}

		// Token: 0x0400003F RID: 63
		private readonly StagedStrategyChain<TStageEnum> innerChain;

		// Token: 0x04000040 RID: 64
		private readonly object lockObject = new object();

		// Token: 0x04000041 RID: 65
		private readonly List<IBuilderStrategy>[] stages;
	}
}
