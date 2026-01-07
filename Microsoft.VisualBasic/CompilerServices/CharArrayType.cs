using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated as of Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000065 RID: 101
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class CharArrayType
	{
		// Token: 0x06000315 RID: 789 RVA: 0x0000FFA0 File Offset: 0x0000EFA0
		private CharArrayType()
		{
		}

		/// <summary>
		///               Returns a CharArray value that corresponds to the specified string. 
		///           </summary>
		/// <returns>
		///               The CharArray value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a CharArray value.
		///           </param>
		// Token: 0x06000316 RID: 790 RVA: 0x0000FFA8 File Offset: 0x0000EFA8
		public static char[] FromString(string Value)
		{
			if (Value == null)
			{
				Value = "";
			}
			return Value.ToCharArray();
		}

		/// <summary>
		///               Returns a CharArray value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The CharArray value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a CharArray value.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000317 RID: 791 RVA: 0x0000FFC8 File Offset: 0x0000EFC8
		public static char[] FromObject(object Value)
		{
			if (Value == null)
			{
				return "".ToCharArray();
			}
			char[] array = Value as char[];
			if (array != null && array.Rank == 1)
			{
				return array;
			}
			IConvertible convertible = Value as IConvertible;
			if (convertible != null && convertible.GetTypeCode() == TypeCode.String)
			{
				return convertible.ToString(null).ToCharArray();
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Char()"
			}));
		}
	}
}
