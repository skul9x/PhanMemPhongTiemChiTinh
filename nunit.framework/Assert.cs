using System;
using System.Collections;
using System.ComponentModel;

namespace NUnit.Framework
{
	// Token: 0x02000029 RID: 41
	public class Assert
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600008D RID: 141 RVA: 0x000036FC File Offset: 0x000026FC
		public static int Counter
		{
			get
			{
				int result = Assert.counter;
				Assert.counter = 0;
				return result;
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000371B File Offset: 0x0000271B
		private static void IncrementAssertCount()
		{
			Assert.counter++;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000372A File Offset: 0x0000272A
		protected Assert()
		{
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00003738 File Offset: 0x00002738
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new static bool Equals(object a, object b)
		{
			throw new AssertionException("Assert.Equals should not be used for Assertions");
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00003750 File Offset: 0x00002750
		public new static void ReferenceEquals(object a, object b)
		{
			throw new AssertionException("Assert.ReferenceEquals should not be used for Assertions");
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000375D File Offset: 0x0000275D
		public static void IsTrue(bool condition, string message, params object[] args)
		{
			Assert.DoAssert(new TrueAsserter(condition, message, args));
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000376E File Offset: 0x0000276E
		public static void IsTrue(bool condition, string message)
		{
			Assert.IsTrue(condition, message, null);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000377A File Offset: 0x0000277A
		public static void IsTrue(bool condition)
		{
			Assert.IsTrue(condition, string.Empty, null);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000378A File Offset: 0x0000278A
		public static void IsFalse(bool condition, string message, params object[] args)
		{
			Assert.DoAssert(new FalseAsserter(condition, message, args));
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000379B File Offset: 0x0000279B
		public static void IsFalse(bool condition, string message)
		{
			Assert.IsFalse(condition, message, null);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000037A7 File Offset: 0x000027A7
		public static void IsFalse(bool condition)
		{
			Assert.IsFalse(condition, string.Empty, null);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000037B7 File Offset: 0x000027B7
		public static void IsNotNull(object anObject, string message, params object[] args)
		{
			Assert.DoAssert(new NotNullAsserter(anObject, message, args));
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000037C8 File Offset: 0x000027C8
		public static void IsNotNull(object anObject, string message)
		{
			Assert.IsNotNull(anObject, message, null);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000037D4 File Offset: 0x000027D4
		public static void IsNotNull(object anObject)
		{
			Assert.IsNotNull(anObject, string.Empty, null);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000037E4 File Offset: 0x000027E4
		public static void IsNull(object anObject, string message, params object[] args)
		{
			Assert.DoAssert(new NullAsserter(anObject, message, args));
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000037F5 File Offset: 0x000027F5
		public static void IsNull(object anObject, string message)
		{
			Assert.IsNull(anObject, message, null);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003801 File Offset: 0x00002801
		public static void IsNull(object anObject)
		{
			Assert.IsNull(anObject, string.Empty, null);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00003811 File Offset: 0x00002811
		public static void IsNaN(double aDouble, string message, params object[] args)
		{
			Assert.DoAssert(new NaNAsserter(aDouble, message, args));
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00003822 File Offset: 0x00002822
		public static void IsNaN(double aDouble, string message)
		{
			Assert.IsNaN(aDouble, message, null);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000382E File Offset: 0x0000282E
		public static void IsNaN(double aDouble)
		{
			Assert.IsNaN(aDouble, string.Empty, null);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000383E File Offset: 0x0000283E
		public static void IsEmpty(string aString, string message, params object[] args)
		{
			Assert.DoAssert(new EmptyAsserter(aString, message, args));
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000384F File Offset: 0x0000284F
		public static void IsEmpty(string aString, string message)
		{
			Assert.IsEmpty(aString, message, null);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000385B File Offset: 0x0000285B
		public static void IsEmpty(string aString)
		{
			Assert.IsEmpty(aString, string.Empty, null);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000386B File Offset: 0x0000286B
		public static void IsEmpty(ICollection collection, string message, params object[] args)
		{
			Assert.DoAssert(new EmptyAsserter(collection, message, args));
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000387C File Offset: 0x0000287C
		public static void IsEmpty(ICollection collection, string message)
		{
			Assert.IsEmpty(collection, message, null);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00003888 File Offset: 0x00002888
		public static void IsEmpty(ICollection collection)
		{
			Assert.IsEmpty(collection, string.Empty, null);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00003898 File Offset: 0x00002898
		public static void IsNotEmpty(string aString, string message, params object[] args)
		{
			Assert.DoAssert(new NotEmptyAsserter(aString, message, args));
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000038A9 File Offset: 0x000028A9
		public static void IsNotEmpty(string aString, string message)
		{
			Assert.IsNotEmpty(aString, message, null);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000038B5 File Offset: 0x000028B5
		public static void IsNotEmpty(string aString)
		{
			Assert.IsNotEmpty(aString, string.Empty, null);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000038C5 File Offset: 0x000028C5
		public static void IsNotEmpty(ICollection collection, string message, params object[] args)
		{
			Assert.DoAssert(new NotEmptyAsserter(collection, message, args));
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000038D6 File Offset: 0x000028D6
		public static void IsNotEmpty(ICollection collection, string message)
		{
			Assert.IsNotEmpty(collection, message, null);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000038E2 File Offset: 0x000028E2
		public static void IsNotEmpty(ICollection collection)
		{
			Assert.IsNotEmpty(collection, string.Empty, null);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000038F2 File Offset: 0x000028F2
		public static void IsAssignableFrom(Type expected, object actual)
		{
			Assert.IsAssignableFrom(expected, actual, "");
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00003902 File Offset: 0x00002902
		public static void IsAssignableFrom(Type expected, object actual, string message)
		{
			Assert.IsAssignableFrom(expected, actual, message, null);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000390F File Offset: 0x0000290F
		public static void IsAssignableFrom(Type expected, object actual, string message, params object[] args)
		{
			Assert.DoAssert(new AssignableFromAsserter(expected, actual, message, args));
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003921 File Offset: 0x00002921
		public static void IsNotAssignableFrom(Type expected, object actual)
		{
			Assert.IsNotAssignableFrom(expected, actual, "");
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00003931 File Offset: 0x00002931
		public static void IsNotAssignableFrom(Type expected, object actual, string message)
		{
			Assert.IsNotAssignableFrom(expected, actual, message, null);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000393E File Offset: 0x0000293E
		public static void IsNotAssignableFrom(Type expected, object actual, string message, params object[] args)
		{
			Assert.DoAssert(new NotAssignableFromAsserter(expected, actual, message, args));
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003950 File Offset: 0x00002950
		public static void IsInstanceOfType(Type expected, object actual)
		{
			Assert.IsInstanceOfType(expected, actual, string.Empty, null);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003961 File Offset: 0x00002961
		public static void IsInstanceOfType(Type expected, object actual, string message)
		{
			Assert.IsInstanceOfType(expected, actual, message, null);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000396E File Offset: 0x0000296E
		public static void IsInstanceOfType(Type expected, object actual, string message, params object[] args)
		{
			Assert.DoAssert(new InstanceOfTypeAsserter(expected, actual, message, args));
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00003980 File Offset: 0x00002980
		public static void IsNotInstanceOfType(Type expected, object actual)
		{
			Assert.IsNotInstanceOfType(expected, actual, string.Empty, null);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00003991 File Offset: 0x00002991
		public static void IsNotInstanceOfType(Type expected, object actual, string message)
		{
			Assert.IsNotInstanceOfType(expected, actual, message, null);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000399E File Offset: 0x0000299E
		public static void IsNotInstanceOfType(Type expected, object actual, string message, params object[] args)
		{
			Assert.DoAssert(new NotInstanceOfTypeAsserter(expected, actual, message, args));
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000039B0 File Offset: 0x000029B0
		public static void AreEqual(int expected, int actual, string message, params object[] args)
		{
			Assert.DoAssert(new EqualAsserter(expected, actual, message, args));
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000039CC File Offset: 0x000029CC
		public static void AreEqual(int expected, int actual, string message)
		{
			Assert.AreEqual(expected, actual, message, null);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000039D9 File Offset: 0x000029D9
		public static void AreEqual(int expected, int actual)
		{
			Assert.AreEqual(expected, actual, string.Empty, null);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000039EA File Offset: 0x000029EA
		public static void AreEqual(uint expected, uint actual, string message, params object[] args)
		{
			Assert.DoAssert(new EqualAsserter(expected, actual, message, args));
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00003A06 File Offset: 0x00002A06
		public static void AreEqual(uint expected, uint actual, string message)
		{
			Assert.AreEqual(expected, actual, message, null);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00003A13 File Offset: 0x00002A13
		public static void AreEqual(uint expected, uint actual)
		{
			Assert.AreEqual(expected, actual, string.Empty, null);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00003A24 File Offset: 0x00002A24
		public static void AreEqual(decimal expected, decimal actual, string message, params object[] args)
		{
			Assert.DoAssert(new EqualAsserter(expected, actual, message, args));
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00003A40 File Offset: 0x00002A40
		public static void AreEqual(decimal expected, decimal actual, string message)
		{
			Assert.AreEqual(expected, actual, message, null);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00003A4D File Offset: 0x00002A4D
		public static void AreEqual(decimal expected, decimal actual)
		{
			Assert.AreEqual(expected, actual, string.Empty, null);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00003A5E File Offset: 0x00002A5E
		public static void AreEqual(double expected, double actual, double delta, string message, params object[] args)
		{
			Assert.DoAssert(new EqualAsserter(expected, actual, delta, message, args));
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00003A72 File Offset: 0x00002A72
		public static void AreEqual(double expected, double actual, double delta, string message)
		{
			Assert.AreEqual(expected, actual, delta, message, null);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00003A80 File Offset: 0x00002A80
		public static void AreEqual(double expected, double actual, double delta)
		{
			Assert.AreEqual(expected, actual, delta, string.Empty, null);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00003A92 File Offset: 0x00002A92
		public static void AreEqual(float expected, float actual, float delta, string message, params object[] args)
		{
			Assert.DoAssert(new EqualAsserter((double)expected, (double)actual, (double)delta, message, args));
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00003AA9 File Offset: 0x00002AA9
		public static void AreEqual(float expected, float actual, float delta, string message)
		{
			Assert.AreEqual(expected, actual, delta, message, null);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00003AB7 File Offset: 0x00002AB7
		public static void AreEqual(float expected, float actual, float delta)
		{
			Assert.AreEqual(expected, actual, delta, string.Empty, null);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00003AC9 File Offset: 0x00002AC9
		public static void AreEqual(object expected, object actual, string message, params object[] args)
		{
			Assert.DoAssert(new EqualAsserter(expected, actual, message, args));
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00003ADB File Offset: 0x00002ADB
		public static void AreEqual(object expected, object actual, string message)
		{
			Assert.AreEqual(expected, actual, message, null);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00003AE8 File Offset: 0x00002AE8
		public static void AreEqual(object expected, object actual)
		{
			Assert.AreEqual(expected, actual, string.Empty, null);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00003AF9 File Offset: 0x00002AF9
		public static void AreNotEqual(object expected, object actual, string message, params object[] args)
		{
			Assert.DoAssert(new NotEqualAsserter(expected, actual, message, args));
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00003B0B File Offset: 0x00002B0B
		public static void AreNotEqual(object expected, object actual, string message)
		{
			Assert.AreNotEqual(expected, actual, message, null);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00003B18 File Offset: 0x00002B18
		public static void AreNotEqual(object expected, object actual)
		{
			Assert.AreNotEqual(expected, actual, string.Empty, null);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00003B29 File Offset: 0x00002B29
		public static void AreNotEqual(int expected, int actual, string message, params object[] args)
		{
			Assert.DoAssert(new NotEqualAsserter(expected, actual, message, args));
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00003B45 File Offset: 0x00002B45
		public static void AreNotEqual(int expected, int actual, string message)
		{
			Assert.AreNotEqual(expected, actual, message, null);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00003B52 File Offset: 0x00002B52
		public static void AreNotEqual(int expected, int actual)
		{
			Assert.AreNotEqual(expected, actual, string.Empty, null);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00003B63 File Offset: 0x00002B63
		public static void AreNotEqual(uint expected, uint actual, string message, params object[] args)
		{
			Assert.DoAssert(new NotEqualAsserter(expected, actual, message, args));
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00003B7F File Offset: 0x00002B7F
		public static void AreNotEqual(uint expected, uint actual, string message)
		{
			Assert.AreNotEqual(expected, actual, message, null);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00003B8C File Offset: 0x00002B8C
		public static void AreNotEqual(uint expected, uint actual)
		{
			Assert.AreNotEqual(expected, actual, string.Empty, null);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00003B9D File Offset: 0x00002B9D
		public static void AreNotEqual(decimal expected, decimal actual, string message, params object[] args)
		{
			Assert.DoAssert(new NotEqualAsserter(expected, actual, message, args));
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00003BB9 File Offset: 0x00002BB9
		public static void AreNotEqual(decimal expected, decimal actual, string message)
		{
			Assert.AreNotEqual(expected, actual, message, null);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00003BC6 File Offset: 0x00002BC6
		public static void AreNotEqual(decimal expected, decimal actual)
		{
			Assert.AreNotEqual(expected, actual, string.Empty, null);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00003BD7 File Offset: 0x00002BD7
		public static void AreNotEqual(float expected, float actual, string message, params object[] args)
		{
			Assert.DoAssert(new NotEqualAsserter(expected, actual, message, args));
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00003BF3 File Offset: 0x00002BF3
		public static void AreNotEqual(float expected, float actual, string message)
		{
			Assert.AreNotEqual(expected, actual, message, null);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00003C00 File Offset: 0x00002C00
		public static void AreNotEqual(float expected, float actual)
		{
			Assert.AreNotEqual(expected, actual, string.Empty, null);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00003C11 File Offset: 0x00002C11
		public static void AreNotEqual(double expected, double actual, string message, params object[] args)
		{
			Assert.DoAssert(new NotEqualAsserter(expected, actual, message, args));
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00003C2D File Offset: 0x00002C2D
		public static void AreNotEqual(double expected, double actual, string message)
		{
			Assert.AreNotEqual(expected, actual, message, null);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00003C3A File Offset: 0x00002C3A
		public static void AreNotEqual(double expected, double actual)
		{
			Assert.AreNotEqual(expected, actual, string.Empty, null);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00003C4B File Offset: 0x00002C4B
		public static void AreSame(object expected, object actual, string message, params object[] args)
		{
			Assert.DoAssert(new SameAsserter(expected, actual, message, args));
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00003C5D File Offset: 0x00002C5D
		public static void AreSame(object expected, object actual, string message)
		{
			Assert.AreSame(expected, actual, message, null);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00003C6A File Offset: 0x00002C6A
		public static void AreSame(object expected, object actual)
		{
			Assert.AreSame(expected, actual, string.Empty, null);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00003C7B File Offset: 0x00002C7B
		public static void AreNotSame(object expected, object actual, string message, params object[] args)
		{
			Assert.DoAssert(new NotSameAsserter(expected, actual, message, args));
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00003C8D File Offset: 0x00002C8D
		public static void AreNotSame(object expected, object actual, string message)
		{
			Assert.AreNotSame(expected, actual, message, null);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00003C9A File Offset: 0x00002C9A
		public static void AreNotSame(object expected, object actual)
		{
			Assert.AreNotSame(expected, actual, string.Empty, null);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00003CAB File Offset: 0x00002CAB
		public static void Greater(int arg1, int arg2, string message, params object[] args)
		{
			Assert.DoAssert(new GreaterAsserter(arg2, arg1, message, args));
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00003CC7 File Offset: 0x00002CC7
		public static void Greater(int arg1, int arg2, string message)
		{
			Assert.Greater(arg1, arg2, message, null);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00003CD4 File Offset: 0x00002CD4
		public static void Greater(int arg1, int arg2)
		{
			Assert.Greater(arg1, arg2, string.Empty, null);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00003CE5 File Offset: 0x00002CE5
		public static void Greater(uint arg1, uint arg2, string message, params object[] args)
		{
			Assert.DoAssert(new GreaterAsserter(arg2, arg1, message, args));
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00003D01 File Offset: 0x00002D01
		public static void Greater(uint arg1, uint arg2, string message)
		{
			Assert.Greater(arg1, arg2, message, null);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00003D0E File Offset: 0x00002D0E
		public static void Greater(uint arg1, uint arg2)
		{
			Assert.Greater(arg1, arg2, string.Empty, null);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00003D1F File Offset: 0x00002D1F
		public static void Greater(decimal arg1, decimal arg2, string message, params object[] args)
		{
			Assert.DoAssert(new GreaterAsserter(arg2, arg1, message, args));
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00003D3B File Offset: 0x00002D3B
		public static void Greater(decimal arg1, decimal arg2, string message)
		{
			Assert.Greater(arg1, arg2, message, null);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00003D48 File Offset: 0x00002D48
		public static void Greater(decimal arg1, decimal arg2)
		{
			Assert.Greater(arg1, arg2, string.Empty, null);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00003D59 File Offset: 0x00002D59
		public static void Greater(double arg1, double arg2, string message, params object[] args)
		{
			Assert.DoAssert(new GreaterAsserter(arg2, arg1, message, args));
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00003D75 File Offset: 0x00002D75
		public static void Greater(double arg1, double arg2, string message)
		{
			Assert.Greater(arg1, arg2, message, null);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00003D82 File Offset: 0x00002D82
		public static void Greater(double arg1, double arg2)
		{
			Assert.Greater(arg1, arg2, string.Empty, null);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00003D93 File Offset: 0x00002D93
		public static void Greater(float arg1, float arg2, string message, params object[] args)
		{
			Assert.DoAssert(new GreaterAsserter(arg2, arg1, message, args));
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00003DAF File Offset: 0x00002DAF
		public static void Greater(float arg1, float arg2, string message)
		{
			Assert.Greater(arg1, arg2, message, null);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00003DBC File Offset: 0x00002DBC
		public static void Greater(float arg1, float arg2)
		{
			Assert.Greater(arg1, arg2, string.Empty, null);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00003DCD File Offset: 0x00002DCD
		public static void Greater(IComparable arg1, IComparable arg2, string message, params object[] args)
		{
			Assert.DoAssert(new GreaterAsserter(arg2, arg1, message, args));
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00003DDF File Offset: 0x00002DDF
		public static void Greater(IComparable arg1, IComparable arg2, string message)
		{
			Assert.Greater(arg1, arg2, message, null);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00003DEC File Offset: 0x00002DEC
		public static void Greater(IComparable arg1, IComparable arg2)
		{
			Assert.Greater(arg1, arg2, string.Empty, null);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00003DFD File Offset: 0x00002DFD
		public static void Less(int arg1, int arg2, string message, params object[] args)
		{
			Assert.DoAssert(new LessAsserter(arg2, arg1, message, args));
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00003E19 File Offset: 0x00002E19
		public static void Less(int arg1, int arg2, string message)
		{
			Assert.Less(arg1, arg2, message, null);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00003E26 File Offset: 0x00002E26
		public static void Less(int arg1, int arg2)
		{
			Assert.Less(arg1, arg2, string.Empty, null);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00003E37 File Offset: 0x00002E37
		public static void Less(uint arg1, uint arg2, string message, params object[] args)
		{
			Assert.DoAssert(new LessAsserter(arg2, arg1, message, args));
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00003E53 File Offset: 0x00002E53
		public static void Less(uint arg1, uint arg2, string message)
		{
			Assert.Less(arg1, arg2, message, null);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00003E60 File Offset: 0x00002E60
		public static void Less(uint arg1, uint arg2)
		{
			Assert.Less(arg1, arg2, string.Empty, null);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00003E71 File Offset: 0x00002E71
		public static void Less(decimal arg1, decimal arg2, string message, params object[] args)
		{
			Assert.DoAssert(new LessAsserter(arg2, arg1, message, args));
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00003E8D File Offset: 0x00002E8D
		public static void Less(decimal arg1, decimal arg2, string message)
		{
			Assert.Less(arg1, arg2, message, null);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00003E9A File Offset: 0x00002E9A
		public static void Less(decimal arg1, decimal arg2)
		{
			Assert.Less(arg1, arg2, string.Empty, null);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00003EAB File Offset: 0x00002EAB
		public static void Less(double arg1, double arg2, string message, params object[] args)
		{
			Assert.DoAssert(new LessAsserter(arg2, arg1, message, args));
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00003EC7 File Offset: 0x00002EC7
		public static void Less(double arg1, double arg2, string message)
		{
			Assert.Less(arg1, arg2, message, null);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00003ED4 File Offset: 0x00002ED4
		public static void Less(double arg1, double arg2)
		{
			Assert.Less(arg1, arg2, string.Empty, null);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00003EE5 File Offset: 0x00002EE5
		public static void Less(float arg1, float arg2, string message, params object[] args)
		{
			Assert.DoAssert(new LessAsserter(arg2, arg1, message, args));
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00003F01 File Offset: 0x00002F01
		public static void Less(float arg1, float arg2, string message)
		{
			Assert.Less(arg1, arg2, message, null);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00003F0E File Offset: 0x00002F0E
		public static void Less(float arg1, float arg2)
		{
			Assert.Less(arg1, arg2, string.Empty, null);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00003F1F File Offset: 0x00002F1F
		public static void Less(IComparable arg1, IComparable arg2, string message, params object[] args)
		{
			Assert.DoAssert(new LessAsserter(arg2, arg1, message, args));
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00003F31 File Offset: 0x00002F31
		public static void Less(IComparable arg1, IComparable arg2, string message)
		{
			Assert.Less(arg1, arg2, message, null);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00003F3E File Offset: 0x00002F3E
		public static void Less(IComparable arg1, IComparable arg2)
		{
			Assert.Less(arg1, arg2, string.Empty, null);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00003F4F File Offset: 0x00002F4F
		public static void Contains(object expected, IList actual, string message, params object[] args)
		{
			Assert.DoAssert(new ListContentsAsserter(expected, actual, message, args));
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00003F61 File Offset: 0x00002F61
		public static void Contains(object expected, IList actual, string message)
		{
			Assert.Contains(expected, actual, message, null);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00003F6E File Offset: 0x00002F6E
		public static void Contains(object expected, IList actual)
		{
			Assert.Contains(expected, actual, string.Empty, null);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00003F80 File Offset: 0x00002F80
		public static void Fail(string message, params object[] args)
		{
			if (message == null)
			{
				message = string.Empty;
			}
			else if (args != null && args.Length > 0)
			{
				message = string.Format(message, args);
			}
			throw new AssertionException(message);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00003FC4 File Offset: 0x00002FC4
		public static void Fail(string message)
		{
			Assert.Fail(message, null);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00003FCF File Offset: 0x00002FCF
		public static void Fail()
		{
			Assert.Fail(string.Empty, null);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00003FE0 File Offset: 0x00002FE0
		public static void Ignore(string message, params object[] args)
		{
			if (message == null)
			{
				message = string.Empty;
			}
			else if (args != null && args.Length > 0)
			{
				message = string.Format(message, args);
			}
			throw new IgnoreException(message);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00004024 File Offset: 0x00003024
		public static void Ignore(string message)
		{
			Assert.Ignore(message, null);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000402F File Offset: 0x0000302F
		public static void Ignore()
		{
			Assert.Ignore(string.Empty, null);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00004040 File Offset: 0x00003040
		public static void DoAssert(IAsserter asserter)
		{
			Assert.IncrementAssertCount();
			if (!asserter.Test())
			{
				throw new AssertionException(asserter.Message);
			}
		}

		// Token: 0x0400001E RID: 30
		private static int counter = 0;
	}
}
