using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates the type of procedure being invoked when calling the CallByName function.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000047 RID: 71
	public enum CallType
	{
		/// <summary>
		///               A method is being invoked.  This member is equivalent to the Visual Basic constant vbMethod.
		///           </summary>
		// Token: 0x040001AF RID: 431
		Method = 1,
		/// <summary>
		///               A property value is being retrieved.  This member is equivalent to the Visual Basic constant vbGet.
		///           </summary>
		// Token: 0x040001B0 RID: 432
		Get,
		/// <summary>
		///               An Object property value is being determined. This member is equivalent to the Visual Basic constant vbLet.
		///           </summary>
		// Token: 0x040001B1 RID: 433
		Let = 4,
		/// <summary>
		///               A property value is being determined.  This member is equivalent to the Visual Basic constant vbSet.
		///           </summary>
		// Token: 0x040001B2 RID: 434
		Set = 8
	}
}
