using System;
using System.Collections;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000032 RID: 50
	public sealed class LdindOpCodesDictionary : DictionaryBase
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x00004258 File Offset: 0x00003258
		private LdindOpCodesDictionary()
		{
			base.Dictionary[typeof(bool)] = OpCodes.Ldind_I1;
			base.Dictionary[typeof(char)] = OpCodes.Ldind_I2;
			base.Dictionary[typeof(sbyte)] = OpCodes.Ldind_I1;
			base.Dictionary[typeof(short)] = OpCodes.Ldind_I2;
			base.Dictionary[typeof(int)] = OpCodes.Ldind_I4;
			base.Dictionary[typeof(long)] = OpCodes.Ldind_I8;
			base.Dictionary[typeof(float)] = OpCodes.Ldind_R4;
			base.Dictionary[typeof(double)] = OpCodes.Ldind_R8;
			base.Dictionary[typeof(byte)] = OpCodes.Ldind_U1;
			base.Dictionary[typeof(ushort)] = OpCodes.Ldind_U2;
			base.Dictionary[typeof(uint)] = OpCodes.Ldind_U4;
			base.Dictionary[typeof(ulong)] = OpCodes.Ldind_I8;
		}

		// Token: 0x1700001E RID: 30
		public OpCode this[Type type]
		{
			get
			{
				if (base.Dictionary.Contains(type))
				{
					return (OpCode)base.Dictionary[type];
				}
				return LdindOpCodesDictionary.EmptyOpCode;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00004406 File Offset: 0x00003406
		public static LdindOpCodesDictionary Instance
		{
			get
			{
				return LdindOpCodesDictionary._dict;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x0000440D File Offset: 0x0000340D
		public static OpCode EmptyOpCode
		{
			get
			{
				return LdindOpCodesDictionary._emptyOpCode;
			}
		}

		// Token: 0x0400004C RID: 76
		private static readonly LdindOpCodesDictionary _dict = new LdindOpCodesDictionary();

		// Token: 0x0400004D RID: 77
		private static readonly OpCode _emptyOpCode = default(OpCode);
	}
}
