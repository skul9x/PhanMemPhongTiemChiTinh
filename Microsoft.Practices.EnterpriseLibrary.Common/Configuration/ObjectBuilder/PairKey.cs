using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x0200007E RID: 126
	internal class PairKey<TLeft, TRight>
	{
		// Token: 0x06000335 RID: 821 RVA: 0x00009506 File Offset: 0x00008506
		internal PairKey(TLeft left, TRight right)
		{
			this.left = left;
			this.right = right;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000951C File Offset: 0x0000851C
		public override bool Equals(object obj)
		{
			PairKey<TLeft, TRight> pairKey = obj as PairKey<TLeft, TRight>;
			return pairKey != null && object.Equals(this.left, pairKey.left) && object.Equals(this.right, pairKey.right);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00009570 File Offset: 0x00008570
		public override int GetHashCode()
		{
			int num = (this.left == null) ? 0 : this.left.GetHashCode();
			int num2 = (this.right == null) ? 0 : this.right.GetHashCode();
			return num ^ num2;
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000338 RID: 824 RVA: 0x000095C4 File Offset: 0x000085C4
		public TLeft Left
		{
			get
			{
				return this.left;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000339 RID: 825 RVA: 0x000095CC File Offset: 0x000085CC
		public TRight Right
		{
			get
			{
				return this.right;
			}
		}

		// Token: 0x040000EA RID: 234
		private TLeft left;

		// Token: 0x040000EB RID: 235
		private TRight right;
	}
}
