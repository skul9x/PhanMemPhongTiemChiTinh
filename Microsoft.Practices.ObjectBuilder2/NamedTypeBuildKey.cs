using System;
using System.Globalization;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000050 RID: 80
	public struct NamedTypeBuildKey : IBuildKey
	{
		// Token: 0x06000183 RID: 387 RVA: 0x000054A0 File Offset: 0x000044A0
		public NamedTypeBuildKey(Type type, string name)
		{
			this.type = type;
			this.name = ((!string.IsNullOrEmpty(name)) ? name : null);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000054BB File Offset: 0x000044BB
		public NamedTypeBuildKey(Type type)
		{
			this = new NamedTypeBuildKey(type, null);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000054C5 File Offset: 0x000044C5
		public static NamedTypeBuildKey Make<T>()
		{
			return new NamedTypeBuildKey(typeof(T));
		}

		// Token: 0x06000186 RID: 390 RVA: 0x000054D6 File Offset: 0x000044D6
		public static NamedTypeBuildKey Make<T>(string name)
		{
			return new NamedTypeBuildKey(typeof(T), name);
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000187 RID: 391 RVA: 0x000054E8 File Offset: 0x000044E8
		public Type Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000188 RID: 392 RVA: 0x000054F0 File Offset: 0x000044F0
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000054F8 File Offset: 0x000044F8
		public object ReplaceType(Type newType)
		{
			return new NamedTypeBuildKey(newType, this.name);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000550B File Offset: 0x0000450B
		public override bool Equals(object obj)
		{
			return obj is NamedTypeBuildKey && this == (NamedTypeBuildKey)obj;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00005528 File Offset: 0x00004528
		public override int GetHashCode()
		{
			int num = (this.type == null) ? 0 : this.type.GetHashCode();
			int num2 = (this.name == null) ? 0 : this.name.GetHashCode();
			return num ^ num2;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00005566 File Offset: 0x00004566
		public static bool operator ==(NamedTypeBuildKey left, NamedTypeBuildKey right)
		{
			return left.type == right.type && string.Compare(left.name, right.name, StringComparison.InvariantCulture) == 0;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00005591 File Offset: 0x00004591
		public static bool operator !=(NamedTypeBuildKey left, NamedTypeBuildKey right)
		{
			return !(left == right);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000055A0 File Offset: 0x000045A0
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "Build Key[{0}, {1}]", new object[]
			{
				this.type,
				this.name ?? "null"
			});
		}

		// Token: 0x04000044 RID: 68
		private Type type;

		// Token: 0x04000045 RID: 69
		private string name;
	}
}
