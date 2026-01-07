using System;
using System.Diagnostics;
using Aspose.Words.NS013;

namespace Aspose.Words.NS012
{
	// Token: 0x0200015C RID: 348
	internal abstract class c000212 : c00002f
	{
		// Token: 0x06000D66 RID: 3430 RVA: 0x000361AC File Offset: 0x000343AC
		public object m0006ed(int p0)
		{
			return base.get_p000013(p0);
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x000361B8 File Offset: 0x000343B8
		internal object m0006a1(int p0)
		{
			object obj = this.m0006ed(p0);
			if (obj == null)
			{
				return this.m0006ee(p0);
			}
			return obj;
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x000361DC File Offset: 0x000343DC
		public object m0006ee(int p0)
		{
			c000212 defaults = this.GetDefaults();
			int num = defaults.m00006d(p0);
			if (num < 0)
			{
				throw new InvalidOperationException(string.Intern("Requested default value for an unknown attribute."));
			}
			return defaults.m00006b(num);
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x00036218 File Offset: 0x00034418
		public virtual void SetAttr(int key, object value)
		{
			base.set_p000013(key, value);
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x00036224 File Offset: 0x00034424
		public virtual void ClearAttrs()
		{
			base.m000064();
		}

		// Token: 0x06000D6B RID: 3435
		protected abstract c000212 GetDefaults();

		// Token: 0x06000D6C RID: 3436 RVA: 0x0003622C File Offset: 0x0003442C
		protected virtual bool CopySimpleAttr(int key, object srcValue, out object dstValue)
		{
			if (srcValue == null || srcValue is ValueType || srcValue is string)
			{
				dstValue = srcValue;
				return true;
			}
			dstValue = null;
			return false;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0003624C File Offset: 0x0003444C
		internal new c000212 Clone()
		{
			c000212 c = (c000212)base.m000065();
			int i = 0;
			while (i < base.p000006)
			{
				int num = base.m00006c(i);
				object obj = base.m00006b(i);
				i00026f i00026f = obj as i00026f;
				object p;
				if (i00026f != null)
				{
					if (!i00026f.m000813())
					{
						p = i00026f.m0000f3();
						goto IL_52;
					}
				}
				else
				{
					if (!this.CopySimpleAttr(num, obj, out p))
					{
						c000212.m0006f4(num);
						goto IL_52;
					}
					goto IL_52;
				}
				IL_5B:
				i++;
				continue;
				IL_52:
				c.set_p000013(num, p);
				goto IL_5B;
			}
			return c;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x000362C4 File Offset: 0x000344C4
		internal void m0006ef(c000212 p0)
		{
			this.m0006ef(p0, null);
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x000362D0 File Offset: 0x000344D0
		internal void m0006ef(c000212 p0, bool p1)
		{
			if (p1)
			{
				c000212 defaults = this.GetDefaults();
				defaults.m0006ef(p0);
			}
			this.m0006ef(p0);
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x000362F8 File Offset: 0x000344F8
		internal void m0006ef(c000212 p0, i000270 p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("dstAttrs");
			}
			int i = 0;
			while (i < base.p000006)
			{
				int num = base.m00006c(i);
				object obj = base.m00006b(i);
				i00026f i00026f = obj as i00026f;
				object p3;
				if (i00026f != null)
				{
					if (!i00026f.m000813())
					{
						i000271 i2 = i00026f as i000271;
						if (i2 != null)
						{
							i000271 p2 = (i000271)p0.get_p000013(num);
							p3 = i2.m000814(p2);
							goto IL_F5;
						}
						p3 = i00026f.m0000f3();
						goto IL_F5;
					}
				}
				else if (obj is enum000165)
				{
					enum000165 @enum = (enum000165)obj;
					switch (@enum)
					{
					case enum000165.f000723:
					case enum000165.f000724:
						p3 = obj;
						goto IL_F5;
					default:
						switch (@enum)
						{
						case enum000165.f000725:
							p3 = p0.m0006a1(num);
							goto IL_F5;
						case enum000165.f000726:
							p3 = c000272.m000815((enum000165)p0.m0006a1(num));
							goto IL_F5;
						default:
							throw new InvalidOperationException(string.Intern("Unknown boolex value."));
						}
						break;
					}
				}
				else
				{
					if (!this.CopySimpleAttr(num, obj, out p3))
					{
						c000212.m0006f4(num);
						goto IL_F5;
					}
					goto IL_F5;
				}
				IL_10C:
				i++;
				continue;
				IL_F5:
				if (p1 != null)
				{
					p1.m00024e(num, p3);
					goto IL_10C;
				}
				p0.set_p000013(num, p3);
				goto IL_10C;
			}
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x00036424 File Offset: 0x00034624
		internal void m0006f0(c000212 p0)
		{
			this.m0006f0(p0, -1);
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x00036430 File Offset: 0x00034630
		internal void m0006f0(c000212 p0, int p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("baseAttrs");
			}
			for (int i = 0; i < p0.p000006; i++)
			{
				int num = p0.m00006c(i);
				if (num != p1)
				{
					int num2 = base.m00006d(num);
					if (num2 >= 0)
					{
						object obj = p0.m00006b(i);
						object obj2 = base.m00006b(num2);
						if (c000212.m0006f2(obj, obj2))
						{
							base.m000070(num2);
						}
						else
						{
							c000212.m0006f3(obj2, obj);
						}
					}
					else
					{
						object obj3 = this.m0006ee(num);
						i00026f i00026f = obj3 as i00026f;
						if (i00026f != null)
						{
							obj3 = i00026f.m0000f3();
							object p2 = p0.m00006b(i);
							c000212.m0006f3(obj3, p2);
						}
						base.set_p000013(num, obj3);
					}
				}
			}
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x000364E8 File Offset: 0x000346E8
		internal bool Equals(c000212 coll, int[] keysToIgnore)
		{
			return c000212.Equals(this, coll, keysToIgnore);
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x000364F4 File Offset: 0x000346F4
		internal static bool Equals(c000212 coll1, c000212 coll2, int[] keysToIgnore)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			bool flag3;
			bool flag4;
			do
			{
				bool flag = c000212.m0006f1(coll1, ref num, ref num3, keysToIgnore);
				bool flag2 = c000212.m0006f1(coll2, ref num2, ref num4, keysToIgnore);
				flag3 = (flag && flag2);
				flag4 = (flag3 ? (num3 == num4 && c000212.m0006f2(coll1.m00006b(num++), coll2.m00006b(num2++))) : (!flag && !flag2));
			}
			while (flag4 && flag3);
			return flag4;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x00036574 File Offset: 0x00034774
		private static bool m0006f1(c000212 p0, ref int p1, ref int p2, int[] p3)
		{
			int p4 = p0.p000006;
			int p5 = p3.Length;
			while (p1 < p4)
			{
				p2 = p0.m00006c(p1);
				if (c00026d.m000191(p3, 0, p5, p2) < 0)
				{
					return true;
				}
				p1++;
			}
			return false;
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x000365B4 File Offset: 0x000347B4
		public static bool m0006f2(object p0, object p1)
		{
			i000273 i = p0 as i000273;
			if (i != null)
			{
				return i.Equals((i000273)p1);
			}
			return p0.Equals(p1);
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x000365E0 File Offset: 0x000347E0
		private static void m0006f3(object p0, object p1)
		{
			i000271 i = p0 as i000271;
			if (i != null)
			{
				i.m0006f0((i000271)p1);
			}
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00036604 File Offset: 0x00034804
		private static void m0006f4(int p0)
		{
			throw new InvalidOperationException(string.Format(string.Intern("Attempted to copy a by reference attribute '{0}', but the attribute does not expose the complex attribute interface."), p0));
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00036624 File Offset: 0x00034824
		[Conditional("ASPOSE_EDITOR")]
		internal static void m0006f5(int p0, object p1)
		{
		}
	}
}
