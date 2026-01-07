using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates how to play sounds when calling audio methods.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000021 RID: 33
	public enum AudioPlayMode
	{
		/// <summary>
		///               Causes the My.Computer.Audio.Play method to play the sound, and waits until it completes before calling code continues.
		///           </summary>
		// Token: 0x040000F3 RID: 243
		WaitToComplete,
		/// <summary>
		///               Causes the My.Computer.Audio.Play method to play the sound in the background. The calling code continues to execute.
		///           </summary>
		// Token: 0x040000F4 RID: 244
		Background,
		/// <summary>
		///               Causes the My.Computer.Audio.Play method to play the sound in the background until the My.Computer.Audio.Stop Method is called. The calling code continues to execute.
		///           </summary>
		// Token: 0x040000F5 RID: 245
		BackgroundLoop
	}
}
