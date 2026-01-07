using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated as of Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000066 RID: 102
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class CharType
	{
		// Token: 0x06000318 RID: 792 RVA: 0x00010044 File Offset: 0x0000F044
		private CharType()
		{
		}

		/// <summary>
		///               Returns a Char value that corresponds to the specified string. 
		///           </summary>
		/// <returns>
		///               The Char value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Char value.
		///           </param>
		// Token: 0x06000319 RID: 793 RVA: 0x0001004C File Offset: 0x0000F04C
		public static char FromString(string Value)
		{
			if (Value == null || Value.Length == 0)
			{
				return '\0';
			}
			return Value[0];
		}

		/// <summary>
		///               Returns a Char value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The Char value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a Char value.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600031A RID: 794 RVA: 0x00010070 File Offset: 0x0000F070
		public static char FromObject(object Value)
		{
			if (Value == null)
			{
				return '\0';
			}
			IConvertible convertible = Value as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Char:
					return convertible.ToChar(null);
				case TypeCode.String:
					return CharType.FromString(convertible.ToString(null));
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Char"
			}));
		}
	}
}
