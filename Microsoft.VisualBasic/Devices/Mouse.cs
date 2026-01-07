using System;
using System.Security.Permissions;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.Devices
{
	/// <summary>
	///               Provides properties for getting information about the format and configuration of the mouse installed on the local computer.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000029 RID: 41
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class Mouse
	{
		/// <summary>
		///               Gets a Boolean that indicates if the functionality of the left and right mouse buttons has been swapped.
		///           </summary>
		/// <returns>
		///               A Boolean with a value True if the functionality of the left and right mouse buttons has been swapped; otherwise, False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00007438 File Offset: 0x00006438
		public bool ButtonsSwapped
		{
			get
			{
				if (SystemInformation.MousePresent)
				{
					return SystemInformation.MouseButtonsSwapped;
				}
				throw ExceptionUtils.GetInvalidOperationException("Mouse_NoMouseIsPresent", new string[0]);
			}
		}

		/// <summary>
		///               Gets a Boolean that indicates if the mouse has a scroll wheel.
		///           </summary>
		/// <returns>
		///               A Boolean with value True if the mouse has a scroll wheel; otherwise False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00007464 File Offset: 0x00006464
		public bool WheelExists
		{
			get
			{
				if (SystemInformation.MousePresent)
				{
					return SystemInformation.MouseWheelPresent;
				}
				throw ExceptionUtils.GetInvalidOperationException("Mouse_NoMouseIsPresent", new string[0]);
			}
		}

		/// <summary>
		///               Gets a number that indicates how much to scroll when the mouse wheel is rotated one notch.
		///           </summary>
		/// <returns>
		///               An Integer that indicates how much to scroll when the mouse wheel is rotated one notch. A positive value indicates scrolling by that number of lines, while a negative value indicates scrolling by one screen at a time.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00007490 File Offset: 0x00006490
		public int WheelScrollLines
		{
			get
			{
				if (this.WheelExists)
				{
					return SystemInformation.MouseWheelScrollLines;
				}
				throw ExceptionUtils.GetInvalidOperationException("Mouse_NoWheelIsPresent", new string[0]);
			}
		}
	}
}
