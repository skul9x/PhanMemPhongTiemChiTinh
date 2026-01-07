using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               Contains utilities that the Visual Basic compiler uses.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000BC RID: 188
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class Utils
	{
		// Token: 0x0600064F RID: 1615 RVA: 0x00030F4C File Offset: 0x0002FF4C
		private Utils()
		{
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x00030F54 File Offset: 0x0002FF54
		internal static ResourceManager VBAResourceManager
		{
			get
			{
				if (Utils.m_VBAResourceManager != null)
				{
					return Utils.m_VBAResourceManager;
				}
				object resourceManagerSyncObj = Utils.ResourceManagerSyncObj;
				ObjectFlowControl.CheckForSyncLockOnValueType(resourceManagerSyncObj);
				lock (resourceManagerSyncObj)
				{
					if (!Utils.m_TriedLoadingResourceManager)
					{
						try
						{
							Utils.m_VBAResourceManager = new ResourceManager("Microsoft.VisualBasic", Assembly.GetExecutingAssembly());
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
						}
						Utils.m_TriedLoadingResourceManager = true;
					}
				}
				return Utils.m_VBAResourceManager;
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00031004 File Offset: 0x00030004
		internal static string GetResourceString(vbErrors ResourceId)
		{
			return Utils.GetResourceString("ID" + Conversions.ToString((int)ResourceId));
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00031028 File Offset: 0x00030028
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal static string GetResourceString(string ResourceKey)
		{
			if (Utils.VBAResourceManager == null)
			{
				return "Message text unavailable.  Resource file 'Microsoft.VisualBasic resources' not found.";
			}
			string text;
			try
			{
				text = Utils.VBAResourceManager.GetString(ResourceKey, Utils.GetCultureInfo());
				if (text == null)
				{
					text = Utils.VBAResourceManager.GetString("ID95");
				}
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
				text = "Message text unavailable.  Resource file 'Microsoft.VisualBasic resources' not found.";
			}
			return text;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x000310B4 File Offset: 0x000300B4
		internal static string GetResourceString(string ResourceKey, bool NotUsed)
		{
			if (Utils.VBAResourceManager == null)
			{
				return "Message text unavailable.  Resource file 'Microsoft.VisualBasic resources' not found.";
			}
			string text;
			try
			{
				text = Utils.VBAResourceManager.GetString(ResourceKey, Utils.GetCultureInfo());
				if (text == null)
				{
					text = Utils.VBAResourceManager.GetString(ResourceKey);
				}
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
				text = null;
			}
			return text;
		}

		/// <summary>
		///               Retrieves and formats a localized resource string or error message.
		///           </summary>
		/// <returns>
		///               A formatted resource string or error message.
		///           </returns>
		/// <param name="ResourceKey">
		///               The identifier of the string or error message to retrieve.
		///           </param>
		/// <param name="Args">
		///               An array of parameters to replace placeholders in the string or error message.
		///           </param>
		// Token: 0x06000654 RID: 1620 RVA: 0x00031138 File Offset: 0x00030138
		public static string GetResourceString(string ResourceKey, params string[] Args)
		{
			string text = null;
			string text2 = null;
			try
			{
				text = Utils.GetResourceString(ResourceKey);
				text2 = string.Format(Thread.CurrentThread.CurrentUICulture, text, Args);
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
			catch (Exception ex4)
			{
			}
			finally
			{
			}
			if (Operators.CompareString(text2, "", false) != 0)
			{
				return text2;
			}
			return text;
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x000311C8 File Offset: 0x000301C8
		internal static string StdFormat(string s)
		{
			NumberFormatInfo numberFormat = Thread.CurrentThread.CurrentCulture.NumberFormat;
			int num = s.IndexOf(numberFormat.NumberDecimalSeparator);
			if (num == -1)
			{
				return s;
			}
			char c;
			char c2;
			char c3;
			try
			{
				c = s[0];
				c2 = s[1];
				c3 = s[2];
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
			}
			if (s[num] == '.')
			{
				if (c == '0' && c2 == '.')
				{
					return s.Substring(1);
				}
				if (c != '-')
				{
					if (c != '+')
					{
						if (c != ' ')
						{
							return s;
						}
					}
				}
				if (c2 == '0' && c3 == '.')
				{
					goto IL_8D;
				}
				return s;
			}
			IL_8D:
			StringBuilder stringBuilder = new StringBuilder(s);
			stringBuilder[num] = '.';
			string result;
			if (c == '0' && c2 == '.')
			{
				result = stringBuilder.ToString(1, checked(stringBuilder.Length - 1));
			}
			else
			{
				if (c != '-')
				{
					if (c != '+')
					{
						if (c != ' ')
						{
							goto IL_EE;
						}
					}
				}
				if (c2 == '0' && c3 == '.')
				{
					stringBuilder.Remove(1, 1);
					return stringBuilder.ToString();
				}
				IL_EE:
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00031304 File Offset: 0x00030304
		internal static string OctFromLong(long Val)
		{
			string text = "";
			int num = Convert.ToInt32('0');
			checked
			{
				bool flag;
				if (Val < 0L)
				{
					Val = long.MaxValue + Val + 1L;
					flag = true;
				}
				do
				{
					int num2 = (int)(Val % 8L);
					Val >>= 3;
					text += Conversions.ToString(Strings.ChrW(num2 + num));
				}
				while (Val > 0L);
				text = Strings.StrReverse(text);
				if (flag)
				{
					text = "1" + text;
				}
				return text;
			}
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00031374 File Offset: 0x00030374
		internal static string OctFromULong(ulong Val)
		{
			string text = "";
			int num = Convert.ToInt32('0');
			checked
			{
				do
				{
					int num2 = (int)(Val % 8UL);
					Val >>= 3;
					text += Conversions.ToString(Strings.ChrW(num2 + num));
				}
				while (Val != 0UL);
				return Strings.StrReverse(text);
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x000313BC File Offset: 0x000303BC
		[DebuggerHidden]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		internal static void SetTime(DateTime dtTime)
		{
			NativeTypes.SystemTime systemTime = new NativeTypes.SystemTime();
			SafeNativeMethods.GetLocalTime(systemTime);
			checked
			{
				systemTime.wHour = (short)dtTime.Hour;
				systemTime.wMinute = (short)dtTime.Minute;
				systemTime.wSecond = (short)dtTime.Second;
				systemTime.wMilliseconds = (short)dtTime.Millisecond;
				if (UnsafeNativeMethods.SetLocalTime(systemTime) != 0)
				{
					return;
				}
				if (Marshal.GetLastWin32Error() == 87)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
				}
				throw new SecurityException(Utils.GetResourceString("SetLocalTimeFailure"));
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00031440 File Offset: 0x00030440
		[DebuggerHidden]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		internal static void SetDate(DateTime vDate)
		{
			NativeTypes.SystemTime systemTime = new NativeTypes.SystemTime();
			SafeNativeMethods.GetLocalTime(systemTime);
			checked
			{
				systemTime.wYear = (short)vDate.Year;
				systemTime.wMonth = (short)vDate.Month;
				systemTime.wDay = (short)vDate.Day;
				if (UnsafeNativeMethods.SetLocalTime(systemTime) != 0)
				{
					return;
				}
				if (Marshal.GetLastWin32Error() == 87)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
				}
				throw new SecurityException(Utils.GetResourceString("SetLocalDateFailure"));
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x000314B8 File Offset: 0x000304B8
		internal static DateTimeFormatInfo GetDateTimeFormatInfo()
		{
			return Thread.CurrentThread.CurrentCulture.DateTimeFormat;
		}

		/// <summary>
		///               Throws a localized Visual Basic exception.
		///           </summary>
		/// <param name="hr">
		///               The Visual Basic error identifier.
		///           </param>
		// Token: 0x0600065B RID: 1627 RVA: 0x000314D4 File Offset: 0x000304D4
		public static void ThrowException(int hr)
		{
			throw ExceptionUtils.VbMakeException(hr);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x000314DC File Offset: 0x000304DC
		internal static int MapHRESULT(int lNumber)
		{
			if (lNumber > 0)
			{
				return lNumber;
			}
			if ((lNumber & 536805376) == 655360)
			{
				return lNumber & 65535;
			}
			int result;
			if (lNumber == -2147467263)
			{
				result = 32768;
			}
			else if (lNumber == -2147467262)
			{
				result = 430;
			}
			else if (lNumber == -2147467260)
			{
				result = 287;
			}
			else if (lNumber == -2147352575)
			{
				result = 438;
			}
			else if (lNumber == -2147352573)
			{
				result = 438;
			}
			else if (lNumber == -2147352572)
			{
				result = 448;
			}
			else if (lNumber == -2147352571)
			{
				result = 13;
			}
			else if (lNumber == -2147352570)
			{
				result = 438;
			}
			else if (lNumber == -2147352569)
			{
				result = 446;
			}
			else if (lNumber == -2147352568)
			{
				result = 458;
			}
			else if (lNumber == -2147352566)
			{
				result = 6;
			}
			else if (lNumber == -2147352565)
			{
				result = 9;
			}
			else if (lNumber == -2147352564)
			{
				result = 447;
			}
			else if (lNumber == -2147352563)
			{
				result = 10;
			}
			else if (lNumber == -2147352562)
			{
				result = 450;
			}
			else if (lNumber == -2147352561)
			{
				result = 449;
			}
			else if (lNumber == -2147352559)
			{
				result = 451;
			}
			else if (lNumber == -2147352558)
			{
				result = 11;
			}
			else if (lNumber == -2147319786)
			{
				result = 32790;
			}
			else if (lNumber == -2147319785)
			{
				result = 461;
			}
			else if (lNumber == -2147319784)
			{
				result = 32792;
			}
			else if (lNumber == -2147319783)
			{
				result = 32793;
			}
			else if (lNumber == -2147319780)
			{
				result = 32796;
			}
			else if (lNumber == -2147319779)
			{
				result = 32797;
			}
			else if (lNumber == -2147319769)
			{
				result = 32807;
			}
			else if (lNumber == -2147319768)
			{
				result = 32808;
			}
			else if (lNumber == -2147319767)
			{
				result = 32809;
			}
			else if (lNumber == -2147319766)
			{
				result = 32810;
			}
			else if (lNumber == -2147319765)
			{
				result = 32811;
			}
			else if (lNumber == -2147319764)
			{
				result = 32812;
			}
			else if (lNumber == -2147319763)
			{
				result = 32813;
			}
			else if (lNumber == -2147319762)
			{
				result = 32814;
			}
			else if (lNumber == -2147319761)
			{
				result = 453;
			}
			else if (lNumber == -2147317571)
			{
				result = 35005;
			}
			else if (lNumber == -2147317563)
			{
				result = 35013;
			}
			else if (lNumber == -2147316576)
			{
				result = 13;
			}
			else if (lNumber == -2147316575)
			{
				result = 9;
			}
			else if (lNumber == -2147316574)
			{
				result = 57;
			}
			else if (lNumber == -2147316573)
			{
				result = 322;
			}
			else if (lNumber == -2147312566)
			{
				result = 48;
			}
			else if (lNumber == -2147312509)
			{
				result = 40067;
			}
			else if (lNumber == -2147312508)
			{
				result = 40068;
			}
			else if (lNumber == -2147287039)
			{
				result = 32774;
			}
			else if (lNumber == -2147287038)
			{
				result = 53;
			}
			else if (lNumber == -2147287037)
			{
				result = 76;
			}
			else if (lNumber == -2147287036)
			{
				result = 67;
			}
			else if (lNumber == -2147287035)
			{
				result = 70;
			}
			else if (lNumber == -2147287034)
			{
				result = 32772;
			}
			else if (lNumber == -2147287032)
			{
				result = 7;
			}
			else if (lNumber == -2147287022)
			{
				result = 67;
			}
			else if (lNumber == -2147287021)
			{
				result = 70;
			}
			else if (lNumber == -2147287015)
			{
				result = 32771;
			}
			else if (lNumber == -2147287011)
			{
				result = 32773;
			}
			else if (lNumber == -2147287010)
			{
				result = 32772;
			}
			else if (lNumber == -2147287008)
			{
				result = 75;
			}
			else if (lNumber == -2147287007)
			{
				result = 70;
			}
			else if (lNumber == -2147286960)
			{
				result = 58;
			}
			else if (lNumber == -2147286928)
			{
				result = 61;
			}
			else if (lNumber == -2147286789)
			{
				result = 32792;
			}
			else if (lNumber == -2147286788)
			{
				result = 53;
			}
			else if (lNumber == -2147286787)
			{
				result = 32792;
			}
			else if (lNumber == -2147286786)
			{
				result = 32768;
			}
			else if (lNumber == -2147286784)
			{
				result = 70;
			}
			else if (lNumber == -2147286783)
			{
				result = 70;
			}
			else if (lNumber == -2147286782)
			{
				result = 32773;
			}
			else if (lNumber == -2147286781)
			{
				result = 57;
			}
			else if (lNumber == -2147286780)
			{
				result = 32793;
			}
			else if (lNumber == -2147286779)
			{
				result = 32793;
			}
			else if (lNumber == -2147286778)
			{
				result = 32789;
			}
			else if (lNumber == -2147286777)
			{
				result = 32793;
			}
			else if (lNumber == -2147286776)
			{
				result = 32793;
			}
			else if (lNumber == -2147221230)
			{
				result = 429;
			}
			else if (lNumber == -2147221164)
			{
				result = 429;
			}
			else if (lNumber == -2147221021)
			{
				result = 429;
			}
			else if (lNumber == -2147221018)
			{
				result = 432;
			}
			else if (lNumber == -2147221014)
			{
				result = 432;
			}
			else if (lNumber == -2147221005)
			{
				result = 429;
			}
			else if (lNumber == -2147221003)
			{
				result = 429;
			}
			else if (lNumber == -2147220994)
			{
				result = 429;
			}
			else if (lNumber == -2147024891)
			{
				result = 70;
			}
			else if (lNumber == -2147024882)
			{
				result = 7;
			}
			else if (lNumber == -2147024809)
			{
				result = 5;
			}
			else if (lNumber == -2147023174)
			{
				result = 462;
			}
			else if (lNumber == -2146959355)
			{
				result = 429;
			}
			else
			{
				result = lNumber;
			}
			return result;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00031AD8 File Offset: 0x00030AD8
		internal static CultureInfo GetCultureInfo()
		{
			return Thread.CurrentThread.CurrentCulture;
		}

		/// <summary>
		///               Sets the culture of the current thread.
		///           </summary>
		/// <returns>
		///               The previous value of the <see cref="P:System.Threading.Thread.CurrentCulture" /> property for the current thread.
		///           </returns>
		/// <param name="Culture">
		///               A <see cref="T:System.Globalization.CultureInfo" /> object to set as the culture of the current thread.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="ControlThread" />
		/// </PermissionSet>
		// Token: 0x0600065E RID: 1630 RVA: 0x00031AF0 File Offset: 0x00030AF0
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.SelfAffectingThreading)]
		public static object SetCultureInfo(CultureInfo Culture)
		{
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			Thread.CurrentThread.CurrentCulture = Culture;
			return currentCulture;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00031B14 File Offset: 0x00030B14
		internal static CultureInfo GetInvariantCultureInfo()
		{
			return CultureInfo.InvariantCulture;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00031B28 File Offset: 0x00030B28
		internal static Encoding GetFileIOEncoding()
		{
			return Encoding.Default;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00031B3C File Offset: 0x00030B3C
		internal static int GetLocaleCodePage()
		{
			return Thread.CurrentThread.CurrentCulture.TextInfo.ANSICodePage;
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00031B60 File Offset: 0x00030B60
		internal static Assembly VBRuntimeAssembly
		{
			get
			{
				if (Utils.m_VBRuntimeAssembly != null)
				{
					return Utils.m_VBRuntimeAssembly;
				}
				Utils.m_VBRuntimeAssembly = Assembly.GetExecutingAssembly();
				return Utils.m_VBRuntimeAssembly;
			}
		}

		/// <summary>
		///               Used by the Visual Basic compiler as a helper for Redim.
		///           </summary>
		/// <returns>
		///               The copied array.
		///           </returns>
		/// <param name="arySrc">
		///               The array to be copied.
		///           </param>
		/// <param name="aryDest">
		///               The destination array.
		///           </param>
		// Token: 0x06000663 RID: 1635 RVA: 0x00031B8C File Offset: 0x00030B8C
		public static Array CopyArray(Array arySrc, Array aryDest)
		{
			if (arySrc == null)
			{
				return aryDest;
			}
			int length = arySrc.Length;
			if (length == 0)
			{
				return aryDest;
			}
			if (aryDest.Rank != arySrc.Rank)
			{
				throw ExceptionUtils.VbMakeException(new InvalidCastException(Utils.GetResourceString("Array_RankMismatch")), 9);
			}
			int num = 0;
			checked
			{
				int num2 = aryDest.Rank - 2;
				for (int i = num; i <= num2; i++)
				{
					if (aryDest.GetUpperBound(i) != arySrc.GetUpperBound(i))
					{
						throw ExceptionUtils.VbMakeException(new ArrayTypeMismatchException(Utils.GetResourceString("Array_TypeMismatch")), 9);
					}
				}
				if (length > aryDest.Length)
				{
					length = aryDest.Length;
				}
				if (arySrc.Rank > 1)
				{
					int rank = arySrc.Rank;
					int length2 = arySrc.GetLength(rank - 1);
					int length3 = aryDest.GetLength(rank - 1);
					if (length3 == 0)
					{
						return aryDest;
					}
					int length4 = Math.Min(length2, length3);
					int num3 = 0;
					int num4 = arySrc.Length / length2 - 1;
					for (int j = num3; j <= num4; j++)
					{
						Array.Copy(arySrc, j * length2, aryDest, j * length3, length4);
					}
				}
				else
				{
					Array.Copy(arySrc, aryDest, length);
				}
				return aryDest;
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00031C90 File Offset: 0x00030C90
		internal static string ToHalfwidthNumbers(string s, CultureInfo culture)
		{
			int lcid = culture.LCID;
			int num = lcid & 1023;
			if (num != 4 && num != 17 && num != 18)
			{
				return s;
			}
			return Strings.vbLCMapString(culture, 4194304, s);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00031CC8 File Offset: 0x00030CC8
		internal static bool IsHexOrOctValue(string Value, ref long i64Value)
		{
			int length = Value.Length;
			checked
			{
				int i;
				while (i < length)
				{
					char c = Value[i];
					if (c == '&' && i + 2 < length)
					{
						c = char.ToLower(Value[i + 1], CultureInfo.InvariantCulture);
						string value = Utils.ToHalfwidthNumbers(Value.Substring(i + 2), Utils.GetCultureInfo());
						if (c == 'h')
						{
							i64Value = Convert.ToInt64(value, 16);
						}
						else
						{
							if (c != 'o')
							{
								throw new FormatException();
							}
							i64Value = Convert.ToInt64(value, 8);
						}
						return true;
					}
					if (c != ' ' && c != '\u3000')
					{
						return false;
					}
					i++;
				}
				return false;
			}
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00031D60 File Offset: 0x00030D60
		internal static bool IsHexOrOctValue(string Value, ref ulong ui64Value)
		{
			int length = Value.Length;
			checked
			{
				int i;
				while (i < length)
				{
					char c = Value[i];
					if (c == '&' && i + 2 < length)
					{
						c = char.ToLower(Value[i + 1], CultureInfo.InvariantCulture);
						string value = Utils.ToHalfwidthNumbers(Value.Substring(i + 2), Utils.GetCultureInfo());
						if (c == 'h')
						{
							ui64Value = Convert.ToUInt64(value, 16);
						}
						else
						{
							if (c != 'o')
							{
								throw new FormatException();
							}
							ui64Value = Convert.ToUInt64(value, 8);
						}
						return true;
					}
					if (c != ' ' && c != '\u3000')
					{
						return false;
					}
					i++;
				}
				return false;
			}
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00031DF8 File Offset: 0x00030DF8
		internal static string VBFriendlyName(object Obj)
		{
			if (Obj == null)
			{
				return "Nothing";
			}
			return Utils.VBFriendlyName(Obj.GetType(), Obj);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00031E1C File Offset: 0x00030E1C
		internal static string VBFriendlyName(Type typ)
		{
			return Utils.VBFriendlyNameOfType(typ, false);
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00031E30 File Offset: 0x00030E30
		internal static string VBFriendlyName(Type typ, object o)
		{
			if (typ.IsCOMObject && Operators.CompareString(typ.FullName, "System.__ComObject", false) == 0)
			{
				return Information.TypeNameOfCOMObject(o, false);
			}
			return Utils.VBFriendlyNameOfType(typ, false);
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00031E68 File Offset: 0x00030E68
		internal static string VBFriendlyNameOfType(Type typ, bool FullName = false)
		{
			string arraySuffixAndElementType = Utils.GetArraySuffixAndElementType(ref typ);
			TypeCode typeCode;
			if (typ.IsEnum)
			{
				typeCode = TypeCode.Object;
			}
			else
			{
				typeCode = Type.GetTypeCode(typ);
			}
			string text;
			switch (typeCode)
			{
			case TypeCode.DBNull:
				text = "DBNull";
				goto IL_1B1;
			case TypeCode.Boolean:
				text = "Boolean";
				goto IL_1B1;
			case TypeCode.Char:
				text = "Char";
				goto IL_1B1;
			case TypeCode.SByte:
				text = "SByte";
				goto IL_1B1;
			case TypeCode.Byte:
				text = "Byte";
				goto IL_1B1;
			case TypeCode.Int16:
				text = "Short";
				goto IL_1B1;
			case TypeCode.UInt16:
				text = "UShort";
				goto IL_1B1;
			case TypeCode.Int32:
				text = "Integer";
				goto IL_1B1;
			case TypeCode.UInt32:
				text = "UInteger";
				goto IL_1B1;
			case TypeCode.Int64:
				text = "Long";
				goto IL_1B1;
			case TypeCode.UInt64:
				text = "ULong";
				goto IL_1B1;
			case TypeCode.Single:
				text = "Single";
				goto IL_1B1;
			case TypeCode.Double:
				text = "Double";
				goto IL_1B1;
			case TypeCode.Decimal:
				text = "Decimal";
				goto IL_1B1;
			case TypeCode.DateTime:
				text = "Date";
				goto IL_1B1;
			case TypeCode.String:
				text = "String";
				goto IL_1B1;
			}
			if (Symbols.IsGenericParameter(typ))
			{
				text = typ.Name;
			}
			else
			{
				string text2 = null;
				string genericArgsSuffix = Utils.GetGenericArgsSuffix(typ);
				string text3;
				if (FullName)
				{
					if (typ.IsNested)
					{
						text2 = Utils.VBFriendlyNameOfType(typ.DeclaringType, true);
						text3 = typ.Name;
					}
					else
					{
						text3 = typ.FullName;
					}
				}
				else
				{
					text3 = typ.Name;
				}
				if (genericArgsSuffix != null)
				{
					int num = text3.LastIndexOf('`');
					if (num != -1)
					{
						text3 = text3.Substring(0, num);
					}
					text = text3 + genericArgsSuffix;
				}
				else
				{
					text = text3;
				}
				if (text2 != null)
				{
					text = text2 + "." + text;
				}
			}
			IL_1B1:
			if (arraySuffixAndElementType != null)
			{
				text += arraySuffixAndElementType;
			}
			return text;
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00032034 File Offset: 0x00031034
		private static string GetArraySuffixAndElementType(ref Type typ)
		{
			if (!typ.IsArray)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			do
			{
				stringBuilder.Append("(");
				stringBuilder.Append(',', checked(typ.GetArrayRank() - 1));
				stringBuilder.Append(")");
				typ = typ.GetElementType();
			}
			while (typ.IsArray);
			return stringBuilder.ToString();
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00032094 File Offset: 0x00031094
		private static string GetGenericArgsSuffix(Type typ)
		{
			if (!typ.IsGenericType)
			{
				return null;
			}
			Type[] genericArguments = typ.GetGenericArguments();
			int num = genericArguments.Length;
			int num2 = num;
			checked
			{
				if (typ.IsNested && typ.DeclaringType.IsGenericType)
				{
					num2 -= typ.DeclaringType.GetGenericArguments().Length;
				}
				if (num2 == 0)
				{
					return null;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("(Of ");
				int num3 = num - num2;
				int num4 = num - 1;
				for (int i = num3; i <= num4; i++)
				{
					stringBuilder.Append(Utils.VBFriendlyNameOfType(genericArguments[i], false));
					if (i != num - 1)
					{
						stringBuilder.Append(',');
					}
				}
				stringBuilder.Append(")");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00032148 File Offset: 0x00031148
		internal static string ParameterToString(ParameterInfo Parameter)
		{
			string text = "";
			Type type = Parameter.ParameterType;
			if (Parameter.IsOptional)
			{
				text += "[";
			}
			if (type.IsByRef)
			{
				text += "ByRef ";
				type = type.GetElementType();
			}
			else if (Symbols.IsParamArray(Parameter))
			{
				text += "ParamArray ";
			}
			text = text + Parameter.Name + " As " + Utils.VBFriendlyNameOfType(type, true);
			if (Parameter.IsOptional)
			{
				object defaultValue = Parameter.DefaultValue;
				if (defaultValue == null)
				{
					text += " = Nothing";
				}
				else
				{
					Type type2 = defaultValue.GetType();
					if (type2 != Utils.VoidType)
					{
						if (Symbols.IsEnum(type2))
						{
							text = text + " = " + Enum.GetName(type2, defaultValue);
						}
						else
						{
							text = text + " = " + Conversions.ToString(defaultValue);
						}
					}
				}
				text += "]";
			}
			return text;
		}

		/// <summary>
		///               Returns a Visual Basic method signature.
		///           </summary>
		/// <returns>
		///               The Visual Basic method signature for the supplied <see cref="T:System.Reflection.MethodBase" /> object.
		///           </returns>
		/// <param name="Method">
		///               A <see cref="T:System.Reflection.MethodBase" /> object to return a Visual Basic method signature for.
		///           </param>
		// Token: 0x0600066E RID: 1646 RVA: 0x00032230 File Offset: 0x00031230
		public static string MethodToString(MethodBase Method)
		{
			Type type = null;
			string text = "";
			if (Method.MemberType == MemberTypes.Method)
			{
				type = ((MethodInfo)Method).ReturnType;
			}
			if (Method.IsPublic)
			{
				text += "Public ";
			}
			else if (Method.IsPrivate)
			{
				text += "Private ";
			}
			else if (Method.IsAssembly)
			{
				text += "Friend ";
			}
			if ((Method.Attributes & MethodAttributes.Virtual) != MethodAttributes.PrivateScope)
			{
				if (!Method.DeclaringType.IsInterface)
				{
					text += "Overrides ";
				}
			}
			else if (Symbols.IsShared(Method))
			{
				text += "Shared ";
			}
			Symbols.UserDefinedOperator userDefinedOperator = Symbols.UserDefinedOperator.UNDEF;
			if (Symbols.IsUserDefinedOperator(Method))
			{
				userDefinedOperator = Symbols.MapToUserDefinedOperator(Method);
			}
			if (userDefinedOperator != Symbols.UserDefinedOperator.UNDEF)
			{
				if (userDefinedOperator == Symbols.UserDefinedOperator.Narrow)
				{
					text += "Narrowing ";
				}
				else if (userDefinedOperator == Symbols.UserDefinedOperator.Widen)
				{
					text += "Widening ";
				}
				text += "Operator ";
			}
			else if (type == null || type == Utils.VoidType)
			{
				text += "Sub ";
			}
			else
			{
				text += "Function ";
			}
			if (userDefinedOperator != Symbols.UserDefinedOperator.UNDEF)
			{
				text += Symbols.OperatorNames[(int)userDefinedOperator];
			}
			else if (Method.MemberType == MemberTypes.Constructor)
			{
				text += "New";
			}
			else
			{
				text += Method.Name;
			}
			bool flag;
			if (Symbols.IsGeneric(Method))
			{
				text += "(Of ";
				flag = true;
				foreach (Type typ in Symbols.GetTypeParameters(Method))
				{
					if (!flag)
					{
						text += ", ";
					}
					else
					{
						flag = false;
					}
					text += Utils.VBFriendlyNameOfType(typ, false);
				}
				text += ")";
			}
			text += "(";
			flag = true;
			foreach (ParameterInfo parameter in Method.GetParameters())
			{
				if (!flag)
				{
					text += ", ";
				}
				else
				{
					flag = false;
				}
				text += Utils.ParameterToString(parameter);
			}
			text += ")";
			if (type != null)
			{
				if (type != Utils.VoidType)
				{
					text = text + " As " + Utils.VBFriendlyNameOfType(type, true);
				}
			}
			return text;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0003245C File Offset: 0x0003145C
		internal static string PropertyToString(PropertyInfo Prop)
		{
			string str = "";
			MethodInfo methodInfo = Prop.GetGetMethod();
			checked
			{
				Utils.PropertyKind propertyKind;
				ParameterInfo[] array;
				Type typ;
				if (methodInfo != null)
				{
					if (Prop.GetSetMethod() != null)
					{
						propertyKind = Utils.PropertyKind.ReadWrite;
					}
					else
					{
						propertyKind = Utils.PropertyKind.ReadOnly;
					}
					array = methodInfo.GetParameters();
					typ = methodInfo.ReturnType;
				}
				else
				{
					propertyKind = Utils.PropertyKind.WriteOnly;
					methodInfo = Prop.GetSetMethod();
					ParameterInfo[] parameters = methodInfo.GetParameters();
					array = new ParameterInfo[parameters.Length - 2 + 1];
					Array.Copy(parameters, array, array.Length);
					typ = parameters[parameters.Length - 1].ParameterType;
				}
				str += "Public ";
				if ((methodInfo.Attributes & MethodAttributes.Virtual) != MethodAttributes.PrivateScope)
				{
					if (!Prop.DeclaringType.IsInterface)
					{
						str += "Overrides ";
					}
				}
				else if (Symbols.IsShared(methodInfo))
				{
					str += "Shared ";
				}
				if (propertyKind == Utils.PropertyKind.ReadOnly)
				{
					str += "ReadOnly ";
				}
				if (propertyKind == Utils.PropertyKind.WriteOnly)
				{
					str += "WriteOnly ";
				}
				str = str + "Property " + Prop.Name + "(";
				bool flag = true;
				foreach (ParameterInfo parameter in array)
				{
					if (!flag)
					{
						str += ", ";
					}
					else
					{
						flag = false;
					}
					str += Utils.ParameterToString(parameter);
				}
				return str + ") As " + Utils.VBFriendlyNameOfType(typ, true);
			}
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x000325BC File Offset: 0x000315BC
		internal static string AdjustArraySuffix(string sRank)
		{
			string text = null;
			int i = sRank.Length;
			checked
			{
				while (i > 0)
				{
					char value = sRank[i - 1];
					switch (value)
					{
					case '(':
						text += ")";
						break;
					case ')':
						text += "(";
						break;
					case '*':
					case '+':
						goto IL_5F;
					case ',':
						text += Conversions.ToString(value);
						break;
					default:
						goto IL_5F;
					}
					IL_6C:
					i--;
					continue;
					IL_5F:
					text = Conversions.ToString(value) + text;
					goto IL_6C;
				}
				return text;
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00032640 File Offset: 0x00031640
		internal static string MemberToString(MemberInfo Member)
		{
			switch (Member.MemberType)
			{
			case MemberTypes.Constructor:
			case MemberTypes.Method:
				return Utils.MethodToString((MethodBase)Member);
			case MemberTypes.Field:
				return Utils.FieldToString((FieldInfo)Member);
			case MemberTypes.Property:
				return Utils.PropertyToString((PropertyInfo)Member);
			}
			return Member.Name;
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x000326C8 File Offset: 0x000316C8
		internal static string FieldToString(FieldInfo Field)
		{
			string str = "";
			Type fieldType = Field.FieldType;
			if (Field.IsPublic)
			{
				str += "Public ";
			}
			else if (Field.IsPrivate)
			{
				str += "Private ";
			}
			else if (Field.IsAssembly)
			{
				str += "Friend ";
			}
			else if (Field.IsFamily)
			{
				str += "Protected ";
			}
			else if (Field.IsFamilyOrAssembly)
			{
				str += "Protected Friend ";
			}
			str += Field.Name;
			str += " As ";
			return str + Utils.VBFriendlyNameOfType(fieldType, true);
		}

		// Token: 0x04000494 RID: 1172
		internal const int SEVERITY_ERROR = -2147483648;

		// Token: 0x04000495 RID: 1173
		internal const int FACILITY_CONTROL = 655360;

		// Token: 0x04000496 RID: 1174
		internal const int FACILITY_RPC = 65536;

		// Token: 0x04000497 RID: 1175
		internal const int FACILITY_ITF = 262144;

		// Token: 0x04000498 RID: 1176
		internal const int SCODE_FACILITY = 536805376;

		// Token: 0x04000499 RID: 1177
		private const int ERROR_INVALID_PARAMETER = 87;

		// Token: 0x0400049A RID: 1178
		internal const char chPeriod = '.';

		// Token: 0x0400049B RID: 1179
		internal const char chSpace = ' ';

		// Token: 0x0400049C RID: 1180
		internal const char chIntlSpace = '\u3000';

		// Token: 0x0400049D RID: 1181
		internal const char chZero = '0';

		// Token: 0x0400049E RID: 1182
		internal const char chHyphen = '-';

		// Token: 0x0400049F RID: 1183
		internal const char chPlus = '+';

		// Token: 0x040004A0 RID: 1184
		internal const char chLetterA = 'A';

		// Token: 0x040004A1 RID: 1185
		internal const char chLetterZ = 'Z';

		// Token: 0x040004A2 RID: 1186
		internal const char chColon = ':';

		// Token: 0x040004A3 RID: 1187
		internal const char chSlash = '/';

		// Token: 0x040004A4 RID: 1188
		internal const char chBackslash = '\\';

		// Token: 0x040004A5 RID: 1189
		internal const char chTab = '\t';

		// Token: 0x040004A6 RID: 1190
		internal const char chCharH0A = '\n';

		// Token: 0x040004A7 RID: 1191
		internal const char chCharH0B = '\v';

		// Token: 0x040004A8 RID: 1192
		internal const char chCharH0C = '\f';

		// Token: 0x040004A9 RID: 1193
		internal const char chCharH0D = '\r';

		// Token: 0x040004AA RID: 1194
		internal const char chLineFeed = '\n';

		// Token: 0x040004AB RID: 1195
		internal const char chDblQuote = '"';

		// Token: 0x040004AC RID: 1196
		internal const char chGenericManglingChar = '`';

		// Token: 0x040004AD RID: 1197
		internal const CompareOptions OptionCompareTextFlags = CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth;

		// Token: 0x040004AE RID: 1198
		private static ResourceManager m_VBAResourceManager;

		// Token: 0x040004AF RID: 1199
		private static bool m_TriedLoadingResourceManager;

		// Token: 0x040004B0 RID: 1200
		private const string ResourceMsgDefault = "Message text unavailable.  Resource file 'Microsoft.VisualBasic resources' not found.";

		// Token: 0x040004B1 RID: 1201
		private const string VBDefaultErrorID = "ID95";

		// Token: 0x040004B2 RID: 1202
		internal static char[] m_achIntlSpace = new char[]
		{
			' ',
			'\u3000'
		};

		// Token: 0x040004B3 RID: 1203
		private static readonly Type VoidType = Type.GetType("System.Void");

		// Token: 0x040004B4 RID: 1204
		private static readonly object ResourceManagerSyncObj = new object();

		// Token: 0x040004B5 RID: 1205
		private static Assembly m_VBRuntimeAssembly;

		// Token: 0x020000BD RID: 189
		private enum PropertyKind
		{
			// Token: 0x040004B7 RID: 1207
			ReadWrite,
			// Token: 0x040004B8 RID: 1208
			ReadOnly,
			// Token: 0x040004B9 RID: 1209
			WriteOnly
		}
	}
}
