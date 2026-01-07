using System;
using System.Collections;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000031 RID: 49
	public sealed class LdcOpCodesDictionary : DictionaryBase
	{
		// Token: 0x060000DE RID: 222 RVA: 0x00004084 File Offset: 0x00003084
		private LdcOpCodesDictionary()
		{
			base.Dictionary[typeof(bool)] = OpCodes.Ldc_I4;
			base.Dictionary[typeof(char)] = OpCodes.Ldc_I4;
			base.Dictionary[typeof(sbyte)] = OpCodes.Ldc_I4;
			base.Dictionary[typeof(short)] = OpCodes.Ldc_I4;
			base.Dictionary[typeof(int)] = OpCodes.Ldc_I4;
			base.Dictionary[typeof(long)] = OpCodes.Ldc_I8;
			base.Dictionary[typeof(float)] = OpCodes.Ldc_R4;
			base.Dictionary[typeof(double)] = OpCodes.Ldc_R8;
			base.Dictionary[typeof(byte)] = OpCodes.Ldc_I4_0;
			base.Dictionary[typeof(ushort)] = OpCodes.Ldc_I4_0;
			base.Dictionary[typeof(uint)] = OpCodes.Ldc_I4_0;
			base.Dictionary[typeof(ulong)] = OpCodes.Ldc_I4_0;
		}

		// Token: 0x1700001B RID: 27
		public OpCode this[Type type]
		{
			get
			{
				if (base.Dictionary.Contains(type))
				{
					return (OpCode)base.Dictionary[type];
				}
				return LdcOpCodesDictionary.EmptyOpCode;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00004232 File Offset: 0x00003232
		public static LdcOpCodesDictionary Instance
		{
			get
			{
				return LdcOpCodesDictionary._dict;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00004239 File Offset: 0x00003239
		public static OpCode EmptyOpCode
		{
			get
			{
				return LdcOpCodesDictionary._emptyOpCode;
			}
		}

		// Token: 0x0400004A RID: 74
		private static readonly LdcOpCodesDictionary _dict = new LdcOpCodesDictionary();

		// Token: 0x0400004B RID: 75
		private static readonly OpCode _emptyOpCode = default(OpCode);
	}
}
