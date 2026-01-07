using System;
using System.Diagnostics;
using System.Reflection;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x0200001E RID: 30
	[__DoNotInstrument]
	[DebuggerNonUserCode]
	internal sealed class ShimInstanceBehaviorClosure
	{
		// Token: 0x06000074 RID: 116 RVA: 0x00003308 File Offset: 0x00001508
		public ShimInstanceBehaviorClosure(object receiver, Type _targetType, IShimBehavior shimBehavior)
		{
			this.Receiver = receiver;
			this._targetType = _targetType;
			this.ShimBehavior = shimBehavior;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003325 File Offset: 0x00001525
		public bool TryGetTargetType(out Type targetType)
		{
			targetType = this._targetType;
			return targetType != null;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003338 File Offset: 0x00001538
		public Delegate GetBehavior(object _receiver, MethodBase method)
		{
			Delegate result;
			if (object.ReferenceEquals(_receiver, this.Receiver) && (this._targetType == null || _receiver.GetType() == this._targetType) && this.ShimBehavior.TryGetShimMethod(method, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x04000027 RID: 39
		public readonly object Receiver;

		// Token: 0x04000028 RID: 40
		public readonly IShimBehavior ShimBehavior;

		// Token: 0x04000029 RID: 41
		private readonly Type _targetType;
	}
}
