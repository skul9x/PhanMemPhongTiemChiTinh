using System;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	/// <summary>Defines a message filter interface.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000297 RID: 663
	public interface IMessageFilter
	{
		/// <summary>Filters out a message before it is dispatched.</summary>
		/// <returns>true to filter the message and stop it from being dispatched; false to allow the message to continue to the next filter or control.</returns>
		/// <param name="m">The message to be dispatched. You cannot modify this message. </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060029FD RID: 10749
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		bool PreFilterMessage(ref Message m);
	}
}
