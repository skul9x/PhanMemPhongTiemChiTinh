using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates the file attributes to use when calling file-access functions.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200004B RID: 75
	[Flags]
	public enum FileAttribute
	{
		/// <summary>
		///               Normal (default for Dir and SetAttr). No special characteristics apply to this file. This member is equivalent to the Visual Basic constant vbNormal.
		///           </summary>
		// Token: 0x040001C6 RID: 454
		Normal = 0,
		/// <summary>
		///               Read only. This member is equivalent to the Visual Basic constant vbReadOnly.
		///           </summary>
		// Token: 0x040001C7 RID: 455
		ReadOnly = 1,
		/// <summary>
		///               Hidden. This member is equivalent to the Visual Basic constant vbHidden.
		///           </summary>
		// Token: 0x040001C8 RID: 456
		Hidden = 2,
		/// <summary>
		///               System file. This member is equivalent to the Visual Basic constant vbSystem.
		///           </summary>
		// Token: 0x040001C9 RID: 457
		System = 4,
		/// <summary>
		///               Volume label. This attribute is not valid when used with SetAttr. This member is equivalent to the Visual Basic constant vbVolume.
		///           </summary>
		// Token: 0x040001CA RID: 458
		Volume = 8,
		/// <summary>
		///               Directory or folder. This member is equivalent to the Visual Basic constant vbDirectory.
		///           </summary>
		// Token: 0x040001CB RID: 459
		Directory = 16,
		/// <summary>
		///               File has changed since last backup. This member is equivalent to the Visual Basic constant vbArchive.
		///           </summary>
		// Token: 0x040001CC RID: 460
		Archive = 32
	}
}
