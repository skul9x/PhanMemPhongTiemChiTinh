using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000037 RID: 55
	internal abstract class OpCodeUtil
	{
		// Token: 0x060000FE RID: 254 RVA: 0x000046D0 File Offset: 0x000036D0
		public static void EmitLoadOpCodeForConstantValue(ILGenerator gen, object value)
		{
			if (value is string)
			{
				gen.Emit(OpCodes.Ldstr, value.ToString());
				return;
			}
			if (value is int)
			{
				OpCode opcode = LdcOpCodesDictionary.Instance[value.GetType()];
				gen.Emit(opcode, (int)value);
				return;
			}
			if (value is bool)
			{
				OpCode opcode2 = LdcOpCodesDictionary.Instance[value.GetType()];
				gen.Emit(opcode2, Convert.ToInt32(value));
				return;
			}
			throw new NotSupportedException();
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000474A File Offset: 0x0000374A
		public static void EmitLoadOpCodeForDefaultValueOfType(ILGenerator gen, Type type)
		{
			if (type.IsPrimitive)
			{
				gen.Emit(LdcOpCodesDictionary.Instance[type], 0);
				return;
			}
			gen.Emit(OpCodes.Ldnull);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00004774 File Offset: 0x00003774
		public static void EmitLoadIndirectOpCodeForType(ILGenerator gen, Type type)
		{
			if (type.IsEnum)
			{
				OpCodeUtil.EmitLoadIndirectOpCodeForType(gen, OpCodeUtil.GetUnderlyingTypeOfEnum(type));
				return;
			}
			if (type.IsByRef)
			{
				throw new NotSupportedException("Cannot load ByRef values");
			}
			if (type.IsPrimitive)
			{
				OpCode opCode = LdindOpCodesDictionary.Instance[type];
				if (object.ReferenceEquals(opCode, LdindOpCodesDictionary.EmptyOpCode))
				{
					throw new ArgumentException("Type " + type + " could not be converted to a OpCode");
				}
				gen.Emit(opCode);
				return;
			}
			else
			{
				if (type.IsValueType)
				{
					gen.Emit(OpCodes.Ldobj, type);
					return;
				}
				gen.Emit(OpCodes.Ldind_Ref);
				return;
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00004814 File Offset: 0x00003814
		public static void EmitStoreIndirectOpCodeForType(ILGenerator gen, Type type)
		{
			if (type.IsEnum)
			{
				OpCodeUtil.EmitStoreIndirectOpCodeForType(gen, OpCodeUtil.GetUnderlyingTypeOfEnum(type));
				return;
			}
			if (type.IsByRef)
			{
				throw new NotSupportedException("Cannot store ByRef values");
			}
			if (type.IsPrimitive)
			{
				OpCode opCode = StindOpCodesDictionary.Instance[type];
				if (object.ReferenceEquals(opCode, StindOpCodesDictionary.EmptyOpCode))
				{
					throw new ArgumentException("Type " + type + " could not be converted to a OpCode");
				}
				gen.Emit(opCode);
				return;
			}
			else
			{
				if (type.IsValueType)
				{
					gen.Emit(OpCodes.Stobj, type);
					return;
				}
				gen.Emit(OpCodes.Stind_Ref);
				return;
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000048B4 File Offset: 0x000038B4
		private static Type GetUnderlyingTypeOfEnum(Type enumType)
		{
			Enum @enum = (Enum)Activator.CreateInstance(enumType);
			switch (@enum.GetTypeCode())
			{
			case TypeCode.SByte:
				return typeof(sbyte);
			case TypeCode.Byte:
				return typeof(byte);
			case TypeCode.Int16:
				return typeof(short);
			case TypeCode.UInt16:
				return typeof(ushort);
			case TypeCode.Int32:
				return typeof(int);
			case TypeCode.UInt32:
				return typeof(uint);
			case TypeCode.Int64:
				return typeof(long);
			case TypeCode.UInt64:
				return typeof(ulong);
			default:
				throw new NotSupportedException();
			}
		}
	}
}
