using System;
using System.Collections;
using System.ComponentModel;
using System.Threading;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               Provides services to the Visual Basic compiler for compiling For...Next and For Each loops.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000075 RID: 117
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class FlowControl
	{
		// Token: 0x060003AD RID: 941 RVA: 0x000161C8 File Offset: 0x000151C8
		private FlowControl()
		{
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
		// Token: 0x060003AE RID: 942 RVA: 0x000161D0 File Offset: 0x000151D0
		public static bool ForNextCheckR4(float count, float limit, float StepValue)
		{
			if (StepValue > 0f)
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
		// Token: 0x060003AF RID: 943 RVA: 0x000161F4 File Offset: 0x000151F4
		public static bool ForNextCheckR8(double count, double limit, double StepValue)
		{
			if (StepValue > 0.0)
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
		///               Required. A Decimal value that represents the initial value passed for the loop counter variable.
		///           </param>
		/// <param name="limit">
		///               Required. A Decimal value that represents the value passed by using the To keyword.
		///           </param>
		/// <param name="StepValue">
		///               Required. A Decimal value that represents the value passed by using the Step keyword.
		///           </param>
		// Token: 0x060003B0 RID: 944 RVA: 0x0001621C File Offset: 0x0001521C
		public static bool ForNextCheckDec(decimal count, decimal limit, decimal StepValue)
		{
			if (StepValue < 0m)
			{
				return count >= limit;
			}
			return count <= limit;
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
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060003B1 RID: 945 RVA: 0x00016248 File Offset: 0x00015248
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
			TypeCode typeCode = ObjectType.GetWidestType(Start, Limit, false);
			typeCode = ObjectType.GetWidestType(StepValue, typeCode);
			if (typeCode == TypeCode.String)
			{
				typeCode = TypeCode.Double;
			}
			if (typeCode == TypeCode.Object)
			{
				throw new ArgumentException(Utils.GetResourceString("ForLoop_CommonType3", new string[]
				{
					Utils.VBFriendlyName(type),
					Utils.VBFriendlyName(type2),
					Utils.VBFriendlyName(StepValue)
				}));
			}
			FlowControl.ObjectFor objectFor = new FlowControl.ObjectFor();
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
					goto IL_159;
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
			IL_159:
			objectFor.EnumType = type4;
			try
			{
				objectFor.Counter = ObjectType.CTypeHelper(Start, typeCode);
			}
			catch (StackOverflowException ex)
			{
				throw ex;
			}
			catch (OutOfMemoryException ex2)
			{
				throw ex2;
			}
			catch (ThreadAbortException ex3)
			{
				throw ex3;
			}
			catch (Exception)
			{
				throw new ArgumentException(Utils.GetResourceString("ForLoop_ConvertToType3", new string[]
				{
					"Start",
					Utils.VBFriendlyName(type),
					Utils.VBFriendlyName(ObjectType.TypeFromTypeCode(typeCode))
				}));
			}
			try
			{
				objectFor.Limit = ObjectType.CTypeHelper(Limit, typeCode);
			}
			catch (StackOverflowException ex4)
			{
				throw ex4;
			}
			catch (OutOfMemoryException ex5)
			{
				throw ex5;
			}
			catch (ThreadAbortException ex6)
			{
				throw ex6;
			}
			catch (Exception)
			{
				throw new ArgumentException(Utils.GetResourceString("ForLoop_ConvertToType3", new string[]
				{
					"Limit",
					Utils.VBFriendlyName(type2),
					Utils.VBFriendlyName(ObjectType.TypeFromTypeCode(typeCode))
				}));
			}
			try
			{
				objectFor.StepValue = ObjectType.CTypeHelper(StepValue, typeCode);
			}
			catch (StackOverflowException ex7)
			{
				throw ex7;
			}
			catch (OutOfMemoryException ex8)
			{
				throw ex8;
			}
			catch (ThreadAbortException ex9)
			{
				throw ex9;
			}
			catch (Exception)
			{
				throw new ArgumentException(Utils.GetResourceString("ForLoop_ConvertToType3", new string[]
				{
					"Step",
					Utils.VBFriendlyName(type3),
					Utils.VBFriendlyName(ObjectType.TypeFromTypeCode(typeCode))
				}));
			}
			object obj = ObjectType.CTypeHelper(0, typeCode);
			IComparable comparable = (IComparable)objectFor.StepValue;
			int num = comparable.CompareTo(obj);
			if (num >= 0)
			{
				objectFor.PositiveStep = true;
			}
			else
			{
				objectFor.PositiveStep = false;
			}
			LoopForResult = objectFor;
			if (objectFor.EnumType != null)
			{
				CounterResult = Enum.ToObject(objectFor.EnumType, objectFor.Counter);
			}
			else
			{
				CounterResult = objectFor.Counter;
			}
			return FlowControl.CheckContinueLoop(objectFor);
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
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060003B2 RID: 946 RVA: 0x000165DC File Offset: 0x000155DC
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
			FlowControl.ObjectFor objectFor = (FlowControl.ObjectFor)LoopObj;
			TypeCode typeCode = ((IConvertible)Counter).GetTypeCode();
			TypeCode typeCode2 = ((IConvertible)objectFor.StepValue).GetTypeCode();
			TypeCode typeCode3;
			TypeCode typeCode4;
			if (typeCode == typeCode2 && typeCode != TypeCode.String)
			{
				typeCode3 = typeCode;
			}
			else
			{
				typeCode3 = ObjectType.GetWidestType(typeCode, typeCode2);
				if (typeCode3 == TypeCode.String)
				{
					typeCode3 = TypeCode.Double;
				}
				if (typeCode4 == TypeCode.Object)
				{
					throw new ArgumentException(Utils.GetResourceString("ForLoop_CommonType2", new string[]
					{
						Utils.VBFriendlyName(ObjectType.TypeFromTypeCode(typeCode)),
						Utils.VBFriendlyName(ObjectType.TypeFromTypeCode(typeCode2))
					}));
				}
				try
				{
					Counter = ObjectType.CTypeHelper(Counter, typeCode3);
				}
				catch (StackOverflowException ex)
				{
					throw ex;
				}
				catch (OutOfMemoryException ex2)
				{
					throw ex2;
				}
				catch (ThreadAbortException ex3)
				{
					throw ex3;
				}
				catch (Exception)
				{
					throw new ArgumentException(Utils.GetResourceString("ForLoop_ConvertToType3", new string[]
					{
						"Start",
						Utils.VBFriendlyName(Counter.GetType()),
						Utils.VBFriendlyName(ObjectType.TypeFromTypeCode(typeCode3))
					}));
				}
				try
				{
					objectFor.Limit = ObjectType.CTypeHelper(objectFor.Limit, typeCode3);
				}
				catch (StackOverflowException ex4)
				{
					throw ex4;
				}
				catch (OutOfMemoryException ex5)
				{
					throw ex5;
				}
				catch (ThreadAbortException ex6)
				{
					throw ex6;
				}
				catch (Exception)
				{
					throw new ArgumentException(Utils.GetResourceString("ForLoop_ConvertToType3", new string[]
					{
						"Limit",
						Utils.VBFriendlyName(objectFor.Limit.GetType()),
						Utils.VBFriendlyName(ObjectType.TypeFromTypeCode(typeCode3))
					}));
				}
				try
				{
					objectFor.StepValue = ObjectType.CTypeHelper(objectFor.StepValue, typeCode3);
				}
				catch (StackOverflowException ex7)
				{
					throw ex7;
				}
				catch (OutOfMemoryException ex8)
				{
					throw ex8;
				}
				catch (ThreadAbortException ex9)
				{
					throw ex9;
				}
				catch (Exception)
				{
					throw new ArgumentException(Utils.GetResourceString("ForLoop_ConvertToType3", new string[]
					{
						"Step",
						Utils.VBFriendlyName(objectFor.StepValue.GetType()),
						Utils.VBFriendlyName(ObjectType.TypeFromTypeCode(typeCode3))
					}));
				}
			}
			objectFor.Counter = ObjectType.AddObj(Counter, objectFor.StepValue);
			typeCode4 = ((IConvertible)objectFor.Counter).GetTypeCode();
			if (objectFor.EnumType != null)
			{
				CounterResult = Enum.ToObject(objectFor.EnumType, objectFor.Counter);
			}
			else
			{
				CounterResult = objectFor.Counter;
			}
			if (typeCode4 != typeCode3)
			{
				objectFor.Limit = ObjectType.CTypeHelper(objectFor.Limit, typeCode4);
				objectFor.StepValue = ObjectType.CTypeHelper(objectFor.StepValue, typeCode4);
				return false;
			}
			return FlowControl.CheckContinueLoop(objectFor);
		}

		/// <summary>
		///               Gets the enumerator for an array being iterated over in a For Each loop.
		///           </summary>
		/// <returns>
		///               The enumerator for <paramref name="ary" />.
		///           </returns>
		/// <param name="ary">
		///               An array being iterated over in a For Each loop.
		///           </param>
		// Token: 0x060003B3 RID: 947 RVA: 0x000168EC File Offset: 0x000158EC
		public static IEnumerator ForEachInArr(Array ary)
		{
			IEnumerator enumerator = ((IEnumerable)ary).GetEnumerator();
			if (enumerator == null)
			{
				throw ExceptionUtils.VbMakeException(92);
			}
			return enumerator;
		}

		/// <summary>
		///               Gets the enumerator for an object being iterated over in a For Each loop.
		///           </summary>
		/// <returns>
		///               The enumerator for <paramref name="obj" />.
		///           </returns>
		/// <param name="obj">
		///               An object being iterated over in a For Each loop.
		///           </param>
		// Token: 0x060003B4 RID: 948 RVA: 0x0001690C File Offset: 0x0001590C
		public static IEnumerator ForEachInObj(object obj)
		{
			if (obj == null)
			{
				throw ExceptionUtils.VbMakeException(91);
			}
			IEnumerable enumerable;
			try
			{
				enumerable = (IEnumerable)obj;
			}
			catch (StackOverflowException ex)
			{
				throw ex;
			}
			catch (OutOfMemoryException ex2)
			{
				throw ex2;
			}
			catch (ThreadAbortException ex3)
			{
				throw ex3;
			}
			catch (Exception)
			{
				throw ExceptionUtils.MakeException1(100, obj.GetType().ToString());
			}
			IEnumerator enumerator = enumerable.GetEnumerator();
			if (enumerator == null)
			{
				throw ExceptionUtils.MakeException1(100, obj.GetType().ToString());
			}
			return enumerator;
		}

		/// <summary>
		///               Sets a reference to the next object in a For Each loop.
		///           </summary>
		/// <returns>True if <paramref name="obj" /> refers to the next object; False if there are no more objects and <paramref name="obj" /> is Nothing.
		///           </returns>
		/// <param name="obj">
		///               The range variable of the For Each loop.
		///           </param>
		/// <param name="enumerator">
		///               The <see cref="T:System.Collections.IEnumerator" /> of the object being iterated over in the For Each loop.
		///           </param>
		// Token: 0x060003B5 RID: 949 RVA: 0x000169A0 File Offset: 0x000159A0
		public static bool ForEachNextObj(ref object obj, IEnumerator enumerator)
		{
			if (enumerator.MoveNext())
			{
				obj = enumerator.Current;
				return true;
			}
			obj = null;
			return false;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000169C4 File Offset: 0x000159C4
		private static bool CheckContinueLoop(FlowControl.ObjectFor LoopFor)
		{
			bool result;
			try
			{
				IComparable comparable = (IComparable)LoopFor.Counter;
				int num = comparable.CompareTo(LoopFor.Limit);
				if (LoopFor.PositiveStep)
				{
					if (num <= 0)
					{
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else if (num >= 0)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (InvalidCastException ex)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_IComparable2", new string[]
				{
					"loop control variable",
					Utils.VBFriendlyName(LoopFor.Counter)
				}));
			}
			return result;
		}

		/// <summary>
		///               Checks for a synchronization lock on the specified type.
		///           </summary>
		/// <param name="obj">
		///               The data type for which to check for synchronization lock.
		///           </param>
		// Token: 0x060003B7 RID: 951 RVA: 0x00016A50 File Offset: 0x00015A50
		public static void CheckForSyncLockOnValueType(object obj)
		{
			if (obj != null && obj.GetType().IsValueType)
			{
				throw new ArgumentException(Utils.GetResourceString("SyncLockRequiresReferenceType1", new string[]
				{
					Utils.VBFriendlyName(obj.GetType())
				}));
			}
		}

		// Token: 0x02000077 RID: 119
		private sealed class ObjectFor
		{
			// Token: 0x0400033B RID: 827
			public object Counter;

			// Token: 0x0400033C RID: 828
			public object Limit;

			// Token: 0x0400033D RID: 829
			public object StepValue;

			// Token: 0x0400033E RID: 830
			public bool PositiveStep;

			// Token: 0x0400033F RID: 831
			public Type EnumType;
		}
	}
}
