using System;
using System.ComponentModel;
using System.Reflection;
using System.Threading;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               The Visual Basic compiler uses this class for object flow control; it is not meant to be called directly from your code.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000076 RID: 118
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ObjectFlowControl
	{
		// Token: 0x060003B8 RID: 952 RVA: 0x00016A9C File Offset: 0x00015A9C
		private ObjectFlowControl()
		{
		}

		/// <summary>
		///               Checks for a synchronization lock on the specified type.
		///           </summary>
		/// <param name="Expression">
		///               The data type for which to check for synchronization lock.
		///           </param>
		// Token: 0x060003B9 RID: 953 RVA: 0x00016AA4 File Offset: 0x00015AA4
		public static void CheckForSyncLockOnValueType(object Expression)
		{
			if (Expression != null && Expression.GetType().IsValueType)
			{
				throw new ArgumentException(Utils.GetResourceString("SyncLockRequiresReferenceType1", new string[]
				{
					Utils.VBFriendlyName(Expression.GetType())
				}));
			}
		}

		/// <summary>
		///               Provides services to the Visual Basic compiler for compiling For...Next loops.
		///           </summary>
		// Token: 0x02000078 RID: 120
		[EditorBrowsable(EditorBrowsableState.Never)]
		public sealed class ForLoopControl
		{
			// Token: 0x060003BB RID: 955 RVA: 0x00016AE8 File Offset: 0x00015AE8
			private ForLoopControl()
			{
			}

			// Token: 0x060003BC RID: 956 RVA: 0x00016AF0 File Offset: 0x00015AF0
			private static Type GetWidestType(Type Type1, Type Type2)
			{
				if (Type1 == null || Type2 == null)
				{
					return null;
				}
				if (!Type1.IsEnum && !Type2.IsEnum)
				{
					TypeCode typeCode = Symbols.GetTypeCode(Type1);
					TypeCode typeCode2 = Symbols.GetTypeCode(Type2);
					if (Symbols.IsNumericType(typeCode) && Symbols.IsNumericType(typeCode2))
					{
						return Symbols.MapTypeCodeToType(ConversionResolution.ForLoopWidestTypeCode[(int)typeCode][(int)typeCode2]);
					}
				}
				Symbols.Method method = null;
				ConversionResolution.ConversionClass conversionClass = ConversionResolution.ClassifyConversion(Type2, Type1, ref method);
				if (conversionClass == ConversionResolution.ConversionClass.Identity || conversionClass == ConversionResolution.ConversionClass.Widening)
				{
					return Type2;
				}
				method = null;
				ConversionResolution.ConversionClass conversionClass2 = ConversionResolution.ClassifyConversion(Type1, Type2, ref method);
				if (conversionClass2 == ConversionResolution.ConversionClass.Widening)
				{
					return Type1;
				}
				return null;
			}

			// Token: 0x060003BD RID: 957 RVA: 0x00016B70 File Offset: 0x00015B70
			private static Type GetWidestType(Type Type1, Type Type2, Type Type3)
			{
				return ObjectFlowControl.ForLoopControl.GetWidestType(Type1, ObjectFlowControl.ForLoopControl.GetWidestType(Type2, Type3));
			}

			// Token: 0x060003BE RID: 958 RVA: 0x00016B8C File Offset: 0x00015B8C
			private static object ConvertLoopElement(string ElementName, object Value, Type SourceType, Type TargetType)
			{
				object result;
				try
				{
					result = Conversions.ChangeType(Value, TargetType);
				}
				catch (AccessViolationException ex)
				{
					throw ex;
				}
				catch (StackOverflowException ex2)
				{
					throw ex2;
				}
				catch (OutOfMemoryException ex3)
				{
					throw ex3;
				}
				catch (ThreadAbortException ex4)
				{
					throw ex4;
				}
				catch (Exception)
				{
					throw new ArgumentException(Utils.GetResourceString("ForLoop_ConvertToType3", new string[]
					{
						ElementName,
						Utils.VBFriendlyName(SourceType),
						Utils.VBFriendlyName(TargetType)
					}));
				}
				return result;
			}

			// Token: 0x060003BF RID: 959 RVA: 0x00016C28 File Offset: 0x00015C28
			private static Symbols.Method VerifyForLoopOperator(Symbols.UserDefinedOperator Op, object ForLoopArgument, Type ForLoopArgumentType)
			{
				Symbols.Method callableUserDefinedOperator = Operators.GetCallableUserDefinedOperator(Op, new object[]
				{
					ForLoopArgument,
					ForLoopArgument
				});
				if (callableUserDefinedOperator == null)
				{
					throw new ArgumentException(Utils.GetResourceString("ForLoop_OperatorRequired2", new string[]
					{
						Utils.VBFriendlyNameOfType(ForLoopArgumentType, true),
						Symbols.OperatorNames[(int)Op]
					}));
				}
				MethodInfo methodInfo = callableUserDefinedOperator.AsMethod() as MethodInfo;
				ParameterInfo[] parameters = methodInfo.GetParameters();
				switch (Op)
				{
				case Symbols.UserDefinedOperator.Plus:
				case Symbols.UserDefinedOperator.Minus:
					if (parameters.Length == 2)
					{
						if (parameters[0].ParameterType == ForLoopArgumentType)
						{
							if (parameters[1].ParameterType == ForLoopArgumentType)
							{
								if (methodInfo.ReturnType == ForLoopArgumentType)
								{
									break;
								}
							}
						}
					}
					throw new ArgumentException(Utils.GetResourceString("ForLoop_UnacceptableOperator2", new string[]
					{
						callableUserDefinedOperator.ToString(),
						Utils.VBFriendlyNameOfType(ForLoopArgumentType, true)
					}));
				case Symbols.UserDefinedOperator.LessEqual:
				case Symbols.UserDefinedOperator.GreaterEqual:
					if (parameters.Length == 2)
					{
						if (parameters[0].ParameterType == ForLoopArgumentType)
						{
							if (parameters[1].ParameterType == ForLoopArgumentType)
							{
								break;
							}
						}
					}
					throw new ArgumentException(Utils.GetResourceString("ForLoop_UnacceptableRelOperator2", new string[]
					{
						callableUserDefinedOperator.ToString(),
						Utils.VBFriendlyNameOfType(ForLoopArgumentType, true)
					}));
				}
				return callableUserDefinedOperator;
			}

			/// <summary>
			///               Initializes a For...Next loop.
			///           </summary>
			/// <returns>False if the loop has terminated; otherwise, True.
			///           </returns>
			/// <param name="Counter">
			///               The loop counter variable.
			///           </param>
			/// <param name="Start">
			///               The initial value of the loop counter.
			///           </param>
			/// <param name="Limit">
			///               The value of the To option.
			///           </param>
			/// <param name="StepValue">
			///               The value of the Step option.
			///           </param>
			/// <param name="LoopForResult">
			///               An object that contains verified values for loop values.
			///           </param>
			/// <param name="CounterResult">
			///               The counter value for the next loop iteration.
			///           </param>
			// Token: 0x060003C0 RID: 960 RVA: 0x00016D98 File Offset: 0x00015D98
			public static bool ForLoopInitObj(object Counter, object Start, object Limit, object StepValue, ref object LoopForResult, ref object CounterResult)
			{
				if (Start == null)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
					{
						"Start"
					}));
				}
				if (Limit == null)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
					{
						"Limit"
					}));
				}
				if (StepValue == null)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
					{
						"Step"
					}));
				}
				Type type = Start.GetType();
				Type type2 = Limit.GetType();
				Type type3 = StepValue.GetType();
				Type widestType = ObjectFlowControl.ForLoopControl.GetWidestType(type3, type, type2);
				if (widestType == null)
				{
					throw new ArgumentException(Utils.GetResourceString("ForLoop_CommonType3", new string[]
					{
						Utils.VBFriendlyName(type),
						Utils.VBFriendlyName(type2),
						Utils.VBFriendlyName(StepValue)
					}));
				}
				ObjectFlowControl.ForLoopControl forLoopControl = new ObjectFlowControl.ForLoopControl();
				TypeCode typeCode = Symbols.GetTypeCode(widestType);
				if (typeCode == TypeCode.Object)
				{
					forLoopControl.UseUserDefinedOperators = true;
				}
				if (typeCode == TypeCode.String)
				{
					typeCode = TypeCode.Double;
				}
				TypeCode typeCode2 = Type.GetTypeCode(type);
				TypeCode typeCode3 = Type.GetTypeCode(type2);
				TypeCode typeCode4 = Type.GetTypeCode(type3);
				Type type4 = null;
				if (typeCode2 == typeCode && type.IsEnum)
				{
					type4 = type;
				}
				if (typeCode3 == typeCode && type2.IsEnum)
				{
					if (type4 != null && type4 != type2)
					{
						type4 = null;
						goto IL_15E;
					}
					type4 = type2;
				}
				if (typeCode4 == typeCode && type3.IsEnum)
				{
					if (type4 != null && type4 != type3)
					{
						type4 = null;
					}
					else
					{
						type4 = type3;
					}
				}
				IL_15E:
				forLoopControl.EnumType = type4;
				if (!forLoopControl.UseUserDefinedOperators)
				{
					forLoopControl.WidestType = Symbols.MapTypeCodeToType(typeCode);
				}
				else
				{
					forLoopControl.WidestType = widestType;
				}
				forLoopControl.WidestTypeCode = typeCode;
				forLoopControl.Counter = ObjectFlowControl.ForLoopControl.ConvertLoopElement("Start", Start, type, forLoopControl.WidestType);
				forLoopControl.Limit = ObjectFlowControl.ForLoopControl.ConvertLoopElement("Limit", Limit, type2, forLoopControl.WidestType);
				forLoopControl.StepValue = ObjectFlowControl.ForLoopControl.ConvertLoopElement("Step", StepValue, type3, forLoopControl.WidestType);
				if (forLoopControl.UseUserDefinedOperators)
				{
					forLoopControl.OperatorPlus = ObjectFlowControl.ForLoopControl.VerifyForLoopOperator(Symbols.UserDefinedOperator.Plus, forLoopControl.Counter, forLoopControl.WidestType);
					ObjectFlowControl.ForLoopControl.VerifyForLoopOperator(Symbols.UserDefinedOperator.Minus, forLoopControl.Counter, forLoopControl.WidestType);
					forLoopControl.OperatorLessEqual = ObjectFlowControl.ForLoopControl.VerifyForLoopOperator(Symbols.UserDefinedOperator.LessEqual, forLoopControl.Counter, forLoopControl.WidestType);
					forLoopControl.OperatorGreaterEqual = ObjectFlowControl.ForLoopControl.VerifyForLoopOperator(Symbols.UserDefinedOperator.GreaterEqual, forLoopControl.Counter, forLoopControl.WidestType);
				}
				forLoopControl.PositiveStep = Operators.ConditionalCompareObjectGreaterEqual(forLoopControl.StepValue, Operators.SubtractObject(forLoopControl.StepValue, forLoopControl.StepValue), false);
				LoopForResult = forLoopControl;
				if (forLoopControl.EnumType != null)
				{
					CounterResult = Enum.ToObject(forLoopControl.EnumType, forLoopControl.Counter);
				}
				else
				{
					CounterResult = forLoopControl.Counter;
				}
				return ObjectFlowControl.ForLoopControl.CheckContinueLoop(forLoopControl);
			}

			/// <summary>
			///               Increments a For...Next loop.
			///           </summary>
			/// <returns>False if the loop has terminated; otherwise, True.
			///           </returns>
			/// <param name="Counter">
			///               The loop counter variable.
			///           </param>
			/// <param name="LoopObj">
			///               An object that contains verified values for loop values.
			///           </param>
			/// <param name="CounterResult">
			///               The counter value for the next loop iteration.
			///           </param>
			// Token: 0x060003C1 RID: 961 RVA: 0x00017058 File Offset: 0x00016058
			public static bool ForNextCheckObj(object Counter, object LoopObj, ref object CounterResult)
			{
				if (LoopObj == null)
				{
					throw ExceptionUtils.VbMakeException(92);
				}
				if (Counter == null)
				{
					throw new NullReferenceException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
					{
						"Counter"
					}));
				}
				ObjectFlowControl.ForLoopControl forLoopControl = (ObjectFlowControl.ForLoopControl)LoopObj;
				bool flag = false;
				if (!forLoopControl.UseUserDefinedOperators)
				{
					TypeCode typeCode = ((IConvertible)Counter).GetTypeCode();
					if (typeCode != forLoopControl.WidestTypeCode || typeCode == TypeCode.String)
					{
						if (typeCode == TypeCode.Object)
						{
							throw new ArgumentException(Utils.GetResourceString("ForLoop_CommonType2", new string[]
							{
								Utils.VBFriendlyName(Symbols.MapTypeCodeToType(typeCode)),
								Utils.VBFriendlyName(forLoopControl.WidestType)
							}));
						}
						Type widestType = ObjectFlowControl.ForLoopControl.GetWidestType(Symbols.MapTypeCodeToType(typeCode), forLoopControl.WidestType);
						TypeCode typeCode2 = Symbols.GetTypeCode(widestType);
						if (typeCode2 == TypeCode.String)
						{
							typeCode2 = TypeCode.Double;
						}
						forLoopControl.WidestTypeCode = typeCode2;
						forLoopControl.WidestType = Symbols.MapTypeCodeToType(typeCode2);
						flag = true;
					}
				}
				if (flag || forLoopControl.UseUserDefinedOperators)
				{
					Counter = ObjectFlowControl.ForLoopControl.ConvertLoopElement("Start", Counter, Counter.GetType(), forLoopControl.WidestType);
					if (!forLoopControl.UseUserDefinedOperators)
					{
						forLoopControl.Limit = ObjectFlowControl.ForLoopControl.ConvertLoopElement("Limit", forLoopControl.Limit, forLoopControl.Limit.GetType(), forLoopControl.WidestType);
						forLoopControl.StepValue = ObjectFlowControl.ForLoopControl.ConvertLoopElement("Step", forLoopControl.StepValue, forLoopControl.StepValue.GetType(), forLoopControl.WidestType);
					}
				}
				if (!forLoopControl.UseUserDefinedOperators)
				{
					forLoopControl.Counter = Operators.AddObject(Counter, forLoopControl.StepValue);
					TypeCode typeCode3 = ((IConvertible)forLoopControl.Counter).GetTypeCode();
					if (forLoopControl.EnumType != null)
					{
						CounterResult = Enum.ToObject(forLoopControl.EnumType, forLoopControl.Counter);
					}
					else
					{
						CounterResult = forLoopControl.Counter;
					}
					if (typeCode3 != forLoopControl.WidestTypeCode)
					{
						forLoopControl.Limit = Conversions.ChangeType(forLoopControl.Limit, Symbols.MapTypeCodeToType(typeCode3));
						forLoopControl.StepValue = Conversions.ChangeType(forLoopControl.StepValue, Symbols.MapTypeCodeToType(typeCode3));
						return false;
					}
				}
				else
				{
					forLoopControl.Counter = Operators.InvokeUserDefinedOperator(forLoopControl.OperatorPlus, true, new object[]
					{
						Counter,
						forLoopControl.StepValue
					});
					if (forLoopControl.Counter.GetType() != forLoopControl.WidestType)
					{
						forLoopControl.Counter = ObjectFlowControl.ForLoopControl.ConvertLoopElement("Start", forLoopControl.Counter, forLoopControl.Counter.GetType(), forLoopControl.WidestType);
					}
					CounterResult = forLoopControl.Counter;
				}
				return ObjectFlowControl.ForLoopControl.CheckContinueLoop(forLoopControl);
			}

			/// <summary>
			///               Checks for valid values for the loop counter, Step, and To values.
			///           </summary>
			/// <returns>True if <paramref name="StepValue" /> is greater than zero and <paramref name="count" /> is less than or equal to <paramref name="limit" />, or if <paramref name="StepValue" /> is less than or equal to zero and <paramref name="count" /> is greater than or equal to <paramref name="limit" />; otherwise, False.
			///           </returns>
			/// <param name="count">
			///               Required. A Single value that represents the initial value passed for the loop counter variable.
			///           </param>
			/// <param name="limit">
			///               Required. A Single value that represents the value passed by using the To keyword.
			///           </param>
			/// <param name="StepValue">
			///               Required. A Single value that represents the value passed by using the Step keyword.
			///           </param>
			// Token: 0x060003C2 RID: 962 RVA: 0x000172C0 File Offset: 0x000162C0
			public static bool ForNextCheckR4(float count, float limit, float StepValue)
			{
				if (StepValue >= 0f)
				{
					return count <= limit;
				}
				return count >= limit;
			}

			/// <summary>
			///               Checks for valid values for the loop counter, Step, and To values.
			///           </summary>
			/// <returns>True if <paramref name="StepValue" /> is greater than zero and <paramref name="count" /> is less than or equal to <paramref name="limit" />, or if <paramref name="StepValue" /> is less than or equal to zero and <paramref name="count" /> is greater than or equal to <paramref name="limit" />; otherwise, False.
			///           </returns>
			/// <param name="count">
			///               Required. A Double value that represents the initial value passed for the loop counter variable.
			///           </param>
			/// <param name="limit">
			///               Required. A Double value that represents the value passed by using the To keyword.
			///           </param>
			/// <param name="StepValue">
			///               Required. A Double value that represents the value passed by using the Step keyword.
			///           </param>
			// Token: 0x060003C3 RID: 963 RVA: 0x000172E4 File Offset: 0x000162E4
			public static bool ForNextCheckR8(double count, double limit, double StepValue)
			{
				if (StepValue >= 0.0)
				{
					return count <= limit;
				}
				return count >= limit;
			}

			/// <summary>
			///               Checks for valid values for the loop counter, Step, and To values.
			///           </summary>
			/// <returns>True if <paramref name="StepValue" /> is greater than zero and <paramref name="count" /> is less than or equal to <paramref name="limit" /> or <paramref name="StepValue" /> is less than or equal to zero and <paramref name="count" /> is greater than or equal to <paramref name="limit" />; otherwise, False.
			///           </returns>
			/// <param name="count">
			///               Required. A Decimal value that represents the initial value passed for the loop counter variable.
			///           </param>
			/// <param name="limit">
			///               Required. A Decimal value that represents the value passed by using the To keyword.
			///           </param>
			/// <param name="StepValue">
			///               Required. A Decimal value that represents the value passed by using the Step keyword.
			///           </param>
			// Token: 0x060003C4 RID: 964 RVA: 0x0001730C File Offset: 0x0001630C
			public static bool ForNextCheckDec(decimal count, decimal limit, decimal StepValue)
			{
				if (decimal.Compare(StepValue, 0m) >= 0)
				{
					return decimal.Compare(count, limit) <= 0;
				}
				return decimal.Compare(count, limit) >= 0;
			}

			// Token: 0x060003C5 RID: 965 RVA: 0x00017344 File Offset: 0x00016344
			private static bool CheckContinueLoop(ObjectFlowControl.ForLoopControl LoopFor)
			{
				if (!LoopFor.UseUserDefinedOperators)
				{
					try
					{
						IComparable comparable = (IComparable)LoopFor.Counter;
						int num = comparable.CompareTo(LoopFor.Limit);
						if (LoopFor.PositiveStep)
						{
							return num <= 0;
						}
						return num >= 0;
					}
					catch (InvalidCastException ex)
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_IComparable2", new string[]
						{
							"loop control variable",
							Utils.VBFriendlyName(LoopFor.Counter)
						}));
					}
				}
				if (LoopFor.PositiveStep)
				{
					return Conversions.ToBoolean(Operators.InvokeUserDefinedOperator(LoopFor.OperatorLessEqual, true, new object[]
					{
						LoopFor.Counter,
						LoopFor.Limit
					}));
				}
				return Conversions.ToBoolean(Operators.InvokeUserDefinedOperator(LoopFor.OperatorGreaterEqual, true, new object[]
				{
					LoopFor.Counter,
					LoopFor.Limit
				}));
			}

			// Token: 0x04000340 RID: 832
			private object Counter;

			// Token: 0x04000341 RID: 833
			private object Limit;

			// Token: 0x04000342 RID: 834
			private object StepValue;

			// Token: 0x04000343 RID: 835
			private bool PositiveStep;

			// Token: 0x04000344 RID: 836
			private Type EnumType;

			// Token: 0x04000345 RID: 837
			private Type WidestType;

			// Token: 0x04000346 RID: 838
			private TypeCode WidestTypeCode;

			// Token: 0x04000347 RID: 839
			private bool UseUserDefinedOperators;

			// Token: 0x04000348 RID: 840
			private Symbols.Method OperatorPlus;

			// Token: 0x04000349 RID: 841
			private Symbols.Method OperatorGreaterEqual;

			// Token: 0x0400034A RID: 842
			private Symbols.Method OperatorLessEqual;
		}
	}
}
