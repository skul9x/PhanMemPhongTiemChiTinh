using System;

namespace Castle.Core
{
	// Token: 0x02000063 RID: 99
	public class Pair<TFirst, TSecond> : IEquatable<Pair<TFirst, TSecond>>
	{
		// Token: 0x06000278 RID: 632 RVA: 0x00004D39 File Offset: 0x00003D39
		public Pair(TFirst first, TSecond second)
		{
			this.first = first;
			this.second = second;
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00004D4F File Offset: 0x00003D4F
		public TFirst First
		{
			get
			{
				return this.first;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00004D57 File Offset: 0x00003D57
		public TSecond Second
		{
			get
			{
				return this.second;
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00004D5F File Offset: 0x00003D5F
		public override string ToString()
		{
			return this.first + " " + this.second;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00004D84 File Offset: 0x00003D84
		public bool Equals(Pair<TFirst, TSecond> pair)
		{
			return pair != null && object.Equals(this.first, pair.first) && object.Equals(this.second, pair.second);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00004DD0 File Offset: 0x00003DD0
		public override bool Equals(object obj)
		{
			return object.ReferenceEquals(this, obj) || this.Equals(obj as Pair<TFirst, TSecond>);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00004DEC File Offset: 0x00003DEC
		public override int GetHashCode()
		{
			TFirst tfirst = this.first;
			int hashCode = tfirst.GetHashCode();
			int num = 29;
			TSecond tsecond = this.second;
			return hashCode + num * tsecond.GetHashCode();
		}

		// Token: 0x0400008A RID: 138
		private readonly TFirst first;

		// Token: 0x0400008B RID: 139
		private readonly TSecond second;
	}
}
