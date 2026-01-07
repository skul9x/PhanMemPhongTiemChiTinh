using System;
using System.Reflection;
using System.Text;
using Castle.Core;
using Castle.MicroKernel.Exceptions;

namespace Castle.MicroKernel
{
	// Token: 0x0200000D RID: 13
	internal class DependencyTrackingScope : IDisposable
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00002AEE File Offset: 0x00001AEE
		public DependencyTrackingScope(CreationContext creationContext, ComponentModel model, MemberInfo info, DependencyModel dependencyModel)
		{
			if (dependencyModel.TargetType != typeof(IKernel))
			{
				this.dependencies = creationContext.Dependencies;
				this.dependencyTrackingKey = this.TrackDependency(model, info, dependencyModel);
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002B25 File Offset: 0x00001B25
		public void Dispose()
		{
			if (this.dependencies != null && this.dependencyTrackingKey != null)
			{
				this.UntrackDependency(this.dependencyTrackingKey);
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002B44 File Offset: 0x00001B44
		private DependencyTrackingScope.DependencyModelExtended TrackDependency(ComponentModel model, MemberInfo info, DependencyModel dependencyModel)
		{
			DependencyTrackingScope.DependencyModelExtended dependencyModelExtended = new DependencyTrackingScope.DependencyModelExtended(model, dependencyModel, info);
			if (this.dependencies.Contains(dependencyModelExtended))
			{
				StringBuilder stringBuilder = new StringBuilder("A cycle was detected when trying to resolve a dependency. ");
				stringBuilder.Append("The dependency graph that resulted in a cycle is:");
				foreach (object obj in this.dependencies)
				{
					DependencyModel dependencyModel2 = (DependencyModel)obj;
					DependencyTrackingScope.DependencyModelExtended dependencyModelExtended2 = dependencyModel2 as DependencyTrackingScope.DependencyModelExtended;
					if (dependencyModelExtended2 != null)
					{
						stringBuilder.AppendFormat("\r\n - {0} for {1} in type {2}", dependencyModel2, dependencyModelExtended2.Info, dependencyModelExtended2.Info.DeclaringType);
					}
					else
					{
						stringBuilder.AppendFormat("\r\n - {0}", dependencyModel2);
					}
				}
				stringBuilder.AppendFormat("\r\n + {0} for {1} in {2}\r\n", dependencyModel, info, info.DeclaringType);
				throw new CircularDependencyException(stringBuilder.ToString());
			}
			this.dependencies.Add(dependencyModelExtended);
			return dependencyModelExtended;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002C34 File Offset: 0x00001C34
		private void UntrackDependency(DependencyModel model)
		{
			this.dependencies.Remove(model);
		}

		// Token: 0x0400000F RID: 15
		private readonly DependencyModel dependencyTrackingKey;

		// Token: 0x04000010 RID: 16
		private DependencyModelCollection dependencies;

		// Token: 0x0200000E RID: 14
		[Serializable]
		internal class DependencyModelExtended : DependencyModel
		{
			// Token: 0x0600003F RID: 63 RVA: 0x00002C42 File Offset: 0x00001C42
			public DependencyModelExtended(ComponentModel model, DependencyModel inner, MemberInfo info) : base(inner.DependencyType, inner.DependencyKey, inner.TargetType, inner.IsOptional)
			{
				this.model = model;
				this.info = info;
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000040 RID: 64 RVA: 0x00002C70 File Offset: 0x00001C70
			public MemberInfo Info
			{
				get
				{
					return this.info;
				}
			}

			// Token: 0x06000041 RID: 65 RVA: 0x00002C78 File Offset: 0x00001C78
			public override bool Equals(object obj)
			{
				DependencyTrackingScope.DependencyModelExtended dependencyModelExtended = obj as DependencyTrackingScope.DependencyModelExtended;
				return dependencyModelExtended != null && (dependencyModelExtended.Info == this.Info && dependencyModelExtended.model == this.model) && base.Equals(dependencyModelExtended);
			}

			// Token: 0x06000042 RID: 66 RVA: 0x00002CB8 File Offset: 0x00001CB8
			public override int GetHashCode()
			{
				int num = 37 ^ this.Info.GetHashCode();
				return base.GetHashCode() + num;
			}

			// Token: 0x04000011 RID: 17
			private readonly ComponentModel model;

			// Token: 0x04000012 RID: 18
			private readonly MemberInfo info;
		}
	}
}
