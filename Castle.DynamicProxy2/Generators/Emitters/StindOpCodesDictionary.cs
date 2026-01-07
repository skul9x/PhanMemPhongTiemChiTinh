using System;
using System.Collections;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x0200003A RID: 58
	public sealed class StindOpCodesDictionary : DictionaryBase
	{
		// Token: 0x06000114 RID: 276 RVA: 0x00004BB8 File Offset: 0x00003BB8
		private StindOpCodesDictionary()
		{
			base.Dictionary[typeof(bool)] = OpCodes.Stind_I1;
			base.Dictionary[typeof(char)] = OpCodes.Stind_I2;
			base.Dictionary[typeof(sbyte)] = OpCodes.Stind_I1;
			base.Dictionary[typeof(short)] = OpCodes.Stind_I2;
			base.Dictionary[typeof(int)] = OpCodes.Stind_I4;
			base.Dictionary[typeof(long)] = OpCodes.Stind_I8;
			base.Dictionary[typeof(float)] = OpCodes.Stind_R4;
			base.Dictionary[typeof(double)] = OpCodes.Stind_R8;
			base.Dictionary[typeof(byte)] = OpCodes.Stind_I1;
			base.Dictionary[typeof(ushort)] = OpCodes.Stind_I2;
			base.Dictionary[typeof(uint)] = OpCodes.Stind_I4;
			base.Dictionary[typeof(ulong)] = OpCodes.Stind_I8;
		}

		// Token: 0x1700002B RID: 43
		public OpCode this[Type type]
		{
			get
			{
				if (base.Dictionary.Contains(type))
				{
					return (OpCode)base.Dictionary[type];
				}
				return StindOpCodesDictionary.EmptyOpCode;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00004D66 File Offset: 0x00003D66
		public static StindOpCodesDictionary Instance
		{
			get
			{
				return StindOpCodesDictionary._dict;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00004D6D File Offset: 0x00003D6D
		public static OpCode EmptyOpCode
		{
			get
			{
				return StindOpCodesDictionary._emptyOpCode;
			}
		}

		// Token: 0x04000058 RID: 88
		private static readonly StindOpCodesDictionary _dict = new StindOpCodesDictionary();

		// Token: 0x04000059 RID: 89
		private static readonly OpCode _emptyOpCode = default(OpCode);
	}
}
