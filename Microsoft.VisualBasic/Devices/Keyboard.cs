using System;
using System.Security.Permissions;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.Devices
{
	/// <summary>
	///               Provides properties for accessing the current state of the keyboard, such as what keys are currently pressed, and provides a method to send keystrokes to the active window.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000028 RID: 40
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class Keyboard
	{
		/// <summary>
		///               Sends one or more keystrokes to the active window, as if typed on the keyboard.
		///           </summary>
		/// <param name="keys">
		///               A String that defines the keys to send.
		///           </param>
		// Token: 0x0600014E RID: 334 RVA: 0x0000735C File Offset: 0x0000635C
		public void SendKeys(string keys)
		{
			this.SendKeys(keys, false);
		}

		/// <summary>
		///               Sends one or more keystrokes to the active window, as if typed on the keyboard.
		///           </summary>
		/// <param name="keys">
		///               A String that defines the keys to send.
		///           </param>
		/// <param name="wait">
		///               Optional. A Boolean that specifies whether or not to wait for keystrokes to get processed before the application continues. True by default.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600014F RID: 335 RVA: 0x00007368 File Offset: 0x00006368
		public void SendKeys(string keys, bool wait)
		{
			if (wait)
			{
				System.Windows.Forms.SendKeys.SendWait(keys);
			}
			else
			{
				System.Windows.Forms.SendKeys.Send(keys);
			}
		}

		/// <summary>
		///               Gets a Boolean indicating if a SHIFT key is down.
		///           </summary>
		/// <returns>
		///               A Boolean value. True if a SHIFT key is down; otherwise False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0000737C File Offset: 0x0000637C
		public bool ShiftKeyDown
		{
			get
			{
				Keys modifierKeys = Control.ModifierKeys;
				return (modifierKeys & Keys.Shift) > Keys.None;
			}
		}

		/// <summary>
		///               Gets a Boolean indicating if the ALT key is down.
		///           </summary>
		/// <returns>
		///               A Boolean value: True if the ALT key is down; otherwise False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0000739C File Offset: 0x0000639C
		public bool AltKeyDown
		{
			get
			{
				Keys modifierKeys = Control.ModifierKeys;
				return (modifierKeys & Keys.Alt) > Keys.None;
			}
		}

		/// <summary>
		///               Gets a Boolean indicating if a CTRL key is down.
		///           </summary>
		/// <returns>
		///               A Boolean value. True if a CTRL key is down; otherwise False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000152 RID: 338 RVA: 0x000073BC File Offset: 0x000063BC
		public bool CtrlKeyDown
		{
			get
			{
				Keys modifierKeys = Control.ModifierKeys;
				return (modifierKeys & Keys.Control) > Keys.None;
			}
		}

		/// <summary>
		///               Gets a Boolean indicating if CAPS LOCK is turned on. 
		///           </summary>
		/// <returns>
		///               A Boolean value: True if CAPS LOCK is turned on; otherwise False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000153 RID: 339 RVA: 0x000073DC File Offset: 0x000063DC
		public bool CapsLock
		{
			get
			{
				return (UnsafeNativeMethods.GetKeyState(20) & 1) != 0;
			}
		}

		/// <summary>
		///               Gets a Boolean indicating if the NUM LOCK key is on. 
		///           </summary>
		/// <returns>
		///               A Boolean value. True if NUM LOCK is on; otherwise False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000154 RID: 340 RVA: 0x000073F8 File Offset: 0x000063F8
		public bool NumLock
		{
			get
			{
				return (UnsafeNativeMethods.GetKeyState(144) & 1) != 0;
			}
		}

		/// <summary>
		///               Gets a Boolean indicating whether the SCROLL LOCK key is on. 
		///           </summary>
		/// <returns>
		///               A Boolean value. True if SCROLL LOCK is on; otherwise False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00007414 File Offset: 0x00006414
		public bool ScrollLock
		{
			get
			{
				return (UnsafeNativeMethods.GetKeyState(145) & 1) != 0;
			}
		}
	}
}
