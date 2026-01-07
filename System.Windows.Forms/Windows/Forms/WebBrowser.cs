using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Permissions;
using System.Text;

namespace System.Windows.Forms
{
	/// <summary>Enables the user to navigate Web pages inside your form. </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200042F RID: 1071
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Url")]
	[DefaultEvent("DocumentCompleted")]
	[Docking(DockingBehavior.AutoDock)]
	[SRDescription("DescriptionWebBrowser")]
	[Designer("System.Windows.Forms.Design.WebBrowserDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class WebBrowser : WebBrowserBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.WebBrowser" /> class.</summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Windows.Forms.WebBrowser" /> control is hosted inside Internet Explorer.</exception>
		// Token: 0x06004A1C RID: 18972 RVA: 0x00137608 File Offset: 0x00135808
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public WebBrowser() : base("8856f961-340a-11d0-a96b-00c04fd705a2")
		{
			this.CheckIfCreatedInIE();
			this.webBrowserState = new BitVector32(37);
			this.AllowNavigation = true;
		}

		/// <summary>Gets or sets a value indicating whether the control can navigate to another page after its initial page has been loaded.</summary>
		/// <returns>true if the control can navigate to another page; otherwise, false.</returns>
		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x06004A1D RID: 18973 RVA: 0x0013763A File Offset: 0x0013583A
		// (set) Token: 0x06004A1E RID: 18974 RVA: 0x00137649 File Offset: 0x00135849
		[SRDescription("WebBrowserAllowNavigationDescr")]
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		public bool AllowNavigation
		{
			get
			{
				return this.webBrowserState[64];
			}
			set
			{
				this.webBrowserState[64] = value;
				if (this.webBrowserEvent != null)
				{
					this.webBrowserEvent.AllowNavigation = value;
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Windows.Forms.WebBrowser" /> control navigates to documents that are dropped onto it.</summary>
		/// <returns>true if the control accepts documents that are dropped onto it; otherwise, false. The default is true.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x06004A1F RID: 18975 RVA: 0x0013766D File Offset: 0x0013586D
		// (set) Token: 0x06004A20 RID: 18976 RVA: 0x0013767A File Offset: 0x0013587A
		[SRDescription("WebBrowserAllowWebBrowserDropDescr")]
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		public bool AllowWebBrowserDrop
		{
			get
			{
				return this.AxIWebBrowser2.RegisterAsDropTarget;
			}
			set
			{
				if (value != this.AllowWebBrowserDrop)
				{
					this.AxIWebBrowser2.RegisterAsDropTarget = value;
					this.Refresh();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Windows.Forms.WebBrowser" /> displays dialog boxes such as script error messages.</summary>
		/// <returns>true if the control does not display its dialog boxes; otherwise, false. The default is false.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x06004A21 RID: 18977 RVA: 0x00137697 File Offset: 0x00135897
		// (set) Token: 0x06004A22 RID: 18978 RVA: 0x001376A4 File Offset: 0x001358A4
		[SRDescription("WebBrowserScriptErrorsSuppressedDescr")]
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		public bool ScriptErrorsSuppressed
		{
			get
			{
				return this.AxIWebBrowser2.Silent;
			}
			set
			{
				if (value != this.ScriptErrorsSuppressed)
				{
					this.AxIWebBrowser2.Silent = value;
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether keyboard shortcuts are enabled within the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <returns>true if keyboard shortcuts are enabled within the control; otherwise, false. The default is true.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x06004A23 RID: 18979 RVA: 0x001376BB File Offset: 0x001358BB
		// (set) Token: 0x06004A24 RID: 18980 RVA: 0x001376C9 File Offset: 0x001358C9
		[SRDescription("WebBrowserWebBrowserShortcutsEnabledDescr")]
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		public bool WebBrowserShortcutsEnabled
		{
			get
			{
				return this.webBrowserState[1];
			}
			set
			{
				this.webBrowserState[1] = value;
			}
		}

		/// <summary>Gets a value indicating whether a previous page in navigation history is available, which allows the <see cref="M:System.Windows.Forms.WebBrowser.GoBack" /> method to succeed.</summary>
		/// <returns>true if the control can navigate backward; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x06004A25 RID: 18981 RVA: 0x001376D8 File Offset: 0x001358D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool CanGoBack
		{
			get
			{
				return this.CanGoBackInternal;
			}
		}

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x06004A26 RID: 18982 RVA: 0x001376E0 File Offset: 0x001358E0
		// (set) Token: 0x06004A27 RID: 18983 RVA: 0x001376EE File Offset: 0x001358EE
		internal bool CanGoBackInternal
		{
			get
			{
				return this.webBrowserState[8];
			}
			set
			{
				if (value != this.CanGoBackInternal)
				{
					this.webBrowserState[8] = value;
					this.OnCanGoBackChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets a value indicating whether a subsequent page in navigation history is available, which allows the <see cref="M:System.Windows.Forms.WebBrowser.GoForward" /> method to succeed.</summary>
		/// <returns>true if the control can navigate forward; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x06004A28 RID: 18984 RVA: 0x00137711 File Offset: 0x00135911
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool CanGoForward
		{
			get
			{
				return this.CanGoForwardInternal;
			}
		}

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x06004A29 RID: 18985 RVA: 0x00137719 File Offset: 0x00135919
		// (set) Token: 0x06004A2A RID: 18986 RVA: 0x00137728 File Offset: 0x00135928
		internal bool CanGoForwardInternal
		{
			get
			{
				return this.webBrowserState[16];
			}
			set
			{
				if (value != this.CanGoForwardInternal)
				{
					this.webBrowserState[16] = value;
					this.OnCanGoForwardChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets an <see cref="T:System.Windows.Forms.HtmlDocument" /> representing the Web page currently displayed in the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <returns>An <see cref="T:System.Windows.Forms.HtmlDocument" /> representing the current page, or null if no page is loaded.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x06004A2B RID: 18987 RVA: 0x0013774C File Offset: 0x0013594C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HtmlDocument Document
		{
			get
			{
				object document = this.AxIWebBrowser2.Document;
				if (document != null)
				{
					UnsafeNativeMethods.IHTMLDocument2 ihtmldocument = null;
					try
					{
						ihtmldocument = (document as UnsafeNativeMethods.IHTMLDocument2);
					}
					catch (InvalidCastException)
					{
					}
					if (ihtmldocument != null)
					{
						UnsafeNativeMethods.IHTMLLocation location = ihtmldocument.GetLocation();
						if (location != null)
						{
							string href = location.GetHref();
							if (!string.IsNullOrEmpty(href))
							{
								Uri url = new Uri(href);
								WebBrowser.EnsureUrlConnectPermission(url);
								return new HtmlDocument(this.ShimManager, ihtmldocument as UnsafeNativeMethods.IHTMLDocument);
							}
						}
					}
				}
				return null;
			}
		}

		/// <summary>Gets or sets a stream containing the contents of the Web page displayed in the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <returns>A <see cref="T:System.IO.Stream" /> containing the contents of the current Web page, or null if no page is loaded. The default is null.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x06004A2C RID: 18988 RVA: 0x001377C4 File Offset: 0x001359C4
		// (set) Token: 0x06004A2D RID: 18989 RVA: 0x00137820 File Offset: 0x00135A20
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Stream DocumentStream
		{
			get
			{
				HtmlDocument document = this.Document;
				if (document == null)
				{
					return null;
				}
				UnsafeNativeMethods.IPersistStreamInit persistStreamInit = document.DomDocument as UnsafeNativeMethods.IPersistStreamInit;
				if (persistStreamInit == null)
				{
					return null;
				}
				MemoryStream memoryStream = new MemoryStream();
				UnsafeNativeMethods.IStream pstm = new UnsafeNativeMethods.ComStreamFromDataStream(memoryStream);
				persistStreamInit.Save(pstm, false);
				return new MemoryStream(memoryStream.GetBuffer(), 0, (int)memoryStream.Length, false);
			}
			set
			{
				this.documentStreamToSetOnLoad = value;
				try
				{
					this.webBrowserState[2] = true;
					this.Url = new Uri("about:blank");
				}
				finally
				{
					this.webBrowserState[2] = false;
				}
			}
		}

		/// <summary>Gets or sets the HTML contents of the page displayed in the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <returns>The HTML text of the displayed page, or the empty string ("") if no document is loaded.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x06004A2E RID: 18990 RVA: 0x00137874 File Offset: 0x00135A74
		// (set) Token: 0x06004A2F RID: 18991 RVA: 0x001378A8 File Offset: 0x00135AA8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DocumentText
		{
			get
			{
				Stream documentStream = this.DocumentStream;
				if (documentStream == null)
				{
					return "";
				}
				StreamReader streamReader = new StreamReader(documentStream);
				documentStream.Position = 0L;
				return streamReader.ReadToEnd();
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				MemoryStream memoryStream = new MemoryStream(value.Length);
				StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
				streamWriter.Write(value);
				streamWriter.Flush();
				memoryStream.Position = 0L;
				this.DocumentStream = memoryStream;
			}
		}

		/// <summary>Gets the title of the document currently displayed in the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <returns>The title of the current document, or the empty string ("") if no document is loaded.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x06004A30 RID: 18992 RVA: 0x001378F4 File Offset: 0x00135AF4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DocumentTitle
		{
			get
			{
				HtmlDocument document = this.Document;
				string result;
				if (document == null)
				{
					result = this.AxIWebBrowser2.LocationName;
				}
				else
				{
					UnsafeNativeMethods.IHTMLDocument2 ihtmldocument = document.DomDocument as UnsafeNativeMethods.IHTMLDocument2;
					try
					{
						result = ihtmldocument.GetTitle();
					}
					catch (COMException)
					{
						result = "";
					}
				}
				return result;
			}
		}

		/// <summary>Gets the type of the document currently displayed in the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <returns>The type of the current document.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x06004A31 RID: 18993 RVA: 0x00137950 File Offset: 0x00135B50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DocumentType
		{
			get
			{
				string result = "";
				HtmlDocument document = this.Document;
				if (document != null)
				{
					UnsafeNativeMethods.IHTMLDocument2 ihtmldocument = document.DomDocument as UnsafeNativeMethods.IHTMLDocument2;
					try
					{
						result = ihtmldocument.GetMimeType();
					}
					catch (COMException)
					{
						result = "";
					}
				}
				return result;
			}
		}

		/// <summary>Gets a value indicating the encryption method used by the document currently displayed in the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.WebBrowserEncryptionLevel" /> values.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x06004A32 RID: 18994 RVA: 0x001379A4 File Offset: 0x00135BA4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebBrowserEncryptionLevel EncryptionLevel
		{
			get
			{
				if (this.Document == null)
				{
					this.encryptionLevel = WebBrowserEncryptionLevel.Unknown;
				}
				return this.encryptionLevel;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Windows.Forms.WebBrowser" /> control is currently loading a new document.</summary>
		/// <returns>true if the control is busy loading a document; otherwise, false.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x06004A33 RID: 18995 RVA: 0x001379C1 File Offset: 0x00135BC1
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsBusy
		{
			get
			{
				return !(this.Document == null) && this.AxIWebBrowser2.Busy;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Windows.Forms.WebBrowser" /> control is in offline mode.</summary>
		/// <returns>true if the <see cref="T:System.Windows.Forms.WebBrowser" /> control is in offline mode; otherwise, false.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x06004A34 RID: 18996 RVA: 0x001379DE File Offset: 0x00135BDE
		[SRDescription("WebBrowserIsOfflineDescr")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsOffline
		{
			get
			{
				return this.AxIWebBrowser2.Offline;
			}
		}

		/// <summary>Gets or a sets a value indicating whether the shortcut menu of the <see cref="T:System.Windows.Forms.WebBrowser" /> control is enabled.</summary>
		/// <returns>true if the <see cref="T:System.Windows.Forms.WebBrowser" /> control shortcut menu is enabled; otherwise, false. The default is true.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x06004A35 RID: 18997 RVA: 0x001379EB File Offset: 0x00135BEB
		// (set) Token: 0x06004A36 RID: 18998 RVA: 0x001379F9 File Offset: 0x00135BF9
		[SRDescription("WebBrowserIsWebBrowserContextMenuEnabledDescr")]
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		public bool IsWebBrowserContextMenuEnabled
		{
			get
			{
				return this.webBrowserState[4];
			}
			set
			{
				this.webBrowserState[4] = value;
			}
		}

		/// <summary>Gets or sets an object that can be accessed by scripting code that is contained within a Web page displayed in the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <returns>The object being made available to the scripting code.</returns>
		/// <exception cref="T:System.ArgumentException">The specified value when setting this property is an instance of a non-public type.-or-The specified value when setting this property is an instance of a type that is not COM-visible. For more information, see <see cref="M:System.Runtime.InteropServices.Marshal.IsTypeVisibleFromCom(System.Type)" />.</exception>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x06004A37 RID: 18999 RVA: 0x00137A08 File Offset: 0x00135C08
		// (set) Token: 0x06004A38 RID: 19000 RVA: 0x00137A10 File Offset: 0x00135C10
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object ObjectForScripting
		{
			get
			{
				return this.objectForScripting;
			}
			set
			{
				if (value != null)
				{
					Type type = value.GetType();
					if (!Marshal.IsTypeVisibleFromCom(type))
					{
						throw new ArgumentException(SR.GetString("WebBrowserObjectForScriptingComVisibleOnly"));
					}
				}
				this.objectForScripting = value;
			}
		}

		/// <summary>This property is not meaningful for this control.</summary>
		/// <returns>
		///   <see cref="F:System.Windows.Forms.Padding.Empty" />
		/// </returns>
		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x06004A39 RID: 19001 RVA: 0x00013442 File Offset: 0x00011642
		// (set) Token: 0x06004A3A RID: 19002 RVA: 0x0001344A File Offset: 0x0001164A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Padding Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
			}
		}

		/// <summary>Occurs when the value of the <see cref="P:System.Windows.Forms.WebBrowser.Padding" /> property changes.</summary>
		// Token: 0x140003BA RID: 954
		// (add) Token: 0x06004A3B RID: 19003 RVA: 0x00013453 File Offset: 0x00011653
		// (remove) Token: 0x06004A3C RID: 19004 RVA: 0x0001345C File Offset: 0x0001165C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRCategory("CatLayout")]
		[SRDescription("ControlOnPaddingChangedDescr")]
		public new event EventHandler PaddingChanged
		{
			add
			{
				base.PaddingChanged += value;
			}
			remove
			{
				base.PaddingChanged -= value;
			}
		}

		/// <summary>Gets a value indicating the current state of the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.WebBrowserReadyState" /> values.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x06004A3D RID: 19005 RVA: 0x00137A46 File Offset: 0x00135C46
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebBrowserReadyState ReadyState
		{
			get
			{
				if (this.Document == null)
				{
					return WebBrowserReadyState.Uninitialized;
				}
				return this.AxIWebBrowser2.ReadyState;
			}
		}

		/// <summary>Gets the status text of the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <returns>The status text.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x06004A3E RID: 19006 RVA: 0x00137A63 File Offset: 0x00135C63
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string StatusText
		{
			get
			{
				if (this.Document == null)
				{
					this.statusText = "";
				}
				return this.statusText;
			}
		}

		/// <summary>Gets or sets the URL of the current document.</summary>
		/// <returns>A <see cref="T:System.Uri" /> representing the URL of the current document.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <exception cref="T:System.ArgumentException">The specified value when setting this property is not an absolute URI. For more information, see <see cref="P:System.Uri.IsAbsoluteUri" />.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x06004A3F RID: 19007 RVA: 0x00137A84 File Offset: 0x00135C84
		// (set) Token: 0x06004A40 RID: 19008 RVA: 0x00137AC8 File Offset: 0x00135CC8
		[SRDescription("WebBrowserUrlDescr")]
		[Bindable(true)]
		[SRCategory("CatBehavior")]
		[TypeConverter(typeof(WebBrowserUriTypeConverter))]
		[DefaultValue(null)]
		public Uri Url
		{
			get
			{
				string locationURL = this.AxIWebBrowser2.LocationURL;
				if (string.IsNullOrEmpty(locationURL))
				{
					return null;
				}
				Uri result;
				try
				{
					result = new Uri(locationURL);
				}
				catch (UriFormatException)
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (value != null && value.ToString() == "")
				{
					value = null;
				}
				this.PerformNavigateHelper(this.ReadyNavigateToUrl(value), false, null, null, null);
			}
		}

		/// <summary>Gets the version of Internet Explorer installed.</summary>
		/// <returns>A <see cref="T:System.Version" /> object representing the version of Internet Explorer installed.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x06004A41 RID: 19009 RVA: 0x00137AFC File Offset: 0x00135CFC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Version Version
		{
			get
			{
				string fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "mshtml.dll");
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(fileName);
				return new Version(versionInfo.FileMajorPart, versionInfo.FileMinorPart, versionInfo.FileBuildPart, versionInfo.FilePrivatePart);
			}
		}

		/// <summary>Navigates the <see cref="T:System.Windows.Forms.WebBrowser" /> control to the previous page in the navigation history, if one is available.</summary>
		/// <returns>true if the navigation succeeds; false if a previous page in the navigation history is not available.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A42 RID: 19010 RVA: 0x00137B40 File Offset: 0x00135D40
		public bool GoBack()
		{
			bool result = true;
			try
			{
				this.AxIWebBrowser2.GoBack();
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
				result = false;
			}
			return result;
		}

		/// <summary>Navigates the <see cref="T:System.Windows.Forms.WebBrowser" /> control to the next page in the navigation history, if one is available.</summary>
		/// <returns>true if the navigation succeeds; false if a subsequent page in the navigation history is not available.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A43 RID: 19011 RVA: 0x00137B7C File Offset: 0x00135D7C
		public bool GoForward()
		{
			bool result = true;
			try
			{
				this.AxIWebBrowser2.GoForward();
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
				result = false;
			}
			return result;
		}

		/// <summary>Navigates the <see cref="T:System.Windows.Forms.WebBrowser" /> control to the home page of the current user.</summary>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A44 RID: 19012 RVA: 0x00137BB8 File Offset: 0x00135DB8
		public void GoHome()
		{
			this.AxIWebBrowser2.GoHome();
		}

		/// <summary>Navigates the <see cref="T:System.Windows.Forms.WebBrowser" /> control to the default search page of the current user.</summary>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A45 RID: 19013 RVA: 0x00137BC5 File Offset: 0x00135DC5
		public void GoSearch()
		{
			this.AxIWebBrowser2.GoSearch();
		}

		/// <summary>Loads the document at the location indicated by the specified <see cref="T:System.Uri" /> into the <see cref="T:System.Windows.Forms.WebBrowser" /> control, replacing the previous document.</summary>
		/// <param name="url">A <see cref="T:System.Uri" /> representing the URL of the document to load. </param>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="url" /> parameter value does not represent an absolute URI. For more information, see <see cref="P:System.Uri.IsAbsoluteUri" />.</exception>
		// Token: 0x06004A46 RID: 19014 RVA: 0x00137BD2 File Offset: 0x00135DD2
		public void Navigate(Uri url)
		{
			this.Url = url;
		}

		/// <summary>Loads the document at the specified Uniform Resource Locator (URL) into the <see cref="T:System.Windows.Forms.WebBrowser" /> control, replacing the previous document.</summary>
		/// <param name="urlString">The URL of the document to load.</param>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A47 RID: 19015 RVA: 0x00137BDB File Offset: 0x00135DDB
		public void Navigate(string urlString)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(urlString), false, null, null, null);
		}

		/// <summary>Loads the document at the location indicated by the specified <see cref="T:System.Uri" /> into the <see cref="T:System.Windows.Forms.WebBrowser" /> control, replacing the contents of the Web page frame with the specified name.</summary>
		/// <param name="url">A <see cref="T:System.Uri" /> representing the URL of the document to load.</param>
		/// <param name="targetFrameName">The name of the frame in which to load the document. </param>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="url" /> parameter value does not represent an absolute URI. For more information, see <see cref="P:System.Uri.IsAbsoluteUri" />.</exception>
		// Token: 0x06004A48 RID: 19016 RVA: 0x00137BEE File Offset: 0x00135DEE
		public void Navigate(Uri url, string targetFrameName)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(url), false, targetFrameName, null, null);
		}

		/// <summary>Loads the document at the specified Uniform Resource Locator (URL) into the <see cref="T:System.Windows.Forms.WebBrowser" /> control, replacing the contents of the Web page frame with the specified name.</summary>
		/// <param name="urlString">The URL of the document to load.</param>
		/// <param name="targetFrameName">The name of the frame in which to load the document.</param>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A49 RID: 19017 RVA: 0x00137C01 File Offset: 0x00135E01
		public void Navigate(string urlString, string targetFrameName)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(urlString), false, targetFrameName, null, null);
		}

		/// <summary>Loads the document at the location indicated by the specified <see cref="T:System.Uri" /> into a new browser window or into the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <param name="url">A <see cref="T:System.Uri" /> representing the URL of the document to load.</param>
		/// <param name="newWindow">true to load the document into a new browser window; false to load the document into the <see cref="T:System.Windows.Forms.WebBrowser" /> control. </param>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="url" /> parameter value does not represent an absolute URI. For more information, see <see cref="P:System.Uri.IsAbsoluteUri" />.</exception>
		// Token: 0x06004A4A RID: 19018 RVA: 0x00137C14 File Offset: 0x00135E14
		public void Navigate(Uri url, bool newWindow)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(url), newWindow, null, null, null);
		}

		/// <summary>Loads the document at the specified Uniform Resource Locator (URL) into a new browser window or into the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <param name="urlString">The URL of the document to load.</param>
		/// <param name="newWindow">true to load the document into a new browser window; false to load the document into the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</param>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A4B RID: 19019 RVA: 0x00137C27 File Offset: 0x00135E27
		public void Navigate(string urlString, bool newWindow)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(urlString), newWindow, null, null, null);
		}

		/// <summary>Loads the document at the location indicated by the specified <see cref="T:System.Uri" /> into the <see cref="T:System.Windows.Forms.WebBrowser" /> control, requesting it using the specified HTTP data and replacing the contents of the Web page frame with the specified name.</summary>
		/// <param name="url">A <see cref="T:System.Uri" /> representing the URL of the document to load.</param>
		/// <param name="targetFrameName">The name of the frame in which to load the document.</param>
		/// <param name="postData">HTTP POST data such as form data.</param>
		/// <param name="additionalHeaders">HTTP headers to add to the default headers.</param>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="url" /> parameter value does not represent an absolute URI. For more information, see <see cref="P:System.Uri.IsAbsoluteUri" />.</exception>
		// Token: 0x06004A4C RID: 19020 RVA: 0x00137C3A File Offset: 0x00135E3A
		public void Navigate(Uri url, string targetFrameName, byte[] postData, string additionalHeaders)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(url), false, targetFrameName, postData, additionalHeaders);
		}

		/// <summary>Loads the document at the specified Uniform Resource Locator (URL) into the <see cref="T:System.Windows.Forms.WebBrowser" /> control, requesting it using the specified HTTP data and replacing the contents of the Web page frame with the specified name.</summary>
		/// <param name="urlString">The URL of the document to load.</param>
		/// <param name="targetFrameName">The name of the frame in which to load the document.</param>
		/// <param name="postData">HTTP POST data such as form data.</param>
		/// <param name="additionalHeaders">HTTP headers to add to the default headers.</param>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		// Token: 0x06004A4D RID: 19021 RVA: 0x00137C4E File Offset: 0x00135E4E
		public void Navigate(string urlString, string targetFrameName, byte[] postData, string additionalHeaders)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(urlString), false, targetFrameName, postData, additionalHeaders);
		}

		/// <summary>Prints the document currently displayed in the <see cref="T:System.Windows.Forms.WebBrowser" /> control using the current print and page settings.</summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A4E RID: 19022 RVA: 0x00137C64 File Offset: 0x00135E64
		public void Print()
		{
			IntSecurity.DefaultPrinting.Demand();
			object obj = null;
			try
			{
				this.AxIWebBrowser2.ExecWB(NativeMethods.OLECMDID.OLECMDID_PRINT, NativeMethods.OLECMDEXECOPT.OLECMDEXECOPT_DONTPROMPTUSER, ref obj, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		/// <summary>Reloads the document currently displayed in the <see cref="T:System.Windows.Forms.WebBrowser" /> control by checking the server for an updated version.</summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A4F RID: 19023 RVA: 0x00137CB0 File Offset: 0x00135EB0
		public override void Refresh()
		{
			try
			{
				if (this.ShouldSerializeDocumentText())
				{
					string documentText = this.DocumentText;
					this.AxIWebBrowser2.Refresh();
					this.DocumentText = documentText;
				}
				else
				{
					this.AxIWebBrowser2.Refresh();
				}
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		/// <summary>Reloads the document currently displayed in the <see cref="T:System.Windows.Forms.WebBrowser" /> control using the specified refresh options.</summary>
		/// <param name="opt">One of the <see cref="T:System.Windows.Forms.WebBrowserRefreshOption" /> values. </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A50 RID: 19024 RVA: 0x00137D0C File Offset: 0x00135F0C
		public void Refresh(WebBrowserRefreshOption opt)
		{
			object obj = opt;
			try
			{
				if (this.ShouldSerializeDocumentText())
				{
					string documentText = this.DocumentText;
					this.AxIWebBrowser2.Refresh2(ref obj);
					this.DocumentText = documentText;
				}
				else
				{
					this.AxIWebBrowser2.Refresh2(ref obj);
				}
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether scroll bars are displayed in the <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <returns>true if scroll bars are displayed in the control; otherwise, false. The default is true.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x06004A51 RID: 19025 RVA: 0x00137D74 File Offset: 0x00135F74
		// (set) Token: 0x06004A52 RID: 19026 RVA: 0x00137D83 File Offset: 0x00135F83
		[SRDescription("WebBrowserScrollBarsEnabledDescr")]
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		public bool ScrollBarsEnabled
		{
			get
			{
				return this.webBrowserState[32];
			}
			set
			{
				if (value != this.webBrowserState[32])
				{
					this.webBrowserState[32] = value;
					this.Refresh();
				}
			}
		}

		/// <summary>Opens the Internet Explorer Page Setup dialog box.</summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A53 RID: 19027 RVA: 0x00137DAC File Offset: 0x00135FAC
		public void ShowPageSetupDialog()
		{
			IntSecurity.SafePrinting.Demand();
			object obj = null;
			try
			{
				this.AxIWebBrowser2.ExecWB(NativeMethods.OLECMDID.OLECMDID_PAGESETUP, NativeMethods.OLECMDEXECOPT.OLECMDEXECOPT_PROMPTUSER, ref obj, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		/// <summary>Opens the Internet Explorer Print dialog box without setting header and footer values.</summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A54 RID: 19028 RVA: 0x00137DF8 File Offset: 0x00135FF8
		public void ShowPrintDialog()
		{
			IntSecurity.SafePrinting.Demand();
			object obj = null;
			try
			{
				this.AxIWebBrowser2.ExecWB(NativeMethods.OLECMDID.OLECMDID_PRINT, NativeMethods.OLECMDEXECOPT.OLECMDEXECOPT_PROMPTUSER, ref obj, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		/// <summary>Opens the Internet Explorer Print Preview dialog box.</summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A55 RID: 19029 RVA: 0x00137E44 File Offset: 0x00136044
		public void ShowPrintPreviewDialog()
		{
			IntSecurity.SafePrinting.Demand();
			object obj = null;
			try
			{
				this.AxIWebBrowser2.ExecWB(NativeMethods.OLECMDID.OLECMDID_PRINTPREVIEW, NativeMethods.OLECMDEXECOPT.OLECMDEXECOPT_PROMPTUSER, ref obj, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		/// <summary>Opens the Internet Explorer Properties dialog box for the current document.</summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A56 RID: 19030 RVA: 0x00137E90 File Offset: 0x00136090
		public void ShowPropertiesDialog()
		{
			object obj = null;
			try
			{
				this.AxIWebBrowser2.ExecWB(NativeMethods.OLECMDID.OLECMDID_PROPERTIES, NativeMethods.OLECMDEXECOPT.OLECMDEXECOPT_PROMPTUSER, ref obj, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		/// <summary>Opens the Internet Explorer Save Web Page dialog box or the Save dialog box of the hosted document if it is not an HTML page.</summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A57 RID: 19031 RVA: 0x00137ED4 File Offset: 0x001360D4
		public void ShowSaveAsDialog()
		{
			IntSecurity.FileDialogSaveFile.Demand();
			object obj = null;
			try
			{
				this.AxIWebBrowser2.ExecWB(NativeMethods.OLECMDID.OLECMDID_SAVEAS, NativeMethods.OLECMDEXECOPT.OLECMDEXECOPT_DODEFAULT, ref obj, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		/// <summary>Cancels any pending navigation and stops any dynamic page elements, such as background sounds and animations.</summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004A58 RID: 19032 RVA: 0x00137F20 File Offset: 0x00136120
		public void Stop()
		{
			try
			{
				this.AxIWebBrowser2.Stop();
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		/// <summary>Occurs when the <see cref="P:System.Windows.Forms.WebBrowser.CanGoBack" /> property value changes.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x140003BB RID: 955
		// (add) Token: 0x06004A59 RID: 19033 RVA: 0x00137F58 File Offset: 0x00136158
		// (remove) Token: 0x06004A5A RID: 19034 RVA: 0x00137F90 File Offset: 0x00136190
		[Browsable(false)]
		[SRCategory("CatPropertyChanged")]
		[SRDescription("WebBrowserCanGoBackChangedDescr")]
		public event EventHandler CanGoBackChanged;

		/// <summary>Occurs when the <see cref="P:System.Windows.Forms.WebBrowser.CanGoForward" /> property value changes.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x140003BC RID: 956
		// (add) Token: 0x06004A5B RID: 19035 RVA: 0x00137FC8 File Offset: 0x001361C8
		// (remove) Token: 0x06004A5C RID: 19036 RVA: 0x00138000 File Offset: 0x00136200
		[Browsable(false)]
		[SRCategory("CatPropertyChanged")]
		[SRDescription("WebBrowserCanGoForwardChangedDescr")]
		public event EventHandler CanGoForwardChanged;

		/// <summary>Occurs when the <see cref="T:System.Windows.Forms.WebBrowser" /> control finishes loading a document.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x140003BD RID: 957
		// (add) Token: 0x06004A5D RID: 19037 RVA: 0x00138038 File Offset: 0x00136238
		// (remove) Token: 0x06004A5E RID: 19038 RVA: 0x00138070 File Offset: 0x00136270
		[SRCategory("CatBehavior")]
		[SRDescription("WebBrowserDocumentCompletedDescr")]
		public event WebBrowserDocumentCompletedEventHandler DocumentCompleted;

		/// <summary>Occurs when the <see cref="P:System.Windows.Forms.WebBrowser.DocumentTitle" /> property value changes.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x140003BE RID: 958
		// (add) Token: 0x06004A5F RID: 19039 RVA: 0x001380A8 File Offset: 0x001362A8
		// (remove) Token: 0x06004A60 RID: 19040 RVA: 0x001380E0 File Offset: 0x001362E0
		[Browsable(false)]
		[SRCategory("CatPropertyChanged")]
		[SRDescription("WebBrowserDocumentTitleChangedDescr")]
		public event EventHandler DocumentTitleChanged;

		/// <summary>Occurs when the <see cref="T:System.Windows.Forms.WebBrowser" /> control navigates to or away from a Web site that uses encryption.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x140003BF RID: 959
		// (add) Token: 0x06004A61 RID: 19041 RVA: 0x00138118 File Offset: 0x00136318
		// (remove) Token: 0x06004A62 RID: 19042 RVA: 0x00138150 File Offset: 0x00136350
		[Browsable(false)]
		[SRCategory("CatPropertyChanged")]
		[SRDescription("WebBrowserEncryptionLevelChangedDescr")]
		public event EventHandler EncryptionLevelChanged;

		/// <summary>Occurs when the <see cref="T:System.Windows.Forms.WebBrowser" /> control downloads a file.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x140003C0 RID: 960
		// (add) Token: 0x06004A63 RID: 19043 RVA: 0x00138188 File Offset: 0x00136388
		// (remove) Token: 0x06004A64 RID: 19044 RVA: 0x001381C0 File Offset: 0x001363C0
		[SRCategory("CatBehavior")]
		[SRDescription("WebBrowserFileDownloadDescr")]
		public event EventHandler FileDownload;

		/// <summary>Occurs when the <see cref="T:System.Windows.Forms.WebBrowser" /> control has navigated to a new document and has begun loading it.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x140003C1 RID: 961
		// (add) Token: 0x06004A65 RID: 19045 RVA: 0x001381F8 File Offset: 0x001363F8
		// (remove) Token: 0x06004A66 RID: 19046 RVA: 0x00138230 File Offset: 0x00136430
		[SRCategory("CatAction")]
		[SRDescription("WebBrowserNavigatedDescr")]
		public event WebBrowserNavigatedEventHandler Navigated;

		/// <summary>Occurs before the <see cref="T:System.Windows.Forms.WebBrowser" /> control navigates to a new document.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x140003C2 RID: 962
		// (add) Token: 0x06004A67 RID: 19047 RVA: 0x00138268 File Offset: 0x00136468
		// (remove) Token: 0x06004A68 RID: 19048 RVA: 0x001382A0 File Offset: 0x001364A0
		[SRCategory("CatAction")]
		[SRDescription("WebBrowserNavigatingDescr")]
		public event WebBrowserNavigatingEventHandler Navigating;

		/// <summary>Occurs before a new browser window is opened.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x140003C3 RID: 963
		// (add) Token: 0x06004A69 RID: 19049 RVA: 0x001382D8 File Offset: 0x001364D8
		// (remove) Token: 0x06004A6A RID: 19050 RVA: 0x00138310 File Offset: 0x00136510
		[SRCategory("CatAction")]
		[SRDescription("WebBrowserNewWindowDescr")]
		public event CancelEventHandler NewWindow;

		/// <summary>Occurs when the <see cref="T:System.Windows.Forms.WebBrowser" /> control has updated information on the download progress of a document it is navigating to.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x140003C4 RID: 964
		// (add) Token: 0x06004A6B RID: 19051 RVA: 0x00138348 File Offset: 0x00136548
		// (remove) Token: 0x06004A6C RID: 19052 RVA: 0x00138380 File Offset: 0x00136580
		[SRCategory("CatAction")]
		[SRDescription("WebBrowserProgressChangedDescr")]
		public event WebBrowserProgressChangedEventHandler ProgressChanged;

		/// <summary>Occurs when the <see cref="P:System.Windows.Forms.WebBrowser.StatusText" /> property value changes.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x140003C5 RID: 965
		// (add) Token: 0x06004A6D RID: 19053 RVA: 0x001383B8 File Offset: 0x001365B8
		// (remove) Token: 0x06004A6E RID: 19054 RVA: 0x001383F0 File Offset: 0x001365F0
		[Browsable(false)]
		[SRCategory("CatPropertyChanged")]
		[SRDescription("WebBrowserStatusTextChangedDescr")]
		public event EventHandler StatusTextChanged;

		/// <summary>Gets a value indicating whether the control or any of its child windows has input focus.</summary>
		/// <returns>true if the control or any of its child windows has input focus; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x06004A6F RID: 19055 RVA: 0x00138428 File Offset: 0x00136628
		public override bool Focused
		{
			get
			{
				if (base.Focused)
				{
					return true;
				}
				IntPtr focus = UnsafeNativeMethods.GetFocus();
				return focus != IntPtr.Zero && SafeNativeMethods.IsChild(new HandleRef(this, base.Handle), new HandleRef(null, focus));
			}
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Windows.Forms.WebBrowser" /> and optionally releases the managed resources. </summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources. </param>
		// Token: 0x06004A70 RID: 19056 RVA: 0x0013846C File Offset: 0x0013666C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.htmlShimManager != null)
				{
					this.htmlShimManager.Dispose();
				}
				this.DetachSink();
				base.ActiveXSite.Dispose();
			}
			base.Dispose(disposing);
		}

		/// <summary>Gets the default size of the control.</summary>
		/// <returns>Gets the default size of the control.</returns>
		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x06004A71 RID: 19057 RVA: 0x0013849C File Offset: 0x0013669C
		protected override Size DefaultSize
		{
			get
			{
				return new Size(250, 250);
			}
		}

		/// <summary>Called by the control when the underlying ActiveX control is created.</summary>
		/// <param name="nativeActiveXObject">An object that represents the underlying ActiveX control.</param>
		// Token: 0x06004A72 RID: 19058 RVA: 0x001384AD File Offset: 0x001366AD
		protected override void AttachInterfaces(object nativeActiveXObject)
		{
			this.axIWebBrowser2 = (UnsafeNativeMethods.IWebBrowser2)nativeActiveXObject;
		}

		/// <summary>Called by the control when the underlying ActiveX control is discarded.</summary>
		// Token: 0x06004A73 RID: 19059 RVA: 0x001384BB File Offset: 0x001366BB
		protected override void DetachInterfaces()
		{
			this.axIWebBrowser2 = null;
		}

		/// <summary>Returns a reference to the unmanaged WebBrowser ActiveX control site, which you can extend to customize the managed <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.WebBrowser.WebBrowserSite" /> that represents the WebBrowser ActiveX control site.</returns>
		// Token: 0x06004A74 RID: 19060 RVA: 0x001384C4 File Offset: 0x001366C4
		protected override WebBrowserSiteBase CreateWebBrowserSiteBase()
		{
			return new WebBrowser.WebBrowserSite(this);
		}

		/// <summary>Associates the underlying ActiveX control with a client that can handle control events.</summary>
		// Token: 0x06004A75 RID: 19061 RVA: 0x001384CC File Offset: 0x001366CC
		protected override void CreateSink()
		{
			object activeXInstance = this.activeXInstance;
			if (activeXInstance != null)
			{
				this.webBrowserEvent = new WebBrowser.WebBrowserEvent(this);
				this.webBrowserEvent.AllowNavigation = this.AllowNavigation;
				this.cookie = new AxHost.ConnectionPointCookie(activeXInstance, this.webBrowserEvent, typeof(UnsafeNativeMethods.DWebBrowserEvents2));
			}
		}

		/// <summary>Releases the event-handling client attached in the <see cref="M:System.Windows.Forms.WebBrowser.CreateSink" /> method from the underlying ActiveX control.</summary>
		// Token: 0x06004A76 RID: 19062 RVA: 0x0013851C File Offset: 0x0013671C
		protected override void DetachSink()
		{
			if (this.cookie != null)
			{
				this.cookie.Disconnect();
				this.cookie = null;
			}
		}

		// Token: 0x06004A77 RID: 19063 RVA: 0x00138538 File Offset: 0x00136738
		internal override void OnTopMostActiveXParentChanged(EventArgs e)
		{
			if (base.TopMostParent.IsIEParent)
			{
				WebBrowser.createdInIE = true;
				this.CheckIfCreatedInIE();
				return;
			}
			WebBrowser.createdInIE = false;
			base.OnTopMostActiveXParentChanged(e);
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.WebBrowser.CanGoBackChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06004A78 RID: 19064 RVA: 0x00138561 File Offset: 0x00136761
		protected virtual void OnCanGoBackChanged(EventArgs e)
		{
			if (this.CanGoBackChanged != null)
			{
				this.CanGoBackChanged(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.WebBrowser.CanGoForwardChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06004A79 RID: 19065 RVA: 0x00138578 File Offset: 0x00136778
		protected virtual void OnCanGoForwardChanged(EventArgs e)
		{
			if (this.CanGoForwardChanged != null)
			{
				this.CanGoForwardChanged(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.WebBrowser.DocumentCompleted" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.WebBrowserDocumentCompletedEventArgs" /> that contains the event data. </param>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Windows.Forms.WebBrowser" /> instance is no longer valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">A reference to an implementation of the IWebBrowser2 interface could not be retrieved from the underlying ActiveX WebBrowser control.</exception>
		// Token: 0x06004A7A RID: 19066 RVA: 0x0013858F File Offset: 0x0013678F
		protected virtual void OnDocumentCompleted(WebBrowserDocumentCompletedEventArgs e)
		{
			this.AxIWebBrowser2.RegisterAsDropTarget = this.AllowWebBrowserDrop;
			if (this.DocumentCompleted != null)
			{
				this.DocumentCompleted(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.WebBrowser.DocumentTitleChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06004A7B RID: 19067 RVA: 0x001385B7 File Offset: 0x001367B7
		protected virtual void OnDocumentTitleChanged(EventArgs e)
		{
			if (this.DocumentTitleChanged != null)
			{
				this.DocumentTitleChanged(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.WebBrowser.EncryptionLevelChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06004A7C RID: 19068 RVA: 0x001385CE File Offset: 0x001367CE
		protected virtual void OnEncryptionLevelChanged(EventArgs e)
		{
			if (this.EncryptionLevelChanged != null)
			{
				this.EncryptionLevelChanged(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.WebBrowser.FileDownload" /> event.</summary>
		/// <param name="e">A <see cref="T:System.ComponentModel.CancelEventArgs" /> that contains the event data. </param>
		// Token: 0x06004A7D RID: 19069 RVA: 0x001385E5 File Offset: 0x001367E5
		protected virtual void OnFileDownload(EventArgs e)
		{
			if (this.FileDownload != null)
			{
				this.FileDownload(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.WebBrowser.Navigated" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.WebBrowserNavigatedEventArgs" /> that contains the event data. </param>
		// Token: 0x06004A7E RID: 19070 RVA: 0x001385FC File Offset: 0x001367FC
		protected virtual void OnNavigated(WebBrowserNavigatedEventArgs e)
		{
			if (this.Navigated != null)
			{
				this.Navigated(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.WebBrowser.Navigating" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.WebBrowserNavigatingEventArgs" /> that contains the event data. </param>
		// Token: 0x06004A7F RID: 19071 RVA: 0x00138613 File Offset: 0x00136813
		protected virtual void OnNavigating(WebBrowserNavigatingEventArgs e)
		{
			if (this.Navigating != null)
			{
				this.Navigating(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.WebBrowser.NewWindow" /> event.</summary>
		/// <param name="e">A <see cref="T:System.ComponentModel.CancelEventArgs" /> that contains the event data. </param>
		// Token: 0x06004A80 RID: 19072 RVA: 0x0013862A File Offset: 0x0013682A
		protected virtual void OnNewWindow(CancelEventArgs e)
		{
			if (this.NewWindow != null)
			{
				this.NewWindow(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.WebBrowser.ProgressChanged" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.WebBrowserProgressChangedEventArgs" /> that contains the event data. </param>
		// Token: 0x06004A81 RID: 19073 RVA: 0x00138641 File Offset: 0x00136841
		protected virtual void OnProgressChanged(WebBrowserProgressChangedEventArgs e)
		{
			if (this.ProgressChanged != null)
			{
				this.ProgressChanged(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.WebBrowser.StatusTextChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06004A82 RID: 19074 RVA: 0x00138658 File Offset: 0x00136858
		protected virtual void OnStatusTextChanged(EventArgs e)
		{
			if (this.StatusTextChanged != null)
			{
				this.StatusTextChanged(this, e);
			}
		}

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x06004A83 RID: 19075 RVA: 0x0013866F File Offset: 0x0013686F
		internal HtmlShimManager ShimManager
		{
			get
			{
				if (this.htmlShimManager == null)
				{
					this.htmlShimManager = new HtmlShimManager();
				}
				return this.htmlShimManager;
			}
		}

		// Token: 0x06004A84 RID: 19076 RVA: 0x0013868A File Offset: 0x0013688A
		private void CheckIfCreatedInIE()
		{
			if (!WebBrowser.createdInIE)
			{
				return;
			}
			if (this.ParentInternal != null)
			{
				this.ParentInternal.Controls.Remove(this);
				base.Dispose();
				return;
			}
			base.Dispose();
			throw new NotSupportedException(SR.GetString("WebBrowserInIENotSupported"));
		}

		// Token: 0x06004A85 RID: 19077 RVA: 0x001386CC File Offset: 0x001368CC
		internal static void EnsureUrlConnectPermission(Uri url)
		{
			WebPermission webPermission = new WebPermission(NetworkAccess.Connect, url.AbsoluteUri);
			webPermission.Demand();
		}

		// Token: 0x06004A86 RID: 19078 RVA: 0x001386ED File Offset: 0x001368ED
		private string ReadyNavigateToUrl(string urlString)
		{
			if (string.IsNullOrEmpty(urlString))
			{
				urlString = "about:blank";
			}
			if (!this.webBrowserState[2])
			{
				this.documentStreamToSetOnLoad = null;
			}
			return urlString;
		}

		// Token: 0x06004A87 RID: 19079 RVA: 0x00138714 File Offset: 0x00136914
		private string ReadyNavigateToUrl(Uri url)
		{
			string urlString;
			if (url == null)
			{
				urlString = "about:blank";
			}
			else
			{
				if (!url.IsAbsoluteUri)
				{
					throw new ArgumentException(SR.GetString("WebBrowserNavigateAbsoluteUri", new object[]
					{
						"uri"
					}));
				}
				urlString = (url.IsFile ? url.OriginalString : url.AbsoluteUri);
			}
			return this.ReadyNavigateToUrl(urlString);
		}

		// Token: 0x06004A88 RID: 19080 RVA: 0x00138778 File Offset: 0x00136978
		private void PerformNavigateHelper(string urlString, bool newWindow, string targetFrameName, byte[] postData, string headers)
		{
			object obj = urlString;
			object obj2 = newWindow ? 1 : 0;
			object obj3 = targetFrameName;
			object obj4 = postData;
			object obj5 = headers;
			this.PerformNavigate2(ref obj, ref obj2, ref obj3, ref obj4, ref obj5);
		}

		// Token: 0x06004A89 RID: 19081 RVA: 0x001387B0 File Offset: 0x001369B0
		private void PerformNavigate2(ref object URL, ref object flags, ref object targetFrameName, ref object postData, ref object headers)
		{
			try
			{
				this.AxIWebBrowser2.Navigate2(ref URL, ref flags, ref targetFrameName, ref postData, ref headers);
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode != -2147023673)
				{
					throw;
				}
			}
		}

		// Token: 0x06004A8A RID: 19082 RVA: 0x001387F4 File Offset: 0x001369F4
		private bool ShouldSerializeDocumentText()
		{
			return this.IsValidUrl;
		}

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x06004A8B RID: 19083 RVA: 0x001387FC File Offset: 0x001369FC
		private bool IsValidUrl
		{
			get
			{
				return this.Url == null || this.Url.AbsoluteUri == "about:blank";
			}
		}

		// Token: 0x06004A8C RID: 19084 RVA: 0x00138823 File Offset: 0x00136A23
		private bool ShouldSerializeUrl()
		{
			return !this.ShouldSerializeDocumentText();
		}

		// Token: 0x06004A8D RID: 19085 RVA: 0x00138830 File Offset: 0x00136A30
		private bool ShowContextMenu(int x, int y)
		{
			ContextMenuStrip contextMenuStrip = this.ContextMenuStrip;
			ContextMenu contextMenu = (contextMenuStrip != null) ? null : this.ContextMenu;
			if (contextMenuStrip == null && contextMenu == null)
			{
				return false;
			}
			bool isKeyboardActivated = false;
			Point point;
			if (x == -1)
			{
				isKeyboardActivated = true;
				point = new Point(base.Width / 2, base.Height / 2);
			}
			else
			{
				point = base.PointToClientInternal(new Point(x, y));
			}
			if (base.ClientRectangle.Contains(point))
			{
				if (contextMenuStrip != null)
				{
					contextMenuStrip.ShowInternal(this, point, isKeyboardActivated);
				}
				else if (contextMenu != null)
				{
					contextMenu.Show(this, point);
				}
				return true;
			}
			return false;
		}

		/// <param name="m">The windows <see cref="T:System.Windows.Forms.Message" /> to process.</param>
		// Token: 0x06004A8E RID: 19086 RVA: 0x001388B8 File Offset: 0x00136AB8
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg == 123)
			{
				int x = NativeMethods.Util.SignedLOWORD(m.LParam);
				int y = NativeMethods.Util.SignedHIWORD(m.LParam);
				if (!this.ShowContextMenu(x, y))
				{
					this.DefWndProc(ref m);
					return;
				}
			}
			else
			{
				base.WndProc(ref m);
			}
		}

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x06004A8F RID: 19087 RVA: 0x00138904 File Offset: 0x00136B04
		private UnsafeNativeMethods.IWebBrowser2 AxIWebBrowser2
		{
			get
			{
				if (this.axIWebBrowser2 == null)
				{
					if (base.IsDisposed)
					{
						throw new ObjectDisposedException(base.GetType().Name);
					}
					base.TransitionUpTo(WebBrowserHelper.AXState.InPlaceActive);
				}
				if (this.axIWebBrowser2 == null)
				{
					throw new InvalidOperationException(SR.GetString("WebBrowserNoCastToIWebBrowser2"));
				}
				return this.axIWebBrowser2;
			}
		}

		// Token: 0x040027CA RID: 10186
		private static bool createdInIE;

		// Token: 0x040027CB RID: 10187
		private UnsafeNativeMethods.IWebBrowser2 axIWebBrowser2;

		// Token: 0x040027CC RID: 10188
		private AxHost.ConnectionPointCookie cookie;

		// Token: 0x040027CD RID: 10189
		private Stream documentStreamToSetOnLoad;

		// Token: 0x040027CE RID: 10190
		private WebBrowserEncryptionLevel encryptionLevel;

		// Token: 0x040027CF RID: 10191
		private object objectForScripting;

		// Token: 0x040027D0 RID: 10192
		private WebBrowser.WebBrowserEvent webBrowserEvent;

		// Token: 0x040027D1 RID: 10193
		internal string statusText = "";

		// Token: 0x040027D2 RID: 10194
		private const int WEBBROWSERSTATE_webBrowserShortcutsEnabled = 1;

		// Token: 0x040027D3 RID: 10195
		private const int WEBBROWSERSTATE_documentStreamJustSet = 2;

		// Token: 0x040027D4 RID: 10196
		private const int WEBBROWSERSTATE_isWebBrowserContextMenuEnabled = 4;

		// Token: 0x040027D5 RID: 10197
		private const int WEBBROWSERSTATE_canGoBack = 8;

		// Token: 0x040027D6 RID: 10198
		private const int WEBBROWSERSTATE_canGoForward = 16;

		// Token: 0x040027D7 RID: 10199
		private const int WEBBROWSERSTATE_scrollbarsEnabled = 32;

		// Token: 0x040027D8 RID: 10200
		private const int WEBBROWSERSTATE_allowNavigation = 64;

		// Token: 0x040027D9 RID: 10201
		private BitVector32 webBrowserState;

		// Token: 0x040027E5 RID: 10213
		private HtmlShimManager htmlShimManager;

		/// <summary>Represents the host window of a <see cref="T:System.Windows.Forms.WebBrowser" /> control.</summary>
		// Token: 0x02000825 RID: 2085
		[ComVisible(false)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected class WebBrowserSite : WebBrowserSiteBase, UnsafeNativeMethods.IDocHostUIHandler
		{
			/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.WebBrowser.WebBrowserSite" /> class. </summary>
			/// <param name="host">The <see cref="T:System.Windows.Forms.WebBrowser" /></param>
			// Token: 0x06006FD2 RID: 28626 RVA: 0x00199CC6 File Offset: 0x00197EC6
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public WebBrowserSite(WebBrowser host) : base(host)
			{
			}

			// Token: 0x06006FD3 RID: 28627 RVA: 0x00199CD0 File Offset: 0x00197ED0
			int UnsafeNativeMethods.IDocHostUIHandler.ShowContextMenu(int dwID, NativeMethods.POINT pt, object pcmdtReserved, object pdispReserved)
			{
				WebBrowser webBrowser = (WebBrowser)base.Host;
				if (webBrowser.IsWebBrowserContextMenuEnabled)
				{
					return 1;
				}
				if (pt.x == 0 && pt.y == 0)
				{
					pt.x = -1;
					pt.y = -1;
				}
				webBrowser.ShowContextMenu(pt.x, pt.y);
				return 0;
			}

			// Token: 0x06006FD4 RID: 28628 RVA: 0x00199D28 File Offset: 0x00197F28
			int UnsafeNativeMethods.IDocHostUIHandler.GetHostInfo(NativeMethods.DOCHOSTUIINFO info)
			{
				WebBrowser webBrowser = (WebBrowser)base.Host;
				info.dwDoubleClick = 0;
				info.dwFlags = 2097168;
				if (webBrowser.ScrollBarsEnabled)
				{
					info.dwFlags |= 128;
				}
				else
				{
					info.dwFlags |= 8;
				}
				if (Application.RenderWithVisualStyles)
				{
					info.dwFlags |= 262144;
				}
				else
				{
					info.dwFlags |= 524288;
				}
				return 0;
			}

			// Token: 0x06006FD5 RID: 28629 RVA: 0x0003BC68 File Offset: 0x00039E68
			int UnsafeNativeMethods.IDocHostUIHandler.EnableModeless(bool fEnable)
			{
				return -2147467263;
			}

			// Token: 0x06006FD6 RID: 28630 RVA: 0x00012E4E File Offset: 0x0001104E
			int UnsafeNativeMethods.IDocHostUIHandler.ShowUI(int dwID, UnsafeNativeMethods.IOleInPlaceActiveObject activeObject, NativeMethods.IOleCommandTarget commandTarget, UnsafeNativeMethods.IOleInPlaceFrame frame, UnsafeNativeMethods.IOleInPlaceUIWindow doc)
			{
				return 1;
			}

			// Token: 0x06006FD7 RID: 28631 RVA: 0x0003BC68 File Offset: 0x00039E68
			int UnsafeNativeMethods.IDocHostUIHandler.HideUI()
			{
				return -2147467263;
			}

			// Token: 0x06006FD8 RID: 28632 RVA: 0x0003BC68 File Offset: 0x00039E68
			int UnsafeNativeMethods.IDocHostUIHandler.UpdateUI()
			{
				return -2147467263;
			}

			// Token: 0x06006FD9 RID: 28633 RVA: 0x0003BC68 File Offset: 0x00039E68
			int UnsafeNativeMethods.IDocHostUIHandler.OnDocWindowActivate(bool fActivate)
			{
				return -2147467263;
			}

			// Token: 0x06006FDA RID: 28634 RVA: 0x0003BC68 File Offset: 0x00039E68
			int UnsafeNativeMethods.IDocHostUIHandler.OnFrameWindowActivate(bool fActivate)
			{
				return -2147467263;
			}

			// Token: 0x06006FDB RID: 28635 RVA: 0x0003BC68 File Offset: 0x00039E68
			int UnsafeNativeMethods.IDocHostUIHandler.ResizeBorder(NativeMethods.COMRECT rect, UnsafeNativeMethods.IOleInPlaceUIWindow doc, bool fFrameWindow)
			{
				return -2147467263;
			}

			// Token: 0x06006FDC RID: 28636 RVA: 0x0003BC68 File Offset: 0x00039E68
			int UnsafeNativeMethods.IDocHostUIHandler.GetOptionKeyPath(string[] pbstrKey, int dw)
			{
				return -2147467263;
			}

			// Token: 0x06006FDD RID: 28637 RVA: 0x000160D7 File Offset: 0x000142D7
			int UnsafeNativeMethods.IDocHostUIHandler.GetDropTarget(UnsafeNativeMethods.IOleDropTarget pDropTarget, out UnsafeNativeMethods.IOleDropTarget ppDropTarget)
			{
				ppDropTarget = null;
				return -2147467263;
			}

			// Token: 0x06006FDE RID: 28638 RVA: 0x00199DAC File Offset: 0x00197FAC
			int UnsafeNativeMethods.IDocHostUIHandler.GetExternal(out object ppDispatch)
			{
				WebBrowser webBrowser = (WebBrowser)base.Host;
				ppDispatch = webBrowser.ObjectForScripting;
				return 0;
			}

			// Token: 0x06006FDF RID: 28639 RVA: 0x00199DD0 File Offset: 0x00197FD0
			int UnsafeNativeMethods.IDocHostUIHandler.TranslateAccelerator(ref NativeMethods.MSG msg, ref Guid group, int nCmdID)
			{
				WebBrowser webBrowser = (WebBrowser)base.Host;
				if (webBrowser.WebBrowserShortcutsEnabled)
				{
					return 1;
				}
				int num = (int)msg.wParam | (int)Control.ModifierKeys;
				if (msg.message != 258 && Enum.IsDefined(typeof(Shortcut), (Shortcut)num))
				{
					return 0;
				}
				return 1;
			}

			// Token: 0x06006FE0 RID: 28640 RVA: 0x00199E2C File Offset: 0x0019802C
			int UnsafeNativeMethods.IDocHostUIHandler.TranslateUrl(int dwTranslate, string strUrlIn, out string pstrUrlOut)
			{
				pstrUrlOut = null;
				return 1;
			}

			// Token: 0x06006FE1 RID: 28641 RVA: 0x00199E32 File Offset: 0x00198032
			int UnsafeNativeMethods.IDocHostUIHandler.FilterDataObject(IDataObject pDO, out IDataObject ppDORet)
			{
				ppDORet = null;
				return 1;
			}

			// Token: 0x06006FE2 RID: 28642 RVA: 0x00199E38 File Offset: 0x00198038
			internal override void OnPropertyChanged(int dispid)
			{
				if (dispid != -525)
				{
					base.OnPropertyChanged(dispid);
				}
			}
		}

		// Token: 0x02000826 RID: 2086
		[ClassInterface(ClassInterfaceType.None)]
		private class WebBrowserEvent : StandardOleMarshalObject, UnsafeNativeMethods.DWebBrowserEvents2
		{
			// Token: 0x06006FE3 RID: 28643 RVA: 0x00199E49 File Offset: 0x00198049
			public WebBrowserEvent(WebBrowser parent)
			{
				this.parent = parent;
			}

			// Token: 0x1700187B RID: 6267
			// (get) Token: 0x06006FE4 RID: 28644 RVA: 0x00199E58 File Offset: 0x00198058
			// (set) Token: 0x06006FE5 RID: 28645 RVA: 0x00199E60 File Offset: 0x00198060
			public bool AllowNavigation
			{
				get
				{
					return this.allowNavigation;
				}
				set
				{
					this.allowNavigation = value;
				}
			}

			// Token: 0x06006FE6 RID: 28646 RVA: 0x00199E69 File Offset: 0x00198069
			public void CommandStateChange(long command, bool enable)
			{
				if (command == 2L)
				{
					this.parent.CanGoBackInternal = enable;
					return;
				}
				if (command == 1L)
				{
					this.parent.CanGoForwardInternal = enable;
				}
			}

			// Token: 0x06006FE7 RID: 28647 RVA: 0x00199E90 File Offset: 0x00198090
			public void BeforeNavigate2(object pDisp, ref object urlObject, ref object flags, ref object targetFrameName, ref object postData, ref object headers, ref bool cancel)
			{
				if (this.AllowNavigation || !this.haveNavigated)
				{
					if (targetFrameName == null)
					{
						targetFrameName = "";
					}
					if (headers == null)
					{
						headers = "";
					}
					string uriString = (urlObject == null) ? "" : ((string)urlObject);
					WebBrowserNavigatingEventArgs webBrowserNavigatingEventArgs = new WebBrowserNavigatingEventArgs(new Uri(uriString), (targetFrameName == null) ? "" : ((string)targetFrameName));
					this.parent.OnNavigating(webBrowserNavigatingEventArgs);
					cancel = webBrowserNavigatingEventArgs.Cancel;
					return;
				}
				cancel = true;
			}

			// Token: 0x06006FE8 RID: 28648 RVA: 0x00199F14 File Offset: 0x00198114
			public void DocumentComplete(object pDisp, ref object urlObject)
			{
				this.haveNavigated = true;
				if (this.parent.documentStreamToSetOnLoad != null && (string)urlObject == "about:blank")
				{
					HtmlDocument document = this.parent.Document;
					if (document != null)
					{
						UnsafeNativeMethods.IPersistStreamInit persistStreamInit = document.DomDocument as UnsafeNativeMethods.IPersistStreamInit;
						UnsafeNativeMethods.IStream pstm = new UnsafeNativeMethods.ComStreamFromDataStream(this.parent.documentStreamToSetOnLoad);
						persistStreamInit.Load(pstm);
						document.Encoding = "unicode";
					}
					this.parent.documentStreamToSetOnLoad = null;
					return;
				}
				string uriString = (urlObject == null) ? "" : urlObject.ToString();
				WebBrowserDocumentCompletedEventArgs e = new WebBrowserDocumentCompletedEventArgs(new Uri(uriString));
				this.parent.OnDocumentCompleted(e);
			}

			// Token: 0x06006FE9 RID: 28649 RVA: 0x00199FC6 File Offset: 0x001981C6
			public void TitleChange(string text)
			{
				this.parent.OnDocumentTitleChanged(EventArgs.Empty);
			}

			// Token: 0x06006FEA RID: 28650 RVA: 0x00199FD8 File Offset: 0x001981D8
			public void SetSecureLockIcon(int secureLockIcon)
			{
				this.parent.encryptionLevel = (WebBrowserEncryptionLevel)secureLockIcon;
				this.parent.OnEncryptionLevelChanged(EventArgs.Empty);
			}

			// Token: 0x06006FEB RID: 28651 RVA: 0x00199FF8 File Offset: 0x001981F8
			public void NavigateComplete2(object pDisp, ref object urlObject)
			{
				string uriString = (urlObject == null) ? "" : ((string)urlObject);
				WebBrowserNavigatedEventArgs e = new WebBrowserNavigatedEventArgs(new Uri(uriString));
				this.parent.OnNavigated(e);
			}

			// Token: 0x06006FEC RID: 28652 RVA: 0x0019A030 File Offset: 0x00198230
			public void NewWindow2(ref object ppDisp, ref bool cancel)
			{
				CancelEventArgs cancelEventArgs = new CancelEventArgs();
				this.parent.OnNewWindow(cancelEventArgs);
				cancel = cancelEventArgs.Cancel;
			}

			// Token: 0x06006FED RID: 28653 RVA: 0x0019A058 File Offset: 0x00198258
			public void ProgressChange(int progress, int progressMax)
			{
				WebBrowserProgressChangedEventArgs e = new WebBrowserProgressChangedEventArgs((long)progress, (long)progressMax);
				this.parent.OnProgressChanged(e);
			}

			// Token: 0x06006FEE RID: 28654 RVA: 0x0019A07B File Offset: 0x0019827B
			public void StatusTextChange(string text)
			{
				this.parent.statusText = ((text == null) ? "" : text);
				this.parent.OnStatusTextChanged(EventArgs.Empty);
			}

			// Token: 0x06006FEF RID: 28655 RVA: 0x0019A0A3 File Offset: 0x001982A3
			public void DownloadBegin()
			{
				this.parent.OnFileDownload(EventArgs.Empty);
			}

			// Token: 0x06006FF0 RID: 28656 RVA: 0x000070A6 File Offset: 0x000052A6
			public void FileDownload(ref bool cancel)
			{
			}

			// Token: 0x06006FF1 RID: 28657 RVA: 0x000070A6 File Offset: 0x000052A6
			public void PrivacyImpactedStateChange(bool bImpacted)
			{
			}

			// Token: 0x06006FF2 RID: 28658 RVA: 0x000070A6 File Offset: 0x000052A6
			public void UpdatePageStatus(object pDisp, ref object nPage, ref object fDone)
			{
			}

			// Token: 0x06006FF3 RID: 28659 RVA: 0x000070A6 File Offset: 0x000052A6
			public void PrintTemplateTeardown(object pDisp)
			{
			}

			// Token: 0x06006FF4 RID: 28660 RVA: 0x000070A6 File Offset: 0x000052A6
			public void PrintTemplateInstantiation(object pDisp)
			{
			}

			// Token: 0x06006FF5 RID: 28661 RVA: 0x000070A6 File Offset: 0x000052A6
			public void NavigateError(object pDisp, ref object url, ref object frame, ref object statusCode, ref bool cancel)
			{
			}

			// Token: 0x06006FF6 RID: 28662 RVA: 0x000070A6 File Offset: 0x000052A6
			public void ClientToHostWindow(ref long cX, ref long cY)
			{
			}

			// Token: 0x06006FF7 RID: 28663 RVA: 0x000070A6 File Offset: 0x000052A6
			public void WindowClosing(bool isChildWindow, ref bool cancel)
			{
			}

			// Token: 0x06006FF8 RID: 28664 RVA: 0x000070A6 File Offset: 0x000052A6
			public void WindowSetHeight(int height)
			{
			}

			// Token: 0x06006FF9 RID: 28665 RVA: 0x000070A6 File Offset: 0x000052A6
			public void WindowSetWidth(int width)
			{
			}

			// Token: 0x06006FFA RID: 28666 RVA: 0x000070A6 File Offset: 0x000052A6
			public void WindowSetTop(int top)
			{
			}

			// Token: 0x06006FFB RID: 28667 RVA: 0x000070A6 File Offset: 0x000052A6
			public void WindowSetLeft(int left)
			{
			}

			// Token: 0x06006FFC RID: 28668 RVA: 0x000070A6 File Offset: 0x000052A6
			public void WindowSetResizable(bool resizable)
			{
			}

			// Token: 0x06006FFD RID: 28669 RVA: 0x000070A6 File Offset: 0x000052A6
			public void OnTheaterMode(bool theaterMode)
			{
			}

			// Token: 0x06006FFE RID: 28670 RVA: 0x000070A6 File Offset: 0x000052A6
			public void OnFullScreen(bool fullScreen)
			{
			}

			// Token: 0x06006FFF RID: 28671 RVA: 0x000070A6 File Offset: 0x000052A6
			public void OnStatusBar(bool statusBar)
			{
			}

			// Token: 0x06007000 RID: 28672 RVA: 0x000070A6 File Offset: 0x000052A6
			public void OnMenuBar(bool menuBar)
			{
			}

			// Token: 0x06007001 RID: 28673 RVA: 0x000070A6 File Offset: 0x000052A6
			public void OnToolBar(bool toolBar)
			{
			}

			// Token: 0x06007002 RID: 28674 RVA: 0x000070A6 File Offset: 0x000052A6
			public void OnVisible(bool visible)
			{
			}

			// Token: 0x06007003 RID: 28675 RVA: 0x000070A6 File Offset: 0x000052A6
			public void OnQuit()
			{
			}

			// Token: 0x06007004 RID: 28676 RVA: 0x000070A6 File Offset: 0x000052A6
			public void PropertyChange(string szProperty)
			{
			}

			// Token: 0x06007005 RID: 28677 RVA: 0x000070A6 File Offset: 0x000052A6
			public void DownloadComplete()
			{
			}

			// Token: 0x04004339 RID: 17209
			private WebBrowser parent;

			// Token: 0x0400433A RID: 17210
			private bool allowNavigation;

			// Token: 0x0400433B RID: 17211
			private bool haveNavigated;
		}
	}
}
