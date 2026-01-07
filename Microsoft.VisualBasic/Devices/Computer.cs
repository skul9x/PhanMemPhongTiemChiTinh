using System;
using System.Security.Permissions;
using System.Windows.Forms;
using Microsoft.VisualBasic.MyServices;

namespace Microsoft.VisualBasic.Devices
{
	/// <summary>
	///               Provides properties for manipulating computer components such as audio, the clock, the keyboard, the file system, and so on.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000024 RID: 36
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class Computer : ServerComputer
	{
		/// <summary>
		///               Gets an object that provides properties for methods for playing sounds.
		///           </summary>
		/// <returns>
		///               This property returns the My.Computer.Audio object for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00006E84 File Offset: 0x00005E84
		public Audio Audio
		{
			get
			{
				if (this.m_Audio != null)
				{
					return this.m_Audio;
				}
				this.m_Audio = new Audio();
				return this.m_Audio;
			}
		}

		/// <summary>
		///               Gets an object that provides methods for manipulating the Clipboard.
		///           </summary>
		/// <returns>
		///               This property returns the My.Computer.Clipboard Object for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00006EB4 File Offset: 0x00005EB4
		public ClipboardProxy Clipboard
		{
			get
			{
				if (Computer.m_Clipboard == null)
				{
					Computer.m_Clipboard = new ClipboardProxy();
				}
				return Computer.m_Clipboard;
			}
		}

		/// <summary>
		///               Gets an object that provides a property and a method for accessing the computer's serial ports.
		///           </summary>
		/// <returns>
		///               This property returns the My.Computer.Ports object.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00006ED8 File Offset: 0x00005ED8
		public Ports Ports
		{
			get
			{
				if (this.m_Ports == null)
				{
					this.m_Ports = new Ports();
				}
				return this.m_Ports;
			}
		}

		/// <summary>
		///               Gets an object that provides properties for getting information about the format and configuration of the mouse installed on the local computer.
		///           </summary>
		/// <returns>
		///               This property returns the My.Computer.Mouse object for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00006F00 File Offset: 0x00005F00
		public Mouse Mouse
		{
			get
			{
				if (Computer.m_Mouse != null)
				{
					return Computer.m_Mouse;
				}
				Computer.m_Mouse = new Mouse();
				return Computer.m_Mouse;
			}
		}

		/// <summary>
		///               Gets an object that provides properties for accessing the current state of the keyboard, such as what keys are currently pressed, and provides a method to send keystrokes to the active window.
		///           </summary>
		/// <returns>
		///               This property returns the My.Computer.Keyboard object for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00006F2C File Offset: 0x00005F2C
		public Keyboard Keyboard
		{
			get
			{
				if (Computer.m_KeyboardInstance != null)
				{
					return Computer.m_KeyboardInstance;
				}
				Computer.m_KeyboardInstance = new Keyboard();
				return Computer.m_KeyboardInstance;
			}
		}

		/// <summary>
		///               Gets the <see cref="T:System.Windows.Forms.Screen" /> object that represents the computer's primary display screen.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Windows.Forms.Screen" /> object that represents the computer's primary screen.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00006F58 File Offset: 0x00005F58
		public Screen Screen
		{
			get
			{
				return Screen.PrimaryScreen;
			}
		}

		// Token: 0x040000F7 RID: 247
		private Audio m_Audio;

		// Token: 0x040000F8 RID: 248
		private Ports m_Ports;

		// Token: 0x040000F9 RID: 249
		private static ClipboardProxy m_Clipboard;

		// Token: 0x040000FA RID: 250
		private static Mouse m_Mouse;

		// Token: 0x040000FB RID: 251
		private static Keyboard m_KeyboardInstance;
	}
}
