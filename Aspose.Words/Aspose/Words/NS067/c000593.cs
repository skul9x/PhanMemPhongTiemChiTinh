using System;
using System.Collections;

namespace Aspose.Words.NS067
{
	// Token: 0x02000518 RID: 1304
	internal class c000593
	{
		// Token: 0x06003118 RID: 12568 RVA: 0x00113DE0 File Offset: 0x00111FE0
		public c000593(params object[] args)
		{
			if (args == null || args.Length == 0)
			{
				this.f001a76 = new ArrayList();
				return;
			}
			this.f001a76 = new ArrayList(args);
		}

		// Token: 0x06003119 RID: 12569 RVA: 0x00113E14 File Offset: 0x00112014
		public c000593(ArrayList args)
		{
			if (args == null || args.Count == 0)
			{
				this.f001a76 = new ArrayList();
				return;
			}
			this.f001a76 = (args.Clone() as ArrayList);
		}

		// Token: 0x0600311B RID: 12571 RVA: 0x00113E64 File Offset: 0x00112064
		public static c000593 m000f61(params c000593[] p0)
		{
			ArrayList arrayList = new ArrayList();
			foreach (c000593 c in p0)
			{
				if (c != null)
				{
					arrayList.AddRange(c.f001a76);
				}
			}
			return new c000593(arrayList);
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x00113EA0 File Offset: 0x001120A0
		public override bool Equals(object obj)
		{
			return c000593.Equals(this, obj as c000593);
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x00113EB0 File Offset: 0x001120B0
		public static bool Equals(c000593 key1, c000593 key2)
		{
			if (key1 == null || key2 == null)
			{
				return false;
			}
			if (key1.GetHashCode() != key2.GetHashCode())
			{
				return false;
			}
			if (key1.f001a76.Count != key2.f001a76.Count)
			{
				return false;
			}
			for (int i = 0; i < key1.f001a76.Count; i++)
			{
				if (!object.Equals(key1.f001a76[i], key2.f001a76[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600311E RID: 12574 RVA: 0x00113F28 File Offset: 0x00112128
		public override int GetHashCode()
		{
			if (-2147483648 == this.f001a75)
			{
				this.f001a75 = 0;
				for (int i = 0; i < this.f001a76.Count; i++)
				{
					if (this.f001a76[i] != null)
					{
						this.f001a75 += this.f001a76[i].GetHashCode();
					}
					this.f001a75 += this.f001a75 << 10;
					this.f001a75 ^= this.f001a75 >> 6;
				}
				this.f001a75 += this.f001a75 << 3;
				this.f001a75 ^= this.f001a75 >> 11;
				this.f001a75 += this.f001a75 << 15;
			}
			return this.f001a75;
		}

		// Token: 0x0400261F RID: 9759
		public static readonly c000593 f0014c8 = new c000593(new object[0]);

		// Token: 0x04002620 RID: 9760
		private int f001a75 = int.MinValue;

		// Token: 0x04002621 RID: 9761
		private readonly ArrayList f001a76;
	}
}
