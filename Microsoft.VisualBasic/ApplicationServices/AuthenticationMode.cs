using System;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Indicates how a Visual Basic application authenticates the user for the My.User object.
	///           </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000009 RID: 9
	public enum AuthenticationMode
	{
		/// <summary>
		///               The <see cref="M:Microsoft.VisualBasic.ApplicationServices.WindowsFormsApplicationBase.#ctor(Microsoft.VisualBasic.ApplicationServices.AuthenticationMode)" /> constructor initializes the principal for the application's main thread with the current user's Windows user information. 
		///           </summary>
		// Token: 0x04000016 RID: 22
		Windows,
		/// <summary>
		///               The <see cref="M:Microsoft.VisualBasic.ApplicationServices.WindowsFormsApplicationBase.#ctor(Microsoft.VisualBasic.ApplicationServices.AuthenticationMode)" /> constructor does not initialize the principal for the application's main thread. The application needs to initialize the principal for the application's main thread.
		///           </summary>
		// Token: 0x04000017 RID: 23
		ApplicationDefined
	}
}
