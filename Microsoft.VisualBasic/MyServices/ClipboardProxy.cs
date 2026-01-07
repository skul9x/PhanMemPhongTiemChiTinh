using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Microsoft.VisualBasic.MyServices
{
	/// <summary>
	///               Provides methods for manipulating the Clipboard.
	///           </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020000DB RID: 219
	[EditorBrowsable(EditorBrowsableState.Never)]
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class ClipboardProxy
	{
		// Token: 0x0600082B RID: 2091 RVA: 0x0003DD44 File Offset: 0x0003CD44
		internal ClipboardProxy()
		{
		}

		/// <summary>
		///               Retrieves text from the Clipboard.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600082C RID: 2092 RVA: 0x0003DD4C File Offset: 0x0003CD4C
		public string GetText()
		{
			return Clipboard.GetText();
		}

		/// <summary>
		///               Retrieves text from the Clipboard.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <param name="format">
		///   <see cref="T:System.Windows.Forms.TextDataFormat" />. If specified, identifies what text format should be retrieved. Default is <see cref="F:System.Windows.Forms.TextDataFormat.CommaSeparatedValue" />. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600082D RID: 2093 RVA: 0x0003DD60 File Offset: 0x0003CD60
		public string GetText(TextDataFormat format)
		{
			return Clipboard.GetText(format);
		}

		/// <summary>
		///               Determines if there is text on the Clipboard.
		///           </summary>
		/// <returns>True if the Clipboard contains text; otherwise False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600082E RID: 2094 RVA: 0x0003DD74 File Offset: 0x0003CD74
		public bool ContainsText()
		{
			return Clipboard.ContainsText();
		}

		/// <summary>
		///               Determines if there is text on the Clipboard.
		///           </summary>
		/// <returns>True if the Clipboard contains text; otherwise False.
		///           </returns>
		/// <param name="format">
		///   <see cref="T:System.Windows.Forms.TextDataFormat" />. If specified, identifies what text format to be checked for. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600082F RID: 2095 RVA: 0x0003DD88 File Offset: 0x0003CD88
		public bool ContainsText(TextDataFormat format)
		{
			return Clipboard.ContainsText(format);
		}

		/// <summary>
		///               Writes text to the Clipboard.
		///           </summary>
		/// <param name="text">String. Text to be written. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000830 RID: 2096 RVA: 0x0003DD9C File Offset: 0x0003CD9C
		public void SetText(string text)
		{
			Clipboard.SetText(text);
		}

		/// <summary>
		///               Writes text to the Clipboard.
		///           </summary>
		/// <param name="text">String. Text to be written. Required. 
		///           </param>
		/// <param name="format">
		///   <see cref="T:System.Windows.Forms.TextDataFormat" />. Format to be used when writing text. Default is <see cref="F:System.Windows.Forms.TextDataFormat.UnicodeText" />. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000831 RID: 2097 RVA: 0x0003DDA4 File Offset: 0x0003CDA4
		public void SetText(string text, TextDataFormat format)
		{
			Clipboard.SetText(text, format);
		}

		/// <summary>
		///               Retrieves an image from the Clipboard.
		///           </summary>
		/// <returns>
		///   <see cref="T:System.Drawing.Image" />
		/// </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000832 RID: 2098 RVA: 0x0003DDB0 File Offset: 0x0003CDB0
		public Image GetImage()
		{
			return Clipboard.GetImage();
		}

		/// <summary>
		///               Returns a Boolean indicating whether an image is stored on the Clipboard.
		///           </summary>
		/// <returns>True if an image is stored on the Clipboard; otherwise False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000833 RID: 2099 RVA: 0x0003DDC4 File Offset: 0x0003CDC4
		public bool ContainsImage()
		{
			return Clipboard.ContainsImage();
		}

		/// <summary>
		///               Writes an image to the Clipboard.
		///           </summary>
		/// <param name="image">
		///   <see cref="T:System.Drawing.Image" />. Image to be written. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000834 RID: 2100 RVA: 0x0003DDD8 File Offset: 0x0003CDD8
		public void SetImage(Image image)
		{
			Clipboard.SetImage(image);
		}

		/// <summary>
		///               Retrieves an audio stream from the Clipboard.
		///           </summary>
		/// <returns>
		///   <see cref="T:System.IO.Stream" />
		/// </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000835 RID: 2101 RVA: 0x0003DDE0 File Offset: 0x0003CDE0
		public Stream GetAudioStream()
		{
			return Clipboard.GetAudioStream();
		}

		/// <summary>
		///               Indicates whether the Clipboard contains audio data.
		///           </summary>
		/// <returns>True if audio data is stored on the Clipboard; otherwise False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000836 RID: 2102 RVA: 0x0003DDF4 File Offset: 0x0003CDF4
		public bool ContainsAudio()
		{
			return Clipboard.ContainsAudio();
		}

		/// <summary>
		///               Writes audio data to the Clipboard.
		///           </summary>
		/// <param name="audioBytes">Byte array. Audio data to be written to the Clipboard. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000837 RID: 2103 RVA: 0x0003DE08 File Offset: 0x0003CE08
		public void SetAudio(byte[] audioBytes)
		{
			Clipboard.SetAudio(audioBytes);
		}

		/// <summary>
		///               Writes audio data to the Clipboard.
		///           </summary>
		/// <param name="audioStream">
		///   <see cref="T:System.IO.Stream" /> Audio data to be written to the clipboard. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000838 RID: 2104 RVA: 0x0003DE10 File Offset: 0x0003CE10
		public void SetAudio(Stream audioStream)
		{
			Clipboard.SetAudio(audioStream);
		}

		/// <summary>
		///               Retrieves a collection of strings representing file names from the Clipboard.
		///           </summary>
		/// <returns>
		///   <see cref="T:System.Collections.Specialized.StringCollection" />
		/// </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000839 RID: 2105 RVA: 0x0003DE18 File Offset: 0x0003CE18
		public StringCollection GetFileDropList()
		{
			return Clipboard.GetFileDropList();
		}

		/// <summary>
		///               Returns a Boolean indicating whether the Clipboard contains a file drop list.
		///           </summary>
		/// <returns>True if a file drop list is stored on the Clipboard; otherwise False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600083A RID: 2106 RVA: 0x0003DE2C File Offset: 0x0003CE2C
		public bool ContainsFileDropList()
		{
			return Clipboard.ContainsFileDropList();
		}

		/// <summary>
		///               Writes a collection of strings representing file paths to the Clipboard.
		///           </summary>
		/// <param name="filePaths">
		///   <see cref="T:System.Collections.Specialized.StringCollection" />. List of file names. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600083B RID: 2107 RVA: 0x0003DE40 File Offset: 0x0003CE40
		public void SetFileDropList(StringCollection filePaths)
		{
			Clipboard.SetFileDropList(filePaths);
		}

		/// <summary>
		///               Retrieves data in a custom format from the Clipboard.
		///           </summary>
		/// <returns>
		///               Object.
		///           </returns>
		/// <param name="format">String. Name of the data format. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600083C RID: 2108 RVA: 0x0003DE48 File Offset: 0x0003CE48
		public object GetData(string format)
		{
			return Clipboard.GetData(format);
		}

		/// <summary>
		///               Indicates whether the Clipboard contains data in the specified custom format.
		///           </summary>
		/// <returns>True if data in the specified custom format is stored on the Clipboard; otherwise False.
		///           </returns>
		/// <param name="format">String. Name of the custom format to be checked. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600083D RID: 2109 RVA: 0x0003DE5C File Offset: 0x0003CE5C
		public bool ContainsData(string format)
		{
			return Clipboard.ContainsData(format);
		}

		/// <summary>
		///               Writes data in a custom format to the Clipboard.
		///           </summary>
		/// <param name="format">String. Format of data. Required. 
		///           </param>
		/// <param name="data">Object. Data object to be written to the Clipboard. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600083E RID: 2110 RVA: 0x0003DE70 File Offset: 0x0003CE70
		public void SetData(string format, object data)
		{
			Clipboard.SetData(format, data);
		}

		/// <summary>
		///               Clears the Clipboard.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600083F RID: 2111 RVA: 0x0003DE7C File Offset: 0x0003CE7C
		public void Clear()
		{
			Clipboard.Clear();
		}

		/// <summary>
		///               Retrieves data from the Clipboard as an <see cref="T:System.Windows.Forms.IDataObject" />.
		///           </summary>
		/// <returns>
		///   <see cref="T:System.Windows.Forms.IDataObject" />
		/// </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000840 RID: 2112 RVA: 0x0003DE84 File Offset: 0x0003CE84
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public IDataObject GetDataObject()
		{
			return Clipboard.GetDataObject();
		}

		/// <summary>
		///               Writes a <see cref="T:System.Windows.Forms.DataObject" /> to the Clipboard.
		///           </summary>
		/// <param name="data">
		///   <see cref="T:System.Windows.Forms.DataObject" />. Data object to be written to the Clipboard. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000841 RID: 2113 RVA: 0x0003DE98 File Offset: 0x0003CE98
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void SetDataObject(DataObject data)
		{
			Clipboard.SetDataObject(data);
		}
	}
}
