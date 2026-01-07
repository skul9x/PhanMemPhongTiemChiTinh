using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	/// <summary>Provides data for the <see cref="E:System.Windows.Forms.WebBrowser.Navigating" /> event.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200043B RID: 1083
	public class WebBrowserNavigatingEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.WebBrowserNavigatingEventArgs" /> class.</summary>
		/// <param name="url">A <see cref="T:System.Uri" /> representing the location of the document to which the <see cref="T:System.Windows.Forms.WebBrowser" /> control is navigating. </param>
		/// <param name="targetFrameName">The name of the Web page frame in which the new document will be loaded. </param>
		// Token: 0x06004B7A RID: 19322 RVA: 0x0013A4C7 File Offset: 0x001386C7
		public WebBrowserNavigatingEventArgs(Uri url, string targetFrameName)
		{
			this.url = url;
			this.targetFrameName = targetFrameName;
		}

		/// <summary>Gets the location of the document to which the <see cref="T:System.Windows.Forms.WebBrowser" /> control is navigating.</summary>
		/// <returns>A <see cref="T:System.Uri" /> representing the location of the document to which the <see cref="T:System.Windows.Forms.WebBrowser" /> control is navigating.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x06004B7B RID: 19323 RVA: 0x0013A4DD File Offset: 0x001386DD
		public Uri Url
		{
			get
			{
				WebBrowser.EnsureUrlConnectPermission(this.url);
				return this.url;
			}
		}

		/// <summary>Gets the name of the Web page frame in which the new document will be loaded.</summary>
		/// <returns>The name of the frame in which the new document will be loaded.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x06004B7C RID: 19324 RVA: 0x0013A4F0 File Offset: 0x001386F0
		public string TargetFrameName
		{
			get
			{
				WebBrowser.EnsureUrlConnectPermission(this.url);
				return this.targetFrameName;
			}
		}

		// Token: 0x0400282A RID: 10282
		private Uri url;

		// Token: 0x0400282B RID: 10283
		private string targetFrameName;
	}
}
